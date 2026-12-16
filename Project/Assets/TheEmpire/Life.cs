using System.Collections.Generic;
using UnityEngine;
using static TheEmpire.District;
using K=TheEmpire.TaskKind;
namespace TheEmpire {
public sealed partial class Road {
 System.Random dice;
 List<string> recent=new List<string>();
 static readonly string[] pairs={
  "Во сне всё время опаздываю на работу.|Я во сне беру выходной. Попробуй.",
  "У тебя есть что-нибудь почитать?|Инструкция от приёмника. Там даже есть картинки.",
  "Если услышишь, что я во сне считаю, разбуди.|До какого числа тебя обычно хватает?",
  "Как думаешь, почта ещё ходит?|Я всё равно напишу. Дашь карандаш?",
  "Знаешь, чем пахнет воскресенье?|Горелыми вафлями. У нас всегда первая горела.",
  "Почему у тебя часы стоят?|Я их на ужин поставлю. Будет хоть один хороший час.",
  "Я уже забываю лица. С голосами проще.|Расскажи, как они тебя звали.",
  "Если дойдём, я первым делом сниму ботинки.|Предупреди заранее. Я выйду.",
  "У тебя на рукаве нитка. Дай уберу.|Оставь. По ней узнаю, где левый.",
  "Какую музыку поставить на вечер?|Что-нибудь с хлопками. Я подыграю.",
  "Помнишь свой старый номер?|Да. Даже пальцы сами набирают.",
  "Всё думаю, кто теперь поливает цветы в офисе.|Кактус и нас переживёт.",
  "Попробуй назвать пять вещей, которые слышишь.|Начну с твоего живота.",
  "Когда станет тише, хочу научиться плавать.|Договорились. А ты научишь меня не бояться глубины.",
  "Я каждый день придумываю новое имя для нашей группы.|Только не говори, что вчерашнее было всерьёз.",
  "Сколько осталось до моего дня рождения?|А сколько тебе хочется? Можем устроить сегодня.",
  "Мне раньше казалось, что я люблю тишину.|А мне сейчас даже храп помогает заснуть.",
  "У нас дома на косяке отмечали рост.|Давай на лямке рюкзака отмечать дни.",
  "Можно я сегодня пойду рядом?|Хорошо. Если устанешь, скажи сразу.",
  "Ты правда веришь, что там нас ждут?|Мне легче идти, когда верю.",
  "Странно, как мало вещей мне теперь нужно.|А мне бы чистую наволочку.",
  "Когда меня кличут по фамилии, я опять в школе.|Ладно. А как тебя звали друзья?",
  "Иногда кажется, что стоит обернуться и всё как раньше.|Хочешь, минутку просто постоим?",
  "У нас осталась хоть одна нормальная шутка?|Есть одна. Берегу её на чёрный день.",
  "Я собираю слова, которые давно никто не говорит.|Запиши «отпуск». И «понедельник».",
  "Кто научил тебя так ровно складывать вещи?|Старшая сестра. У нас был один шкаф на двоих.",
  "Можно попросить тебя об одной вещи?|Если опять про носки, то нет.",
  "Каждую ночь вижу один и тот же двор.|Нарисуй его как-нибудь. Я хочу там побывать.",
  "Мне нравится, когда все идут в ногу.|А я тогда сбиваюсь. Слишком много считаю.",
  "Когда всё кончится, я заведу огромную собаку.|А если она первая тебя найдёт?",
 };
 void Fresh(Heart m,ref string line){
  if(line!=""&&!recent.Contains(line)&&recent.Contains(m.answer)){
   string[] replies={"Слушаю. Продолжай, если хочется.","Спасибо. Это останется между нами.","Знаешь, мне нужно было это услышать.","Я запомню.","Вот почему ты сегодня молчишь.","Не знаю, что сказать. Дай подумать."};
   foreach(string reply in replies)if(!recent.Contains(reply)){m.answer=reply;break;}
  }
  if(line==""||recent.Contains(line)||recent.Contains(m.answer)){
   int j=dice.Next(pairs.Length);
   if(voices!=null&&voices.Count>0&&m.partner>=0){
    var a=team[m.id];var b=team[m.partner];
    bool dark=daylight<.3f,camp=AtCamp(a)&&AtCamp(b);
    bool close=m.trust[m.partner]>=20&&b.mind.trust[m.id]>=0;
    int bucket=dark?5:camp?6:close?7:-1;
    int start=bucket>=0&&dice.Next(3)==0?bucket*30+dice.Next(30):dice.Next(voices.Count);
    voices.Select(VoiceBook.Cast(a.s.profile.female,b.s.profile.female),start,dark,camp,close,
     m.griefEnd>clock||b.mind.griefEnd>clock,recent,out line,out m.answer);
   }
   if(line==""||recent.Contains(line)||recent.Contains(m.answer))
   for(int i=0;i<pairs.Length;i++){
    var pair=pairs[(j+i)%pairs.Length].Split('|');
    if(recent.Contains(pair[0])||recent.Contains(pair[1]))continue;
    line=pair[0];m.answer=pair[1];break;
   }
  }
  if(string.IsNullOrEmpty(line)||recent.Contains(line)||recent.Contains(m.answer)){line="";return;}
  recent.Add(line);recent.Add(m.answer);
  if(recent.Count>260)recent.RemoveRange(0,2);
 }
 float think,chatAfter,postBattle,afterTalk;
 Unit speaking;
 List<string> speechHistory=new List<string>();
 string lastLine;
 int person,book,scroll,said;
 void BeginLives(){
  speechHistory.Clear();recent.Clear();dice=new System.Random(seed+119);think=chatAfter=postBattle=afterTalk=0;person=book=scroll=said=0;lastLine="";speaking=null;
  teller=new Narrator();later.Clear();int i=0;
  foreach(var u in team){
   var m=u.mind;m.id=i++;m.goal=(m.id+seed)%5;m.next=1+m.id*.76f;m.tired=dice.Next(14,48);m.hunger=dice.Next(8,32);m.thirst=dice.Next(10,30);
   m.stress=dice.Next(10,38);m.souvenir=Heart.Keepsake(u.s.past);
   m.Log("День 1. Здесь нас "+count+". "+u.s.past);
  }
  foreach(var a in team)foreach(var b in team)if(a!=b)a.mind.Bond(b.mind.id,(a.s.belief==b.s.belief?8:0)+(a.s.trait=="Чуткость"?4:0)+dice.Next(-4,6));
  if(team.Count>2)team[2].mind.tired=62;
 }
 static string First(Unit a)=>a.s.name.Split(' ')[0];
 bool Near(Unit a,Unit b,float radius=6)=>a!=b&&!b.dead&&(a.pos-b.pos).sqrMagnitude<radius*radius&&world.Clear(a.cell,b.cell);
 bool AtCamp(Unit u)=>level>0&&(u.pos-home).sqrMagnitude<=64;
 bool Risk(Unit u){
  if(u.Moving||u.foe!=null||u.target!=null||u.hitUntil>clock||u.mind.alert>clock)return true;
  foreach(var z in mob)if(!z.dead&&(u.pos-z.pos).sqrMagnitude<81&&world.Clear(u.cell,z.cell))return true;
  return false;
 }
 string StateOf(Unit u)=>u.dead?(u.s.profile.gone?"Ушёл":"Нет в живых"):u.hitUntil>clock||u.foe!=null?"В бою":u.Moving?(u.mind.errand?"По делам":u.quiet?"Крадётся":"В пути"):u.mind.State;
 bool ConversationBusy()=>team.Exists(u=>!u.dead&&(u.mind.partner>=0||u.mind.speechEnd>clock));
 void RecordLine(Unit a,string line){
  lastLine=First(a)+"   «"+line+"»";
  speechHistory.Insert(0,DayTime+"   •   "+lastLine);
  if(speechHistory.Count>120)speechHistory.RemoveRange(120,speechHistory.Count-120);
 }
 void Say(Unit a,string line){
  speaking=a;a.mind.Say(line,clock);RecordLine(a,line);
  var m=a.mind;
  if(m.partner>=0&&m.partner<team.Count){
   var partner=team[m.partner].mind;
   if(partner.partner!=m.id)return;
   if(m.replyAt>clock)m.replyAt=m.speechEnd+.18f;
   float end=m.speechEnd+.32f;
   m.until=Mathf.Max(m.until,end);partner.until=Mathf.Max(partner.until,end);
  }
 }
 void BreakOff(Unit u){
  var m=u.mind;int j=m.partner;
  if(j>=0&&team[j].mind.partner==m.id)team[j].mind.Cancel(clock);
  m.Cancel(clock);
 }
 void ReactLoss(Unit lost){
  BreakOff(lost);postBattle=clock+12;
  foreach(var a in team)if(!a.dead){
   var m=a.mind;int trust=m.trust[lost.mind.id];
   int cost=Mathf.Max(2,7+trust/4+(a.s.trait=="Чуткость"?4:0)+diff);
   m.Hurt(a.s,cost,clock,"Потеря • "+lost.s.name);m.loss=lost.s.name;m.griefEnd=clock+155+Mathf.Max(0,trust);m.remembered=false;
  }
 }
 void WitnessChoice(Unit leader,bool help){
  foreach(var a in team)if(!a.dead&&(a==leader||Near(leader,a,10))){
   int judgement=a.s.belief=="Помогать каждому"?1:a.s.belief=="Любой ценой"?-1:0;
   int felt=judgement*(help?1:-1);
   int change=felt<0?-(8+3*diff):felt>0?6:0;
   a.s.spirit=Heart.Cap(a.s.spirit+change);
   a.mind.Bond(leader.mind.id,change);a.mind.Log(First(leader)+(help?" делится пайком.":" забирает чужой рюкзак.")+(felt<0?" Мне с этим тяжело.":felt>0?" Поддерживаю.":""));
  }
 }
 Routine Habits(Unit a)=>new Routine(a.mind,a.s.profile,daylight<.4f,AtCamp(a),false,integrity<45+20*level&&timber>0);
 void StartPair(Unit a,Unit b,K role){
  var m=a.mind;var n=b.mind;
  float span=Habits(a).staySeconds;
  m.Begin(role,clock,span,b.mind.id);n.Begin(role==K.Teach?K.Learn:K.Listen,clock,span+.1f,m.id);
  m.replyAt=clock+3.95f;chatAfter=clock+Habits(a).quietSeconds+dice.Next(18);
  Face(a,b.pos);Face(b,a.pos);
 }
 void Paired(Unit a,Unit b){
  var m=a.mind;var n=b.mind;
  bool teach=a.s.skill>b.s.skill&&m.trust[n.id]>=0&&n.trust[m.id]>=0&&dice.Next(Habits(a).teachOdds)==0;
  bool comfort=n.stress>=Habits(a).comfortAt||n.griefEnd>clock||n.feeling==Feeling.Overwhelmed;
  K role=comfort?K.Reassure:teach?K.Teach:K.Talk;
  StartPair(a,b,role);
  var tie=m.With(n.id);
  if(!comfort&&clock>=tie.discussAfter&&(tie.hurt&&!tie.apology||tie.thanks&&!tie.hurt)){
   if(Recollections.Pick(tie.hurt?0:1+tie.aidKind,a.s.profile.female,b.s.profile.female,recent,dice.Next(4),out var recall,out var responseText)){
    m.task=K.Talk;n.task=K.Listen;tie.discussAfter=clock+240;
    m.thankTalk=!tie.hurt;m.answer=responseText;Say(a,recall);return;
   }
  }
  string line;
  if(!comfort&&m.subject!=""&&!m.shared){m.disclosing=true;line=m.subject+" Не могу выбросить это из головы.";m.answer="Я рядом. Хочешь, пройдём немного вместе?";role=K.Talk;m.task=role;n.task=K.Listen;}
  else if(comfort){
   if(!Consolation.Pick(n,n.trust[m.id],clock,recent,dice,out line,out m.answer,b.s.profile.female)){
    BreakOff(a);return;
   }
  }
  else if(teach){
   switch(a.s.job){
    case "Механик":line="Слышишь, как дребезжит? В дороге эта пряжка выдаст нас за квартал.";m.answer="Обмотаю лямку тканью. Так тише?";break;
    case "Лесник":line="Посмотри на траву у края тропы. Видишь, где прошли люди?";m.answer="Теперь вижу. И шли они к воде.";break;
    case "Учитель":line="Нарисуй улицу по памяти. А теперь посчитаем, сколько пропустили дверей.";m.answer="Две. Я смотрю только на окна.";break;
    case "Курьер":line="Запоминай обратный путь по вывескам с другой стороны улицы.";m.answer="Точно. Оттуда аптека вообще не видна.";break;
    case "Повар":line="Когда-то я на глаз делил обед на сорок человек. Давай попробуем на нас.";m.answer="Теперь понятно, откуда у тебя всегда добавка.";break;
    default:line="Когда человек боится, сначала назови его по имени.";m.answer="А потом уже спрашивать, где болит?";break;
   }
  }
  else if(m.trust[n.id]<-6){line="После того случая я тебе спиной не повернусь.";m.answer="Тогда хотя бы не теряй меня из виду.";}
  else {
   line=m.lastTopic<0?m.souvenir:"";m.lastTopic=0;
   m.answer=new[]{"И часто ты это вспоминаешь?","Вот бы увидеть это своими глазами.","Спасибо, что рассказываешь.","Давай запишем, пока помним."}[dice.Next(4)];
  }
  if(role==K.Talk&&line==""&&dice.Next(3)==0){
   if(Remembrance.Pick(m,a.s,daylight<.3f,recent,dice,out var memory,out var response)){line=memory;m.answer=response;}
  }
  if(role==K.Talk&&(line==""||m.trust[n.id]>=-6&&(m.subject==""||m.shared)))Fresh(m,ref line);
  else{
   if(recent.Contains(line)||recent.Contains(m.answer)){
    BreakOff(a);return;
   }
   recent.Add(line);recent.Add(m.answer);if(recent.Count>260)recent.RemoveRange(0,2);
  }
  if(string.IsNullOrEmpty(line)){BreakOff(a);return;}
  Say(a,line);
 }
 void Finish(Unit a){
  var m=a.mind;
  if(m.partner>=0){
   var b=team[m.partner];var n=b.mind;
   if(!m.ExchangeComplete(n,clock)){BreakOff(a);return;}
   if(m.task==K.Reassure&&n.trust[m.id]<0){
    n.privateAfter=clock+60;n.Log("Мне нужно немного побыть наедине с собой.");BreakOff(a);return;
   }
   if(m.repairTalk){
    int gain=n.With(m.id).Apologize(clock);
    n.Bond(m.id,gain);m.Bond(n.id,gain);
    n.Log(First(a)+" просит прощения.");m.Log("Разговор по душам • "+First(b));
   }else if(m.task==K.Teach){m.Teach(n,b.s);n.Log("Урок от "+First(a)+". Практика "+n.lessons+" из "+((n.lessons/2+1)*2)+".");}
   else{
    if(m.thankTalk)m.With(n.id).thanks=false;
    bool friction=(m.With(n.id).hurt||n.With(m.id).hurt||m.trust[n.id]<-6)&&m.task!=K.Reassure;
    int gain=friction?-2:a.s.trait=="Чуткость"?6:3;
    m.contact=n.contact=clock;m.lonely=n.lonely=0;
    m.Bond(n.id,gain);n.Bond(m.id,gain);m.stress=Heart.Limit(m.stress-gain);n.stress=Heart.Limit(n.stress-gain*2);
    b.s.spirit=Heart.Cap(b.s.spirit+(friction?-1:m.task==K.Reassure?5:1));
    if(m.disclosing&&!m.shared){n.Log(First(a)+" рассказывает • "+m.subject);m.shared=true;}
    if(m.task==K.Reassure)n.Support(clock,n.trust[m.id]);
    if(m.task==K.Reassure)n.Log(First(a)+" остаётся рядом в трудную минуту.");
   }
   BreakOff(a);return;
  }
  SettleShift(a);
  if(m.task==K.Repair&&timber>0&&AtCamp(a)&&integrity<45+level*20){
   timber--;integrity=Mathf.Min(45+level*20,integrity+18+a.s.skill*2);m.Log("Укрепление навеса • потрачена доска.");Tell(a.s.name+" чинит укрытие. Осталось досок "+timber+".");
  }
  if(m.task==K.Watch){m.watchCount++;if(m.watchCount==1)m.Log("Первое дежурство. На посту обзор увеличен.");}
  if(m.task==K.Grieve){m.remembered=true;m.stress=Heart.Limit(m.stress-7);}
  if(m.task==K.Pack){
   a.energy=100;m.stress=Heart.Limit(m.stress-3);
   if(AtCamp(a)&&a.s.job=="Повар"&&food>=2&&clock>=afterTalk){afterTalk=clock+120;food++;Tell(First(a)+" делает из остатков ещё одну порцию.");}
  }
  if(m.task==K.Rest&&a.s.spirit<85)a.s.spirit=Heart.Cap(a.s.spirit+2);
  if(m.task==K.Meal){
   string result="";
   if(m.thirst>=58&&water>0){water--;m.thirst=Heart.Limit(m.thirst-55);result="Вода";}
   if(m.hunger>=60&&food>0){food--;m.hunger=Heart.Limit(m.hunger-54);result+=(result==""?"":" и ")+"паёк";}
   if(result!=""){m.Log(result+" из рюкзака.");a.s.spirit=Heart.Cap(a.s.spirit+1);}
  }
  m.Cancel(clock);m.next=clock+1+dice.Next(4);
 }
 void ChooseJob(Unit a){
  var m=a.mind;
  if((m.thirst>=58&&water>0)||(m.hunger>=60&&food>0)){m.Begin(K.Meal,clock,4);return;}
  if(!m.voluntary)return;
  var habits=Habits(a);
  if(m.feeling==Feeling.Overwhelmed||m.tired>=90){
   m.Begin(K.Rest,clock,habits.restSeconds);return;
  }
  if(KeepCompany(a))return;
  if(m.griefEnd>clock&&!m.remembered&&m.duty!=1){m.Begin(K.Grieve,clock,8);return;}
  if(Shift(a)||OfferSupplies(a))return;
  if(AtCamp(a)&&!siege&&m.roamAfter<clock&&clock>14&&a.stance==0&&!a.quiet){
   m.roamAfter=clock+27+dice.Next(32);
   if(a.s.job=="Механик"&&integrity<45+level*20&&timber>0||dice.Next(3)==0){
    var to=home+new Vector3((m.id%3-1)*1.14f,0,m.id<3?-1.85f:2.72f);
    if((a.pos-to).sqrMagnitude>2.25f&&!Occupied(to,1.1f)&&world.Walkable(Flat(a.pos),Flat(to))){
     Travel(a,to,null);m.errand=a.Moving;return;
    }
   }
  }
  Unit mate=null;float best=-999;
  if(clock>=m.privateAfter&&clock>=chatAfter&&clock>=beat.block&&!ConversationBusy()&&!a.quiet&&!team.Exists(u=>!u.dead&&u.target!=null)){
   foreach(var b in team)if(clock>=b.mind.privateAfter&&Near(a,b,habits.reach)&&b.mind.task==K.Free&&b.s.profile.tree<0&&!(b.mind.duty==1&&settlement.plan>0)&&!b.quiet&&!Risk(b)&&b.mind.voluntary){
    float score=dice.Next(15)+(b.mind.griefEnd>clock?25:0)+habits.Preference(m,b.mind)+b.mind.stress*.24f+m.trust[b.mind.id]*.12f-(b.pos-a.pos).magnitude;
    if(score>best){best=score;mate=b;}
   }
  }
  K k=Instinct.Idle(m,a.s.profile,daylight<.4f,AtCamp(a),team.Exists(b=>!b.dead&&b.mind.task==K.Watch&&AtCamp(b)),integrity<45+20*level&&timber>0,mate!=null);
  if(mate!=null&&mate.mind.griefEnd>clock&&m.tired<80&&
    (a.s.trait=="Чуткость"||m.trust[mate.mind.id]>=20)&&mate.mind.contact+45<=clock)k=K.Talk;
  if(k==K.Talk){Paired(a,mate);return;}
  if(k==K.Repair)Face(a,home);
  m.Begin(k,clock,habits.Duration(k)+dice.Next(3));
 }
 void LivingWorld(){
  if(clock<think)return;float dt=Mathf.Clamp(clock-think+.3f,.05f,.7f);think=clock+.3f;
  foreach(var a in team)if(!a.dead){
   carrier=a;var m=a.mind;Personal(a,dt);m.Live(dt,diff,a.Moving,daylight<.4f,a.s);
   if(m.watchBonus&&clock>=m.alert)m.watchBonus=false;
   if((a.Moving||!m.voluntary)&&a.foe==null&&(m.thirst>83||m.hunger>85)){
    if(m.thirst>83&&water>0){water--;m.thirst-=48;m.Log("Глоток воды на ходу.");}
    if(m.hunger>85&&food>0){food--;m.hunger-=44;m.Log("Еда на ходу.");}
   }
   if(clock>=m.lastMeal){
    m.lastMeal=clock+23;
    if(m.hunger>85||m.thirst>85){a.s.spirit=Heart.Cap(a.s.spirit-3-diff);m.Log("Без еды или воды падает дух.");}
    if(m.shockEnd>0&&clock>m.shockEnd){m.shockEnd=0;a.s.spirit=Heart.Cap(a.s.spirit+3);}
   }
   if(m.errand&&(!a.Moving||a.foe!=null||a.target!=null))m.errand=false;
   if(m.errand&&(siege||mob.Exists(z=>!z.dead&&(z.pos-a.pos).sqrMagnitude<100))){a.Stop();m.errand=false;}
   if(Risk(a)){if(m.task!=K.Free)BreakOff(a);m.next=clock+2;continue;}
   if(m.partner>=0){
    var b=team[m.partner];if(!Near(a,b,8)||Risk(b)||!b.mind.voluntary||b.mind.partner!=m.id){BreakOff(a);continue;}
    if(m.replyAt>0&&clock>=m.replyAt){m.replyAt=0;Say(b,m.answer);m.answered=true;}
    if(m.task==K.Listen||m.task==K.Learn)continue;
   }
   if(m.task!=K.Free&&clock>=m.until){Finish(a);continue;}
   if(a.s.profile.tree<0&&m.task==K.Free&&clock>=m.next)ChooseJob(a);
  }
  carrier=null;Direct();
 }

}
}
