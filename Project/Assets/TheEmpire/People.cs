using System;
using System.Collections.Generic;
namespace TheEmpire {
public enum TaskKind {Free,Talk,Listen,Rest,Watch,Pack,Repair,Teach,Learn,Grieve,Meal,Reassure,Build,Cook,Filter,Radio,Nurse}
[System.Serializable] public partial class Heart {
 public int choice,listener;public bool resolved;public float walked,disclosed;
 public int duty,shifts,confidant=-1,goal,stage;
 public float offerAfter;public float contact,privateAfter,lonely,rested;
 public int[] promise=new int[5];
 public int id,partner=-1,practice,lessons,lastTopic=-1,lastJob=-1,watchCount;
 public float hunger,thirst,tired,stress,until,next,lastMeal,shockEnd,griefEnd,alert,seat,started,replyAt;
 public bool errand; public float roamAfter;
 public bool voluntary=true,shared,remembered,watchBonus;
 public string subject="",speech="",answer="",loss="",thought="",souvenir="";
 public float speechStart,speechEnd;
 public int[] trust=new int[5];
 public List<string> memory=new List<string>();
 public TaskKind task;
 public string State=>states[(int)task];
 static string[] states={"Наблюдает","Говорит","Слушает","Отдыхает","На посту","Разбирает вещи","Чинит укрытие","Показывает приём","Учится","Вспоминает","Перекусывает","Поддерживает","Строит","Готовит","Собирает воду","На связи","Лечит"};
 public static float Limit(float v)=>Math.Min(100,Math.Max(0,v));
 public static int Cap(int v)=>Math.Min(100,Math.Max(0,v));
 public void Log(string text){
  if(memory.Count>0&&memory[0]==text)return;
  memory.Insert(0,text);if(memory.Count>18)memory.RemoveAt(18);
 }
 public void Bond(int j,int n){if(j!=id)trust[j]=Math.Max(-60,Math.Min(100,trust[j]+n));}
 public void Hurt(Survivor s,int cost,float now,string what){
  if(cost<=0)return;
  s.spirit=Cap(s.spirit-cost);stress=Limit(stress+cost*1.6f);
  shockEnd=now+95;subject=what;shared=false;Log(what+"  •  дух −"+cost);
 }
 public void Live(float dt,int difficulty,bool walking,bool night,Survivor s){
  float pressure=.82f+difficulty*.18f;
  hunger=Limit(hunger+dt*(walking?.25f:.145f)*pressure);
  thirst=Limit(thirst+dt*(walking?.32f:.18f)*pressure);
  tired=Limit(tired+dt*(task==TaskKind.Rest?-4.6f:walking?.5f:.107f)*(s.trait=="Выносливость"&&task!=TaskKind.Rest?.74f:1));
  stress=Limit(stress+dt*((night&&s.flaw=="Тревожность"?.085f:0)+(thirst>80||hunger>85?.17f:-.038f)-(task==TaskKind.Rest?.31f:0)));
 }
 public float Pace=>1-(tired>=70?.18f:0)-(thirst>=80?.13f:0)-(hunger>=85?.09f:0);
 public bool answered;
 public bool ExchangeComplete(Heart peer,float now)=>answered&&partner==peer.id&&peer.partner==id&&now>=peer.speechEnd&&now>=speechEnd;
 public void Begin(TaskKind job,float time,float duration,int buddy=-1){
  answered=disclosing=repairTalk=thankTalk=false;task=job;started=time;until=time+duration;partner=buddy;lastJob=(int)job;replyAt=0;
 }
 public void Cancel(float time){
  answered=disclosing=repairTalk=thankTalk=false;task=TaskKind.Free;partner=-1;next=time+2.5f;replyAt=0;until=0;speechEnd=0;
 }
 public void Say(string s,float now){speech=s;speechStart=now;speechEnd=now+SpeechLayout.Duration(s.Length);}
 public void Teach(Heart pupil,Survivor student){
  Bond(pupil.id,2);pupil.Bond(id,4);pupil.lessons++;
  if(pupil.lessons%2==0){student.skill=Math.Min(8,student.skill+1);student.profile.skills[student.profile.background]=student.skill;pupil.Log("Профессиональный навык • "+student.skill);}
 }
 public static string Keepsake(string past){
  if(past.Contains("звонок"))return "Иногда набираю мамин номер. Просто чтобы услышать гудок.";
  if(past.Contains("ключей"))return "Всё думаю, куда положить ключи. Дома ведь больше нет.";
  if(past.Contains("сестру"))return "У воды посмотри на перила. Сестра рисовала там птиц.";
  if(past.Contains("автобус"))return "В тот автобус ещё двое точно поместились бы.";
  if(past.Contains("блокнот"))return "Записываю имена. Не хочу, чтобы остались одни цифры.";
  if(past.Contains("собаку"))return "Моя бы уже прибежала на этот свист.";
  return "Помню, как летом с моста прыгали в реку.";
 }
}
public class Narrator {
 public readonly HashSet<int> used=new HashSet<int>();
 public float next=100,quiet;
 public int last=-1,previous=-1;
 public int Choose(int[] weights,Random random){
  int sum=0;
  for(int i=0;i<weights.Length;i++)if(!used.Contains(i)&&i!=last&&i!=previous)sum+=weights[i];
  if(sum==0)return -1;
  int pick=random.Next(sum);
  for(int i=0;i<weights.Length;i++)if(!used.Contains(i)&&i!=last&&i!=previous){
   pick-=weights[i];if(pick<0){previous=last;last=i;used.Add(i);return i;}
  }
  return -1;
 }
}
}
