using UnityEngine;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 [System.Serializable] class Wild {
  public int species=-1;
  public float end,next,phase;
  public Vector3 point,dir;
 }
 Transform animal;
 Transform[] feet=new Transform[4];
 static readonly string[] wildlife={"Олень","Лиса","Заяц","Волк"};
 void WildModel(){
  var w=settlement.wild;int k=w.species;if(k<0)return;
  var mesh=new Surface(12);int fur=new[]{0x896246,0xa85321,0x897865,0x5c5b55}[k];
  var skin=0xd4c4a0;bool deer=k==0,bunny=k==2;
  float y=deer?.91f:.56f;
  mesh.Form(0,y,0,.225f,.26f,.58f,fur);
  mesh.Form(0,y-.12f,0,.191f,.16f,.45f,skin);
  mesh.Form(0,y+.16f,.4f,.189f,deer?.43f:.24f,.2f,fur);
  float h=y+(deer?.56f:.27f);
  mesh.Form(0,h,.51f,.152f,.171f,.211f,fur);
  mesh.Form(0,h-.039f,.68f,.092f,.086f,bunny?.071f:.158f,skin);
  mesh.Form(0,h-.01f,bunny?.75f:.828f,.058f,.042f,.037f,0x211c19);
  mesh.Form(0,y-.07f,-.57f,.093f,.108f,deer||bunny?.13f:.367f,fur);
  for(int j=-1;j<2;j+=2){
   mesh.Form(.117f*j,h+.043f,.628f,.021f,.024f,.024f,0x191514);
   mesh.Form(.091f*j,h+.173f,.45f,.053f,bunny?.241f:.122f,.061f,fur,.95f,-.5f);
   if(deer)for(int n=0;n<3;n++)mesh.Form(j*(.09f+n*.04f),h+.21f+n*.087f,.49f,.02f,.114f,.02f,0xbda577);
  }
  var bodyMesh=mesh.MeshFor();owned.Add(bodyMesh);animal=Draw(bodyMesh,scene,w.point);
  animal.localScale=Vector3.one*new[]{1f,.54f,.34f,.93f}[k];
  var legShape=new Surface(10);legShape.Form(0,-y*.44f,0,.063f,y*.52f,.079f,fur,1,.29f);
  legShape.Form(0,-y+.05f,.023f,.066f,.047f,.09f,0x302924);
  var footMesh=legShape.MeshFor();owned.Add(footMesh);
  for(int i=0;i<4;i++)feet[i]=Draw(footMesh,animal,new Vector3(i%2==0?.127f:-.127f,y,i<2?.36f:-.37f));
 }
 void ClearAnimal(){
  if(animal){foreach(var t in new[]{animal,feet[0]}){var mesh=t.GetComponent<MeshFilter>().sharedMesh;owned.Remove(mesh);Destroy(mesh);}Destroy(animal.gameObject);}
  settlement.wild.species=-1;
 }
 bool TryWild(Unit a){
  var w=settlement.wild;
  for(int i=0;i<40;i++){
   int q=a.cell+dice.Next(-8,9)+W*dice.Next(-8,9);
   if(q<0||q>=N||world.wall[q]||world.land[q]!=0||Dist(q,a.cell)<25||!world.Clear(a.cell,q))continue;
   w.point=Pos(q);w.species=dice.Next(4);w.end=clock+70;w.next=clock+2;WildModel();
   Tell(wildlife[w.species]+" • в траве что-то шевелится.");LockEvent(70);return true;
  }return false;
 }
 void WildlifeTick(float dt){
  var w=settlement.wild;if(w.species<0)return;
  if(clock>w.end){ClearAnimal();return;}
  Unit near=null;float d=float.MaxValue;
  foreach(var b in team)if(!b.dead&&(b.pos-w.point).sqrMagnitude<d){near=b;d=(b.pos-w.point).sqrMagnitude;}
  if(near==null)return;
  bool sees=d<144&&world.Clear(near.cell,Cell(w.point));
  if(clock>w.next){
   w.next=clock+1;
   w.dir=sees?(near.pos-w.point).normalized*(w.species==3?1:-1):Quaternion.Euler(0,dice.Next(360),0)*Vector3.forward*.28f;
   if(sees&&d<2&&w.species==3){
    near.injury++;near.mind.Hurt(near.s,8,clock,"Волк бросился из зарослей.");
    Tell(First(near)+" получает рану. Волк скрылся.");ClearAnimal();
    if(near.injury>=5-diff)Depart(near,false," погибает от ран.");return;
   }
  }
  Vector3 dest=Ground(w.point+w.dir*dt*3.1f);
  if(world.Free(Flat(dest)))w.point=dest;else w.next=clock;
  animal.position=w.point;animal.gameObject.SetActive(world.fog[Cell(w.point)]==2);
  if(w.dir.sqrMagnitude>.001f)animal.rotation=Quaternion.LookRotation(w.dir);
  w.phase+=dt*13*w.dir.magnitude;
  for(int i=0;i<4;i++)feet[i].localRotation=Quaternion.Euler(28*Mathf.Sin(w.phase)*(i==1||i==2?-1:1),0,0);
 }
 bool Welcome(Survivor s){
  if(Living()>=5)return false;
  for(int r=1;r<5;r++)for(int j=-r;j<=r;j++)for(int k=-r;k<=r;k++){
    int q=Cell(home)+j+W*k;if(q<0||q>=N||world.wall[q]||Occupied(Pos(q),1))continue;
    int slot=team.FindIndex(u=>u.dead);
    var a=Spawn(q,s);crowd.Remove(a);
    if(slot<0)slot=count++;
    else{
     var old=team[slot];
     team.RemoveAt(team.Count-1);team[slot]=a;crowd.Remove(old);
     later.RemoveAll(e=>e.who==old);
     if(lead==old)lead=null;if(other==old)other=null;if(speaking==old)speaking=null;if(witness==old)witness=null;
     foreach(var u in crowd){
      if(u.foe==old)u.foe=null;
      if(u.s==null)continue;
      var m=u.mind;m.trust[slot]=m.promise[slot]=0;
      if(m.confidant==slot)m.confidant=-1;
      if(m.partner==slot)BreakOff(u);
      if(m.listener==slot&&m.choice!=0&&!m.resolved){m.choice=0;m.Log("Разговор с "+First(old)+" остался в прошлом.");}
     }
     rigs.Remove(old);Destroy(old.root.gameObject);
    }
    crowd.Insert(slot,a);a.mind.id=slot;a.mind.goal=1;
    a.mind.souvenir=Heart.Keepsake(s.past);a.mind.tired=81;a.mind.Log("Меня впустили в лагерь.");
    rep++;Tell(s.name+" теперь с нами.");CloseVisit();return true;
  }return false;
 }
 void Visitors(){
  var s=settlement.visitor;
  Panel(276,123,728,466,ink);L(319,158,630,58,"У входа в лагерь",32,paper);
  L(319,231,630,110,s.name+"   /   "+s.job+"   /   "+s.trait+"\n«У меня остались вещи, но я вторую ночь не сплю. Можно остаться?»",20,mint);
  if(Living()<5&&B(319,350,636,51,"Принять в группу")){
   if(Welcome(s))return;info="Нет свободной площадки у входа.";
  }
  if(B(319,414,636,51,"Дать еду и попрощаться   /   1 порция")){
   if(food==0)info="В рюкзаке нет еды.";else{food--;rep++;WitnessChoice(active,true);CloseVisit();return;}
  }
  if(B(319,478,636,51,"Отказать")){rep--;WitnessChoice(active,false);CloseVisit();return;}
  L(319,537,634,42,info!=""?info:Living()==5?"Все пять мест заняты.":"",16,gold);
 }
 void CloseVisit(){settlement.visitor=null;LockEvent(12);page=2;}
}
}
