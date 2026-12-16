using UnityEngine;
using UnityEngine.Rendering;
namespace TheEmpire {
public sealed partial class Road {
 MeshRenderer roof;
 void RoofView(){
  if(!roof)return;
  var eye=cam.transform.position-home;
  float margin=roof.shadowCastingMode==ShadowCastingMode.ShadowsOnly?.48f:.24f;
  float Height(Vector3 p)=>p.y-1.91f-(p.z+1.15f)*(.49f/3.27f);
  bool Crosses(Vector3 target){
   var delta=target-home-eye;
   float h=Height(eye),den=h-Height(eye+delta);
   if(Mathf.Abs(den)<.00001f)return false;
   float t=h/den;
   if(t<0||t>1)return false;
   var p=eye+delta*t;
   return Mathf.Abs(p.x)<2.08f+margin&&p.z>=-1.15f-margin&&p.z<=2.12f+margin;
  }
  bool hide=false;
  foreach(var a in team)if(!a.dead){
   float top=1.79f-.73f*a.mind.seat;
   for(int j=1;j<=5;j++)if(Crosses(a.pos+Vector3.up*(top*j*.2f))){hide=true;break;}
   if(hide)break;
  }
  roof.shadowCastingMode=hide?ShadowCastingMode.ShadowsOnly:ShadowCastingMode.On;
 }
}
}
