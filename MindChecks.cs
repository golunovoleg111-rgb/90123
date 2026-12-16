using TheEmpire;
using System;
using System.Collections.Generic;
public static class MindChecks{
 public static void Voices(string data){
  var book=new VoiceBook(data);
  Require(book.Count==300,"voice book");
  for(int c=0;c<4;c++){
   var pairs=new HashSet<string>();
   for(int i=0;i<book.Count;i++){
    string line=book.Text(c,i,0),reply=book.Text(c,i,1);
    Require(pairs.Add(line+"|"+reply)&&line.Length<=112&&reply.Length<=110,"voice "+i);
   }
  }
  Require(book.Text(1,13,0).Contains("боялась")&&book.Text(2,13,0).Contains("боялся"),"speaker");
  Require(book.Text(1,19,1).Contains("вставала"),"reply addresses speaker");
  Require(book.Text(2,70,0).Contains("испортила")&&book.Text(2,70,1).Contains("Взяла"),"listener form");
  var recent=new List<string>();
  for(int i=0;i<2000;i++){
   Require(book.Select(i%4,i*19%300,false,false,false,true,recent,out var a,out var b),"exhaustion");
   Require(!recent.Contains(a)&&!recent.Contains(b),"repeated scene");
   for(int j=150;j<300;j++)if(j<240||j>=270)Require(book.Text(i%4,j,0)!=a,"misplaced topic");
   recent.Add(a);recent.Add(b);if(recent.Count>260)recent.RemoveRange(0,2);
  }
  Console.WriteLine("OK 300 voice scenes, four casts, 2000 restricted rotations");
 }
 static void CheckRoutines(){
  var profiles=new HashSet<Routine>();
  var h=new Heart();var person=new Identity();
  for(int occupation=0;occupation<6;occupation++)
  for(int trait=0;trait<4;trait++)
  for(int fatigue=0;fatigue<=100;fatigue+=25)
  for(int stress=0;stress<=100;stress+=25)
  for(int isolation=0;isolation<=100;isolation+=25)
  for(int context=0;context<5;context++){
   person.background=occupation;person.trait=trait;
   h.tired=fatigue;h.stress=stress;h.lonely=isolation;
   bool night=context==1||context==3,camp=context>=2;
   var r=new Routine(h,person,night,camp,false,context==4);
   Require(r.reach<=8&&r.reach>=3&&r.staySeconds>=8&&r.quietSeconds>r.staySeconds,"routine limits");
   Require(r.restSeconds>=6&&r.watchSeconds>=4&&r.comfortAt>=20,"response limits");
   profiles.Add(r);
  }
  Require(profiles.Count==15000,"collapsed routine parameters");
  Console.WriteLine("Distinct parameter sets across 15000 routines: "+profiles.Count);
 }
 static void CheckFeelings(){
  var p=new Identity();
  var h=new Heart{id=0,stress=80,tired=85,lonely=80};
  var friend=new Heart{id=1};
  for(int t=1;t<=51;t++)h.Process(t,1,false,false,p);
  Require(h.strain>=65&&h.feeling==Feeling.Alarm,"safe window");
  h.Process(52,1,false,true,p);
  Require(h.feeling==Feeling.Overwhelmed&&Instinct.Idle(h,p,false,true,false,true,true)==TaskKind.Rest,"overload");
  h.Support(52,-1);Require(h.reliefUntil==0,"unwanted support");
  h.Support(53,25);h.Process(58,1,true,true,p);
  Require(h.feeling==Feeling.Relieved,"comfort");
  h.griefEnd=110;h.Process(59,1,true,true,p);
  Require(h.feeling==Feeling.Bereaved,"grief persists");
  h.stress=0;h.tired=0;h.Process(111,1,false,true,p);
  Require(h.feeling==Feeling.Isolated,"isolation");
  h.lonely=55;h.Process(112,1,true,true,p);
  Require(h.feeling==Feeling.Isolated,"hysteresis");
  h.lonely=40;h.Process(113,1,true,true,p);
  Require(h.feeling==Feeling.Steady,"recover");
  h.Begin(TaskKind.Teach,120,9,1);friend.Begin(TaskKind.Learn,120,9,0);
  Require(!h.ExchangeComplete(friend,130),"silent lesson");
  h.answered=true;friend.Say("Да",130);
  Require(!h.ExchangeComplete(friend,131)&&h.ExchangeComplete(friend,133),"wait for reply");
  friend.Cancel(132);Require(!h.ExchangeComplete(friend,133),"interruption");
  var rng=new Random(8);var used=new List<string>();
  for(int j=0;j<4;j++){
   h.griefEnd=j==1?50:0;h.feeling=j==2?Feeling.Overwhelmed:Feeling.Steady;
   for(int i=0;i<5;i++){
    bool found=Consolation.Pick(h,j==3?-1:30,1,used,rng,out string a,out string b,true);
    Require(found==(i<4)&&!b.Contains("{"),"context fatigue");
    if(found){used.Add(a);used.Add(b);}
   }
  }
  var trace=new Trace{profile=2};
  trace.Remember(28,1);
  Require(trace.Decide(2,5,-1,trace.Heard(15,9,2),false,true)==Pursuit.Search&&trace.last==28,"focus");
  Require(trace.Heard(15,9,5)==-1&&trace.Heard(15,16,6)==15,"single signal");
  Require(trace.Decide(6,5,-1,15,false,true)==Pursuit.Investigate,"new signal");
  Require(trace.Decide(20,5,-1,-1,false,true)==Pursuit.Migrate,"return to migration");
  Console.WriteLine("OK emotional transitions, boundaries, 16 support scenes, interrupted lesson, signal memory");
 }
 static void CheckSpeech(){
  var seen=new HashSet<int>();
  foreach(string past in Identity.stories){
   int idx=PersonalStory.Find(past);var h=PersonalStory.All[idx];
   Require(past.Contains(h.clue)&&seen.Add(idx),"unmatched story "+past);
   var lines=new HashSet<string>{h.opening,h.Answer(1),h.Answer(2),h.milestone,h.Recall(1),h.Recall(2)};
   Require(lines.Count==6&&!lines.Contains(""),"duplicate story beat");
  }
  Require(seen.Count==7,"missing stories");
  var zones=new SpeechLayout.Box[]{new SpeechLayout.Box(180,6,896,76),new SpeechLayout.Box(1078,16,185,229),new SpeechLayout.Box(205,620,870,75),new SpeechLayout.Box(644,300,46,54)};
  int placed=0,probes=0;
  foreach(int w in new[]{36,90,278})
  for(int x=0;x<=1280;x+=16)for(int y=0;y<=720;y+=12){
   probes++;
   if(!SpeechLayout.Place(x,y,w,w==36?21:w==90?32:70,zones,zones.Length,out var b))continue;
   Require(b.x>=6&&b.x+w<=1274&&b.y>=6&&b.y+b.h<y&&x>=b.x+12&&x<=b.x+w-12,"stray bubble");
   foreach(var zone in zones)Require(!zone.Hits(b),"HUD overlap");
   placed++;
  }
  Require(placed>probes/2&&!SpeechLayout.Place(-1,500,90,32,zones,0,out _),"placement");
  var heart=new Heart();heart.Say("Да.",3);
  Require(heart.speechStart==3&&heart.speechEnd==5.4f,"short speech");
  heart.Say(new string('а',112),0);
  Require(heart.speechEnd==6.6f,"long speech");
  Console.WriteLine("OK 14 story branches, speech timing, "+placed+" safe placements in "+probes+" probes");
 }
 static void Require(bool b,string tag){if(!b)throw new Exception(tag);}
 public static void Run(){
 CheckRoutines();CheckFeelings();CheckSpeech();CheckRelationships();CheckSearch();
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
 static void CheckRelationships(){
  for(int k=0;k<3;k++)for(int pair=0;pair<4;pair++){
   var recent=new List<string>();
   for(int t=0;t<=4;t++){
    bool selected=Recollections.Pick(k,pair%2!=0,pair>=2,recent,0,out var line,out var answer);
    Require(selected==(t<4)&&!line.Contains("{")&&!answer.Contains("{"),"social lines");
   }
  }
  var m=new Heart{id=0,stress=60};
  m.AidFrom(1,0,3,95,"А");m.AidFrom(1,0,0,30,"А");
  Require(m.trust[1]==0,"no credit for gear or surplus");
  m.AidFrom(1,0,1,90,"А");m.AidFrom(1,1,1,90,"А");
  Require(m.With(1).thanks&&m.trust[1]==8&&m.stress==54,"no repeated credit");
  m.AidFrom(2,2,0,88,"Б");
  Require(m.trust[2]==8&&m.With(2).aidKind==0&&m.With(1).aidKind==1,"direction");
  m.promise[1]=40;
  Require(m.PromiseResult(1,23,false)==0&&m.promise[1]==40,"leave and return");
  Require(m.PromiseResult(1,40,true)==10&&m.PromiseResult(1,41,true)==0,"kept once");
  m.promise[1]=80;
  Require(m.PromiseResult(1,80,false)==-12&&m.With(1).hurt,"hurt");
  var tie=m.With(1);
  Require(tie.Apologize(96)==2&&tie.hurt&&tie.Apologize(300)==0,"no instant forgiveness");
  m.promise[1]=350;
  Require(m.PromiseResult(1,350,true)==14&&!tie.hurt&&!tie.apology,"repair by action");
  Require(tie.Priority(20,88,10,false)>m.With(3).Priority(20,88,10,false),"reciprocity");
  m.Forget(1);Require(m.With(1).kept==0&&m.trust[1]==0&&!m.With(1).thanks&&m.trust[2]==8,"new identity");
  m.relations=null;Require(m.With(4).favors==0,"legacy");
  var pupil=new Heart{id=1};var s=Survivor.Roll(new Random(89));s.profile.Set(s,new Random(26));
  int was=s.skill;m.Teach(pupil,s);m.Teach(pupil,s);
  Require(s.skill==was+1&&s.skill==s.profile.skills[s.profile.background],"skill sheet");
  Console.WriteLine("OK gifts, promises, apologies, reciprocity, replacement, lessons");
 }
 static void CheckSearch(){
  var sound=new Trace{profile=1};var patient=new Trace{profile=2};
  Require(sound.SoundRadius(1)<sound.SoundRadius(0)&&sound.SoundRadius(0)>patient.SoundRadius(0),"hearing");
  sound.Decide(0,10,20,-1,false,false);patient.Decide(0,10,20,-1,false,false);
  Require(sound.Decide(7,11,-1,-1,false,false)==Pursuit.Wander&&patient.Decide(7,11,-1,-1,false,false)==Pursuit.Search,"profiles");
  int checkedCells=0;
  for(int seed=1;seed<=12;seed++){
   var d=new District(seed,seed%3);
   for(int q=0;q<District.N;q+=97){
    if(d.wall[q])continue;
    patient.Decide(10,q,q,-1,false,false);
    Require(patient.Decide(11,q,-1,-1,false,false)==Pursuit.Search&&patient.checking,"inspect");
    int next=patient.Inspect(d,q,seed);
    if(next<0)continue;
    Require(!d.wall[next]&&District.Dist(q,next)<=8&&d.Walkable(District.Center(q),District.Center(next)),"wall crossing");
    patient.probe=next;
    Require(patient.Decide(12,next,-1,-1,false,true)==Pursuit.Migrate,"resume after search");
    checkedCells++;
   }
  }
  Require(checkedCells>5000,"coverage");
  Console.WriteLine("OK "+checkedCells+" search destinations on 12 districts");
 }
}
