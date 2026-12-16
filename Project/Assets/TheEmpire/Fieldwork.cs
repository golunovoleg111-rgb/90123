using UnityEngine;
using static TheEmpire.District;
namespace TheEmpire {
public sealed partial class Road {
 static readonly string[] resources={"Еда","Вода","Медикаменты","Детали","Доски"};
 static readonly string[] crafts={"Медицина","Лесное дело","Переноска","Кулинария","Ремонт","Обучение"};
 static readonly string[] steps={"Валит дерево","Снимает ветви","Делит ствол","Вкапывает столб"};
 void Fell(int q){if(wood.TryGetValue(q,out var tree)){tree.gameObject.SetActive(false);world.wall[q]=false;}}
 void Trample(int q){int i=beat.farms.IndexOf(q);if(i<0)return;beat.farms.RemoveAt(i);beat.ripe.RemoveAt(i);Destroy(plots101[q].gameObject);plots101.Remove(q);}
 void Plant(int q,bool farm){
  var b=new Batch();if(farm){
   b.Box(Vector3.zero,1.56f,.09f,1.5f,0x523c2c);
   for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++)b.Box(new Vector3(i*.29f,.08f,j*.28f),.13f,.19f,.11f,0x6a8541);
  }else{b.Box(Vector3.zero,.27f,1.48f,.27f,0x6c4830);world.wall[q]=true;}
  var mesh=b.Finish();owned.Add(mesh);plots101[q]=Draw(mesh,scene,Pos(q));
 }
 void Cut(Unit a,float dt){
  var p=a.s.profile;int q=p.tree;
  if(a.Moving||a.foe!=null||Risk(a)||(Pos(q)-a.pos).sqrMagnitude>16)return;
  Face(a,Pos(q));p.progress+=dt*(1+.07f*p.skills[1]);
  if(p.progress<8)return;
  if(p.stage==3&&(Occupied(Pos(q),1.6f)||beat.farms.Contains(q)))return;
  p.progress=0;
  if(p.stage==0){Fell(q);beat.trees.Add(q);}
  if(p.stage==3){
   Plant(q,false);beat.posts.Add(q);p.tree=-1;p.stage=0;Tell(First(a)+" устанавливает один столб.");return;
  }
  p.stage++;Tell(First(a)+" • "+steps[p.stage]);
 }
 void OpenPersonal(int i){pane=i;page=13;info="";recipient=team.FindIndex(b=>Near(active,b,3));}
 void Belongings(){
  var a=active;var m=a.mind;var p=a.s.profile;
  Panel(303,55,674,610,ink);GUI.DrawTexture(new Rect(335,77,64,64),Portrait(a.s));
  L(421,73,494,40,a.s.name,24,paper);L(421,111,492,26,a.s.job+"   /   "+StateOf(a),16,mint);
  string[] names={"Рюкзак","Мысли","Навыки","Работы"};
  for(int j=0;j<4;j++)if(B(334+154*j,159,148,42,names[j],j==pane)){pane=j;info="";}
  if(pane==0){
   if(recipient>=0&&B(335,218,602,38,"Передать  /  "+team[recipient].s.name+"   ›")){
    for(int j=1;j<=team.Count;j++){int n=(recipient+j)%team.Count;if(Near(a,team[n],3)){recipient=n;break;}}
   }
   if(recipient<0)L(335,218,602,38,"Для передачи вещей подойдите к товарищу на 3 м.",17,mint);
   for(int k=0;k<5;k++){
    int y=267+k*45;L(337,y,248,38,resources[k]+"   ×   "+p.pack[k],19,paper);
    if(p.pack[k]>0&&recipient>=0&&B(792,y,144,36,"Передать")){
     var b=team[recipient];if(Near(a,b,3)&&p.Give(b.s.profile,k)){b.mind.AidFrom(m.id,clock,k,k==0?b.mind.hunger:b.mind.thirst,First(a));info=resources[k]+" → "+First(b);}
    }
    if(p.pack[k]>0&&k<3&&B(600,y,177,36,k==0?"Съесть":k==1?"Выпить":"Помощь")){
     if(k==0&&m.hunger>0){food--;m.hunger=Heart.Limit(m.hunger-45);}
     if(k==1&&m.thirst>0){water--;m.thirst=Heart.Limit(m.thirst-50);}
     if(k==2&&(a.injury>0||p.sick>clock)){med--;a.injury=Mathf.Max(0,a.injury-1);p.sick=0;}
    }
   }
   L(337,495,610,36,p.armed?(p.ready?"Оружие в руках":"Оружие в рюкзаке"):"Без оружия",16,mint);
  }else if(pane==1){
   L(337,215,600,62,Concern(a),21,gold);
   string[] needs={"Голод","Жажда","Усталость","Напряжение","Одиночество","Дух"};
   float[] vals={m.hunger,m.thirst,m.tired,m.stress,m.lonely,a.s.spirit};
   for(int j=0;j<6;j++){
    int y=286+35*j;L(337,y,208,29,needs[j],17,paper);Panel(563,y+10,320,7,dark);Panel(563,y+10,3.2f*Heart.Limit(vals[j]),7,j==5?mint:gold);
    L(892,y,57,29,Mathf.RoundToInt(vals[j]).ToString(),16,paper);
   }
   if(B(337,508,289,38,"Поговорить"))OpenExtra(11);
   if(B(644,508,292,38,"Воспоминания"))OpenBook();
  }else if(pane==2){
   L(337,221,600,53,a.s.trait+"  /  "+a.s.flaw+"  /  "+a.s.belief,18,mint);
   for(int j=0;j<6;j++){L(337,278+j*41,229,35,crafts[j],18,paper);for(int k=0;k<8;k++)Panel(582+k*43,287+j*41,38,12,k<p.skills[j]?gold:dark);}
  }else if(pane==3){
   int q=a.cell;
   if(B(337,223,598,45,p.tree<0?"Дерево → один столб":steps[p.stage]+"   /   отменить")){
    if(p.tree>=0){p.tree=-1;p.stage=0;p.progress=0;}
    else{
     foreach(var t in wood)if(t.Value.gameObject.activeSelf&&(Pos(t.Key)-a.pos).sqrMagnitude<=16&&!team.Exists(b=>!b.dead&&b.s.profile.tree==t.Key)){p.tree=t.Key;break;}
     if(p.tree<0)info="Подойдите к свободному дереву на 4 м.";else{a.Stop();BreakOff(a);page=2;}
    }
   }
   if(B(337,278,598,45,"Грядка   /   1 еда и 1 вода")){
    if(world.land[q]!=0||world.wall[q]||team.Exists(u=>!u.dead&&u.s.profile.tree==q)||beat.farms.Contains(q)||food<1||water<1)info="Нужны свободная земля, еда и вода.";
    else{food--;water--;Plant(q,true);beat.farms.Add(q);beat.ripe.Add(clock+Cycle);info="Урожай можно собрать через сутки.";}
   }
   if(B(337,333,598,45,"Собрать урожай")){
    if(!beat.farms.Contains(q)||clock<beat.ripe[beat.farms.IndexOf(q)])info="Встаньте у созревшей грядки.";
    else{food+=4;Trample(q);info="В рюкзаке ещё четыре порции.";}
   }
   if(B(337,388,598,45,"Ночлег у дома или в машине")){
    if(a.Moving||a.foe!=null||Risk(a)||!world.plots.Exists(t=>t.type!=4&&Dist(q,t.p)<=16))info="Нужно безопасное место у здания или машины.";
    else{BreakOff(a);m.Begin(TaskKind.Rest,clock,60);page=2;}
   }
   if(B(337,443,598,45,"Строительство и смены"))OpenExtra(10);
   if(B(337,495,185,40,a.quiet?"Обычный шаг":"Тихий шаг"))a.quiet=!a.quiet;
   if(B(534,495,185,40,Stance(a)))a.stance=(a.stance+1)%3;
   if(B(731,495,204,40,"Стоп")){a.Stop();BreakOff(a);page=2;}
  }else{
   L(337,240,600,122,a.s.name+" уйдёт со всеми вещами. "+(Living()==1?"Это последний человек. Партия закончится.":"Вернуть решение нельзя."),23,paper);
   if(B(337,415,598,51,"Подтвердить уход")){Depart(a,true);return;}
  }
  L(337,547,610,43,info,16,gold);
  if(B(337,594,290,43,"Закрыть"))page=2;
  if(B(644,594,292,43,"Журнал"))OpenBook();
 }
}
}
