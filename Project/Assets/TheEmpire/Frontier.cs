using UnityEngine;
using System.Collections.Generic;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 Unit carrier;
 Rhythm beat=>settlement.rhythm;
 int Q(int i)=>(carrier??active)?.s.profile.pack[i]??0;
 void Put(int i,int v){var a=carrier??active;if(a!=null)a.s.profile.pack[i]=Mathf.Max(0,v);}
 int food{get=>Q(0);set=>Put(0,value);}
 int water{get=>Q(1);set=>Put(1,value);}
 int med{get=>Q(2);set=>Put(2,value);}
 int parts{get=>Q(3);set=>Put(3,value);}
 int timber{get=>Q(4);set=>Put(4,value);}
 readonly List<Transform> campNodes=new List<Transform>();
 readonly Dictionary<int,Transform> wood=new Dictionary<int,Transform>(),plots101=new Dictionary<int,Transform>();
 static float riverZ,otherX,relief,phase101;
 static Vector3 Ground(Vector3 v){
  float x=v.x,z=v.z;
  float edge=Mathf.Min(Mathf.Abs(x-256),Mathf.Abs(x-otherX));
  float hills=Mathf.SmoothStep(0,1,Mathf.Clamp01((edge-27)/64))*Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Abs(z-riverZ)-30)/72));
  v.y=hills*(4+relief*3)*(.62f+.53f*Mathf.Sin(x*.034f+phase101)*Mathf.Cos(z*.029f)+.23f*Mathf.Sin(z*.061f-x*.024f));return v;
 }
 static bool GroundHit(Ray ray,out float t){
  t=0;for(int j=1;j<=256;j++){
   var v=ray.GetPoint(j);if(v.y>Ground(v).y)continue;
   float lo=j-1,hi=j;for(int i=0;i<10;i++){t=(lo+hi)*.5f;v=ray.GetPoint(t);if(v.y>Ground(v).y)lo=t;else hi=t;}return true;
  }return false;
 }
 void RestoreFrontier(){
  WildModel();foreach(int i in beat.trees)Fell(i);
  foreach(int i in beat.posts)Plant(i,false);
  foreach(int i in beat.farms)Plant(i,true);
 }
 void Ruin(){
  if(roof)Destroy(roof.gameObject);foreach(var t in campNodes)if(t)Destroy(t.gameObject);
  campNodes.Clear();ClearFrame();level=integrity=settlement.built=settlement.plan=settlement.signal=0;settlement.work=0;siege=false;
  foreach(var z in mob)if(z.raid){z.Stop();z.raid=false;}
  foreach(var a in team)if(!a.dead){a.mind.duty=0;BreakOff(a);a.mind.Hurt(a.s,12,clock,"Лагерь разрушен.");}
  Shader.SetGlobalVector("_CampLamp",Vector4.zero);Tell("Укрытие потеряно. Всё, что уцелело в рюкзаках, осталось с нами.");
 }
 void Depart(Unit a,bool leave,string reason=" погибает от инфекции."){
  ExitEyes();a.Stop();BreakOff(a);a.dead=true;a.s.profile.gone=leave;a.root.gameObject.SetActive(false);
  if(!leave)ReactLoss(a);
  else foreach(var b in team)if(!b.dead)b.mind.Hurt(b.s,b.mind.confidant==a.mind.id?18:4,clock,First(a)+" уходит.");
  mask=0;selected=-1;page=2;beat.who=-1;Tell(a.s.name+(leave?" покидает группу.":reason));
  if(!LivingAny())End(false,"В группе никого не осталось.");
 }
 bool Available()=>clock>=beat.block&&page==2&&!wheel&&!siege&&clock>=postBattle&&!team.Exists(a=>!a.dead&&(a.mind.partner>=0||a.mind.speechEnd>clock||a.foe!=null));
 void LockEvent(float duration){beat.block=Mathf.Max(beat.block,clock+duration);}
 bool PulseVisible()=>beat.who>=0&&beat.who<team.Count&&!team[beat.who].dead&&clock<beat.until;
 Rect PulseRect(){var v=ScreenPoint(team[beat.who].pos+Vector3.up*2.35f);return new Rect(v.x-19,v.y-37,38,38);}
 void ThoughtUI(){
  if(!PulseVisible()||eyes)return;
  var r=PulseRect();var a=team[beat.who];var m=a.mind;
  Panel(r.x,r.y,38,38,ink);L(r.x,r.y,38,38,m.stress>60||m.hunger>75||m.thirst>75||a.s.profile.infection>0?"!":"?",25,gold,true);
 }
 void FrontierTick(){
  float dt=Time.unscaledDeltaTime;int nights=Rhythm.Nights(clock);beat.Tick(dt,nights,dice);
  WildlifeTick(dt);if(page!=2)return;
  foreach(var a in team)if(!a.dead){
   var p=a.s.profile;var m=a.mind;
   if(p.infection>0&&clock>=p.infection){Depart(a,false);if(page!=2)return;continue;}
   p.despair=Mathf.Max(0,p.despair+(m.stress>85&&a.s.spirit<18&&m.lonely>60?dt:-2*dt));
   if(p.despair>90){Depart(a,true);if(page!=2)return;continue;}
   if(p.sick>clock)m.tired=Heart.Limit(m.tired+dt*.22f);
   if(p.tree>=0)Cut(a,dt);
  }
  if(Current!=0||beat.thought!=0&&beat.world!=0||!Available()||team.Exists(a=>!a.dead&&(a.target!=null||a.hitUntil>clock)))return;
  var people=team.FindAll(a=>!a.dead);var hero=people[dice.Next(people.Count)];
  int kind=beat.Next(true);beat.Start(kind,clock,hero.mind.id,dice);
  if(kind==1){hero.mind.Log(Concern(hero));return;}
  int season=(nights/30)%4;
  int eventId=dice.Next(6);
  if(eventId<=2){
   int[] choices=season==3?new[]{5,5,6}:season==1?new[]{4,7,1}:new[]{1,6,region==1?5:1};
   settlement.weather=choices[dice.Next(choices.Length)];settlement.end=clock+120+dice.Next(181);
   if(Current==6||Current==4||Current==7){
    foreach(int i in beat.farms)Destroy(plots101[i].gameObject);
    beat.farms.Clear();beat.ripe.Clear();
    foreach(var b in people)if(!AtCamp(b)&&b.s.profile.pack[0]>0)b.s.profile.pack[0]--;
   }
   if(Current==5||Current==1)foreach(var b in people)if(!AtCamp(b)&&dice.Next(4)==0)b.s.profile.sick=clock+180;
   Tell(WeatherName+" • "+(Current==1?"Ищите укрытие от дождя.":Current==5?"На открытом воздухе можно заболеть.":"Проверьте грядки и припасы."));return;
  }
  if(eventId==5&&TryWild(hero))return;
  if(eventId==3&&level>=2){
   if(rep<0){integrity-=12;if(integrity<=0)Ruin();else Tell("Чужаки повредили ограждение.");}
   else if(people.Exists(b=>AtCamp(b))){settlement.visitor=Survivor.Roll(dice);settlement.visitor.profile.Set(settlement.visitor,dice);info="";page=15;}
   else Tell("Кто-то прошёл мимо пустого лагеря.");return;
  }
  bool bang=eventId==4;
  float reach=Mathf.Max(38,88-level*12);
  int origin=Cell(hero.pos+Quaternion.Euler(0,dice.Next(360),0)*Vector3.forward*reach);
  int size=dice.Next(30,301),made=0;
  var occupied=new HashSet<int>();
  foreach(var unit in crowd)if(!unit.dead)occupied.Add(unit.cell);
  var cells=world.Migration(origin,size,dice,occupied);
  if(cells.Count==0)return;
  if(bang){noise=Pos(origin);noiseTime=clock+40;Cue(warning,.65f);LockEvent(40);}
  else LockEvent(Mathf.Max(24,size*.09f+5));
  foreach(int q in cells){
   var z=Spawn(q,null);z.raid=level>=3;z.next=clock+made*.09f;made++;
   if(!z.raid&&!bang)z.migration=q+(q/W>H/2?-24:24)*W;
  }
  Tell(bang?"Далёкий хлопок. Слышны крики.":"Издалека доносится тяжёлый шаркающий шаг.");
 }
 string Concern(Unit a){
  var m=a.mind;var p=a.s.profile;
  return p.infection>0?"Жар нарастает. Боюсь, что времени осталось мало.":p.despair>15?"Я на пределе. Думаю уйти.":p.sick>clock?"Знобит. Мне бы в тепло.":m.griefEnd>clock?"Опять вспоминаю, кого мы потеряли.":m.thirst>65?"Во рту пересохло.":m.hunger>65?"Когда мы ели в последний раз?":m.tired>60?"На ходу засыпаю.":m.lonely>60?"Побудь со мной хотя бы немного.":wishes[m.goal];
 }
}
}
