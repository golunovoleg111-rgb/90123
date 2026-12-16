using TheEmpire;
using System;
using System.Collections.Generic;
using System.IO;
using static TheEmpire.District;
public static class EmpireChecks{
 static void Test(bool ok,string s){if(!ok)throw new Exception(s);}
 public static void Run(){
 var rng=new Random(462);
 Test(Identity.Limit(0)==5&&Identity.Limit(1)==3&&Identity.Limit(2)==2,"sizes");
 Test(Rhythm.Nights(2759)==1&&Rhythm.Nights(2760)==2&&Rhythm.Nights(7080)==5,"dawn");
 for(int i=0;i<10000;i++){
 var a=Survivor.Roll(rng);var p=a.profile;p.Set(a,rng);var b=a.Copy();
 p.pack[2]=2;Test(p.Give(b.profile,2)&&p.pack[2]==1&&b.profile.pack[2]==1&&!p.Give(p,2),"pack");
 b.profile.Set(b);Test(b.skill==a.skill&&b.coat==a.coat&&b.skill>=4,"skills");
 var r=new Rhythm();r.Tick(12000,1,rng);Test(r.Next(true)==0,"night one");
 r.Tick(1,2,rng);Test(r.thought>=300&&r.thought<=3000&&r.world<0,"initial");
 r.Tick(3000,4,rng);Test(r.Next(true)==1&&r.Next(false)==0,"lock");
 r.Start(1,0,1,rng);Test(r.thought>=1800&&r.thought<=3000,"quiet");
 r.Tick(1,5,rng);Test(r.world>=600&&r.world<=4800,"world");
 r.Tick(4800,5,rng);Test(r.Next(true)==2&&r.Next(false)==0,"one event");
 r.Start(2,5000,1,rng);Test(r.Next(true)==1,"deferred");
 }
 Console.WriteLine("OK 10000 profiles, inventories and event schedules");
 int n=0;var path=new List<Point>();
 for(int i=0;i<60;i++){
 var d=new District(1100+i,i%3);
 var blocked=new HashSet<int>{d.start,At(3,3)};
 foreach(int origin in new[]{At(2,2),At(W-3,H-3),d.start}){
  var cells=d.Migration(origin,300,new Random(i),blocked);
  Test(cells.Count==300&&new HashSet<int>(cells).Count==300,"size");
  foreach(var q in cells)Test(!blocked.Contains(q)&&!d.wall[q]&&d.land[q]!=2&&d.fog[q]!=2&&Math.Abs(q%W-origin%W)<=35,"spawn");
 }
 int pole=-1;
 for(int q=W;q<N-W;q++)if(d.Pole(q)&&!d.wall[q]){pole=q;break;}
 Test(pole>=0&&!d.SeePole(pole),"unseen pole");
 d.fog[pole]=2;Test(d.SeePole(pole)&&!d.SeePole(d.start),"visible pole only");
 int door=d.WaterAddress(d.start);
 Test(door>=0&&d.sites.Exists(u=>u.type==6&&u.p==door),"real address");
 Test(!d.AtAddress(door,door+1),"unknown door");
 d.fog[door]=2;Test(d.AtAddress(door,door+1)&&!d.AtAddress(d.start,door+1),"must arrive");
 for(int j=0;j<50;j++){
 var a=Center(d.start);var b=Center(rng.Next(N));if(!d.Plan(a,b,path))continue;
 foreach(var v in path){Test(d.Walkable(a,v),"wall");a=v;}
 if(d.Free(b))Test(a.Distance(b)<.001f,"endpoint");n++;
 }
 }
 Test(n>2400,"routes");Console.WriteLine("OK "+n+" routes, 180 migrations of 300, pole visibility and water clues on 60 maps");
 for(int j=0;j<5;j++){double x=j*2*Math.PI/5;Test(Dial.Pick((float)Math.Sin(x)*140,-(float)Math.Cos(x)*140)==j,"dial");}
 Test(Dial.Pick(0,0)==-1&&Dial.Pick(200,0)==-1,"dead zone");
 string f=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".sav");
 try{RunFile.Put(f,"one",true);RunFile.Put(f,"two",true);Test(RunFile.Read(f)=="two"&&RunFile.Read(f+".bak")=="one","backup");
 File.AppendAllText(f,"bad");try{RunFile.Read(f);throw new Exception("tamper");}catch(InvalidDataException){}
 }finally{File.Delete(f);File.Delete(f+".bak");}
 Console.WriteLine("OK dial, backup and tamper detection");
 }
}
