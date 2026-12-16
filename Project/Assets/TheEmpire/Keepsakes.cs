using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 int Origin(Unit a)=>PersonalStory.Find(a.s.past);
 void MemoryStep(Unit a,float dt){
  var m=a.mind;
  if(m.choice==0||m.resolved)return;
  if(a.Moving)m.walked+=dt*a.s.Speed*m.Pace*(a.quiet?.58f:1);
  int k=Origin(a);
  var friend=team[m.listener];
  bool near=Near(a,friend,7);
  bool ok=m.choice==2?clock-m.disclosed>=75&&near:
   k==0?settlement.signal>0:k==1?level>0&&AtCamp(a):
   k==2?Mathf.Abs(a.cell/District.W-world.river)<10&&near:
   k==3?AtCamp(a)&&m.task==TaskKind.Rest&&near:
   k==4?daylight<.3f&&near:k==5?m.walked>=90&&near:world.land[a.cell]==3;
  if(friend.dead){m.resolved=true;m.Log("Разговор так и остался между нами. "+First(friend)+" больше нет.");return;}
  if(!ok||Risk(a)||clock-m.disclosed<10)return;
  m.resolved=true;m.Bond(m.listener,12);friend.mind.Bond(m.id,8);
  m.stress=Heart.Limit(m.stress-18);a.s.spirit=Heart.Cap(a.s.spirit+8);
  var text=PersonalStory.All[k].Recall(m.choice);
  m.Log(text);friend.mind.Log(First(a)+" • "+text);
  if(!a.quiet&&Available()&&!ConversationBusy())Say(a,text);
  else RecordLine(a,text);
 }
 void Disclosure(){
  var a=active;var m=a.mind;var h=PersonalStory.All[Origin(a)];
  Panel(196,115,888,488,ink);
  GUI.DrawTexture(new Rect(237,150,84,84),Portrait(a.s));
  L(346,150,605,66,a.s.name+"    /    Личное",26,gold);
  L(237,245,794,105,m.resolved?m.memory.Find(x=>x==h.Recall(m.choice))??"Этот разговор останется в памяти.":h.opening,22,paper);
  if(m.choice==0&&peer>=0){
   var b=team[peer];
   L(237,342,780,50,First(b)+" может ответить",17,mint);
   for(int i=1;i<=2;i++)if(B(237,335+i*53,797,46,h.Answer(i))){
    m.choice=i;m.listener=peer;m.disclosed=clock;m.Log(h.opening);b.mind.Log(First(a)+" • "+h.opening);
    m.Bond(peer,4);BreakOff(a);BreakOff(b);Face(a,b.pos);Face(b,a.pos);
    m.Begin(TaskKind.Talk,clock,9,peer);b.mind.Begin(TaskKind.Listen,clock,9.1f,m.id);
    m.answer=h.Answer(i);m.replyAt=clock+1;Say(a,h.opening);chatAfter=clock+32;
    page=2;follow=true;return;
   }
  }else if(m.choice!=0)L(237,359,795,106,m.resolved?"Эта история завершена.":"Собеседник • "+First(team[m.listener])+"\n"+(m.choice==2?"Снова встретиться через 75 с":h.milestone),19,mint);
  if(B(237,526,797,45,"К личному делу"))page=11;
 }
}
}
