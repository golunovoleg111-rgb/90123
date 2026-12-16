using UnityEngine;
using System.Collections.Generic;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road:MonoBehaviour {
 Catalog db;District world;
 AudioClip impact,chime,warning;
 void Cue(AudioClip clip,float volume){if(clip&&sound.volume>0)sound.PlayOneShot(clip,volume);}
 Camera cam;Light sun;AudioSource sound;Font heading,body;
 System.Random rng=new System.Random();
 int region=1,diff=1,seed,page,selected=-1,count=5,slot,back,bind=-1,tab,rep;
 bool follow=true,paused,small,big,wheel,stats,win;
 float yaw,tilt=34,zoom=21,clock,nextFog,until,avg,peak,reset,slow,noiseTime;
 Vector3 focus,noise;Vector2 center;string note="",ending="";
 Survivor[] roster=new Survivor[5];
 List<string> journal=new List<string>();
 class Unit {
  public Trace trace=new Trace();public Heart mind=new Heart();
  public Survivor s;public Transform root;public Transform[] limbs=new Transform[4];
  public Vector3 dest;public Unit foe;public int kills,stance,hp=3;
  public float track,stuck,wind,energy=100,hitUntil,stun,expire;public bool raid;public int migration;
  public List<Point> path=new List<Point>();public int step,injury,xp;public float phase,next,attack,care;
  public Site target;public bool dead,quiet;
  public Vector3 pos;public int cell=>Cell(pos);
  public bool Moving=>step<path.Count;
  public void Stop(){path.Clear();step=0;target=null;foe=null;}
 }
 List<Unit> team=new List<Unit>(),mob=new List<Unit>();
 Unit active {get{if(selected>=0&&selected<team.Count&&!team[selected].dead)return team[selected];return team.Find(a=>!a.dead);}}
 int carStory; Site encounter;Unit witness;
 void Start(){
  bool verify=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-empireVerify101")>=0;
  try{InitializeRoad();if(verify)Verify101();}
  catch(System.Exception e){if(!verify)throw;Debug.LogException(e);Application.Quit(1);}
 }
 void InitializeRoad(){
  db=Catalog.Load();heading=Resources.Load<Font>("BebasNeue_400Regular");body=Resources.Load<Font>("Roboto_400Regular");
  cam=new GameObject("Survey").AddComponent<Camera>();cam.gameObject.AddComponent<AudioListener>();cam.nearClipPlane=.12f;
  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=C(0x919999);Shader.SetGlobalColor("_SkyTint",cam.backgroundColor);
  sound=cam.gameObject.AddComponent<AudioSource>();sound.clip=Resources.Load<AudioClip>("wind");sound.loop=true;sound.Play();
  sun=new GameObject("Autumn").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.19f;sun.color=C(0xffd5a5);sun.transform.rotation=Quaternion.Euler(32,-128,0);
  impact=Resources.Load<AudioClip>("Contact");chime=Resources.Load<AudioClip>("Salvage");warning=Resources.Load<AudioClip>("Signal");
  LoadExtras();Art();CreateDial();Settings();Roll();Menu();Intro();

 }
 void Roll(){for(int i=0;i<5;i++)if(roster[i]==null||!roster[i].locked)Reroll(i);}
 void Reroll(int i){do{roster[i]=Survivor.Roll(rng);}while(System.Array.FindAll(roster,a=>a!=null&&a.name==roster[i].name).Length>1);roster[i].profile.Set(roster[i],rng);dirty=true;}
 bool oldIron;
 void Menu(){
  ExitEyes();nature.Stop();info="";Shader.SetGlobalFloat("_Wet",0);Shader.SetGlobalFloat("_Smoke",0);foreach(var unit in team)unit.root.gameObject.SetActive(false);
  oldIron=System.IO.File.Exists(FileAt(4));
  drag=false;mask=0;
  cam.backgroundColor=C(0x919999);Shader.SetGlobalColor("_SkyTint",cam.backgroundColor);Shader.SetGlobalFloat("_Twilight",0);Shader.SetGlobalVector("_CampLamp",Vector4.zero);sun.color=C(0xffd5a5);sun.intensity=1.19f;page=0;wheel=big=small=paused=false;team.Clear();mob.Clear();seed=rng.Next(10000,999999);
  if(world==null){world=new District(seed,region);Terrain();}
  Shader.SetGlobalFloat("_Explore",0);
  cam.transform.SetPositionAndRotation(Pos(world.start)+new Vector3(-2,2.1f,-4),Quaternion.Euler(3,3,0));
 }
 Unit Spawn(int p,Survivor s){
  var a=new Unit{s=s,pos=Pos(p)};int k=s==null?rng.Next(6,9):s.coat;a.root=Draw(bodies[k],scene,Pos(p));
  for(int j=0;j<4;j++)a.limbs[j]=Draw(j<2?leg:limbs[k],a.root,new Vector3((j%2==0?1:-1)*(j<2?.107f:.246f),j<2?.88f:1.415f,0));
  if(s!=null){a.root.GetComponent<MeshRenderer>().enabled=false;foreach(var o in a.limbs)o.gameObject.SetActive(false);Dress(a);}
  if(s==null){a.trace.profile=(int)(((long)p*31+mob.Count*17+(uint)seed)%3);a.root.gameObject.SetActive(false);mob.Add(a);}else team.Add(a);
  crowd.Add(a);return a;
 }
 void Begin(){
  world=new District(seed,region);Terrain();team.Clear();mob.Clear();journal.Clear();ResetRun();
  for(int j=0;j<count;j++){var p=roster[j].profile;p.pack=new[]{3-diff,3-diff,p.background==0?2:0,1,0};}
  for(int j=0;j<count;j++)Spawn(world.start+new[]{0,-1,1,-W-1,1-W}[j],roster[j].Copy());
  BeginLives();carStory=dice.Next(4);
  var r=new System.Random(seed);
  for(int j=0;j<62+diff*32;j++){int p=r.Next(N);if(j<24)p=At((j%2==0?128:world.second)+r.Next(-2,3),r.Next(44,289));
   if(!world.wall[p]&&!Occupied(Pos(p),1)&&Dist(p,world.start)>196)Spawn(p,null);}
  page=2;selected=-1;clock=nextFog=noiseTime=0;rep=0;follow=true;
  focus=Pos(world.start);zoom=11;tilt=32;yaw=0;Shader.SetGlobalFloat("_Explore",1);Vision();View();
  Tell("Соберите доски для лагеря или идите в северный приют. ПКМ по заражённому — бой.");
 }
 void Tell(string s){note=s;until=clock+5;journal.Insert(0,s);if(journal.Count>160)journal.RemoveRange(160,journal.Count-160);}
 void Vision(){
  nextFog=clock+.16f;
  for(int i=0;i<N;i++)if(world.fog[i]==2)world.fog[i]=1;
  foreach(var a in team)if(!a.dead){var f=eyes&&a==active?Quaternion.Euler(0,azimuth,0)*Vector3.forward:a.root.forward;world.Look(a.cell,f.x,f.z,Mathf.RoundToInt((a.s.Sight+(a.mind.task==TaskKind.Watch||a.mind.watchBonus&&clock<a.mind.alert?5:0))*(.63f+.37f*daylight)*(Current==2?.66f:1)));}
  for(int i=0;i<N;i++){
   int v=world.fog[i];byte g=(byte)(v==0?0:v==1?74:255);pixels[i]=new Color32(g,g,g,255);
   var c=C(world.land[i]==2?0x527886:world.wall[i]?0x282e2b:world.land[i]==0?0x596547:0xb8aa8a);
   mini[i]=v==0?C(0x10191b):v==1?Color.Lerp(c,Color.black,.51f):c;
  }
  sight.SetPixels32(pixels);sight.Apply(false);map.SetPixels32(mini);map.Apply(false);
  foreach(var a in mob){bool see=world.fog[a.cell]==2&&(!a.dead||a.expire>clock);if(see!=a.root.gameObject.activeSelf)a.root.gameObject.SetActive(see);}
 }
 int Living()=>team.FindAll(a=>!a.dead).Count;
 void Search(Unit a,Site s){
  if(s.done)return;
  if(!Available()){a.target=s;return;}
  if(s.type==4){s.done=true;a.s.profile.pack[0]+=2;a.s.profile.pack[1]+=2;rep++;Tell("Приют • вода и еда. Можно идти дальше.");LockEvent(8);return;}
  a.Stop();BreakOff(a);witness=a;encounter=s;page=6;
 }
 void Resolve(bool help){
  var a=witness;carrier=a;int t=encounter.type;encounter.done=true;page=2;a.xp++;string report=a.s.name+" • ";
  if(t>=7){
   if(t==7){
    if(help){parts+=2;timber+=2;report+="Сняли ящики. Доски +2, детали +2.";}
    else{parts++;report+="Взяли только мелкие детали +1.";}
   }else if(t==8){
    if(help){water+=3;food++;report+="Чемодан вскрыт. Вода +3, паёк +1.";}
    else{water++;report+="В боковом кармане бутылка. Вода +1.";}
   }else if(help&&rep>=2){med+=2;food+=2;report+="Беженцы ответили по рации. Под сиденьем их тайник. Наборы +2, пайки +2.";}
   else if(help){report+="В эфире тишина. На ваш зов отозвались заражённые.";}
   else{timber+=2;report+="Сняли две доски с багажника.";}
   if(help&&(t==9||a.s.job!="Механик")){noise=a.pos;noiseTime=clock+12;}
  }else if(t==0){
   if(help&&carStory==1){water+=2;EchoAfter(3,a);report+="В бардачке — чужая карта и две бутылки. Один адрес обведён трижды.";}
   else if(help&&carStory==2){Loud(a);med++;report+="В салоне пусто, но сигнализация разбудила улицу. Под сиденьем один набор.";}
   else if(help&&carStory==3){food+=2;rep--;report+="На пакетах написаны имена. Кто-то ещё надеется вернуться за едой. Пайки +2.";WitnessChoiceForStory(a,false);}
   else if(help){food++;foreach(var u in team)if(!u.dead&&(u==a||Near(a,u,10)))u.mind.Hurt(u.s,u.s.Shock(diff),clock,"Детское кресло в оставленной машине.");
    report+="Ребёнок в кресле не выжил. Одни отворачиваются, другие молча забирают паёк.";}
   else report+="Машину оставили закрытой.";
  }else if(t==5){
   
   if(help&&food>0){food--;rep+=2;med++;report+="В обмен на ужин беженцы поделились бинтами.";}
   else{rep-=2;food+=2;report+="Припасы забрали силой. Люди кричат.";noise=a.pos;noiseTime=clock+13;}
   WitnessChoice(a,help);if(!help)EchoAfter(4,a);
  }else{
   int gain=help?2:1;
   if(help&&a.s.job!="Механик"){noise=a.pos;noiseTime=clock+10;}
   if(t==2){med+=gain;report+="Перевязочные наборы +"+gain;}
   else if(t==3){parts+=gain;report+="Детали +"+gain+". Ими можно отвлечь заражённых.";}
   else{gain+=a.s.job=="Повар"?1:0;food+=gain;report+="Пайки +"+gain;}
  }
  if(t==1||t==3||t==6||(t==0&&help)){
   int wood=t==0?2:help?4:2;timber+=wood;water+=t==0?0:wood;
   report+="  Доски +"+wood+(t==0?".":", вода +"+wood+".");
  }
  carrier=null;LockEvent(6);a.mind.Log(report);teller.quiet=clock+15;
  if(noiseTime>clock)Cue(chime,.54f);Tell(report);
 }
 void End(bool ok,string s){if(LivingAny())return;ExitEyes();page=7;win=ok;ending=s;wheel=false;}
 void Tick(){
  clock+=Time.deltaTime;Warmth();FrontierTick();if(page!=2)return;Siege();WorkSite();
  foreach(var a in team)if(!a.dead){
   a.energy=Mathf.Min(100,a.energy+Time.deltaTime*(a.Moving?5:9)*(a.mind.tired>70?.58f:1));Fight(a);
   Move(a,a.mind.Pace*(a.s.Speed+Mathf.Min(.4f,a.xp*.05f))*(a.quiet?.58f:1)*(a.injury>0?.76f:1)*(a.s.spirit<45?.82f:1));
   if(a.target!=null&&(!a.Moving||(a.pos-Pos(a.target.p)).sqrMagnitude<1.6f)){var s=a.target;a.target=null;if(Dist(a.cell,s.p)<=2)Search(a,s);if(page!=2)return;}
  }
  if(clock>=nextFog)Vision();
  Enemies();Spacing();if(page==2)LivingWorld();
 }
 bool LivingAny()=>team.Exists(a=>!a.dead);
 Vector2 Mouse=>new Vector2(Input.mousePosition.x*1280/Screen.width,720-Input.mousePosition.y*720/Screen.height);
 Vector2 ScreenPoint(Vector3 p){var v=cam.WorldToViewportPoint(p);return v.z<0?new Vector2(-500,-500):new Vector2(v.x*1280,(1-v.y)*720);}
 int Hover(){int hit=-1;float best=28;for(int i=0;i<team.Count;i++)if(!team[i].dead){
  var a=team[i];var lo=ScreenPoint(a.pos+Vector3.up*.21f);
  var hi=ScreenPoint(a.pos+Vector3.up*(1.71f-a.mind.seat*.73f));
  if(hi.x==-500||lo.x==-500)continue;
  var axis=hi-lo;
  var v=lo+axis*Mathf.Clamp01(Vector2.Dot(Mouse-lo,axis)/Mathf.Max(.01f,axis.sqrMagnitude));
  float d=(Mouse-v).magnitude+.025f*Vector3.Distance(cam.transform.position,a.pos);
  if(d<best){best=d;hit=i;}}return hit;}
 void View(){
  var rot=Quaternion.Euler(tilt,yaw,0);
  if(active==null)return;
  focus=Ground(active.pos+Vector3.ClampMagnitude(focus-active.pos,9));
  var aim=focus+Vector3.up*.92f;var eye=aim+rot*Vector3.back*Mathf.Min(zoom,14);
  eye.y=Mathf.Max(eye.y,Ground(eye).y+1.2f);eye=active.pos+Vector3.ClampMagnitude(eye-active.pos,14.999f);
  Shader.SetGlobalVector("_LookAt",aim);cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
  EyeView();RoofView();
 }
 void Update(){if(FrontInput())return;
  ShadowRange();avg=Mathf.Lerp(avg,Time.unscaledDeltaTime,.07f);peak=Mathf.Max(peak,Time.unscaledDeltaTime);
  if(Time.unscaledTime>reset){slow=peak;peak=0;reset=Time.unscaledTime+1;}
  if(bind>=0)return;
  if(ExtraInput())return;
  if(Down(11))stats=!stats;
  if(Input.GetKeyDown(KeyCode.Escape)){
   drag=false;if(page==9){page=saveBack;return;}if(wheel)wheel=false;else if(big)big=false;else if(page==2)page=3;else if(page==3||page==5)page=2;else if(page==4){Reload();page=back;}else if(page==1){ClearPreview();page=0;};return;
  }
  if(page==5&&Down(12)){page=2;return;}if(page!=2)return;if(wheel){if(Input.GetMouseButtonDown(1))wheel=false;return;}
  if(Down(10)){drag=false;big=!big;}if(big)return;
  if(Down(9))small=!small;
  if(Down(6))paused=!paused;
  if(Down(7)){mask=0;selected=-1;}
  if(Down(8)){follow=true;yaw=0;}
  if(Down(12)){drag=false;OpenBook();return;}
  for(int i=0;i<count;i++)if(Down(13+i)&&!team[i].dead){mask=0;selected=i;follow=true;}
  if(Input.GetKeyDown(KeyCode.F5)&&!Iron)WriteRun(0);
  if(Input.GetKeyDown(KeyCode.F9)&&!Iron){OpenSaves();return;}
  if(!eyes&&(!OverStrip()||drag))SelectMouse();
  float dt=Mathf.Min(.06f,Time.unscaledDeltaTime);
  yaw+=(Axis(5,4))*dt*75;
  if(!Grab&&!drag&&Input.GetMouseButton(2)){yaw+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,15,66);}
  zoom=Mathf.Clamp(zoom*Mathf.Pow(.88f,Input.mouseScrollDelta.y),3.2f,14);
  var pan=eyes?Vector3.zero:Quaternion.Euler(0,yaw,0)*(new Vector3(Axis(3,2),0,Axis(0,1))+MousePan());
  if(pan.sqrMagnitude>.01f){follow=false;focus+=Vector3.ClampMagnitude(pan,3)*dt*(zoom+5)*(options[9]+1)*.39f;focus.x=Mathf.Clamp(focus.x,5,W*2-6);focus.z=Mathf.Clamp(focus.z,5,H*2-6);}
  if(!eyes&&!OverStrip()&&Input.GetMouseButtonDown(1)){
   drag=false;int i=Hover();
   var foe=Input.GetMouseButtonDown(1)?EnemyUnderMouse():null;
   if(i>=0&&foe!=null&&Vector2.Distance(Mouse,ScreenPoint(team[i].pos+Vector3.up))<Vector2.Distance(Mouse,ScreenPoint(foe.pos+Vector3.up)))foe=null;
   if(foe!=null)Group(foe.pos,null,foe);
   else if(i>=0){mask=0;selected=i;if(Input.GetMouseButtonDown(1)){wheel=true;center=new Vector2(Mathf.Clamp(Mouse.x,224,1056),Mathf.Clamp(Mouse.y,220,500));return;}}
   else if(Input.GetMouseButtonDown(0))selected=-1;
   else{
    var ray=cam.ScreenPointToRay(Input.mousePosition);float t;
    if(GroundHit(ray,out t)){
     int p=Cell(ray.GetPoint(t));Site site=null;float best=34;
     foreach(var s in world.sites)if(!s.done&&world.fog[s.p]>0){float d=Vector2.Distance(Mouse,ScreenPoint(Pos(s.p)+Vector3.up*1.6f));if(d<best||Dist(p,s.p)==0){best=d;site=s;}}
     Group(ray.GetPoint(t),site,null);
    }
   }
  }
  if(!paused){Tick();foreach(var u in crowd)if(!u.dead){if(u.s==null)u.root.position=u.pos;else Pose(u);}}if(page!=2)return;
  AutoRun();if(!drag&&follow)focus=Vector3.Lerp(focus,active.pos,1-Mathf.Exp(-dt*7));
  View();Soundscape();
 }
}
}
