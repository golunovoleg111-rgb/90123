using UnityEngine;
using K=TheEmpire.TaskKind;
namespace TheEmpire {
public sealed partial class Road {
 const float Cycle=1440;
 string DayTime{
  get{int minute=(int)clock+480;return "День "+(minute/1440+1)+"    "+(minute/60%24).ToString("00")+":"+(minute%60).ToString("00");}
 }
 static readonly string[] projects={"","Навес","Ограда","Лазарет","Кухня","Водосбор","Радиостанция"};
 static readonly int[] boards={0,4,3,2,2,1,2}, hardware={0,0,0,1,0,1,2};
 static readonly string[] roles={"Свободен","Стройка","Кухня","Вода","Эфир","Дозор","Отдых","Уход"};
 static readonly string[] benefit={"","Открывает стоянку","Снижает урон лагерю","Улучшает лечение","Ужин для отряда","Даёт воду каждые 2 мин","Обмен с соседями"};
 Transform frame;
 bool Has(int k)=>k<=3?level>=k:(settlement.built&(1<<k))!=0;
 string info="";
 void StartBuild(int k){
  Unit a=active;
  if(a==null||settlement.plan!=0||Has(k)){info="Завершите или отмените текущее строительство.";return;}
  if(level==0&&k!=1||k<=3&&k!=level+1){info="Сначала постройте предыдущую ступень укрытия.";return;}
  if(siege||Risk(a)){info="Дождитесь безопасной остановки выбранного строителя.";return;}
  if(level>0&&!AtCamp(a)){info="Верните строителя к навесу.";return;}
  if(timber<boards[k]||parts<hardware[k]){info="Не хватает материалов. Ищите машины и магазины.";return;}
  if(level==0){
   int p=a.cell;for(int u=-1;u<=1;u++)for(int v=-1;v<=1;v++){
    int q=p+u+v*District.W;
    if(Mathf.Abs(Pos(q).y-a.pos.y)>.3f||world.wall[q]||world.land[q]==3||world.land[q]==2){info="Нужна свободная площадка 6 × 6 м.";return;}
   }
   home=Pos(p);
  }
  timber-=boards[k];parts-=hardware[k];settlement.plan=k;settlement.work=0;
  OrderDuty(a,1);MakeFrame();info=projects[k]+" • "+First(a)+" приступит после закрытия окна.";
 }
 void OrderDuty(Unit a,int role){
  BreakOff(a);a.mind.duty=role;a.mind.next=clock;a.mind.voluntary=true;
  if(a.mind.errand){a.Stop();a.mind.errand=false;}
 }
 void Camp(){
  info="";
  if(settlement.plan!=0){if((active.pos-home).sqrMagnitude>=64){focus=home;follow=false;Tell("Подойдите к стройке на 8 м.");return;}OrderDuty(active,1);Tell("Назначен строитель • "+First(active));return;}
  if(level>0&&AtCamp(active)&&integrity<45+level*20&&timber>0){OrderDuty(active,1);Tell("Назначен ремонт • "+First(active));return;}
  if(level==3){page=10;return;}
  StartBuild(level+1);Tell(info);
 }
 void Deco(int k){
  var b=new Batch();
  void Box(float x,float z,float y,float w,float h,float d,int c)=>b.Box(new Vector3(x,y,z),w,h,d,c);
  if(k==4){
   Box(-1.48f,-.58f,0,.68f,.65f,.56f,0x583929);
   Box(-1.48f,-.58f,.65f,.76f,.06f,.61f,0x272725);
   Box(-1.48f,-.58f,.71f,.38f,.24f,.37f,0x838579);
   Box(-1.48f,-.58f,.95f,.41f,.03f,.4f,0x333532);
   Box(-1.48f,-.87f,.21f,.4f,.22f,.03f,0xce722e);
  }else if(k==5){
   Box(1.48f,-.58f,0,.55f,.91f,.6f,0x416573);
   for(int j=0;j<3;j++)Box(1.48f,-.58f,.1f+.36f*j,.58f,.048f,.63f,0x263839);
   Box(1.48f,-.58f,.91f,.71f,.065f,.74f,0x97a8a4);
   Box(1.48f,-.9f,.22f,.08f,.1f,.14f,0xd1a570);
  }else{
   Box(-1.95f,1.56f,0,.052f,5,.052f,0x474543);
   for(int j=0;j<4;j++)Box(-1.95f,1.56f,4+j*.25f,1.6f-j*.31f,.035f,.04f,0x9ca4a7);
   Box(-1.3f,.96f,.42f,.51f,.28f,.29f,0x262727);
   Box(-1.3f,.807f,.56f,.31f,.08f,.026f,0x94cbb1);
  }
  var mesh=b.Finish();owned.Add(mesh);var node=Draw(mesh,scene,home);campNodes.Add(node);
 }
 void MakeFrame(){
  frame=new GameObject("Assembly").transform;frame.SetParent(scene,false);frame.position=home;
  int k=settlement.plan;
  void Part(float x,float y,float z,float w,float h,float d,int tint){
   var b=new Batch();b.Box(Vector3.zero,w,h,d,tint);var mesh=b.Finish();owned.Add(mesh);
   Draw(mesh,frame,new Vector3(x,y,z));
  }
  if(k==1){
   for(int i=-1;i<=1;i+=2){Part(i*1.9f,0,-1,.1f,1.91f,.1f,0x513f30);Part(i*1.9f,0,1.9f,.1f,2.4f,.1f,0x513f30);}
   Part(-1.3f,0,.6f,.72f,.42f,1.2f,0x83573b);Part(1.34f,0,.65f,.64f,.69f,.65f,0x3e5b62);
   for(int n=0;n<6;n++)Part(0,1.93f+n*.081f,-.89f+.54f*n,4.16f,.028f,.55f,0x77734d);
  }else if(k==2){
   for(int n=0;n<3;n++)for(int s=-1;s<=1;s+=2)Part(s*2.3f,.2f+.31f*n,.35f,.18f,.24f,3.6f,0x805a3b);
  }else if(k==3){
   for(int j=0;j<4;j++)Part(.91f,j*.225f,1.45f,1.22f,.224f,.61f,0x74503a);
   Part(.9f,.9f,1.45f,.7f,.48f,.44f,0xebe4cd);
  }else if(k==6){
   Part(-1.3f,.42f,.96f,.51f,.28f,.29f,0x262727);
   Part(-1.95f,0,1.56f,.052f,5,.052f,0x474543);
   for(int j=0;j<4;j++)Part(-1.95f,4+j*.25f,1.56f,1.6f-j*.31f,.035f,.04f,0x9ca4a7);
  }else{
   float x=k==4?-1.48f:1.48f;
   for(int j=0;j<5;j++)Part(x,j*.14f,-.58f,.63f,.138f,.58f,k==4?0x583929:0x416573);
   Part(x,.7f,-.58f,.7f,.08f,.65f,0x343632);
  }
  ScaleFrame();
 }
 void ScaleFrame(){
  if(!frame)return;
  for(int j=0;j<frame.childCount;j++){
   var piece=frame.GetChild(j);float t=Mathf.Clamp01(settlement.work*.01f*frame.childCount-j);
   piece.gameObject.SetActive(t>0);
   piece.localScale=new Vector3(1,Mathf.SmoothStep(0,1,t),1);
  }
 }
 void ClearFrame(){
  if(!frame)return;
  foreach(var mf in frame.GetComponentsInChildren<MeshFilter>(true)){owned.Remove(mf.sharedMesh);Destroy(mf.sharedMesh);}
  Destroy(frame.gameObject);frame=null;
 }
 void Rebuild(){ExitEyes();
  for(int k=4;k<=6;k++)if(Has(k))Deco(k);
  if(settlement.plan>0)MakeFrame();
 }
 void WorkSite(){
  if(settlement.plan==0||siege)return;
  float speed=0;
  foreach(var a in team)if(!a.dead&&a.mind.task==K.Build&&!Risk(a)&&(a.pos-home).sqrMagnitude<64)
   speed+=4+a.s.skill*.45f+(a.s.job=="Механик"?3:0);
  if(speed==0)return;
  if((int)(clock*1.6f)!=(int)((clock-Time.deltaTime)*1.6f)&&Vector3.Distance(cam.transform.position,home)<35)Cue(buildClip,.29f);
  settlement.work=Mathf.Min(100,settlement.work+speed*Time.deltaTime);ScaleFrame();
  if(settlement.work<100)return;
  int k=settlement.plan;settlement.plan=0;ClearFrame();
  if(k<=3){level=k;integrity=45+level*20;BuildHome();if(k==1)alarm=clock+135;}
  else{settlement.built|=1<<k;Deco(k);}
  foreach(var a in team)if(!a.dead&&a.mind.duty==1){
   if(a.mind.task==K.Build){a.mind.Log("Моя работа • "+projects[k]);a.mind.shifts++;a.s.spirit=Heart.Cap(a.s.spirit+3);}
   a.mind.duty=0;if(a.mind.task==K.Build)a.mind.Cancel(clock);
  }
  Tell(projects[k]+" • готово. "+benefit[k]+(k==1?". Первая стая через 135 с.":""));
 }
 bool CanLeave()=>Has(6)&&settlement.signal>=3&&!siege&&team.TrueForAll(a=>a.dead||AtCamp(a)&&!Risk(a));
 void CancelBuild(){
  int k=settlement.plan;if(k==0)return;
  timber+=boards[k];parts+=hardware[k];settlement.plan=0;settlement.work=0;
  ClearFrame();
  foreach(var a in team)if(!a.dead&&a.mind.duty==1)OrderDuty(a,0);
  info="Материалы возвращены.";
 }
}
}
