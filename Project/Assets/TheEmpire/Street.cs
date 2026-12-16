using UnityEngine;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 void StreetFurniture(Batch b,Vector3 o,int p){
  int sign=(p%W<128&&Mathf.Abs(p%W-128)==3||p%W<world.second&&Mathf.Abs(p%W-world.second)==3)?1:-1;
  b.Box(o,.182f,6.54f,.182f,0x514339);b.Box(o+Vector3.up*6.28f,2,.14f,.14f,0x544538);
  b.Box(o+Vector3.up*2.15f,.23f,.31f,.22f,0xae9e75);
  for(int n=-1;n<=1;n++){
   b.Box(o+new Vector3(n*.82f,6.38f,0),.09f,.19f,.09f,0x373f3d);
   if(p+12*W<N&&world.Pole(p+12*W)){
    Vector3 cable(float t)=>o+new Vector3(n*.82f,6.54f-2.95f*t*(1-t),24*t);
    for(int q=0;q<8;q++){
     var a=cable(q*.125f);var z=cable((q+1)*.125f);
     var u=Vector3.up*.016f;var w=Vector3.right*.015f;
     b.Quad(a-u,a+u,z+u,z-u,C(0x282729));b.Quad(a-w,a+w,z+w,z-w,C(0x282729));
    }
   }
  }
  b.Box(o+new Vector3(.84f*sign,5.2f,0),1.68f,.08f,.08f,0x45473c);
  b.Box(o+new Vector3(1.63f*sign,5.1f,0),.78f,.15f,.34f,0x353931);
  b.Box(o+new Vector3(1.63f*sign,5.078f,0),.67f,.03f,.25f,0xb7b5a4);
  if(p/W%36!=0)return;
  var pt=o+Vector3.forward*.14f;
  b.Box(pt,.54f,.02f,.52f,0x36332b);
  b.Box(pt+Vector3.up*1.41f,.59f,.42f,.035f,0x304b42);
  b.Box(pt+Vector3.up*1.59f,.5f,.037f,.043f,0xead8a8);
  b.Box(pt+new Vector3(sign*.19f,1.53f,0),.043f,.16f,.046f,0xead8a8);
 }
}
}
