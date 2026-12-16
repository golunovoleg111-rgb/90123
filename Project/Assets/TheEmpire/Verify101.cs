using UnityEngine;
using System.IO;
using System;
namespace TheEmpire {
public sealed partial class Road {
 string sandboxTest;
 void Verify101(){
  sandboxTest=Path.Combine(Application.temporaryCachePath,"Empire-"+Guid.NewGuid().ToString("N"));
  int status=1;
  try{
   void Must(bool ok,string label){if(!ok)throw new InvalidOperationException(label);Debug.Log("101 OK "+label);}
   Must(valley!=null&&Array.TrueForAll(glyphs,g=>g!=null),"menu textures");
   seed=90121;region=1;diff=1;count=Identity.Limit(diff);Begin();
   Must(team.Count==3&&Living()==3,"roster");
   var a=active;a.s.profile.pack[2]=9;
   home=a.pos;level=1;BuildHome();integrity=10;Ruin();
   Must(page==2&&Living()==3&&level==0&&med==9,"camp loss");
   level=1;BuildHome();integrity=62;
   Survivor Newcomer(){var s=Survivor.Roll(dice);s.profile.Set(s,dice);return s;}
   Must(Welcome(Newcomer())&&Welcome(Newcomer()),"recruit");
   Must(!Welcome(Newcomer()),"full roster");
   team[0].mind.trust[3]=90;team[0].mind.promise[3]=60;
   Depart(team[3],true);
   Must(Welcome(Newcomer())&&team[0].mind.trust[3]==0&&team[0].mind.promise[3]==0,"no inherited trust");
   Must(crowd[3]==team[3]&&crowd[5].s==null&&Living()==5,"entity order");
   beat.Start(1,clock,0,dice);string name=team[3].s.name;float delay=beat.thought;
   Must(WriteRun(1),"save");med=0;beat.thought=0;page=3;LoadRun(1);
   Must(page==2&&count==5&&team[3].s.name==name&&med==9&&beat.thought==delay&&level==1,"restore");
   focus=active.pos+new Vector3(100,0,100);zoom=100;View();
   Must(Vector3.Distance(cam.transform.position,active.pos)<=15.001f,"camera");
   while(Living()>1){Depart(active,true);Must(page==2,"survivors continue");}
   Depart(active,true);Must(page==7,"last leaves");
   status=0;Debug.Log("EMPIRE_101_PASS");
  }catch(Exception e){Debug.LogException(e);}
  finally{if(Directory.Exists(sandboxTest))Directory.Delete(sandboxTest,true);Application.Quit(status);}
 }
}
}
