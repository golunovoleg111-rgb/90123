using System;
namespace TheEmpire {
public enum Pursuit { Wander, Investigate, Follow, Search, Camp, Migrate }
[Serializable] public sealed class Trace {
 public float expires;
 public float focusUntil;
 public int lastSignal=-1;public float signalEnd;
 public int Heard(int source,float until,float now){
  if(source<0||now>=until||source==lastSignal&&until==signalEnd)return -1;
  lastSignal=source;signalEnd=until;return source;
 }
 public int last,profile,probe;
 public bool checking;
 public float SoundRadius(float rain)=> (profile==1?43:profile==2?29:36)*(1-.32f*rain);
 public float ProbeSpeed=>action==Pursuit.Search&&checking?.63f:1;
 public void Remember(int seen,float now){
  focusUntil=now+(profile==2?4:profile==1?0:2);last=seen;expires=now+(profile==2?14:profile==1?6:9);checking=false;probe=0;
 }
 // Only inspect walkable cells visible from the last contact, never a hidden survivor's position.
 public int Inspect(District world,int cell,int salt){
  if(!checking||cell<0||cell>=District.N)return -1;
  for(int j=0;j<8;j++){
   int k=(salt+j*3)&7;
   int x=last%District.W+(k<3?-2:k<5?0:2);
   int y=last/District.W+(k==3?-2:k==4?2:(k%5%3-1)*2);
   if(x<2||y<2||x>=District.W-2||y>=District.H-2)continue;
   int q=District.At(x,y);
   if(q!=cell&&!world.wall[q]&&world.land[q]!=2&&world.Walkable(District.Center(cell),District.Center(q)))return q;
  }
  return -1;
 }
 public Pursuit action;
 public static bool Notices(float squared,bool clear,bool quiet,bool moving,bool heavy,float light,float rain){
  float range=quiet?4+light*2:moving?(heavy?19:14)+(1-light)*2:6+light*4;
  range*=1-.25f*rain;
  return clear&&squared<=range*range;
 }
 public Pursuit Decide(float now,int cell,int seen,int noise,bool raid,bool migrating){
  if(seen>=0){Remember(seen,now);return action=Pursuit.Follow;}
  if(noise>=0&&now>=focusUntil){last=noise;expires=now+(profile==1?10:5);checking=false;probe=0;return action=Pursuit.Investigate;}
  if(expires>now){
   if(last!=cell&&!checking)return action=Pursuit.Search;
   if(profile!=0&&!checking){checking=true;return action=Pursuit.Search;}
   if(checking&&probe>0&&cell!=probe)return action=Pursuit.Search;
  }
  checking=false;probe=0;
  expires=0;
  return action=raid?Pursuit.Camp:migrating?Pursuit.Migrate:Pursuit.Wander;
 }
}
public static class Instinct {
 public static TaskKind Idle(Heart m,Identity p,bool night,bool camp,bool lookout,bool repair,bool company){
  var routine=new Routine(m,p,night,camp,lookout,repair);
  if(m.feeling==Feeling.Overwhelmed)return TaskKind.Rest;
  float rest=m.tired*1.35f+(night?14:0)+m.stress*.18f-(p.trait==2?7:0);
  float guard=routine.watchWeight-m.tired*.32f+(m.feeling==Feeling.Alarm?14:0);
  float social=m.lonely+.3f*m.stress+routine.talkWeight;
  float best=26;TaskKind pick=TaskKind.Pack;
  void Score(TaskKind k,float v){if(m.lastJob==(int)k)v-=18;if(v>best){best=v;pick=k;}}
  Score(TaskKind.Watch,guard);
  if(company)Score(TaskKind.Talk,social);
  if(repair&&camp)Score(TaskKind.Repair,routine.repairWeight);
  Score(TaskKind.Rest,rest);
  return m.tired>=90?TaskKind.Rest:pick;
 }
 public static bool Shares(Survivor donor,Heart m,int peer,int stock,float need,float own){
  if(stock<=0||need<78||own>=70||m.trust[peer]<-15)return false;
  int reserve=donor.belief=="Любой ценой"?2:1;
  if((donor.belief=="Помогать каждому"||m.trust[peer]>=35)&&need>=90&&own<45)reserve=0;
  return stock>reserve;
 }
}
}
