using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 // Each story has a first disclosure, a choice, an observed milestone and a recollection.
 static readonly string[][] histories={
  new[]{"матери","Мама замолчала на середине слова. Иногда я подношу телефон к уху и додумываю конец.","Попросим передать её имя на берег","Запишем сообщение для неё","Первый сеанс связи","Если она услышит меня, то узнает по тому, как я произношу её имя.","Вчера я наконец вспомнил это слово. Она сказала «домой»."},
  new[]{"ключей","Эти ключи больше ничего не откроют. Но когда я их не слышу, мне кажется, что я опять что-то потерял.","Оставим ключи у нового порога","Сохрани их как память","Построить навес","Под первым столбом я оставил ключ. Теперь мне есть куда вернуться.","Связка всё ещё в кармане. Только я перестал сжимать её во сне."},
  new[]{"сестру","Сестра сказала ждать у воды. Смешно, правда? Река тянется через весь город.","Пойдём к реке вместе","Оставим ей наш маршрут","Подойти к реке","Я не увидел её среди людей. Но теперь знаю, куда возвращаться.","Маршрут на бумаге. Надеюсь, она узнает мои кривые стрелки."},
  new[]{"автобус","Иногда я пересчитываю тех, кто не влез в автобус. Каждый раз выходит другое число.","Прочитаем список вдвоём","Дай себе передышку","Отдохнуть под навесом","Вдвоём читать имена оказалось легче. Я перестал сбиваться.","Впервые я проспал целую смену без этого автобуса."},
  new[]{"блокнот","В блокноте одни погибшие. Вдруг я однажды забуду, что было хорошего?","Запишем и наши имена","Начнём с хорошей истории","Пережить закат вместе","Я оставил после каждого имени целую страницу. Пусть будет куда писать.","На первой странице теперь смешная история о нас. Остальные подождут."},
  new[]{"собаку","Перед отъездом я отвязал собаку. Она побежала за машиной. Я до сих пор вижу её в зеркале.","Будем смотреть по сторонам","Расскажи, как её звали","Пройти 90 м после беседы","На каждом повороте я ждал знакомый лай. Спасибо, что смотрел вместе со мной.","Её звали Плюшка. Странно, что мне так тяжело было произнести это вслух."},
  new[]{"моста","Хочу проверить, осталось ли хоть что-то от деревянного моста. Дед вырезал наши инициалы на перилах.","Дойдём до переправы","Нарисуем старый мост по памяти","Выйти на мост","Теперь там бетон. Но пару минут мне казалось, что под ногами доски.","На рисунке не хватает одной буквы. Оставлю её для тебя."}
 };
 int Origin(Unit a){for(int i=0;i<6;i++)if(a.s.past.Contains(histories[i][0]))return i;return 6;}
 void MemoryStep(Unit a,float dt){
  var m=a.mind;
  if(m.choice==0||m.resolved)return;
  if(a.Moving)m.walked+=dt*a.s.Speed*m.Pace*(a.quiet?.58f:1);
  int k=Origin(a);
  var friend=team[m.listener];
  bool near=Near(a,friend,7);
  bool ok=m.choice==2?clock-m.disclosed>=75&&near:
   k==0?settlement.signal>0:k==1?level>0&&AtCamp(a):
   k==2?Mathf.Abs(a.cell/District.W-world.river)<10&&near:
   k==3?AtCamp(a)&&m.task==TaskKind.Rest&&near:
   k==4?daylight<.3f&&near:k==5?m.walked>=90&&near:world.land[a.cell]==3;
  if(friend.dead){m.resolved=true;m.Log("Разговор так и остался между нами. "+First(friend)+" больше нет.");return;}
  if(!ok||Risk(a)||clock-m.disclosed<10)return;
  m.resolved=true;m.Bond(m.listener,12);friend.mind.Bond(m.id,8);
  m.stress=Heart.Limit(m.stress-18);a.s.spirit=Heart.Cap(a.s.spirit+8);
  var text=histories[k][3+m.choice];
  m.Log(text);friend.mind.Log(First(a)+" • "+text);
  if(speaking==null||speaking.mind.speechEnd<clock)Say(a,text);
  else journal.Insert(0,First(a)+" • "+text);
 }
 void Disclosure(){
  var a=active;var m=a.mind;var h=histories[Origin(a)];
  Panel(196,115,888,488,ink);
  GUI.DrawTexture(new Rect(237,150,84,84),Portrait(a.s));
  L(346,150,605,66,a.s.name+"    /    Личное",26,gold);
  L(237,245,794,105,m.resolved?m.memory.Find(x=>x==h[4]||x==h[5])??"Этот разговор останется в памяти.":h[1],22,paper);
  if(m.choice==0&&peer>=0){
   var b=team[peer];
   L(237,342,780,50,First(b)+" может ответить",17,mint);
   for(int i=1;i<=2;i++)if(B(237,335+i*53,797,46,h[i])){
    m.choice=i;m.listener=peer;m.disclosed=clock;m.Log(h[1]);b.mind.Log(First(a)+" • "+h[1]);
    m.Bond(peer,4);BreakOff(a);BreakOff(b);Face(a,b.pos);Face(b,a.pos);
    m.Begin(TaskKind.Talk,clock,9,peer);b.mind.Begin(TaskKind.Listen,clock,9.1f,m.id);
    Say(a,h[1]);m.answer=h[i];m.replyAt=clock+4;chatAfter=clock+32;
    page=2;follow=true;return;
   }
  }else if(m.choice!=0)L(237,359,795,106,m.resolved?"Эта история завершена.":"Собеседник • "+First(team[m.listener])+"\n"+(m.choice==2?"Снова встретиться через 75 с":h[3]),19,mint);
  if(B(237,526,797,45,"К личному делу"))page=11;
 }
}
}
