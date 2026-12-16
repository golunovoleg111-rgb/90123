using UnityEngine;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 Color ink=new Color(.049f,.077f,.08f,.96f),paper=C(0xebe4d0),gold=C(0xe4b469),mint=C(0x98bdb2),dark=C(0x243330),red=C(0xe17452);
 GUIStyle style;
 void Panel(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void L(float x,float y,float w,float h,string text,int size,Color c,bool mid=false,bool title=false){
  style.font=title?heading:body;style.fontSize=size;style.alignment=mid?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
  style.normal.textColor=c;GUI.Label(new Rect(x,y,w,h),text,style);
 }
 bool B(float x,float y,float w,float h,string t,bool hot=false){
  Rect rect=new Rect(x,y,w,h);bool hi=hot||rect.Contains(Event.current.mousePosition);
  Panel(x,y,w,h,hi?gold:dark);L(x+7,y,w-14,h,t,18,hi?ink:paper,true);return GUI.Button(rect,GUIContent.none,GUIStyle.none);
 }
 void OnGUI(){
  if(cam==null||world==null)return;
  if(style==null)style=new GUIStyle{wordWrap=true};
  GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
  if(FrontGUI())return;if(page==12){Disclosure();return;}if(page==10){Board();return;}if(page==11){Conversation();return;}
  if(page==9){SaveUI();return;}if(page==0){
   FrontMenu();
  }else if(page==1)Roster();
  else if(page==4)OptionsPanel();
  else if(page==2){
   if(big||small)MapView(big);
   if(!big){
    Markers();FrameUI();ThoughtUI();
    foreach(var s in world.sites)if(!s.done&&world.fog[s.p]==2){
     var p=ScreenPoint(Pos(s.p)+Vector3.up*1.6f);bool near=Vector2.Distance(p,Mouse)<59;
     Panel(p.x-6,p.y-6,12,12,ink);Panel(p.x-4,p.y-4,8,8,gold);
     if(near){Panel(p.x-137,p.y-47,274,35,ink);L(p.x-137,p.y-47,274,35,s.Title,17,paper,true);}
    }
    if(!wheel&&clock<until){Panel(210,626,860,62,ink);L(228,626,824,62,note,18,paper,true);}
    if(paused)L(540,112,200,40,"П А У З А",19,gold,true);
    if(wheel)Wheel();else {Dialogue();Strip();}
   }
  }else if(page==3||page==7){
   Panel(352,126,576,468,ink);
   L(390,161,500,65,page==3?"Пауза":"Группа распалась",36,paper,true);
   if(page==3){
    if(B(414,244,452,52,"Вернуться",true))page=2;
    if(B(414,307,452,52,"Настройки")){page=4;back=3;}
    if(B(414,370,452,52,"Журнал отряда"))OpenBook();
    if(!Iron&&B(414,431,452,48,"Сохранить или загрузить"))OpenSaves();
   }else L(406,255,468,140,ending,22,mint,true);
   if(B(414,491,452,52,page==3?"Сохранить и выйти в меню":"В меню")){if(page==3&&!WriteRun(Iron?4:3))return;foreach(var a in team)a.root.gameObject.SetActive(false);foreach(var z in mob)z.root.gameObject.SetActive(false);Menu();}
   if(page==3)L(370,545,540,40,saveMsg,15,red,true);
  }else if(page==5)Diary();else if(page==6)Story();else if(page==8)Decision();
  if(stats)L(14,3,565,32,Mathf.RoundToInt(1/Mathf.Max(avg,.001f))+" FPS    "+(avg*1000).ToString("F1")+" мс    пик за секунду "+(slow*1000).ToString("F1")+" мс",16,gold);
 }
 void MapView(bool large){
  float w=large?480:171,h=w*H/W,x=large?90:1085,y=large?40:23;
  Panel(x-4,y-4,w+8,h+8,ink);GUI.DrawTexture(new Rect(x,y,w,h),map);
  Vector2 P(Vector3 v)=>new Vector2(x+w*(v.x+1)/(2*W),y+h*(1-(v.z+1)/(2*H)));
  void Dot(Vector3 v,int r,Color col){var p=P(v);Panel(p.x-r,p.y-r,2*r,2*r,col);}
  foreach(var a in team)if(!a.dead){Dot(a.pos,3,mint);Dot(a.pos+a.root.forward*(large?5:12),2,paper);}
  if(level>0)Dot(home,5,paper);
  foreach(var z in mob)if(!z.dead&&world.fog[z.cell]==2)Dot(z.pos,2,red);
  if(large)Panel(600,156,615,450,ink);
  int n=0;foreach(var s in world.sites)if(world.fog[s.p]>0){
   Dot(Pos(s.p),3,s.done?dark:gold);
   if(large){n++;var v=P(Pos(s.p));var row=new Rect(612+300*((n-1)/28),160+(n-1)%28*16,298,16);
    bool lit=row.Contains(Mouse)||Vector2.Distance(v,Mouse)<6;
    if(lit){Panel(row.x,row.y,298,23,dark);Panel(v.x-8,v.y-8,16,16,gold);Panel(v.x-4,v.y-4,8,8,ink);}
    L(row.x+4,row.y,293,16,n+"  "+s.Title+(s.done?"  /  осмотрено":""),12,lit?gold:s.done?mint:paper);}
  }
  if(beat.waterAddress>0){
   var door=Pos(beat.waterAddress-1);Dot(door,large?8:4,mint);Dot(door,large?5:2,ink);
   if(large){var pt=P(door);L(pt.x-9,pt.y-9,18,18,"?",13,paper,true);}
  }
  if(large){Panel(600,36,615,121,ink);L(630,48,546,91,db.regions[region].name+"   /   № "+seed+"\n512 × 640 м. Север вверху. Приют у северной дороги.\n"+(beat.waterAddress>0?"?   Адрес со столба • проверьте крыльцо":"Наведите на строку, чтобы найти место на карте."),18,paper);
   if(B(652,615,491,55,"Закрыть карту"))big=false;}
 }
 void Story(){
  Panel(245,145,790,426,ink);int t=encounter.type;
  L(289,180,704,67,encounter.Title,34,gold);
  string[] descriptions={"Окна запотели изнутри. За стеклом детское кресло. Рядом с ним лежит пакет с едой.","На кассе лежат деньги. Полки пусты, но за дверью склада видны коробки.","Кто-то аккуратно рассортировал бинты. На полу рассыпаны стеклянные ампулы.","В кабине осталась сумка механика. На задней двери висит цепь.","","В палатке двое. Они готовы отдать бинты за еду. У входа стоит чужой рюкзак.","На двери записка «Мы ушли к реке». На кухне пахнет сыростью.","На крыше закреплены ящики с инструментами. Рядом с дверью лежит моток провода.","На заднем сиденье два чемодана. Из бокового кармана выглядывает бутылка.","Под дворником клочок бумаги. «Если вы помогли нашим у моста, вызовите нас по рации». Ответ могут услышать и другие."};
  if(t==0)descriptions[0]=new[]{"Окна запотели изнутри. За стеклом детское кресло. Рядом пакет с едой.","На ветровом стекле наклейка туристического клуба. Из бардачка торчит край карты.","На панели мигает красный огонёк. Дверь водителя приоткрыта.","Под дворником табличка «За детьми. Скоро вернусь». На заднем сиденье пакеты."}[carStory];
  L(289,257,700,140,witness.s.name+"\n"+descriptions[t],22,paper);
  if(t==5&&B(815,164,188,42,"Уйти")){page=2;Tell("Отошли от палатки.");return;}
  if(t!=5||food>0){if(B(289,422,697,51,t==9?"Передать сигнал • будет шумно":t==0?"Заглянуть внутрь":t==5?"Отдать паёк":witness.s.job=="Механик"?"Вскрыть тихо • навык механика":"Обыскать всё • будет шумно",true)){Resolve(true);return;}}
  if(B(289,488,697,51,t==9?"Снять доски":t==0?"Пройти мимо":t==5?"Отобрать рюкзак":"Взять только то, что под рукой"))Resolve(false);
 }
}
}
