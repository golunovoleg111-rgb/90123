using UnityEngine;
using System.IO;
using System.Collections.Generic;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 [System.Serializable] class PersonData {
  public Vector3 pos,dest;
  public int kills,stance,hp,step,injury,xp;
  public float track,stuck,wind,energy,hitUntil,stun,expire,phase,next,attack,care;
  public bool raid,dead,quiet;public int migration;
  public Trace trace;public bool enemy; public Survivor identity;public Heart mind;
  public int foe,site;public Quaternion rotation;public Point[] path;
 }
 [System.Serializable] class Pending { public int kind,id; public float due; }
 [System.Serializable] class Run {
  public CampData camp;
  public int seed,region,diff,count,selected,mask,food,med,rep,parts,water,timber,level,integrity,wave,defeated,carStory,tale,said;
  public bool follow,small,siege;
  public float yaw,tilt,zoom,clock,noiseTime,supper,alarm,lastWarning,think,chatAfter,postBattle,afterTalk;
  public Vector3 focus,noise,home;
  public string lastLine,caption,sceneText,yes,no;
  public int version,screen,who,guest,voice,actor,place,last,previous;
  public float next,quiet;public int[] used;
  public PersonData[] people;public bool[] done;public string fog;
  public List<string> log,lines,conversations;public Pending[] pending;
 }
 int saveBack,confirm=-1;float autoAt;string saveMsg="";
 bool Iron=>db.difficulty[diff].saveOnExitOnly;
 string FileAt(int i)=>sandboxTest!=null?Path.Combine(sandboxTest,"test"+i+".sav"):Path.Combine(Application.persistentDataPath,"Runs101","run"+i+".sav");
 string[] titles={"Быстрое","Запись 1","Запись 2","Авто","Одна жизнь"};
 string[] runLabels=new string[5];
 bool WriteRun(int i){
  try{
   var r=new Run();r.seed=seed;r.region=region;r.diff=diff;r.count=count;r.selected=selected;r.mask=mask;r.food=food;r.med=med;r.rep=rep;r.parts=parts;r.water=water;r.timber=timber;r.level=level;r.integrity=integrity;r.wave=wave;r.defeated=defeated;r.carStory=carStory;r.tale=tale;r.said=said;r.follow=follow;r.small=small;r.siege=siege;r.yaw=yaw;r.tilt=tilt;r.zoom=zoom;r.clock=clock;r.noiseTime=noiseTime;r.supper=supper;r.alarm=alarm;r.lastWarning=lastWarning;r.think=think;r.chatAfter=chatAfter;r.postBattle=postBattle;r.afterTalk=afterTalk;r.focus=focus;r.noise=noise;r.home=home;r.lastLine=lastLine;r.caption=caption;r.sceneText=sceneText;r.yes=yes;r.no=no;
   r.camp=settlement;r.version=1001;r.screen=page==6||page==8||page==15?page:2;
   r.who=team.IndexOf(lead);r.guest=team.IndexOf(other);r.voice=team.IndexOf(speaking);
   r.actor=team.IndexOf(witness);r.place=world.sites.IndexOf(encounter);
   r.last=teller.last;r.previous=teller.previous;r.next=teller.next;r.quiet=teller.quiet;
   r.used=new List<int>(teller.used).ToArray();
   r.people=crowd.ConvertAll(a=>{
    var d=new PersonData();d.pos=a.pos;d.dest=a.dest;d.kills=a.kills;d.stance=a.stance;d.hp=a.hp;d.step=a.step;d.injury=a.injury;d.xp=a.xp;d.track=a.track;d.stuck=a.stuck;d.wind=a.wind;d.energy=a.energy;d.hitUntil=a.hitUntil;d.stun=a.stun;d.expire=a.expire;d.phase=a.phase;d.next=a.next;d.attack=a.attack;d.care=a.care;d.raid=a.raid;d.dead=a.dead;d.quiet=a.quiet;
    d.trace=a.trace;d.migration=a.migration;d.enemy=a.s==null;d.identity=a.s;d.mind=a.mind;d.path=a.path.ToArray();
    d.foe=crowd.IndexOf(a.foe);d.site=world.sites.IndexOf(a.target);d.rotation=a.root.rotation;return d;
   }).ToArray();
   r.pending=later.ConvertAll(e=>new Pending{kind=e.kind,id=team.IndexOf(e.who),due=e.due}).ToArray();
   r.done=world.sites.ConvertAll(s=>s.done).ToArray();r.fog=System.Convert.ToBase64String(world.fog);
   r.log=journal;r.lines=recent;r.conversations=speechHistory;
   RunFile.Put(FileAt(i),JsonUtility.ToJson(r),i!=4);
   saveMsg="Записано • "+titles[i];if(page==2&&i==0){note=saveMsg;until=clock+2;}return true;
  }catch(System.Exception e){Debug.LogError(e);saveMsg="Не удалось записать игру. Проверьте место на диске.";note=saveMsg;until=clock+6;return false;}
 }
 void AutoRun(){if(!Iron&&clock>=autoAt&&!paused){autoAt=clock+180;WriteRun(3);}}
 void OnApplicationQuit(){
  if(sandboxTest==null&&team.Count>0&&page!=7&&page!=0&&page!=1)WriteRun(Iron?4:3);
 }
 void OpenSaves(){
  drag=false;saveBack=page;page=9;confirm=-1;saveMsg="";
  for(int j=0;j<5;j++){
   var f=FileAt(j);runLabels[j]=File.Exists(f)?File.GetLastWriteTime(f).ToString("dd.MM.yy   HH:mm"):j!=4&&File.Exists(f+".bak")?"Резерв":"";
  }
 }
 void LoadRun(int i){
  try{
   string p=FileAt(i);string json;bool recovery=false;
   try{json=RunFile.Read(p);}catch(IOException)when(i!=4){json=RunFile.Read(p+".bak");recovery=true;}
   catch(System.IO.InvalidDataException)when(i!=4){json=RunFile.Read(p+".bak");recovery=true;}
   var r=JsonUtility.FromJson<Run>(json);
   var district=new District(r.seed,r.region);var fog=System.Convert.FromBase64String(r.fog);
   if(r.camp==null||r.version!=1001||fog.Length!=N||district.sites.Count!=r.done.Length||r.count<1||r.count>5||r.people.Length<r.count||r.diff<0||r.diff>2||db.difficulty[r.diff].saveOnExitOnly!=(i==4))throw new InvalidDataException();
   for(int k=0;k<r.people.Length;k++){
    var d=r.people[k];
    if(d.trace!=null&&(d.trace.last<0||d.trace.last>=N||d.trace.probe< -1||d.trace.probe>=N||d.trace.profile<0||d.trace.profile>2))throw new InvalidDataException();
    if((!d.enemy&&(d.identity?.profile?.pack?.Length!=5))||d.enemy!=(k>=r.count)||d.step>d.path.Length||d.foe>=r.people.Length||d.site>=r.done.Length||d.mind.partner>=r.count)throw new InvalidDataException();
   }
   bool BadId(int id)=>id < -1 || id>=r.count;
   var rhythm=r.camp.rhythm;
   if(rhythm==null||rhythm.waterAddress<0||rhythm.waterAddress>N||rhythm.farms.Count!=rhythm.ripe.Count||BadId(rhythm.who)||
      BadId(r.selected)||BadId(r.who)||BadId(r.guest)||BadId(r.voice)||BadId(r.actor)||
      r.place < -1||r.place>=r.done.Length||r.pending==null||r.used==null||r.lines==null||r.log==null||
      r.level<0||r.level>3||r.camp.weather<0||r.camp.weather>7)throw new InvalidDataException();
   foreach(var e in r.pending)if(e.id<0||BadId(e.id))throw new InvalidDataException();
   var occupied=new HashSet<int>();
   foreach(var q in rhythm.farms)if(q<0||q>=N||!occupied.Add(q))throw new InvalidDataException();
   foreach(var q in rhythm.posts)if(q<0||q>=N||!occupied.Add(q))throw new InvalidDataException();
   for(int k=0;k<r.count;k++){
    var d=r.people[k];var profile=d.identity.profile;
    if(d.mind.id!=k||BadId(d.mind.listener)||d.mind.trust?.Length!=5||d.mind.promise?.Length!=5||
       profile.skills?.Length!=6||profile.shape?.Length!=10||d.identity.coat<0||d.identity.coat>=6)throw new InvalidDataException();
   }
   ExitEyes();world=district;Terrain();team.Clear();mob.Clear();ResetRun();
   settlement=r.camp;RestoreFrontier();seed=r.seed;region=r.region;diff=r.diff;count=r.count;selected=r.selected;mask=r.mask;rep=r.rep;level=r.level;integrity=r.integrity;wave=r.wave;defeated=r.defeated;carStory=r.carStory;tale=r.tale;said=r.said;follow=r.follow;small=r.small;siege=r.siege;yaw=r.yaw;tilt=r.tilt;zoom=r.zoom;clock=r.clock;noiseTime=r.noiseTime;supper=r.supper;alarm=r.alarm;lastWarning=r.lastWarning;think=r.think;chatAfter=r.chatAfter;postBattle=r.postBattle;afterTalk=r.afterTalk;focus=r.focus;noise=r.noise;home=r.home;lastLine=r.lastLine;caption=r.caption;sceneText=r.sceneText;yes=r.yes;no=r.no;
   world.fog=fog;for(int j=0;j<r.done.Length;j++)world.sites[j].done=r.done[j];
   for(level=1;level<=r.level;level++)BuildHome();level=r.level;Rebuild();
   foreach(var d in r.people){
    var a=Spawn(Cell(d.pos),d.enemy?null:d.identity);a.trace=d.trace??new Trace();a.migration=d.migration;a.pos=d.pos;a.dest=d.dest;a.kills=d.kills;a.stance=d.stance;a.hp=d.hp;a.step=d.step;a.injury=d.injury;a.xp=d.xp;a.track=d.track;a.stuck=d.stuck;a.wind=d.wind;a.energy=d.energy;a.hitUntil=d.hitUntil;a.stun=d.stun;a.expire=d.expire;a.phase=d.phase;a.next=d.next;a.attack=d.attack;a.care=d.care;a.raid=d.raid;a.dead=d.dead;a.quiet=d.quiet;
    a.root.SetPositionAndRotation(a.pos,d.rotation);a.mind=d.mind;a.path.AddRange(d.path);
    if(d.site>=0)a.target=world.sites[d.site];
    if(a.dead&&a.s!=null)a.root.gameObject.SetActive(false);
   }
   for(int j=0;j<crowd.Count;j++){int id=r.people[j].foe;if(id>=0)crowd[j].foe=crowd[id];}
   Unit AtId(int id)=>id<0?null:team[id];
   lead=AtId(r.who);other=AtId(r.guest);speaking=AtId(r.voice);witness=AtId(r.actor);
   encounter=r.place<0?null:world.sites[r.place];
   journal=r.log;recent=r.lines;speechHistory=r.conversations??new List<string>();later.Clear();
   foreach(var e in r.pending)later.Add(new Echo{due=e.due,kind=e.kind,who=AtId(e.id)});
   dice=new System.Random(seed+(int)(clock*100));teller=new Narrator{last=r.last,previous=r.previous,next=r.next,quiet=r.quiet};
   teller.used.UnionWith(r.used);
   carrier=null;wheel=big=paused=drag=false;autoAt=clock+180;page=r.screen;Warmth();Vision();View();Shader.SetGlobalFloat("_Explore",1);
   if(i==4)File.Delete(p);
   note=recovery?"Восстановлена резервная копия":"Вылазка загружена";until=clock+3;
  }catch(System.Exception e){Debug.LogError(e);saveMsg="Ошибка чтения записи. Подробности в Player.log.";confirm=-1;}
 }
 void SaveUI(){
  Panel(244,81,792,558,ink);L(285,100,710,60,"Вылазки   /   1.0.1",31,paper);
  for(int j=0;j<5;j++){
   float y=183+j*69;L(285,y,345,48,titles[j]+"    "+(runLabels[j]==""?"—":runLabels[j]),18,mint);
   if(saveBack!=0&&j<3&&B(630,y,165,48,confirm==j?"Заменить?":"Записать")){
    if(confirm!=j&&runLabels[j]!="")confirm=j;else{if(WriteRun(j)){string s=saveMsg;page=saveBack;OpenSaves();saveMsg=s;}return;}
   }
   if(runLabels[j]!=""&&(j!=4||saveBack==0)&&B(810,y,185,48,confirm==10+j?"Подтвердить":"Загрузить",confirm==10+j)){
    if(confirm==10+j)LoadRun(j);else{confirm=10+j;saveMsg=j==4?"После загрузки запись исчезнет.":saveBack==0?"Открыть эту вылазку?":"Несохранённые изменения пропадут.";}return;
   }
  }
  L(285,529,484,70,saveMsg,16,gold);
  if(B(810,547,185,48,"Назад"))page=saveBack;
 }
}
}
