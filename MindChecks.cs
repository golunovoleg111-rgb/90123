using TheEmpire;
using System;
using System.Collections.Generic;
public static class MindChecks{
 static void Require(bool b,string tag){if(!b)throw new Exception(tag);}
 public static void Run(){
 var rng=new Random(27);
 var variants=new HashSet<string>();
 for(int i=0;i<35000;i++){
  string x,y;Remembrance.Lines(i,false,out x,out y);
  Require(x.Length<=112&&y.Length<=110&&!x.Contains("{")&&!y.Contains("{")&&variants.Add(x+"|"+y),"invalid pair "+i);
 }
 Console.WriteLine("OK "+variants.Count+" distinct composed exchanges, 70 memories");
 var a=Survivor.Roll(rng);a.profile.Set(a,rng);
 var m=new Heart{partner=1,stress=50};var recent=new List<string>();
 for(int i=0;i<40;i++){
  string x,y;m.trust[1]=i%2*30;
  Require(Remembrance.Pick(m,a,false,recent,rng,out x,out y),"no dialogue");
  Require(!recent.Contains(x)&&!recent.Contains(y),"repeat");recent.Add(x);recent.Add(y);
 }
 var counts=new Dictionary<TaskKind,int>();
 int n=0;
 for(int condition=0;condition<24;condition++)
 for(int fatigue=0;fatigue<5;fatigue++)
 for(int stress=0;stress<5;stress++)
 for(int lonely=0;lonely<5;lonely++)
 for(int context=0;context<5;context++){
  var p=a.profile;p.background=condition/4;p.trait=condition%4;p.Set(a);
  m.tired=fatigue*25;m.stress=stress*25;m.lonely=lonely*25;m.lastJob=-1;
  bool camp=context>=2,repair=context==3,company=context==1||context==4;
  var job=Instinct.Idle(m,p,context==2||context==4,camp,context==3,repair,company);
  Require(fatigue<4||job==TaskKind.Rest,"exhaustion");
  Require(job!=TaskKind.Talk||company,"alone");Require(job!=TaskKind.Repair||camp&&repair,"repair");
  if(!counts.ContainsKey(job))counts[job]=0;counts[job]++;n++;
 }
 Require(counts.Count==5&&n==15000,"coverage");Console.WriteLine("OK "+n+" situations, "+string.Join(", ",counts));
 a.belief="Помогать каждому";m.trust[1]=0;
 Require(Instinct.Shares(a,m,1,1,95,20)&&!Instinct.Shares(a,m,1,1,95,75),"donor");
 a.belief="Любой ценой";Require(!Instinct.Shares(a,m,1,1,95,20),"reserve");
 m.trust[1]=50;Require(Instinct.Shares(a,m,1,1,95,20),"friend");
 var z=new Trace();
 Require(!Trace.Notices(1,false,false,true,true,1,0)&&Trace.Notices(100,true,false,true,false,1,0),"wall");
 Require(!Trace.Notices(100,true,true,true,false,1,0)&&!Trace.Notices(169,true,false,true,false,1,1),"quiet and storm");
 Require(z.Decide(0,30,40,50,true,true)==Pursuit.Follow,"sight");
 Require(z.Decide(8,34,-1,-1,false,false)==Pursuit.Search&&z.last==40,"last seen");
 Require(z.Decide(9,34,-1,-1,false,false)==Pursuit.Wander,"forget");
 Require(z.Decide(10,34,-1,50,false,true)==Pursuit.Investigate,"sound");
 Require(z.Decide(11,50,-1,-1,false,true)==Pursuit.Migrate,"resume");
 Require(z.Decide(12,50,-1,-1,true,false)==Pursuit.Camp,"camp");
 Console.WriteLine("OK perception, memory, sharing, dialogue rotation");
 }
}
