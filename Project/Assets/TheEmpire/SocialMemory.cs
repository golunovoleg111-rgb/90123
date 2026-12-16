using System;
namespace TheEmpire {
[Serializable] public sealed class SocialMemory {
 public int favors,kept,broken,aidKind;
 public float offerAgain,discussAfter,apologyAfter;
 public bool hurt,apology,thanks;
 public string Describe(){
  if(hurt)return apology?"Извинения приняты. Жду, что в этот раз ты останешься.":"В трудную минуту тебя не было рядом.";
  if(kept>0)return "Ты умеешь держать слово. Выполнено обещаний • "+kept;
  if(favors>0)return aidKind==1?"Помню ту воду от тебя.":"Помню ту еду от тебя.";
  return "";
 }
 public bool Receive(float now,int kind,float need){
  if(kind<0||kind>1||need<55||now<offerAgain)return false;
  offerAgain=now+180;aidKind=kind;thanks=true;favors=Math.Min(8,favors+1);
  discussAfter=now+24;return true;
 }
 public int Resolve(bool stayed,float now){
  discussAfter=now+15;
  if(!stayed){broken++;hurt=true;apology=false;return -12-Math.Min(6,broken-1);}
  kept++;int gain=apology?14:10;
  hurt=apology=false;return gain;
 }
 public int Priority(int trust,float need,float stress,bool grieving){
  int value=(int)need+Math.Min(6,favors*2)+Math.Min(4,kept);
  if(hurt)value-=apology?3:9;
  return value+Math.Max(-5,Math.Min(5,trust/6))+(grieving?4:0)+(stress>=80?2:0);
 }
 public bool CanApologize(float now)=>now>=apologyAfter&&!apology;
 public int Apologize(float now){
  if(!CanApologize(now))return 0;
  apologyAfter=now+180;apology=hurt;
  return hurt?2:6;
 }
}
public partial class Heart {
 public SocialMemory[] relations=new SocialMemory[5];
 public bool disclosing,repairTalk,thankTalk;
 public SocialMemory With(int peer){
  if(relations==null||relations.Length!=5)relations=new SocialMemory[5];
  return relations[peer]??(relations[peer]=new SocialMemory());
 }
 public void Forget(int peer){
  With(peer);relations[peer]=null;
  trust[peer]=promise[peer]=0;if(confidant==peer)confidant=-1;
 }
 public void AidFrom(int peer,float now,int item,float need,string name){
  if(!With(peer).Receive(now,item,need))return;
  Bond(peer,need>=85?8:4);stress=Limit(stress-6);
  Log((item==1?"Вода от товарища • ":"Паёк от товарища • ")+name);
 }
 public int PromiseResult(int peer,float now,bool near){
  if(promise[peer]<=0||now<promise[peer])return 0;
  promise[peer]=0;int delta=With(peer).Resolve(near,now);
  Bond(peer,delta);stress=Limit(stress+(near?-10:8));return delta;
 }
}
}
