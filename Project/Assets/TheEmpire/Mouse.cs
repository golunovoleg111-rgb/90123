using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 int mask;
 bool drag;
 Vector2 origin;
 Rect Frame=>Rect.MinMaxRect(Mathf.Min(origin.x,Mouse.x),Mathf.Min(origin.y,Mouse.y),Mathf.Max(origin.x,Mouse.x),Mathf.Max(origin.y,Mouse.y));
 bool InBox(Unit a){
  var v=ScreenPoint(a.pos+Vector3.up*(.95f-.58f*a.mind.seat));
  return !a.dead&&Frame.Contains(v);
 }
 void FrameUI(){
  if(!drag||(Mouse-origin).sqrMagnitude<25)return;
  Rect r=Frame;Panel(r.x,r.y,r.width,r.height,new Color(.4f,.9f,.8f,.12f));
  Panel(r.x,r.y,r.width,1,mint);Panel(r.x,r.yMax,r.width,1,mint);
  Panel(r.x,r.y,1,r.height,mint);Panel(r.xMax,r.y,1,r.height,mint);
 }
 void SelectMouse(){
  if(Input.GetMouseButtonDown(0)){drag=true;origin=Mouse;}
  if(!drag)return;
  if(Input.GetMouseButton(1)||!Application.isFocused){drag=false;return;}
  if(Input.GetMouseButtonUp(0)){
   bool box=(Mouse-origin).sqrMagnitude>=25;
   int hit=Hover(),bits=0;
   for(int i=0;i<team.Count;i++)if(box?InBox(team[i]):hit==i)bits|=1<<i;
   if(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))bits|=mask!=0?mask:selected>=0?1<<selected:0;
   mask=bits;selected=team.FindIndex(a=>!a.dead&&(bits&(1<<team.IndexOf(a)))!=0);
   if(selected<0)mask=0;
  }
  drag=Input.GetMouseButton(0);
 }
 Vector3 MousePan(){
  if(!Application.isFocused||drag)return Vector3.zero;
  if(Grab)return new Vector3(-Input.GetAxisRaw("Mouse X"),0,-Input.GetAxisRaw("Mouse Y"))*1.6f;
  if(Input.GetMouseButton(2)||Mouse.x<0||Mouse.x>1280||Mouse.y<0||Mouse.y>720)return Vector3.zero;
  return new Vector3(Mouse.x<10?-1:Mouse.x>1270?1:0,0,Mouse.y<10?1:Mouse.y>710?-1:0);
 }
 bool Grab=>Input.GetMouseButton(2)&&(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
}
}
