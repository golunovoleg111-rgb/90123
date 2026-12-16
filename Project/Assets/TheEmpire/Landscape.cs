using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 static Color32 C(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
 struct Tri {public Color32 c;public Vector3 a,b,d;}
 Tri[][] kit=new Tri[9][];
 Material mat;
 Texture2D sight,map;
 Color32[] pixels=new Color32[N],mini=new Color32[N];
 Transform scene;
 List<MeshRenderer> chunks=new List<MeshRenderer>();
 float cullTime;
 void ShadowRange(){
  if(Time.unscaledTime<cullTime)return;cullTime=Time.unscaledTime+.36f;
  float range=options[5]==1?30:65;
  foreach(var chunk in chunks){bool cast=options[5]>0&&chunk.bounds.SqrDistance(cam.transform.position)<range*range;
   var mode=cast?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off;
   if(chunk.shadowCastingMode!=mode)chunk.shadowCastingMode=mode;
  }
 }
 List<Mesh> owned=new List<Mesh>();
 Mesh[] bodies=new Mesh[9],limbs=new Mesh[9];
 Mesh leg;
 int[] colors={0xa8472f,0x366866,0xb38a47,0x566648,0x40536d,0x794854,0x555044,0x594e43,0x44483d};
 static Vector3 Pos(int p)=>Ground(new Vector3(p%W*2,0,p/W*2));
 static int Cell(Vector3 v)=>At(Mathf.Clamp(Mathf.RoundToInt(v.x*.5f),2,W-3),Mathf.Clamp(Mathf.RoundToInt(v.z*.5f),2,H-3));
 class Batch {
  List<Vector3> v=new List<Vector3>();List<Color32> c=new List<Color32>();List<int> idx=new List<int>();
  public void T(Vector3 a,Vector3 b,Vector3 d,Color32 col){
   int i=v.Count;v.Add(a);v.Add(b);v.Add(d);c.Add(col);c.Add(col);c.Add(col);idx.Add(i);idx.Add(i+1);idx.Add(i+2);
  }
  public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,Color32 col){T(a,b,d,col);T(a,d,e,col);}
  public void Box(Vector3 o,float w,float h,float z,int color){
   var col=C(color);
   if(color==0x954e37||color==0x774938)col.a=100;
   else if(color==0x949c93||color==0xc2b7a5)col.a=132;
   else if(color==0x243134||color==0x253137)col.a=200;
   Vector3 x=Vector3.right*w*.5f,y=Vector3.up*h,f=Vector3.forward*z*.5f;
   var a=o-x-f;var b=o-x+f;var d=o+x+f;var e=o+x-f;
   Quad(a+y,b+y,d+y,e+y,col);Quad(e,a,a+y,e+y,col);Quad(a,b,b+y,a+y,col);Quad(b,d,d+y,b+y,col);Quad(d,e,e+y,d+y,col);
  }
  public void Stamp(Tri[] tris,Vector3 o,float scale,int tint,float angle=0,int person=-1){
   var rot=Quaternion.Euler(0,angle,0);
   foreach(var t in tris){
    var c=t.c.r==170&&t.c.g==68?C(tint):t.c;
    if(person<0&&t.a.y>2.2f&&t.b.y>2.2f&&t.d.y>2.2f)c.a=207;
    if(person>=0){
     if(c.r==178&&c.g==129)c=C(person>=6?0x858573:person==2?0x80563c:person==4?0xdbac8a:0xb68267);
     if(c.r==56&&c.g==42)c=C(person==1?0x92603e:person==3?0x908679:person==5?0xc99d69:0x32271f);
     if(person>=6&&t.a.z<-.175f&&t.a.y>.89f&&t.a.y<1.42f)continue;
     c.a=235;
    }
    T(o+rot*(t.a*scale),o+rot*(t.b*scale),o+rot*(t.d*scale),c);
   }
  }
  public Mesh Finish(){
   if(v.Count==0)return null;
   Mesh m=new Mesh();if(v.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   m.SetVertices(v);m.SetColors(c);m.SetTriangles(idx,0);m.RecalculateNormals();m.UploadMeshData(true);v.Clear();c.Clear();idx.Clear();return m;
  }
 }
 Transform Draw(Mesh mesh,Transform parent,Vector3 offset){
  var obj=new GameObject("District");obj.transform.SetParent(parent,false);obj.transform.localPosition=offset;
  obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;return obj.transform;
 }
 void Art(){
  using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Kit").bytes))){
   Vector3 V()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
   for(int j=0;j<9;j++){kit[j]=new Tri[r.ReadInt32()];for(int i=0;i<kit[j].Length;i++)kit[j][i]=new Tri{c=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),255),a=V(),d=V(),b=V()};}
  }
  mat=new Material(Resources.Load<Shader>("District"));var b=new Batch();
  for(int j=0;j<9;j++){b.Stamp(kit[2],Vector3.zero,1,colors[j],0,j);
   if(j==1||j==4){b.Box(new Vector3(0,1.77f,0),.26f,.075f,.25f,colors[j]);b.Box(new Vector3(0,1.74f,.155f),.24f,.027f,.15f,colors[j]);}
   if(j==3||j==5)b.Box(new Vector3(0,1.47f,-.104f),.226f,.3f,.113f,j==3?0x908679:0x906b41);
   bodies[j]=b.Finish();b.Stamp(kit[4],Vector3.zero,1,colors[j],0,j);limbs[j]=b.Finish();}
  b.Stamp(kit[3],Vector3.zero,1,0,0,0);leg=b.Finish();
  var tex=new Texture2D(256,256,TextureFormat.RGBA32,true,true);var noise=new Color32[65536];var r1=new System.Random(5);
  for(int k=0;k<noise.Length;k++){float x=k%256/256f,y=k/256/256f;noise[k]=new Color32((byte)r1.Next(256),(byte)(Mathf.PerlinNoise(x*12,y*12)*255),(byte)(Mathf.PerlinNoise(x*6,y*6)*255),255);}
  tex.SetPixels32(noise);tex.Apply(true,true);mat.SetTexture("_BaseMap",tex);
  var surfaces=new Texture2D(2048,2048,TextureFormat.RGBA32,true,true);
  surfaces.SetPixelData(Resources.Load<TextAsset>("Surfaces").bytes,0);surfaces.filterMode=FilterMode.Trilinear;surfaces.anisoLevel=6;surfaces.Apply(true,true);mat.SetTexture("_Surfaces",surfaces);
  sight=new Texture2D(W,H,TextureFormat.RGBA32,false,true);map=new Texture2D(W,H,TextureFormat.RGBA32,false);
  sight.wrapMode=map.wrapMode=TextureWrapMode.Clamp;map.filterMode=FilterMode.Point;Shader.SetGlobalTexture("_SightMap",sight);
 }
 void House(Batch b,Vector3 o,int type,int skin){
  bool shop=type==2;float h=shop?3.7f:region==1?3.3f:6.4f,w=shop?8:11,d=shop?8:10;
  int color=shop?0xb7afa0:region==0?0xcfbfa3:region==2?0x954e37:skin%2==0?0x949c93:0xc2b7a5;
  int roof=region==0?0x804632:0x394147;
  void Box(float x,float y,float z,float a,float l,float depth,int rgb)=>b.Box(o+new Vector3(x,y,z),a,l,depth,rgb);
  if(shop&&skin==5){
   for(int a=-1;a<=1;a+=2){
    var basePt=o+Vector3.forward*a*2;
    var span=Vector3.right*3;var peak=Vector3.up*2.7f;var side=Vector3.forward*1.85f;
    var tarp=C(a==1?0x967649:0x506057);
    b.Quad(basePt-span-side,basePt-span+peak,basePt+span+peak,basePt+span-side,tarp);
    b.Quad(basePt-span+peak,basePt-span+side,basePt+span+side,basePt+span+peak,tarp);
    b.T(basePt+span-side,basePt+span+peak,basePt+span+side,C(0x302f2a));
    Box(3.55f,0,a*2,.81f,.65f,.92f,0x765034);
   }
   return;
  }
  Facade(b,o,w,h,d,skin);Box(0,0,0,w,h,d,color);Box(0,0,0,w+.12f,.4f,d+.12f,0x655f55);
  for(int side=-1;side<=1;side+=2){
   float z=side*(d/2+.06f);
   for(int j=0;j<(h>5?2:1);j++)for(int k=-2;k<=2;k++){
    float x=k*w*.195f,y=j*3+.85f;
    if(k==0&&j==0){Box(0,0,z,1.35f,2.38f,.16f,0x403931);continue;}
    Box(x,y,z,1.19f,1.5f,.14f,0x243134);Box(x,y-.07f,z,1.45f,.13f,.29f,0xc3b89e);
    Box(x,y,z,.075f,1.54f,.18f,0xa69b85);
    if((skin+k+j)%4==0)Box(x,y+.45f,z,1.47f,.31f,.23f,0x705238);
   }
   for(int k=-1;k<=1;k++){Box(side*(w/2+.05f),1,k*2.35f,.13f,1.35f,1.35f,0x253137);}
   if(region==0&&!shop)for(int k=-2;k<=2;k++)Box(2.15f*k+.91f,3,z,.17f,3.4f,.19f,0x533e32);
  }
  if(shop){
   Box(0,h,0,w+.48f,.25f,d+.5f,roof);Box(4.12f,2.55f,0,.4f,.65f,8,skin==2?0xb0362b:0x376464);
   Box(4.08f,0,0,.22f,2.55f,1.6f,0x2c3636);
   if(skin==2){Box(4.35f,2.57f,0,.05f,.59f,.14f,0xffffff);Box(4.35f,2.8f,0,.05f,.14f,.59f,0xffffff);}
  }else{
   var top=o+Vector3.up*h;var x=Vector3.right*(w*.5f+.45f);var f=Vector3.forward*(d*.5f+.5f);var y=Vector3.up*(region==1?2:3.5f);
   var tile=C(roof);tile.a=165;
   b.Quad(top-x-f,top-x+y,top+x+y,top+x-f,tile);b.Quad(top-x+y,top-x+f,top+x+f,top+x+y,tile);
   foreach(int s in new[]{-1,1})b.T(top+s*x-f,top+s*x+f,top+s*x+y,C(color));
   Box(3,h,1,.8f,3.6f,.87f,0x774938);
  }
 }
 void Terrain(){rigs.Clear();campNodes.Clear();wood.Clear();var canopies=new Mesh[4];plots101.Clear();riverZ=world.river*2;otherX=world.second*2;relief=world.region+1;phase101=world.start%61;
  if(scene){scene.gameObject.SetActive(false);Destroy(scene.gameObject);foreach(var m in owned)Destroy(m);owned.Clear();chunks.Clear();}
  scene=new GameObject("River district").transform;
  var b=new Batch();int[] palette={0x677047,0x4a4b48,0x426168,0x666058,0x928976};
  for(int y=0;y<H;y+=16)for(int x=0;x<W;x+=16){
   for(int v=y;v<y+16;v++)for(int u=x;u<x+16;u++){
    int p=At(u,v),t=world.land[p];var o=Pos(p);var a=Vector3.right;var f=Vector3.forward;
    var c=C(palette[t]);if(t==0)c.a=224;
    if(t==4)c.a=194;if(t==3)c.a=65;if(t==2)c.a=0;else if(t==1)c.a=65;
    b.Quad(Ground(o-a-f),Ground(o-a+f),Ground(o+a+f),Ground(o+a-f),c);
    int line=Mathf.Min(Mathf.Abs(u-128),Mathf.Abs(u-world.second));
    if(t==1||t==3){
     if(line==0&&v%3==0)b.Box(o,.12f,.025f,1.62f,0xd3be86);
     if(line==2&&t==3)b.Box(o+Vector3.right*(u==world.second-2||u==126?-.88f:.88f),.22f,.72f,2,0x797769);
     if(line>3&&u%3==0&&System.Array.IndexOf(world.roads,v)>=0)b.Box(o,1.5f,.02f,.11f,0xe3d7ab);
    }
    if(world.Pole(p))StreetFurniture(b,o,p);
    if(t==0&&Mathf.PerlinNoise(u*.21f,v*.21f)>.49f){
     for(int j=0;j<7;j++){
      float turn=p*1.317f+j*2.39f;var leaf=a*Mathf.Sin(turn)+f*Mathf.Cos(turn);
      var g=Ground(o+leaf*(.17f+j*.1f));
      var tip=g+Vector3.up*(.15f+.24f*Mathf.Abs(leaf.z))+leaf*.126f;
      var mid=Vector3.Lerp(g,tip,.61f)-leaf*.063f;
      var lc=C(j%2==0?0x978353:0x667144);lc.a=211;
      b.Quad(g-leaf*.021f,mid-leaf*.013f,mid+leaf*.013f,g+leaf*.021f,lc);
      b.T(mid-leaf*.013f,tip,mid+leaf*.013f,lc);
     }
    }
    if((t==1||t==4)&&p%5==0)Debris(b,o,p);
    if(t==1&&p%9==0){
     var g=o+a*(Mathf.Sin(p)*.71f)+f*.31f;var w=a*.13f+f*.08f;var d=f*.15f-a*.1f;
     g.y+=.032f;b.Quad(g-w-d,g-w+d,g+w+d,g+w-d,C(p%4==0?0xb1a78e:0x63563b));
    }
    if(t==4&&v%9==2&&line==3){
     b.Box(o,.51f,.79f,.52f,0x35473f);b.Box(o+Vector3.up*.79f,.57f,.075f,.58f,0x252f31);
    }
   }
   foreach(var plot in world.plots){
    int u=plot.p%W,v=plot.p/W;if(u<x||u>=x+16||v<y||v>=y+16)continue;
    var o=Pos(plot.p);int k=plot.skin;
    if(plot.type==4){
     int variant=k<5?0:k==5?3:k%2+1;
     if(!canopies[variant]){
      var tree=new Batch();tree.Stamp(kit[5+variant],Vector3.zero,1,0);canopies[variant]=tree.Finish();owned.Add(canopies[variant]);
     }
     var crown=wood[plot.p]=Draw(canopies[variant],scene,o);
     crown.localScale=Vector3.one*(.73f+k*.055f);crown.localRotation=Quaternion.Euler(0,k*35,0);
    }
    else if(plot.type==1||plot.type==3)b.Stamp(kit[plot.type==1&&k==1?1:0],o,1,colors[k],plot.type==1?0:88);
    else House(b,o,plot.type,k);
   }
   if(world.exit%W>=x&&world.exit%W<x+16&&world.exit/W>=y&&world.exit/W<y+16){
    var gate=Pos(world.exit);
    foreach(int sign in new[]{-1,1}){
     b.Box(gate+Vector3.right*sign*5,.35f,4.6f,.37f,0x4a483c);
     for(int j=0;j<6;j++)b.Box(gate+Vector3.right*sign*(6+j*1.6f),1.52f,1.3f,.6f,0x68594b);
    }
    b.Box(gate+Vector3.up*3.6f,10.5f,.95f,.25f,0x385d54);
    b.Box(gate+new Vector3(0,3.7f,-.2f),.2f,.75f,.08f,0xe4dabc);
    b.Box(gate+new Vector3(0,3.99f,-.2f),.75f,.2f,.08f,0xe4dabc);
   }
   var m=b.Finish();owned.Add(m);chunks.Add(Draw(m,scene,Vector3.zero).GetComponent<MeshRenderer>());
  }
 }
}
}
