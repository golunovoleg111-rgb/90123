using System;
namespace TheEmpire {
public enum Pursuit { Wander, Investigate, Follow, Search, Camp, Migrate }
[Serializable] public sealed class Trace {
 public float expires;
 public int last;
 public Pursuit action;
 public static bool Notices(float squared,bool clear,bool quiet,bool moving,bool heavy,float light,float rain){
  float range=quiet?4+light*2:moving?(heavy?19:14)+(1-light)*2:6+light*4;
  range*=1-.25f*rain;
  return clear&&squared<=range*range;
 }
 public Pursuit Decide(float now,int cell,int seen,int noise,bool raid,bool migrating){
  if(seen>=0){last=seen;expires=now+9;return action=Pursuit.Follow;}
  if(noise>=0){last=noise;expires=now+5;return action=Pursuit.Investigate;}
  if(expires>now&&last!=cell)return action=Pursuit.Search;
  expires=0;
  return action=raid?Pursuit.Camp:migrating?Pursuit.Migrate:Pursuit.Wander;
 }
}
public static class Instinct {
 public static TaskKind Idle(Heart m,Identity p,bool night,bool camp,bool lookout,bool repair,bool company){
  float rest=m.tired*1.35f+(night?14:0)+m.stress*.18f-(p.trait==2?7:0);
  float guard=(camp&&!lookout?62:18)+(night?12:0)+(p.trait==0?10:0)-m.tired*.32f;
  float social=m.lonely+.3f*m.stress+(p.trait==3?15:0)+15;
  float best=26;TaskKind pick=TaskKind.Pack;
  void Score(TaskKind k,float v){if(m.lastJob==(int)k)v-=18;if(v>best){best=v;pick=k;}}
  Score(TaskKind.Watch,guard);
  if(company)Score(TaskKind.Talk,social);
  if(repair&&camp)Score(TaskKind.Repair,35+6*p.skills[4]);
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
