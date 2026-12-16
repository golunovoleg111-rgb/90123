using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 string[] labels={"Разрешение","Экран","Масштаб рендера","Ограничение FPS","Сглаживание","Тени","Цвет и виньетка","Симуляция • диаметр","Дальность камеры","Скорость камеры","Поле зрения","Громкость"};
 string[][] vals={
 new[]{"1280 × 720","1600 × 900","1920 × 1080"},new[]{"Окно","Без рамки"},new[]{"70%","80%","90%","100%"},new[]{"30","45","60","90"},
 new[]{"Нет","MSAA 2×","MSAA 4×","FXAA + эффекты"},new[]{"Нет","Ближние","Дальние"},new[]{"Выкл.","Вкл."},new[]{"250 м","500 м","750 м"},new[]{"85 м","135 м","195 м"},new[]{"Медленно","Обычно","Быстро"},new[]{"42°","52°","62°"},new[]{"Выкл.","25%","50%","75%","100%"}};
 int[] options={1,0,2,1,1,1,1,1,1,1,1,2};
 string[] actions={"Вперёд","Назад","Влево","Вправо","Поворот влево","Поворот вправо","Пауза","Выбрать всех","К отряду • север","Мини-карта","Большая карта","Замеры FPS","Журнал","Персонаж 1","Персонаж 2","Персонаж 3","Персонаж 4","Персонаж 5"};
 KeyCode[] keys={KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.Q,KeyCode.E,KeyCode.Space,KeyCode.G,KeyCode.F,KeyCode.M,KeyCode.Tab,KeyCode.F3,KeyCode.J,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5};
 KeyCode[] defaults;
 bool Down(int i)=>Input.GetKeyDown(keys[i]);
 int Axis(int a,int b)=>(Input.GetKey(keys[a])?1:0)-(Input.GetKey(keys[b])?1:0);
 void Settings(){
  speechMode=Mathf.Clamp(PlayerPrefs.GetInt("teSpeechMode",0),0,2);
  defaults=(KeyCode[])keys.Clone();
  for(int i=0;i<keys.Length;i++)keys[i]=(KeyCode)PlayerPrefs.GetInt("te2key"+i,(int)keys[i]);
  for(int j=0;j<keys.Length;j++)if(keys[j]==KeyCode.F6||keys[j]==KeyCode.F7||keys[j]==KeyCode.F8){keys=(KeyCode[])defaults.Clone();break;}
  for(int i=0;i<options.Length;i++)options[i]=Mathf.Clamp(PlayerPrefs.GetInt("te2v"+i,options[i]),0,vals[i].Length-1);
  Apply();
 }
 void Apply(){
  PlayerPrefs.SetInt("teSpeechMode",speechMode);
  for(int i=0;i<keys.Length;i++)PlayerPrefs.SetInt("te2key"+i,(int)keys[i]);
  for(int i=0;i<options.Length;i++)PlayerPrefs.SetInt("te2v"+i,options[i]);PlayerPrefs.Save();
  int w=1280+320*options[0];
  if(!Application.isEditor)Screen.SetResolution(w,w*9/16,options[1]==0?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow);
  QualitySettings.vSyncCount=0;Application.targetFrameRate=int.Parse(vals[3][options[3]]);
  cam.fieldOfView=42+10*options[10];cam.farClipPlane=new[]{85,135,195}[options[8]];sound.volume=options[11]*.2f;
  if(nature)nature.volume=sound.volume*.7f;
  sun.shadows=options[5]==0?LightShadows.None:LightShadows.Hard;sun.shadowStrength=.78f;
  RenderOptions();
 }
 void OptionsPanel(){
  Panel(100,33,1080,655,ink);
  if(B(138,58,310,47,"Изображение и звук",tab==0))tab=0;
  if(B(462,58,300,47,"Управление",tab==1))tab=1;
  if(tab==0){
   for(int i=0;i<options.Length;i++){
    int x=138+i/6*515,y=136+i%6*62;
    L(x,y,245,48,labels[i],18,paper);
    if(B(x+245,y,230,48,vals[i][options[i]]+"   ›"))options[i]=(options[i]+1)%vals[i].Length;
   }
   if(B(888,527,252,42,"Речь · "+speechModes[speechMode]+"  ›"))speechMode=(speechMode+1)%3;
   L(138,571,997,36,"Фоновые реплики можно перечитать в журнале отряда во вкладке «Разговоры».",16,mint);
   if(B(138,527,236,42,"Экономный"))options=new[]{0,0,1,0,0,0,0,0,0,1,1,2};
   if(B(388,527,236,42,"Сбалансированный"))options=new[]{1,0,2,1,1,1,1,1,1,1,1,2};
   if(B(638,527,236,42,"Детальный"))options=new[]{2,1,3,2,2,2,1,2,2,1,1,2};
  }else{
   var e=Event.current;
   if(bind>=0&&e.type==EventType.KeyDown&&e.keyCode!=KeyCode.None){
    if(e.keyCode!=KeyCode.F6&&e.keyCode!=KeyCode.F7&&e.keyCode!=KeyCode.F8&&e.keyCode!=KeyCode.F5&&e.keyCode!=KeyCode.F9&&e.keyCode!=KeyCode.Escape){int j=System.Array.IndexOf(keys,e.keyCode);if(j>=0)keys[j]=keys[bind];keys[bind]=e.keyCode;}
    bind=-1;e.Use();
   }
   for(int i=0;i<keys.Length;i++){int x=138+i/9*515,y=120+i%9*47;L(x,y,240,41,actions[i],18,paper);
    if(B(x+243,y,224,40,bind==i?"Нажмите клавишу":keys[i].ToString(),bind==i))bind=i;}
   L(138,543,980,60,"ЛКМ — рамка. Shift — добавить. ПКМ — приказ. Край экрана или Shift + зажатое колесо — сдвиг. Колесо — зум, зажать — вращение. F5 / F9 — записи.",16,mint);
   if(B(475,615,245,44,"Исходные клавиши")){keys=(KeyCode[])defaults.Clone();bind=-1;}
  }
  if(B(138,615,240,44,"Назад")){bind=-1;Reload();page=back;}
  if(B(868,615,272,44,"Применить",true)){bind=-1;Apply();page=back;}
 }
 void Reload(){
  speechMode=Mathf.Clamp(PlayerPrefs.GetInt("teSpeechMode",0),0,2);
  for(int i=0;i<keys.Length;i++)keys[i]=(KeyCode)PlayerPrefs.GetInt("te2key"+i,(int)keys[i]);
  for(int j=0;j<keys.Length;j++)if(keys[j]==KeyCode.F6||keys[j]==KeyCode.F7||keys[j]==KeyCode.F8){keys=(KeyCode[])defaults.Clone();break;}
  for(int i=0;i<options.Length;i++)options[i]=PlayerPrefs.GetInt("te2v"+i,options[i]);
 }
}
}
