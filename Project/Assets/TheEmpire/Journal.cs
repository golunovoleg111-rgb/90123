using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 void OpenBook(){page=5;book=scroll=0;person=team.IndexOf(active);if(person<0)person=0;}
 readonly System.Collections.Generic.Dictionary<Survivor,Texture2D> faces=new System.Collections.Generic.Dictionary<Survivor,Texture2D>();
 Texture2D Portrait(Survivor s){
  int k=s.coat;var key=s;
  if(faces.ContainsKey(key))return faces[key];
  const int n=128;
  var pixels=new Color32[n*n];
  Color skin=C(complexion[s.profile.skin]),hair=C(tints[s.profile.hair]);
  for(int j=0;j<n*n;j++){
   float x=j%n-64,y=j/n-64,r=x*x+y*y;
   if(r>3969)continue;
   bool Ell(float a,float b,float w,float h)=>((x-a)*(x-a)/(w*w)+(y-b)*(y-b)/(h*h))<1;
   Color col=Color.Lerp(dark,C(colors[k]),.4f+y*.004f);
   if(Ell(0,-62,56,30))col=C(colors[k]);
   if(Ell(0,-28,16,14))col=skin*.8f;
   if(Ell(0,-32,36,10))col=C(0x958269);
   if(Ell(0,9,29,36)||Ell(Mathf.Sign(x)*28,6,6,10))col=skin;
   if(Ell(-5,37,29,15)||Ell(20,33,12,16)||Ell(-26,22,6,18))col=hair;
   if((s.profile.cut==1)&&(Ell(0,37,34,19)||Ell(4,26,40,5)))col=C(colors[k]);
   if(Ell(12*Mathf.Sign(x),9,3,4)||Ell(12*Mathf.Sign(x),17,7,1.8f))col=ink;
   if(Ell(2,1,3,6)||Ell(0,-11,9,1.6f))col=C(0x874934);
   if(x<-.24f*y)col*=.8f;
   col.a=1;pixels[j]=r>3500?mint:col;
  }
  var pic=new Texture2D(n,n,TextureFormat.RGBA32,true);pic.SetPixels32(pixels);pic.Apply(true,true);faces[key]=pic;return pic;
 }
 void Dialogue(){
  if(speaking==null||speaking.dead||clock>=speaking.mind.speechEnd||zoom>45)return;
  var m=speaking.mind;
  var v=ScreenPoint(speaking.pos+Vector3.up*(2.03f-m.seat*.7f));
  if(v.x<0||v.x>1280||v.y<0||v.y>720)return;
  float x=Mathf.Clamp(v.x-205,16,854),y=Mathf.Clamp(v.y-124,12,500);
  // Reserve space above every face within the speech card's width.
  foreach(var actor in team)if(!actor.dead){
   var face=ScreenPoint(actor.pos+Vector3.up*(2.03f-actor.mind.seat*.7f));
   if(face.x>x-22&&face.x<x+432&&face.y>0&&face.y<v.y)
    y=Mathf.Min(y,face.y-122);
  }
  if(y<115){x=v.x>640?16:854;y=117;}
  Panel(x+3,y+5,410,106,new Color(0,0,0,.26f));Panel(x,y,410,106,ink);
  float tip=Mathf.Clamp(v.x,x+18,x+392);
  if(v.y>y+106&&v.x>=x&&v.x<=x+410)for(int j=0;j<10;j++)Panel(tip-10+j,y+106+j,20-j*2,1,ink);
  GUI.DrawTexture(new Rect(x+13,y+20,62,62),Portrait(speaking.s));
  string to=m.partner>=0?"    /    "+First(team[m.partner]):"";
  L(x+87,y+6,310,25,First(speaking)+to,16,gold);
  L(x+87,y+30,310,69,m.speech, m.speech.Length>101?13:15,paper);
  Panel(x,y+104,410*Mathf.Clamp01((m.speechEnd-clock)/3.8f),2,mint);
 }
 void Diary(){
  Panel(55,32,1170,655,ink);
  L(87,50,1090,48,DayTime+"   /   "+(daylight<.4f?"Ночь":"День")+"     •     Еда "+food+"     Вода "+water+"     Наборы "+med+"     Доски "+timber+"     Детали "+parts+"     Репутация "+rep,20,gold);
  for(int i=0;i<team.Count;i++){
   var u=team[i];if(B(88,125+78*i,272,66,u.s.name+"\n"+StateOf(u),i==person)){person=i;scroll=book=0;}
  }
  string[] tabs={"Состояние","Личная память","Хроника"};
  for(int j=0;j<3;j++)if(B(395+j*264,125,254,45,tabs[j],j==book)){book=j;scroll=0;}
  Unit a=team[person];var m=a.mind;
  if(book==0){
   L(398,181,780,42,a.s.name+"   /   "+a.s.job+"   •   Уровень "+a.s.skill+"    /    Победы "+a.kills+"    /    Ранения "+a.injury,20,paper);
   L(398,225,772,56,a.s.past,17,mint);
   void Bar(int idx,string label,float value,bool high){
    int x=399+idx%2*393,y=293+idx/2*49;
    L(x,y,350,26,label+"    "+Mathf.RoundToInt(value),16,paper);Panel(x,y+30,350,4,dark);Panel(x,y+30,3.5f*value,4,(high?value>69:value<32)?red:mint);
   }
   Bar(0,"Дух",a.s.spirit,false);Bar(1,"Стресс",m.stress,true);Bar(2,"Голод",m.hunger,true);Bar(3,"Жажда",m.thirst,true);Bar(4,"Усталость",m.tired,true);Bar(5,"Выносливость",a.energy,false);
   string ties="";foreach(var u in team)if(u!=a)ties+=First(u)+" "+m.trust[u.mind.id]+"     ";
   L(398,446,775,42,"Доверие    /    "+(ties==""?"В пути один":ties),17,gold);
   L(398,485,776,64,a.s.trait+"  •  "+a.s.flaw+"  •  "+a.s.belief+"  /  Уроков "+m.lessons+"\n"+(m.griefEnd>clock?"Скорбит • "+m.loss:m.shockEnd>clock?"Потрясение • "+m.subject:"Состояние • "+StateOf(a)),17,mint);
   if(!a.dead){
    if(B(399,556,241,42,m.voluntary?"Свободные занятия":"Только приказы")){m.voluntary=!m.voluntary;if(m.errand){a.Stop();m.errand=false;}BreakOff(a);}
    if(B(651,556,240,42,"Дать отдохнуть")){
     if(Risk(a))m.Log("Сейчас небезопасно отдыхать.");else{BreakOff(a);m.Begin(TaskKind.Rest,clock,16);page=2;}
    }
    if(B(905,556,258,42,"Перейти к человеку")){mask=0;selected=person;follow=true;page=2;}
   }
  }else{
   var lines=book==1?m.memory:journal;
   int max=Mathf.Max(0,lines.Count-6);scroll=Mathf.Clamp(scroll,0,max);
   for(int j=0;j<6&&scroll+j<lines.Count;j++){Panel(397,182+j*60,783,56,dark);L(410,182+j*60,757,56,lines[scroll+j],16,paper);}
   if(B(399,556,222,42,"Свежее"))scroll=Mathf.Max(0,scroll-6);
   if(B(939,556,222,42,"Раньше"))scroll=Mathf.Min(max,scroll+6);
   L(623,555,314,42,(scroll+1)+" — "+Mathf.Min(scroll+6,lines.Count)+"   /   "+lines.Count,16,mint,true);
  }
  L(88,611,750,51,CampInfo(),18,gold);
  if(B(907,615,255,45,"Вернуться"))page=2;
 }
}
}
