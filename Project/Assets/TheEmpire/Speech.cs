using UnityEngine;
using SpeechBox=TheEmpire.SpeechLayout.Box;
namespace TheEmpire {
public sealed partial class Road {
 int speechMode;
 static readonly string[] speechModes={"Облачка","При наведении","Только журнал"};
 readonly SpeechLayout.Box[] avoidSpeech=new SpeechLayout.Box[20];
 readonly GUIContent speechContent=new GUIContent();
 GUIStyle speechStyle;
 string measuredSpeech;
 float bubbleW,bubbleH;
 Unit hoverSpeaker;
 bool expanded;
 Vector2 HeadPoint(Unit u){
  var top=rigs.TryGetValue(u,out var rig)&&rig.head?rig.head.position+Vector3.up*.36f:u.pos+Vector3.up*(2.03f-u.mind.seat*.7f);
  return ScreenPoint(top);
 }
 bool IsTalking(Unit u)=>u==speaking&&!u.dead&&clock<u.mind.speechEnd&&speechMode!=2;
 void MeasureLine(string line){
  if(measuredSpeech==line&&speechStyle!=null)return;
  measuredSpeech=line;speechContent.text=line;
  if(speechStyle==null)speechStyle=new GUIStyle{font=body,alignment=TextAnchor.MiddleCenter,richText=false};
  speechStyle.normal.textColor=paper;
  speechStyle.fontSize=15;speechStyle.wordWrap=false;
  float natural=speechStyle.CalcSize(speechContent).x;
  float width=natural<246?natural+2:natural<440?natural*.56f+8:254;
  width=Mathf.Clamp(Mathf.Ceil(width),28,254);
  speechStyle.wordWrap=true;
  float height=speechStyle.CalcHeight(speechContent,width);
  if(height>60||height>42&&width<254){
   width=254;height=speechStyle.CalcHeight(speechContent,width);
   if(height>60){speechStyle.fontSize=14;height=speechStyle.CalcHeight(speechContent,width);}
  }
  bubbleW=width+24;bubbleH=Mathf.Ceil(height)+12;
 }
 void RoundSpeech(Rect r,Color color,float radius){
  GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
 }
 void Dialogue(){
  if(Event.current.type!=EventType.Repaint||drag||speaking==null||!IsTalking(speaking))return;
  var a=speaking;var m=a.mind;
  if(string.IsNullOrEmpty(m.speech))return;
  bool self=eyes&&a==active;
  if(self&&speechMode==1)return;
  var v=self?new Vector2(640,577):HeadPoint(a);
  if(v.x<0||v.x>1280||v.y<0||v.y>720)return;
  int n=0;
  avoidSpeech[n++]=new SpeechBox(180,6,896,76);
  if(settlement.plan>0||siege||level>0&&integrity<30||settlement.end>clock)avoidSpeech[n++]=new SpeechBox(436,77,408,35);
  if(small)avoidSpeech[n++]=new SpeechBox(1078,16,185,229);
  if(clock<until)avoidSpeech[n++]=new SpeechBox(205,620,870,75);
  if(paused)avoidSpeech[n++]=new SpeechBox(532,108,216,49);
  if(PulseVisible()&&!eyes){var p=PulseRect();avoidSpeech[n++]=new SpeechBox(p.x,p.y,p.width,p.height);}
  int hovered=Hover();
  foreach(var u in team)if(u!=a&&!u.dead&&!(eyes&&u==active)){
   var f=HeadPoint(u);if(f.x<0||f.x>1280)continue;
   avoidSpeech[n++]=new SpeechBox(f.x-23,f.y-5,46,54);
   if(hovered==u.mind.id)avoidSpeech[n++]=new SpeechBox(f.x-105,f.y-55,210,61);
  }
  MeasureLine(m.speech);
  bool room=SpeechLayout.Place(v.x,v.y,bubbleW,bubbleH,avoidSpeech,n,out var full);
  bool hasDot=SpeechLayout.Place(v.x,v.y,36,21,avoidSpeech,n,out var dot);
  if(hoverSpeaker!=a){expanded=false;hoverSpeaker=a;}
  var mouse=Mouse;
  expanded=hovered==a.mind.id||hasDot&&dot.Contains(mouse.x,mouse.y)||expanded&&room&&full.Contains(mouse.x,mouse.y);
  bool tiny=!room||speechMode==1&&!expanded;
  if(tiny&&!hasDot)return;
  var box=tiny?dot:full;
  float alpha=Mathf.Clamp01(Mathf.Min((m.speechEnd-clock)/.38f,(clock-m.speechStart)/.16f));
  var old=GUI.color;
  try{
   GUI.color=new Color(1,1,1,alpha);
   var frame=new Rect(Mathf.Round(box.x),Mathf.Round(box.y),box.w,box.h);
   GUI.DrawTexture(frame,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.63f,.75f,.69f,.82f),1,10);
   RoundSpeech(new Rect(frame.x+1,frame.y+1,box.w-2,box.h-2),new Color(.045f,.069f,.073f,.87f),9);
   if(!self)for(int i=0;i<6;i++)GUI.DrawTexture(new Rect(Mathf.Round(v.x)-6+i,frame.yMax+i,12-2*i,1),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,mint,0,0);
   if(tiny){
    for(int i=-1;i<=1;i++)RoundSpeech(new Rect(frame.center.x+7*i-2,frame.center.y-2,4,4),paper,2);
   }else GUI.Label(new Rect(frame.x+12,frame.y+5,box.w-24,box.h-10),speechContent,speechStyle);
  }finally{GUI.color=old;}
 }
}
}
