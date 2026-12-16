using UnityEngine;
using System.Collections.Generic;
using K=TheEmpire.TaskKind;
namespace TheEmpire {
public sealed partial class Road {
 // Each joint carries one combined mesh. Local +Z points forward.
 class Surface {
  readonly List<Vector3> v=new List<Vector3>();
  readonly List<Color32> c=new List<Color32>();
  readonly List<int> tri=new List<int>();
  public readonly int n;
  public Surface(int n){this.n=n;}
  static float Curve(float x,float e)=>Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),e);
  public void Form(float x,float y,float z,float w,float h,float depth,int rgb,float power=.76f,float taper=0){
   int start=v.Count,rows=n/2;
   Color32 col=C(rgb);col.a=235;
   for(int j=0;j<=rows;j++){
    float a=(j/(float)rows-.5f)*Mathf.PI;
    float s=Curve(Mathf.Sin(a),power),r=(j==0||j==rows)?.0001f:Curve(Mathf.Cos(a),power)*(1+s*taper);
    for(int k=0;k<n;k++){
     float b=k*2*Mathf.PI/n;
     v.Add(new Vector3(x+w*r*Curve(Mathf.Sin(b),power),y+h*s,z+depth*r*Curve(Mathf.Cos(b),power)));
     c.Add(col);
     if(j==0)continue;
     int l=start+(j-1)*n+k,q=start+(j-1)*n+(k+1)%n;
     tri.Add(l);tri.Add(q);tri.Add(l+n);tri.Add(q);tri.Add(q+n);tri.Add(l+n);
    }
   }
  }
  public Mesh MeshFor(){
   var mesh=new Mesh();mesh.SetVertices(v);mesh.SetColors(c);mesh.SetTriangles(tri,0);
   mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
  }
 }
 class Rig {
  public Transform hip,chest,head,prop,receiver,parcel,ladle;
  public Transform[] thigh=new Transform[2],shin=new Transform[2],foot=new Transform[2],arm=new Transform[2],elbow=new Transform[2];
  public List<MeshFilter> nodes=new List<MeshFilter>();
  public List<Mesh> hi=new List<Mesh>(),lo=new List<Mesh>();
  public bool close=true;
  public float walk,speak,work,scan,nod,sad,drink;
  public void Detail(bool state){
   if(close==state)return;close=state;
   for(int j=0;j<nodes.Count;j++)nodes[j].sharedMesh=state?hi[j]:lo[j];
  }
 }
 readonly Dictionary<Unit,Rig> rigs=new Dictionary<Unit,Rig>();
 void Dress(Unit a){
  var g=rigs[a]=new Rig();int k=a.s.coat;
  int coat=colors[k],trim=0x43362c,denim=k%2==0?0x283740:0x393e39;
  var id=a.s.profile;var f=id.shape;int skin=complexion[id.skin],hair=tints[id.hair];
  Transform Joint(Transform parent,float x,float y,float z,System.Action<Surface> shape){
   Mesh Build(int n){var b=new Surface(n);shape(b);var mesh=b.MeshFor();owned.Add(mesh);return mesh;}
   Mesh m=Build(28);var t=Draw(m,parent,new Vector3(x,y,z));
   g.nodes.Add(t.GetComponent<MeshFilter>());g.hi.Add(m);g.lo.Add(Build(8));return t;
  }
  a.root.localScale=new Vector3(.83f+.33f*f[7]+.1f*f[8],.85f+.25f*f[6],.86f+.29f*f[7]);
  g.hip=Joint(a.root,0,.91f,0,b=>{
   b.Form(0,.01f,0,.186f,.121f,.136f,denim);
   b.Form(0,.072f,0,.19f,.032f,.141f,trim,.43f);
   b.Form(0,.072f,.14f,.041f,.025f,.012f,0xb69864,.33f);
  });
  g.chest=Joint(g.hip,0,.08f,0,b=>{
   b.Form(0,.233f,0,.182f+.044f*f[8],.291f,.141f,coat,.62f,.104f);
   b.Form(0,.474f,0,.159f,.066f,.135f,0x746047);
   b.Form(0,.539f,0,.085f,.092f,.084f,skin);
   b.Form(0,.433f,.006f,.172f,.036f,.152f,0x625542,.63f);
   b.Form(0,.46f,.006f,.165f,.029f,.15f,0x877254,.68f);
   b.Form(0,.485f,.006f,.161f,.027f,.143f,0x695a44,.68f);
   for(int side=-1;side<=1;side+=2){
    b.Form(side*.122f,.274f,.128f,.027f,.194f,.023f,0x453e30,.42f);
    b.Form(side*.122f,.27f,.15f,.031f,.033f,.009f,0x998365,.35f);
    b.Form(side*.122f,.27f,.158f,.021f,.019f,.004f,0x37362d,.35f);
    b.Form(side*.098f,.125f,.152f,.073f,.018f,.018f,coat,.36f);
    b.Form(side*.096f,.12f,.171f,.008f,.008f,.004f,0xb7a482);
   }
   for(int n=0;n<10;n++)b.Form(0,.123f+n*.027f,.148f,.006f,.003f,.005f,0x978672,.48f);
   b.Form(0,.221f,.14f,.009f,.22f,.008f,trim);
   b.Form(0,.36f,.154f,.012f,.026f,.006f,0xb4a282,.4f);
   b.Form(-.103f,.264f,.144f,.056f,.043f,.011f,0x554d40,.35f);
   for(int j=0;j<3;j++)b.Form(-.103f,.245f+j*.016f,.157f,.041f,.003f,.003f,0xcac1a0);
   b.Form(.188f,.22f,-.242f,.049f,.112f,.055f,0x566861);
   b.Form(.188f,.342f,-.242f,.031f,.019f,.031f,0x262522);
   b.Form(0,.492f,-.224f,.186f,.067f,.073f,k%2==1?0x6a6e53:0x756648);
   for(int i=-1;i<=1;i+=2)b.Form(i*.119f,.492f,-.224f,.015f,.071f,.076f,trim);
   if(a.s.job=="Фельдшер"){
    b.Form(0,.18f,-.364f,.058f,.016f,.004f,0xd19774);
    b.Form(0,.18f,-.364f,.016f,.058f,.004f,0xd19774);
   }
   b.Form(0,.245f,-.21f,.197f,.252f,.114f,0x635840,.43f);
   b.Form(0,.186f,-.321f,.142f,.11f,.039f,0x877557,.45f);
   b.Form(0,.421f,-.23f,.21f,.069f,.128f,0x776747,.54f);
   for(int i=-1;i<=1;i+=2){
    b.Form(i*.129f,.336f,.105f,.026f,.17f,.026f,trim);
    b.Form(i*.129f,.284f,.134f,.03f,.023f,.006f,0xab9a73,.34f);
    b.Form(i*.108f,.091f,.123f,.071f,.061f,.023f,coat,.45f);
    b.Form(i*.105f,.27f,-.337f,.016f,.192f,.012f,trim);
   }
  });
  g.head=Joint(g.chest,0,.55f,.015f,b=>{
   b.Form(0,.131f,.004f,.116f,.148f,.13f,skin,.72f,.22f-f[5]*.15f);
   b.Form(0,.111f,.132f,.012f+.006f*f[1],.033f,.012f+.011f*f[1],skin,.9f,-.38f);
   b.Form(0,.089f,.145f,.014f+.007f*f[1],.012f,.011f+.007f*f[1],skin,.86f);
   b.Form(0,.052f,.119f,.023f+.017f*f[4],.006f,.009f,id.female&&f[9]>.5f?0x9a413f:0x9b6151,.95f);
   b.Form(0,.054f,.127f,.021f+.017f*f[4],.0018f,.002f,0x552c26);
   if(k==3||a.s.flaw=="Плохое зрение")b.Form(0,.132f,.152f,.022f,.004f,.005f,trim);
   for(int j=0;j<8;j++){
    float angle=j*.79f;
    b.Form(.094f*Mathf.Cos(angle),.219f+.014f*Mathf.Sin(j*3),-.024f+.096f*Mathf.Sin(angle),.043f,.068f,.047f,hair,.88f);
   }
   if(id.cut!=1)for(int j=0;j<12;j++){
    float q=(j-5.5f)*.017f;
    b.Form(q,.234f+.018f*Mathf.Sin(j*.4f),.094f-q*q*5,.024f,.046f,.032f,hair,.96f,-.34f);
   }
   b.Form(0,.216f,-.022f,.134f,.102f,.136f,hair,.81f);
   b.Form(0,.135f,-.084f,.12f,.119f,.066f,hair);
   for(int i=-1;i<=1;i+=2){
    b.Form(i*.122f,.113f,-.009f,.022f,.024f+.027f*f[3],.022f,skin);
    b.Form(i*.049f,.127f,.129f,.018f+.012f*f[2],.007f+.007f*f[2],.008f,0xd7bf9c);
    b.Form(i*.049f,.128f,.136f,.009f,.009f,.004f,k%2==0?0x383228:0x30474a);
    b.Form(i*.046f,.132f,.14f,.0026f,.0026f,.001f,0xffefd7);
    b.Form(i*.05f,.136f,.132f,.023f,.0025f,.006f,trim);
    if(k==3||a.s.flaw=="Плохое зрение"){
     b.Form(i*.052f,.154f,.146f,.039f,.004f,.004f,trim);
     b.Form(i*.052f,.105f,.146f,.039f,.004f,.004f,trim);
     b.Form(i*.09f,.13f,.146f,.004f,.026f,.004f,trim);
     b.Form(i*.014f,.13f,.146f,.004f,.026f,.004f,trim);
     b.Form(i*.11f,.141f,.071f,.004f,.005f,.079f,trim);
    }
    b.Form(i*.111f,.158f,-.004f,.013f,.064f,.051f,hair);
    if(a.s.age>46)b.Form(i*.067f,.106f,.109f,.021f,.002f,.004f,0x915e4d);
    if(k==5)b.Form(i*.126f,.084f,.007f,.009f,.015f,.009f,0xbb9257);
    b.Form(i*.05f,.155f,.131f,.029f,.007f,.007f,hair);
   }
   if(id.cut==1){
    b.Form(0,.246f,0,.148f,.093f,.15f,coat);
    b.Form(0,.218f,0,.15f,.026f,.151f,trim,.56f);
    b.Form(0,.256f,.148f,.035f,.023f,.005f,0xbdab81,.42f);
    b.Form(0,.256f,.153f,.024f,.012f,.004f,trim,.44f);
    b.Form(0,.197f,.122f,.135f,.013f,.115f,coat);
   }else if(id.cut==2)b.Form(0,.106f,-.157f,.066f,.17f,.066f,hair);
   if(!id.female&&f[9]>.24f){
    b.Form(0,.014f,.067f,.092f,.014f+.025f*f[9],.054f,hair,.86f);
    for(int j=-1;j<=1;j+=2){
     b.Form(j*.075f,.043f,.069f,.022f,.051f,.029f,hair,.88f);
     b.Form(j*.021f,.069f,.13f,.024f,.008f,.008f,hair);
    }
   }
   if(id.roll%3==0)b.Form(.063f,.082f,.116f,.003f,.003f,.002f,trim);
  });
  for(int j=0;j<2;j++){
   int i=j==0?1:-1;
   g.thigh[j]=Joint(g.hip,i*.102f,0,0,b=>{
    b.Form(0,-.196f,0,.096f,.247f,.113f,denim,.8f,.12f);
    b.Form(i*.081f,-.21f,0,.023f,.075f,.074f,0x485048,.42f);
   });
   g.shin[j]=Joint(g.thigh[j],0,-.4f,0,b=>{
    b.Form(0,-.188f,0,.077f,.237f,.086f,denim,.83f,.13f);
    b.Form(0,-.345f,0,.082f,.076f,.09f,trim);
   });
   g.foot[j]=Joint(g.shin[j],0,-.415f,0,b=>{
    b.Form(0,0,.053f,.089f,.078f,.16f,trim,.6f);
    b.Form(0,-.068f,.053f,.092f,.023f,.164f,0x242421,.43f);
    for(int t=0;t<3;t++)b.Form(0,.065f,.045f+t*.028f,.055f,.007f,.009f,0x887355);
   });
   g.arm[j]=Joint(g.chest,i*.231f,.415f,0,b=>{
    b.Form(0,-.12f,0,.066f+.03f*f[8],.21f,.096f,coat,.8f,.1f);
    b.Form(i*.071f,-.133f,0,.012f,.056f,.048f,0x5e5142,.5f);
   });
   g.elbow[j]=Joint(g.arm[j],0,-.29f,0,b=>{
    b.Form(0,-.118f,0,.067f,.165f,.076f,coat,.8f,.08f);
    b.Form(0,-.242f,0,.06f,.045f,.068f,trim);
    b.Form(0,-.315f,0,.037f,.062f,.052f,skin);
    for(int digit=0;digit<4;digit++)b.Form(-i*.008f,-.373f,.031f-.021f*digit,.018f,.037f-.004f*digit,.012f,skin);
    if(j==1){
     b.Form(0,-.27f,0,.062f,.022f,.066f,0x2d2924);
     b.Form(i*.059f,-.267f,.006f,.012f,.03f,.032f,0x838981);
    }
    b.Form(-i*.034f,-.317f,.041f,.022f,.046f,.024f,skin);
   });
  }
  g.head.localScale=new Vector3(.9f+.2f*f[0],1,1);
  g.prop=Joint(g.elbow[0],-.04f,-.345f,.018f,b=>{
   b.Form(0,0,0,.052f,.098f,.046f,0x71948a,.55f);
   b.Form(0,-.106f,0,.031f,.019f,.031f,0xd2c6a9);
  });
  g.receiver=Joint(g.elbow[0],0,-.37f,0,b=>{
   b.Form(0,0,.026f,.042f,.096f,.041f,0x262b29,.33f);
   b.Form(0,-.164f,.03f,.006f,.084f,.006f,0x312f2d);
   b.Form(.043f,-.044f,.018f,.004f,.02f,.026f,0xaab992);
  });
  g.parcel=Joint(g.elbow[0],-.04f,-.36f,.04f,b=>{
   b.Form(0,0,0,.07f,.05f,.062f,0xe2dbbe,.55f);
   b.Form(0,0,0,.072f,.016f,.064f,0x9e4639,.52f);
  });
  g.ladle=Joint(g.elbow[0],0,-.36f,0,b=>{
   b.Form(0,.044f,.114f,.014f,.014f,.21f,0x947657);
   b.Form(0,.044f,.33f,.068f,.026f,.075f,0x6a6b60);
  });
  g.receiver.gameObject.SetActive(false);g.ladle.gameObject.SetActive(false);g.parcel.gameObject.SetActive(false);
  g.prop.gameObject.SetActive(false);
 }
 void Pose(Unit a){
  var g=rigs[a];var m=a.mind;var job=a.s.profile.tree>=0&&!a.Moving?K.Build:m.task;
  g.Detail((cam.transform.position-a.pos).sqrMagnitude<(g.close?324:256));
  bool idle=!a.Moving&&clock>a.hitUntil&&a.foe==null;
  bool sitting=idle&&(job==K.Rest||job==K.Grieve||job==K.Meal);
  float dt=Time.deltaTime,t=clock*(1+m.id*.045f)+m.id*2.7f;
  float Blend(float val,bool on,float rate=4)=>Mathf.MoveTowards(val,on?1:0,dt*rate);
  m.seat=Blend(m.seat,sitting,sitting?1.35f:5);
  g.walk=Blend(g.walk,a.Moving,7);g.speak=Blend(g.speak,idle&&m.speechEnd>clock);
  g.work=Blend(g.work,idle&&(job==K.Pack||job==K.Repair||(int)job>=(int)K.Build));
  g.scan=Blend(g.scan,idle&&job==K.Watch);
  g.nod=Blend(g.nod,idle&&(job==K.Listen||job==K.Learn));
  g.sad=Blend(g.sad,idle&&job==K.Grieve,2);
  g.drink=Blend(g.drink,idle&&job==K.Meal&&clock-m.started>.66f&&m.until-clock>.38f);
  g.prop.gameObject.SetActive(g.drink>.22f&&m.thirst>=58&&a.s.profile.pack[1]>0||idle&&job==K.Filter);
  g.ladle.gameObject.SetActive(idle&&job==K.Cook);
  g.receiver.gameObject.SetActive(idle&&job==K.Radio);
  g.parcel.gameObject.SetActive(idle&&job==K.Nurse);
  float s=m.seat,w=g.walk,u=Mathf.Sin(t*2.4f),stride=Mathf.Sin(a.phase),lift=Mathf.Cos(a.phase);
  float f=Mathf.Sin(Mathf.Clamp01((a.hitUntil-clock)/.38f)*Mathf.PI);
  float crouch=g.work*(job==K.Repair?1:.56f),tired=m.tired*.075f+(a.injury>0?6:0);
  float talk=g.speak,gesture=(job==K.Teach?1.35f:job==K.Reassure?.62f:1)*talk;
  float transition=Mathf.Sin(s*Mathf.PI);
  float shift=.018f*Mathf.Sin(t*.83f)*(1-w)*(1-s);
  float ready=a.s.profile.ready?6:idle?0:a.quiet?11:0;
  a.root.position=a.pos;
  g.hip.localPosition=new Vector3(shift+.018f*w*stride,.91f-.766f*s-.188f*crouch-.033f*w*stride*stride,-.13f*crouch-.21f*transition);
  g.chest.localPosition=new Vector3(0,.08f+.005f*u,0);
  g.chest.localRotation=Quaternion.Euler(3+ready+tired+21*transition+24*crouch+g.sad*21+6*w-10*s+11*f,8*w*stride+6*gesture*u-22*f,2*u+3*w*stride);
  if(g.scan>.01f)a.root.Rotate(0,dt*26*g.scan*Mathf.Cos((clock-m.started)*.92f),0);
  g.head.localRotation=Quaternion.Euler(-3-tired*.5f+g.nod*9*Mathf.Sin(4*t)+15*g.sad+12*g.work-17*g.drink,Mathf.Sin(t*.91f)*(idle&&m.partner<0?22:5),talk*4*u);
  for(int j=0;j<2;j++){
   int i=j==0?1:-1;float swing=w*i*stride;
   float knee=37*w*Mathf.Max(0,i*lift)+crouch*77+transition*73+s*(j==0?54:24);
   float leg=-30*swing-knee*.5f-s*89;
   g.thigh[j].localRotation=Quaternion.Euler(leg,i*(4+11*s),i*(2+s*5));
   g.shin[j].localRotation=Quaternion.Euler(knee,0,0);
   g.foot[j].localRotation=Quaternion.Euler(-leg-knee-9*s,0,0);
   float reach=j==0?f:0,bite=j==0?g.drink:0;
   float hands=g.work*(.79f+.2f*i*Mathf.Sin(t*(job==K.Build?9:job==K.Repair?7:4)));
   if(job==K.Radio&&j==0){hands=0;bite=g.work*(.85f+.025f*u);}
   if(job==K.Cook&&j==0)hands=g.work*(.92f+.14f*Mathf.Cos(4*t));
   float palm=gesture*(j==m.id%2?.83f+.16f*u:.31f);
   g.arm[j].localRotation=Quaternion.Euler(5-(a.s.profile.ready&&job==K.Free?34:0)-(job==K.Build?g.work*(34+25*i*Mathf.Sin(t*8)):0)+25*swing+22*s*(1-bite)-42*hands-40*palm-92*reach-44*bite-8*g.sad+2*u,-i*(14*hands+21*bite+(job==K.Cook?g.work*13*Mathf.Sin(t*4):0)),i*(7+14*s*(1-bite)+11*palm-5*hands-9*bite));
   g.elbow[j].localRotation=Quaternion.Euler(-13-13*w+5*s*(1-bite)-37*s*bite-53*hands-51*palm-9*u*talk-82*bite-12*g.sad+10*reach,-i*14*hands,0);
  }
 }
}
}
