using UnityEngine;
using System.Collections.Generic;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 static Point Flat(Vector3 v)=>new Point(v.x,v.z);
 static Vector3 XYZ(Point a)=>Ground(new Vector3(a.x,0,a.z));
 Vector3 marker;float marked;
 readonly List<Unit> crowd=new List<Unit>();
 readonly List<Vector3> slots=new List<Vector3>();
 bool Occupied(Vector3 p,float radius){
  foreach(var u in crowd)if(!u.dead&&(p-u.pos).sqrMagnitude<radius*radius)return true;
  return false;
 }
 void Order(Unit a,int p,Site site)=>Travel(a,Pos(p),site);
 void Travel(Unit a,Vector3 dest,Site site){
  a.Stop();a.dest=dest;
  if(world.Plan(Flat(a.pos),Flat(dest),a.path)){a.target=site;a.dest=XYZ(a.path[a.path.Count-1]);}
  else if(a.s!=null)Tell("Прохода нет. Выберите другую точку.");
 }
 void Group(Vector3 point,Site site,Unit foe){
  point=site!=null?Pos(site.p):foe!=null?foe.pos:point;
  if(point.x<3.5f||point.z<3.5f||point.x>W*2-6||point.z>H*2-6){Tell("За границей района.");return;}
  slots.Clear();int j=0;
  foreach(var a in team)if(!a.dead&&(mask!=0?(mask&(1<<team.IndexOf(a)))!=0:selected<0||a==active)){
   Vector3 q=point;
   for(int i=j==0?0:1;i<45;i++){
    float angle=i*2.39996f+yaw*.01745f;
    var candidate=point+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(i==0?0:1.55f+(i-1)/6*1.24f);
    if(!world.Free(Flat(candidate)))continue;
    bool used=false;foreach(var f in slots)if((f-candidate).sqrMagnitude<1.6f)used=true;
    if(!used){q=candidate;break;}
   }
   a.mind.errand=false;a.mind.roamAfter=clock+19;Travel(a,q,j==0?site:null);slots.Add(a.dest);a.foe=foe;a.track=clock+.38f;
   if(j++==0){marker=a.dest;marked=clock+1.15f;}
  }
 }
 void Move(Unit a,float speed){
  float dt=Mathf.Min(Time.deltaTime,.08f);
  bool walking=a.Moving&&clock>=a.stun;
  if(walking){
   if(a.step+1<a.path.Count&&(XYZ(a.path[a.step])-a.pos).sqrMagnitude<2.25f&&world.Walkable(Flat(a.pos),a.path[a.step+1]))a.step++;
   Vector3 goal=XYZ(a.path[a.step]),delta=goal-a.pos;
   if(a.step+1<a.path.Count&&delta.sqrMagnitude<1.6f){
    foreach(var u in crowd){
     if(u==a)break;
     if(!u.dead&&u.Moving&&(u.pos-goal).sqrMagnitude<1.6f&&(XYZ(u.path[u.step])-goal).sqrMagnitude<.25f){
      var retreat=a.pos+(a.pos-XYZ(a.path[a.step+1])).normalized*speed*dt;
      if(world.Free(Flat(retreat)))a.pos=Ground(retreat);return;
     }
    }
   }
   var dir=delta.normalized;var side=Vector3.Cross(Vector3.up,dir);
   float dodge=0;
   if(delta.magnitude>.55f){
    foreach(var u in crowd){
     if(a==u||u.dead)continue;var rel=u.pos-a.pos;
     if(rel.sqrMagnitude>3.9f||Vector3.Dot(rel,dir)<.08f)continue;
     float h=Vector3.Dot(rel,side);
     if(Mathf.Abs(h)<.85f)dodge+=(h>.04f?-1:1)*(.95f-Mathf.Abs(h));
    }
   }
   var steer=(dir+side*Mathf.Clamp(dodge,-1.3f,1.3f)).normalized;
   float step=Mathf.Min(speed*dt,delta.magnitude);
   var p=a.pos+steer*step;
   if(!world.Free(Flat(p)))p=Vector3.MoveTowards(a.pos,goal,step);
   if(!world.Free(Flat(p))){var zOnly=new Vector3(a.pos.x,a.pos.y,p.z);var xOnly=new Vector3(p.x,a.pos.y,a.pos.z);if(world.Free(Flat(zOnly))&&Mathf.Abs(delta.z)>.02f)p=zOnly;else if(world.Free(Flat(xOnly))&&Mathf.Abs(delta.x)>.02f)p=xOnly;}
   if(world.Free(Flat(p)))a.pos=Ground(p);
   else if(clock>a.stuck){var f=a.foe;Travel(a,a.dest,a.target);a.foe=f;a.stuck=clock+.4f;}
   if(delta.sqrMagnitude>.001f)a.root.rotation=Quaternion.RotateTowards(a.root.rotation,Quaternion.LookRotation(steer),dt*475);
   if((a.pos-goal).sqrMagnitude<.045f&&a.Moving)a.step++;
   a.phase+=speed*dt*3.1f;
  }
  float swing=walking?Mathf.Sin(a.phase)*28:0;
  float strike=Mathf.Sin(Mathf.Clamp01((a.hitUntil-clock)/.38f)*Mathf.PI);
  for(int j=0;j<4;j++)a.limbs[j].localRotation=Quaternion.Euler((j==1||j==2?swing:-swing)+(j>1&&a.s==null?-62:0)-(j==2?strike*92:0),0,0);
 }
 readonly Dictionary<int,List<Unit>> buckets=new Dictionary<int,List<Unit>>();
 readonly Stack<List<Unit>> freeBuckets=new Stack<List<Unit>>();
 void Spacing(){
  for(int pass=0;pass<4;pass++){
   foreach(var bucket in buckets.Values){bucket.Clear();freeBuckets.Push(bucket);}
   buckets.Clear();bool any=false;
   foreach(var a in crowd){
    if(a.dead)continue;
    int cell=a.cell;
    for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){
     if(!buckets.TryGetValue(cell+x+W*z,out var list))continue;
     foreach(var b in list){
      if((a.pos-b.pos).sqrMagnitude>.76f)continue;
      Point p=Flat(a.pos),q=Flat(b.pos);if(!world.Separate(ref p,ref q))continue;
      a.pos=XYZ(p);b.pos=XYZ(q);any=true;
     }
    }
    if(!buckets.TryGetValue(a.cell,out var own))buckets[a.cell]=own=freeBuckets.Count==0?new List<Unit>():freeBuckets.Pop();
    own.Add(a);
   }
   if(!any)break;
  }
 }
}
}
