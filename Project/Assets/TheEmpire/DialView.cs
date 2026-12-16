using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 Texture2D disc,halo;Texture2D[] wedge=new Texture2D[5];
 void CreateDial(){
  const int n=512;
  var c=new Color32[n*n];var layer=new Color32[n*n];var ring=new Color32[n*n];int[] pick=new int[n*n];
  for(int j=0;j<c.Length;j++){
   float dx=(j%n+.5f)*400/n-200,dy=200-(j/n+.5f)*400/n;
   float r=Mathf.Sqrt(dx*dx+dy*dy);
   int sector=Dial.Pick(dx,dy);pick[j]=-1;
   float a=Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(dx,-dy)*Mathf.Rad2Deg,sector*72));
   if(r<78)c[j]=r>76?gold:ink;
   if(sector>=0&&a<35.3f){
    pick[j]=sector;
    c[j]=r>193||r<85?mint:new Color(.055f+.05f*r/196,.107f+.07f*r/196,.112f+.06f*r/196,.95f);
   }
   float fade=Mathf.Clamp01(1-Mathf.Abs(r-166)/9)+.32f*Mathf.Clamp01(1-Mathf.Abs(r-158)/34);
   ring[j]=new Color(1,1,1,Mathf.Clamp01(fade));
  }
  Texture2D Bake(Color32[] data){var t=new Texture2D(n,n,TextureFormat.RGBA32,true);t.wrapMode=TextureWrapMode.Clamp;t.SetPixels32(data);t.Apply(true,true);return t;}
  disc=Bake(c);halo=Bake(ring);
  for(int i=0;i<5;i++){for(int j=0;j<c.Length;j++)layer[j]=pick[j]==i?gold:Color.clear;wedge[i]=Bake(layer);}
 }
 void Halo(Vector3 pos,Color tint,float factor){
  var p=ScreenPoint(pos+Vector3.up*.055f);if(p.x<0||p.y<0)return;
  float width=Mathf.Clamp(Vector2.Distance(p,ScreenPoint(pos+cam.transform.right*1.52f)),17,200)*factor;
  float h=width*Mathf.Clamp(Mathf.Sin(tilt*Mathf.Deg2Rad),.34f,.95f);
  GUI.color=tint;GUI.DrawTexture(new Rect(p.x-width/2,p.y-h/2,width,h),halo);GUI.color=Color.white;
 }
 void Markers(){
  int hovered=Hover();
  foreach(var a in team)if(!a.dead){
   bool solo=drag&&InBox(a)||selected==team.IndexOf(a)||(mask&(1<<team.IndexOf(a)))!=0;
   if(solo||hovered==team.IndexOf(a)||selected<0&&(a.Moving||marked>clock))Halo(a.pos,solo?gold:new Color(.6f,.87f,.82f,.43f),.81f);
   if(hovered==team.IndexOf(a)&&!wheel&&!IsTalking(a)){
    var p=ScreenPoint(a.pos+Vector3.up*(2.15f-a.mind.seat*.69f));
    Panel(p.x-100,p.y-36,200,30,ink);L(p.x-100,p.y-36,200,30,First(a)+"  /  "+StateOf(a),14,paper,true);
    Panel(p.x-99,p.y-6,198*a.energy/100,2,mint);
   }
  }
  if(marked>clock)Halo(marker,gold,1+(marked-clock)*.42f);
  var z=EnemyUnderMouse();
  foreach(var enemy in mob)if(!enemy.dead&&world.fog[enemy.cell]==2&&(enemy==z||enemy.hp<3||enemy.wind>0)){
   var p=ScreenPoint(enemy.pos+Vector3.up*2.07f);
   if(enemy==z)Halo(enemy.pos,red,1.1f);
   Panel(p.x-16,p.y,32,4,ink);Panel(p.x-16,p.y,32*enemy.hp/3f,4,red);
  }
 }
 string Stance(Unit a)=>a.stance==0?"Защита":a.stance==1?"Натиск":"Уход";
 void Wheel(){
  float x=center.x,y=center.y;var a=active;
  var rect=new Rect(x-200,y-200,400,400);
  var e=Event.current;var delta=Mouse-center;
  int i=Dial.Pick(delta.x,delta.y);
  GUI.DrawTexture(rect,disc);
  if(i>=0)GUI.DrawTexture(rect,wedge[i]);
  string[] hints={"Инвентарь","Мысли","Навыки",a.s.profile.ready?"Убрать оружие":"Достать оружие","Уйти из группы"};
  for(int j=0;j<5;j++){float t=j*Mathf.PI*.4f;GUI.color=i==j?ink:paper;GUI.DrawTexture(new Rect(x+Mathf.Sin(t)*138-24,y-Mathf.Cos(t)*138-24,48,48),glyphs[j]);GUI.color=Color.white;}
  L(x-67,y-51,134,48,a.s.name,17,paper,true);
  L(x-69,y-2,138,33,i<0?"Журнал":hints[i],14,gold,true);
  L(x-61,y+28,122,22,"Дух "+a.s.spirit+"  /  "+a.injury+" ран.",13,mint,true);
  if(e.type!=EventType.MouseDown||e.button!=0)return;
  e.Use();wheel=false;
  if(i<0){if(delta.magnitude<78)OpenBook();return;}
  if(i==3){var p=a.s.profile;if(!p.armed)Tell("В рюкзаке нет оружия.");else{p.ready=!p.ready;Tell(p.ready?"Оружие в руках":"Оружие убрано");}return;}
  OpenPersonal(i);
 }
}
}
