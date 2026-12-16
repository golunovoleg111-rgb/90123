using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 void Debris(Batch b,Vector3 o,int p){
  uint seed=(uint)(p*7919+world.start);
  float R(){seed=1664525u*seed+1013904223u;return (seed>>8)/16777216f;}
  var basePt=o+new Vector3(R()-.5f,.024f,R()-.5f);
  for(int i=0;i<5;i++){
   float t=R()*6.28f;
   var d=new Vector3(Mathf.Cos(t),0,Mathf.Sin(t));var side=Vector3.Cross(Vector3.up,d);
   var a=basePt+d*R()*.65f+Vector3.up*(i*.0012f);
   var x=side*(.018f+R()*.084f);var z=d*(.04f+.13f*R());
   int color=i==0?0xc0ad8e:i==1?0x605948:i==2?0x88816e:i==3?0x9b713a:0x462e25;
   b.Quad(a-x-z,a-x+z+Vector3.up*.016f,a+x+z,a+x-z,C(color));
   if(i==0){for(int j=0;j<3;j++){var r=a+z*(j*.25f-.3f)+Vector3.up*.015f;b.Quad(r-x*.78f,r-x*.78f+z*.09f,r+x*.52f+z*.09f,r+x*.52f,C(0x584f43));}}
  }
  if(p%3==0){
   b.Box(basePt,.076f,.116f,.076f,p%2==0?0x845341:0x4e6766);
   b.Box(basePt+Vector3.up*.116f,.077f,.01f,.077f,0x93948b);
  }
  if(p%7==0){
   var q=basePt+Vector3.right*.29f;
   b.Box(q,.42f,.17f,.29f,0x856548);b.Box(q+Vector3.up*.172f,.085f,.006f,.29f,0xab8760);
  }
 }
 void Facade(Batch b,Vector3 o,float w,float h,float d,int k){
  void Box(float x,float y,float z,float a,float l,float depth,int rgb)=>b.Box(o+new Vector3(x,y,z),a,l,depth,rgb);
  for(int i=-1;i<=1;i+=2){
   float z=i*(d*.5f+.18f);
   Box(w*.47f,.08f,z,.084f,h,.092f,0x51534c);
   Box(0,h-.17f,z,w+.4f,.13f,.12f,0x343a3b);
   Box(-.9f,1.52f,z,.32f,.46f,.036f,0xd3c39f);
   for(int n=0;n<4;n++)Box(-.9f,1.85f-n*.074f,z+i*.021f,n==0?.23f:.16f,.02f,.01f,n==0?0x863b2e:0x594a44);
   if(k%2==0){
    Box(-w*.26f,.02f,z,.64f,.52f,.49f,0x4b5148);
    Box(-w*.26f,.54f,z,.68f,.05f,.52f,0x373f3c);
    Box(-w*.26f,.18f,z+i*.26f,.31f,.09f,.012f,0xaba58e);
   }
   for(int j=0;j<8;j++){
    float y=(j+1)*.31f;float x=-w*.45f+Mathf.Sin(j+k)*.14f;
    var l=o+new Vector3(x,y,z);var up=Vector3.up*.18f;var side=Vector3.right*.22f;
    b.T(l-side,l+up,l+side,C(j%2==0?0x4d5530:0x596136));
    b.Box(l-Vector3.up*.29f,.04f,.36f,.04f,0x554830);
   }
   if(k==1||k==5){
    float x=w*.31f;
    Box(x,h-.97f,z,.83f,.52f,.37f,0x8c8b7b);
    for(int j=0;j<6;j++)Box(x,h-.9f+j*.066f,z+i*.19f,.65f,.033f,.016f,0x424746);
   }
  }
  if(k%3==0){
   Box(-1.6f,h,0,.045f,3.8f,.045f,0x393e3d);
   for(int n=0;n<5;n++)Box(-1.6f,h+3.1f+.128f*n,0,.92f-.12f*n,.024f,.024f,0x727979);
  }
 }
}
}
