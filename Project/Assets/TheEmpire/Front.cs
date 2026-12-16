using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 Texture2D valley;Texture2D[] glyphs=new Texture2D[5];
 Unit preview;float opening,angle=164,refresh;bool edit,dirty,closeUp;
 int pane,recipient;
 static readonly int[] complexion={0xf1c6a4,0xe3ab80,0xc08661,0x966049,0x784736,0x59362a},tints={0x261913,0x482f23,0x653422,0xa66034,0xc49b69,0x97918a};
 void Intro(){
  valley=Resources.Load<Texture2D>("Valley");for(int i=0;i<5;i++)glyphs[i]=Resources.Load<Texture2D>("Wheel"+i);
  opening=Time.unscaledTime;page=14;
 }
 bool FrontGUI(){
  if(page==15){Visitors();return true;}
  if(page==13){Belongings();return true;}
  if(page!=0&&page!=14)return false;
  float t=Time.unscaledTime-opening;
  if(valley)GUI.DrawTexture(new Rect(0,0,1280,720),valley,ScaleMode.ScaleAndCrop);
  if(page==0)return false;
  Panel(0,0,1280,720,new Color(.02f,.04f,.04f,Mathf.Clamp01(1-t*.21f)));
  L(0,273,1280,102,"THE EMPIRE",96,paper,true,true);
  Panel(540,390,200*Mathf.Clamp01(t/4),2,gold);
  L(0,410,1280,32,"THE LAST CHANCE TO SURVIVE",24,paper,true,true);return true;
 }
 bool FrontInput(){
  if(page==14){if(Input.anyKeyDown||Time.unscaledTime-opening>4)page=0;return true;}
  if(page==15)return true;
  if(page==13){if(Input.GetKeyDown(KeyCode.Escape))page=2;return true;}
  if(page==1){
   if(Input.GetMouseButton(1))angle+=Input.GetAxisRaw("Mouse X")*5;
   if(dirty&&Time.unscaledTime>refresh){ClearPreview();dirty=false;refresh=Time.unscaledTime+.15f;
    foreach(var pic in faces.Values)Destroy(pic);faces.Clear();
    scene.gameObject.SetActive(false);preview=new Unit{s=roster[slot],root=new GameObject("Studio").transform};Dress(preview);
    cam.transform.SetPositionAndRotation(new Vector3(0,100,0),Quaternion.identity);cam.backgroundColor=C(0x263230);}
   if(preview!=null){
    float z=(closeUp?.38f:1.32f)/Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f);
    preview.root.SetPositionAndRotation(new Vector3(-.21f*z*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f),100-(closeUp?1.66f:.91f)*preview.root.localScale.y,z),Quaternion.Euler(0,angle,0));
    rigs[preview].chest.localRotation=Quaternion.Euler(Mathf.Sin(Time.unscaledTime*2)*1.1f,0,0);
   }
  }
  if(page==2&&!big&&!wheel&&!eyes&&PulseVisible()&&PulseRect().Contains(Mouse)&&Input.GetMouseButtonDown(0)){
   selected=beat.who;mask=0;drag=false;OpenPersonal(1);beat.who=-1;return true;}
  return false;
 }
 void ClearPreview(){
  if(preview==null)return;
  var g=rigs[preview];foreach(var list in new[]{g.hi,g.lo})foreach(var mesh in list){owned.Remove(mesh);Destroy(mesh);}
  rigs.Remove(preview);Destroy(preview.root.gameObject);preview=null;scene.gameObject.SetActive(true);
 }
 void FrontMenu(){
  Panel(0,0,476,720,new Color(.025f,.055f,.056f,.89f));Panel(60,92,54,3,gold);
  L(58,110,400,98,"THE EMPIRE",86,paper,false,true);
  L(61,205,380,34,"THE LAST CHANCE TO SURVIVE",27,gold,false,true);
  if(B(61,324,345,54,"Новая песочница",true)){count=1;slot=0;edit=closeUp=false;Roll();dirty=true;page=1;}
  if(B(61,390,345,50,"Продолжить из записи"))OpenSaves();
  if(B(61,452,345,50,"Настройки")){back=0;page=4;}
  if(B(61,514,345,50,"Выйти"))Application.Quit();
  L(61,637,375,38,"ПЕРВЫЕ НЕДЕЛИ     /     1.0.1   DEV",14,mint);
 }
 readonly string[] fields={"Лицо","Нос","Глаза","Уши","Рот","Скулы","Рост","Вес","Мускулатура","Борода"};
 void Roster(){
  var s=roster[slot];var p=s.profile;int max=Identity.Limit(diff);
  Panel(0,0,208,720,ink);Panel(918,0,362,720,ink);
  L(20,19,165,47,"Группа   "+count+" / "+max,22,gold);
  for(int j=0;j<count;j++){
   var y=78+j*92;
   if(B(14,y,180,79,"          "+roster[j].name.Split(' ')[0],j==slot)){slot=j;dirty=true;return;}
   GUI.DrawTexture(new Rect(21,y+12,55,55),Portrait(roster[j]));
  }
  if(count<max&&B(14,78+92*count,180,56,"+")){slot=count++;dirty=true;return;}
  if(B(14,650,180,46,"Назад")){ClearPreview();page=0;return;}
  if(GUI.Button(new Rect(295,48,490,532),GUIContent.none,GUIStyle.none)){edit=true;closeUp=!closeUp;}
  L(212,572,700,34,"ЛКМ  •  лицо / фигура       ПКМ  •  поворот",16,paper,true);
  if(B(307,624,242,46,edit?"Биография":"Внешность")){edit=!edit;closeUp=edit;}
  if(B(562,624,235,46,"Другой человек")){Reroll(slot);return;}
  L(943,20,314,36,edit?"ВНЕШНОСТЬ":"ЛИЧНОЕ ДЕЛО",16,gold);
  s.name=GUI.TextField(new Rect(943,65,310,32),s.name,28);
  if(edit){
   if(B(943,110,150,35,p.female?"Женщина":"Мужчина")){p.female=!p.female;dirty=true;}
   if(B(1100,110,153,35,"Кожа   "+(p.skin+1))){p.skin=(p.skin+1)%6;dirty=true;}
   if(B(943,153,150,35,"Волосы   "+(p.cut+1))){p.cut=(p.cut+1)%3;dirty=true;}
   if(B(1100,153,153,35,"Цвет   "+(p.hair+1))){p.hair=(p.hair+1)%6;dirty=true;}
   for(int i=0;i<10;i++){
    int y=201+38*i;L(943,y,130,32,i==9&&p.female?"Макияж":fields[i],16,paper);
    float v=GUI.HorizontalSlider(new Rect(1075,y+9,176,20),p.shape[i],0,1);
    if(v!=p.shape[i]){p.shape[i]=v;dirty=true;closeUp=i<6||i==9;}
   }
  }else{
   if(B(943,112,310,40,db.difficulty[diff].name+"  /  "+max+" чел.  ›")){diff=(diff+1)%3;count=Mathf.Min(count,Identity.Limit(diff));slot=Mathf.Min(count-1,slot);dirty=true;return;}
   if(B(943,161,310,40,db.regions[region].name+"  ›"))region=(region+1)%db.regions.Length;
   if(B(943,217,310,40,s.job+"  ›")){p.background=(p.background+1)%6;p.Set(s);dirty=true;}
   if(B(943,267,310,40,s.trait+"  ›")){p.trait=(p.trait+1)%4;p.Set(s);dirty=true;}
   if(B(943,317,310,40,s.belief+"  ›"))s.belief=s.belief=="Любой ценой"?"Свои важнее":s.belief=="Свои важнее"?"Помогать каждому":"Любой ценой";
   if(B(943,369,310,76,s.past+"  ›")){p.story=(p.story+1)%Identity.stories.Length;p.Set(s);dirty=true;}
   L(943,455,311,86,"Возраст  "+s.age+"   /   "+s.flaw+"\nПрофильный навык  "+s.skill+"\nОдежда подобрана по биографии",17,mint);
   if(B(943,547,310,40,"Район № "+seed+"   ›"))seed=rng.Next(10000,999999);
  }
  if(Iron&&oldIron){L(943,600,310,84,"Есть запись «Одна жизнь». Сначала загрузите её из меню.",17,gold);return;}
  bool ready=count==max;for(int j=0;j<count;j++)ready&=!string.IsNullOrWhiteSpace(roster[j].name);
  if(B(943,624,310,46,ready?"Начать выживание":count<max?"Добавьте ещё "+(max-count):"Заполните имена",ready)&&ready){ClearPreview();Begin();}
 }
}
}
