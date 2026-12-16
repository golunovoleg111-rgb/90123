using System;
namespace TheEmpire {
public enum Feeling { Steady, Alarm, Isolated, Bereaved, Overwhelmed, Relieved }
public partial class Heart {
 public Feeling feeling;
 public float strain,reliefUntil,overloadUntil;
 public string InnerVoice {
  get {
   switch(feeling){
    case Feeling.Alarm:return "Всё ещё прислушиваюсь к каждому шороху.";
    case Feeling.Isolated:return "Уже забылось, когда меня просто спрашивали, как дела.";
    case Feeling.Bereaved:return "Всё ещё считаю нас по старой привычке. "+loss+"…";
    case Feeling.Overwhelmed:return "Дай мне перевести дух. Руки дрожат.";
    case Feeling.Relieved:return "Хорошо, что мы хоть немного посидели вместе.";
    default:return "";
   }
  }
 }
 public void Process(float now,float dt,bool trusted,bool safe,Identity p){
  bool lossActive=griefEnd>now;
  float pressure=(stress>=75?1:0)+(tired>=80?.55f:0)+(lonely>=72?.35f:0)
   +(lossActive?.45f:0)+(shockEnd>now?.45f:0);
  float support=(trusted?.45f:0)+(task==TaskKind.Rest?.7f:0)+(reliefUntil>now?.65f:0);
  strain=Limit(strain+dt*(pressure-(p.trait==1?.88f:.6f)-support));
  if(strain>=65&&safe&&now>=overloadUntil){
   overloadUntil=now+18;strain=25;
  }
  Feeling state=now<overloadUntil?Feeling.Overwhelmed:lossActive?Feeling.Bereaved:
   now<reliefUntil?Feeling.Relieved:shockEnd>now||stress>=(feeling==Feeling.Alarm?50:68)?Feeling.Alarm:
   lonely>=(feeling==Feeling.Isolated?48:70)?Feeling.Isolated:Feeling.Steady;
  if(state==feeling)return;
  feeling=state;
  if(state==Feeling.Overwhelmed||state==Feeling.Isolated)Log(InnerVoice);
 }
 public void Support(float now,int trustLevel){
  if(trustLevel<0)return;
  strain=Limit(strain-12);reliefUntil=now+40;
  overloadUntil=Math.Min(overloadUntil,now+4);
 }
}
// Parameters drive different decisions over time. One policy is shared across the group.
public readonly struct Routine {
 public readonly int restSeconds,watchSeconds,comfortAt,reach,staySeconds,packSeconds;
 public readonly int watchWeight,talkWeight,repairWeight,teachOdds,quietSeconds;
 static int Band(float v)=>Math.Min(4,Math.Max(0,(int)((v+12.5f)/25)));
 public Routine(Heart m,Identity p,bool night,bool camp,bool lookout,bool repair){
  int fatigue=Band(m.tired),strain=Band(m.stress),isolation=Band(m.lonely);
  int job=p.background,trait=p.trait;
  // Longer pauses on exposed ground, especially after dark. Repairs occupy the group.
  quietSeconds=camp?(repair?32:night?26:20):(night?48:36);
  restSeconds=6+fatigue*3+(trait==2?0:1);
  watchSeconds=8+(job==1?5:0)+(night?3:0)+(trait==0?2:0)-fatigue;
  packSeconds=job==2?4:job==3?8:job==4?7:6;
  comfortAt=56-strain*4-(trait==3?10:0)-(job==0?6:0);
  reach=3+isolation+(trait==3?1:0);
  staySeconds=8+isolation+(job==0?2:0);
  watchWeight=(camp&&!lookout?62:18)+(night?12:0)+(trait==0?10:0)+(job==1?8:0);
  talkWeight=15+(trait==3?15:0)+(job==5?8:0)+(trait==1?3:0);
  repairWeight=repair&&camp?35+6*p.skills[4]+(job==4?8:0):0;
  teachOdds=job==5?2:trait==1?3:4;
 }
 public int Duration(TaskKind k)=>k==TaskKind.Rest?restSeconds:k==TaskKind.Watch?watchSeconds:k==TaskKind.Pack?packSeconds:9;
 public int Preference(Heart m,Heart peer){
  int id=peer.id;
  var tie=m.With(id);
  return (m.confidant==id?12:0)+(tie.thanks?8:0)+(peer.stress>=comfortAt?12:0)
    +(peer.feeling==Feeling.Overwhelmed?20:0)+(peer.feeling==Feeling.Isolated?8:0)
    -(tie.hurt&&!tie.apology?16:0);
 }
}
}
namespace TheEmpire {
public static class Consolation {
 static readonly string[][] sets={
  new[]{
   "Можно я побуду здесь?|Садись. Только давай пока без вопросов.",
   "Давай я посторожу. Можешь закрыть глаза.|Разбуди, если что-нибудь услышишь.",
   "Знаешь, я тоже иногда боюсь.|А по тебе совсем не видно.",
   "Я слышу, как ты вздыхаешь. Что случилось?|Не знаю, с чего начать."},
  new[]{
   "Расскажешь что-нибудь смешное про тех, кого мы потеряли?|Знаешь, одна история есть. Про день рождения.",
   "Мне всё время хочется пересчитать нас ещё раз.|А я опять чуть не отложил{а} лишнюю порцию.",
   "Как думаешь, мы ещё будем вспоминать хорошие дни?|Да. Просто сегодня у меня не получается.",
   "Давай хоть минуту помолчим в память о них.|Постой со мной, ладно?"},
  new[]{
   "Оставь пока вещи. Я подожду.|У меня пальцы не слушаются.",
   "Слышишь мой голос? Я здесь.|Говори ещё. О чём угодно.",
   "Давай присядем прямо здесь.|Мне страшно, что я потом не встану.",
   "Можешь сейчас ничего не решать.|Спасибо. Просто дай мне минуту."},
  new[]{
   "Если хочешь, я отойду.|Да. Мне нужно побыть без тебя.",
   "Не буду лезть с расспросами.|Хорошо. Нам и так есть о чём спорить.",
   "Я могу чем-нибудь помочь?|Пока просто оставь мне немного места.",
   "Поговорим потом?|Когда у меня будет на это сил побольше."}
 };
 public static bool Pick(Heart peer,int trust,float now,System.Collections.Generic.List<string> recent,Random rng,out string line,out string reply,bool female=false){
  int topic=trust<0?3:peer.feeling==Feeling.Overwhelmed?2:peer.griefEnd>now?1:0;
  var pool=sets[topic];int first=rng.Next(pool.Length);
  for(int i=0;i<pool.Length;i++){
   var pair=pool[(first+i)%pool.Length].Replace("{а}",female?"а":"").Split('|');
   if(recent.Contains(pair[0])||recent.Contains(pair[1]))continue;
   line=pair[0];reply=pair[1];return true;
  }
  line=reply="";return false;
 }
}
}
