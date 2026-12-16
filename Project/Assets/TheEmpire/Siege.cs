using UnityEngine;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 [System.Serializable] class CampData{public Rhythm rhythm=new Rhythm(); public Wild wild=new Wild();public Survivor visitor;
  public int built,plan,signal,weather;
  public float work,meal,collect,radio,end,check=360;
 }
 CampData settlement=new CampData();
 int level,integrity,wave,defeated;
 float dusk,supper,alarm,daylight,lastWarning;
 Vector3 home;
 bool siege;
 void ResetRun(){
  settlement=new CampData();crowd.Clear();autoAt=180;mask=0;drag=false;saveMsg="";level=integrity=wave=defeated=0;supper=145;alarm=0;daylight=1;lastWarning=marked=0;dusk=0;siege=false;
 }
 void Warmth(){
  dusk=(clock+480)%Cycle;
  daylight=Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Cos((dusk-750)*.004363323f)+.19f)*2.1f));
  SunPath();
  cam.backgroundColor=Color.Lerp(C(0x172533),C(0x919999),daylight);Shader.SetGlobalColor("_SkyTint",cam.backgroundColor);
  
  Shader.SetGlobalFloat("_Twilight",1-daylight);
  Shader.SetGlobalVector("_CampLamp",new Vector4(home.x-1.3f,home.y+.61f,home.z+.6f,level>0?(1-daylight)*(.93f+.07f*Mathf.Sin(clock*4)):0));
 }
 void BuildHome(){
  var b=new Batch();Vector3 o=home;
  void Box(float x,float z,float y,float w,float h,float d,int c)=>b.Box(o+new Vector3(x,y,z),w,h,d,c);
  if(level==1){
   for(int i=-1;i<=1;i+=2){Box(i*1.9f,1.9f,0,.1f,2.4f,.1f,0x513f30);Box(i*1.9f,-1,0,.1f,1.91f,.1f,0x513f30);}
   var x=Vector3.right*2.08f;var a=o+new Vector3(0,1.91f,-1.15f);var c=o+new Vector3(0,2.4f,2.12f);
   var canopy=new Batch();
   canopy.Quad(a-x,c-x,c+x,a+x,C(0x77734d));
   var cover=canopy.Finish();owned.Add(cover);
   roof=Draw(cover,scene,Vector3.zero).GetComponent<MeshRenderer>();
   Box(-1.3f,.6f,0,.72f,.42f,1.2f,0x83573b);Box(1.34f,.65f,0,.64f,.69f,.65f,0x3e5b62);
   Box(-1.3f,.6f,.42f,.23f,.06f,.23f,0x423626);
   Box(-1.3f,.6f,.48f,.17f,.25f,.17f,0xffbc53);
   Box(-1.3f,.6f,.73f,.23f,.06f,.23f,0x352e27);
   for(int j=-1;j<=1;j+=2){
    Box(-1.3f+j*.106f,.6f,.46f,.022f,.27f,.022f,0x352e27);
    Box(.4f*j,1.08f,.01f,.69f,.07f,1.35f,j==1?0x5c513f:0x555c49);
    Box(.4f*j,1.58f,.08f,.6f,.14f,.29f,0x988a70);
   }
   Box(1.9f,1.9f,2.4f,.065f,1.7f,.065f,0x362b26);Box(2.42f,1.9f,3.4f,1.07f,.64f,.038f,0xb05d35);
  }else if(level==2){
   for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)Box(s*2.3f,.35f,.2f+.31f*j,.18f,.24f,3.6f,0x805a3b);
  }else{
   Box(.91f,1.45f,0,1.22f,.9f,.61f,0x74503a);Box(.9f,1.45f,.9f,.7f,.48f,.44f,0xebe4cd);
   Box(.9f,1.21f,.95f,.11f,.36f,.04f,0xae422d);Box(.9f,1.21f,1.08f,.36f,.11f,.04f,0xae422d);
  }
  var mesh=b.Finish();owned.Add(mesh);campNodes.Add(Draw(mesh,scene,Vector3.zero));
 }
 string CampInfo()=>level==0?"Нет лагеря":"Укрытие • "+integrity+(siege?" • Атака":"");
 void Siege(){siege=level>0&&mob.Exists(z=>z.raid&&!z.dead&&(home-z.pos).sqrMagnitude<100);}
 readonly System.Collections.Generic.List<int> raidPath=new System.Collections.Generic.List<int>();
 Unit EnemyUnderMouse(){
  Unit hit=null;float best=25;
  foreach(var z in mob)if(!z.dead&&world.fog[z.cell]==2){
   float d=Vector2.Distance(Mouse,ScreenPoint(z.pos+Vector3.up));
   if(d<best){best=d;hit=z;}
  }
  return hit;
 }
 void Fight(Unit a){
  var foe=a.foe;
  if(foe!=null&&(foe.dead||world.fog[foe.cell]!=2)){a.Stop();foe=null;}
  if(foe!=null&&(a.pos-foe.pos).sqrMagnitude>2.65f&&clock>=a.track){
   Travel(a,foe.pos,null);a.foe=foe;a.track=clock+.5f;
  }
  if(a.stance==2&&foe==null)return;
  float best=foe==null&&a.stance==1&&!a.Moving?26:2.66f;Unit target=null;
  foreach(var z in mob)if(!z.dead&&world.fog[z.cell]==2){
   float d=(a.pos-z.pos).sqrMagnitude;
   if(d<best&&world.Clear(a.cell,z.cell)){target=z;best=d;}
  }
  if(target==null)return;
  if(best>2.65f){Travel(a,target.pos,null);a.foe=target;return;}
  if(a.foe==target){a.path.Clear();a.step=0;}
  if(clock<a.attack||a.energy<14)return;
  Face(a,target.pos);a.energy-=14;a.attack=clock+(a.s.spirit<45?1.5f:1.04f);
  Cue(impact,.48f);a.hitUntil=clock+.38f;target.hp-=1+(a.kills>=5?1:0);target.stun=clock+.44f;
  if(target.hp<=0){
   foreach(var ally in team)if(Near(a,ally,3.8f)&&(ally.pos-target.pos).sqrMagnitude<5){
    ally.mind.Bond(a.mind.id,5);ally.mind.Log(First(a)+" прикрывает меня в схватке.");
   }
   postBattle=clock+14;a.mind.stress=Heart.Limit(a.mind.stress+(a.s.trait=="Хладнокровие"?1:5));
   target.dead=true;target.Stop();target.root.rotation*=Quaternion.Euler(84,0,0);
   target.root.position=target.pos+Vector3.up*.18f;target.expire=clock+18;
   defeated++;a.kills++;a.xp++;if(a.foe==target)a.Stop();
   if(a.kills==1||a.kills==5)Tell(a.s.name+(a.kills==1?" • первая победа":" • навык боя вырос"));
  }
 }
 void Face(Unit a,Vector3 p){var dir=p-a.pos;dir.y=0;if(dir.sqrMagnitude>.0001f)a.root.rotation=Quaternion.LookRotation(dir);}
 void Enemies(){
  foreach(var z in mob){
   if(z.dead)continue;
   Unit near=null;float best=float.MaxValue;
   foreach(var u in team)if(!u.dead){float ds=(z.pos-u.pos).sqrMagnitude;if(ds<best){best=ds;near=u;}}
   if(near==null){End(false,"Никто не дошёл до реки.");return;}
   float range=options[7]==0?125:options[7]==1?250:375;
   if(!z.raid&&z.migration==0&&best>range*range){
    if(clock>=z.next){z.next=clock+9;int p=z.cell+(rng.Next(2)==0?1:-1);if(!world.wall[p]&&!Occupied(Pos(p),1))z.pos=Pos(p);}continue;
   }
   Unit seen=null;float nearest=442;
   if(best<=441)foreach(var u in team)if(!u.dead){
    float d=(u.pos-z.pos).sqrMagnitude;
    if(d>=nearest||d>441)continue;
    if(Trace.Notices(d,world.Clear(z.cell,u.cell),u.quiet,u.Moving,u.s.flaw=="Тяжёлый шаг",daylight,Current==6?1f:Current==1?.5f:0)){
     nearest=d;seen=u;
    }
   }
   bool close=seen!=null&&nearest<1.92f;
   if(close){near=seen;z.trace.Remember(seen.cell,clock);}
   bool campHit=z.raid&&!close&&(home-z.pos).sqrMagnitude<8;
   if(close||campHit)z.Stop();
   else if(clock>=z.next){
    z.next=clock+.67f+(float)rng.NextDouble()*.4f;
    float hearing=z.trace.SoundRadius(Current==6?1f:Current==1?.5f:0);
    int heard=noiseTime>clock&&(noise-z.pos).sqrMagnitude<hearing*hearing?Cell(noise):-1;
    heard=z.trace.Heard(heard,noiseTime,clock);
    Pursuit before=z.trace.action;var state=z.trace.Decide(clock,z.cell,seen!=null?seen.cell:-1,heard,z.raid,z.migration>0);
    if(state==Pursuit.Follow)Travel(z,seen.pos,null);
    else if(state==Pursuit.Search||state==Pursuit.Investigate){
     if(z.trace.checking&&z.trace.probe==0)z.trace.probe=z.trace.Inspect(world,z.cell,z.cell+seed);
     int goal=z.trace.checking?z.trace.probe:z.trace.last;
     if(goal>0&&goal<N&&goal!=z.cell&&(!z.Moving||Cell(z.dest)!=goal))Order(z,goal,null);
     else if(goal<=0||goal==z.cell)z.Stop();
    }
    else if(state==Pursuit.Camp)Travel(z,home,null);
    else if(state==Pursuit.Migrate){
     if(z.migration>=N||world.wall[z.migration]||z.cell==z.migration)z.migration=0;
     else if(!z.Moving||before!=Pursuit.Migrate){Order(z,z.migration,null);if(!z.Moving)z.migration=0;}
    }
    else if(before==Pursuit.Search||before==Pursuit.Investigate||before==Pursuit.Follow)z.Stop();
    else if(!z.Moving&&rng.Next(5)==0){int p=z.cell+(rng.Next(2)==0?1:-1)*W;if(!world.wall[p])Order(z,p,null);}
   }
   Move(z,(.93f+.21f*diff)*z.trace.ProbeSpeed);Trample(z.cell);
   if(!close&&!campHit){z.wind=0;continue;}
   Face(z,close?near.pos:home);
   if(clock<z.attack||clock<z.stun)continue;
   if(z.wind==0){z.wind=clock+.58f;z.hitUntil=z.wind;continue;}
   if(clock<z.wind)continue;
   z.wind=0;z.attack=clock+2.55f;
   if(campHit){
    integrity-=level>1?4:7;
    if(integrity<=0){Ruin();return;}
    if(clock>lastWarning){Tell("Лагерь атакуют • прочность "+integrity);lastWarning=clock+5;}continue;
   }
   near.mind.Hurt(near.s,3+diff,clock,"Ранение в схватке.");postBattle=clock+15;
   Cue(impact,.84f);near.injury++;if(near.s.profile.infection==0&&dice.Next(100)<14+diff*4)near.s.profile.infection=clock+420;Tell(near.s.name+" • ранение "+near.injury+" из "+(5-diff));
   if(near.injury>=5-diff){
    near.dead=true;near.root.gameObject.SetActive(false);ReactLoss(near);Tell(near.s.name+" погибает.");
    if(!LivingAny()){End(false,"Отряд погиб.");return;}
    mask&=~(1<<team.IndexOf(near));
    if(selected==team.IndexOf(near))selected=team.FindIndex(u=>!u.dead&&(mask&(1<<team.IndexOf(u)))!=0);
   }
  }
 }
}
}
