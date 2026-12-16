using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 static readonly string[] wishes={"Подружиться с кем-нибудь","Завершить две смены","Выйти на пост трижды","Провести минуту в лагере ночью","Дождаться связи с берегом"};
 void Personal(Unit a,float dt){
  var m=a.mind;MemoryStep(a,dt);
  int closest=-1,score=14;
  foreach(var b in team)if(a!=b&&!b.dead){
   int id=b.mind.id;
   if(m.trust[id]>score){score=m.trust[id];closest=id;}
   if(m.promise[id]>0&&clock>=m.promise[id]){
    bool kept=Near(a,b,7);m.PromiseResult(id,clock,kept);
    string line=First(b)+(kept?" рядом в трудную минуту.":" далеко в назначенное время.");
    m.Log(line);b.mind.Log(First(a)+(kept?" больше мне доверяет.":" больше не верит моим обещаниям."));Tell(First(a)+" • "+line);
   }
  }
  if(closest!=m.confidant){m.confidant=closest;if(closest>=0)m.Log("Больше всего доверяю • "+First(team[closest]));}
  bool together=closest>=0&&Near(a,team[closest],6);
  m.Process(clock,dt,together,!Risk(a),a.s.profile);
  m.lonely=Heart.Limit(m.lonely+dt*(together?-.7f:clock-m.contact>90?.23f:0));
  if(together)m.stress=Heart.Limit(m.stress-dt*.09f);
  if(m.lonely>65)m.stress=Heart.Limit(m.stress+dt*.11f);
  if(AtCamp(a)&&daylight<.3f&&!siege)m.rested+=dt;
  if(m.stage==0&&(m.goal==0&&closest>=0||m.goal==1&&m.shifts>=2||m.goal==2&&m.watchCount>=3||m.goal==3&&m.rested>=60||m.goal==4&&settlement.signal>0)){
   m.stage=1;a.s.spirit=Heart.Cap(a.s.spirit+10);m.Log("Получилось • "+wishes[m.goal]);Tell(First(a)+" • "+wishes[m.goal]+" ✓   Дух +10");
  }
 }
}
}
