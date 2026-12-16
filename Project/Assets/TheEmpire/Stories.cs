using UnityEngine;
using System.Collections.Generic;
namespace TheEmpire {
public sealed partial class Road {
 Narrator teller;
 class Echo { public float due; public int kind; public Unit who; }
 readonly List<Echo> later=new List<Echo>();
 Unit lead,other;int tale;string caption,sceneText,yes,no;
 void EchoAfter(int id,Unit a){later.Add(new Echo{due=clock+35+dice.Next(36),kind=id,who=a});}
 void Loud(Unit a){noise=a.pos;noiseTime=clock+14;Cue(chime,.6f);}
 void Direct(){
  if(page!=2||siege||clock<postBattle||!Available())return;
  foreach(var u in team)if(!u.dead&&(u.hitUntil>clock||u.foe!=null||mob.Exists(z=>!z.dead&&(z.pos-u.pos).sqrMagnitude<100)))return;
  if(team.Exists(u=>!u.dead&&(u.mind.partner>=0||u.mind.speechEnd+5>clock)))return;
  if(beat.waterAddress>0){
   var finder=team.Find(u=>!u.dead&&world.AtAddress(u.cell,beat.waterAddress));
   if(finder!=null){
    beat.waterAddress=0;finder.s.profile.pack[1]+=3;
    string note=First(finder)+" находит у двери три бутылки воды. Стрелка на столбе не обманула.";
    finder.mind.Log(note);Tell(note);LockEvent(10);return;
   }
  }
  for(int j=0;j<later.Count;j++)if(later[j].due<=clock){
   var e=later[j];later.RemoveAt(j);var a=e.who.dead?active:e.who;
   string text;
   switch(e.kind){
    case 0:rep++;med++;text="На частоте 91.4 благодарят за воду. Нам передали перевязочный набор.";break;
    case 1:if(dice.Next(3)==0){food+=2;text="В ответ на сигнал незнакомцы принесли две банки фасоли.";}else{Loud(a);text="На наш сигнал ответили гудком совсем рядом. Заражённые меняют направление.";}break;
    case 2:a.mind.stress=Heart.Limit(a.mind.stress-12);a.s.spirit=Heart.Cap(a.s.spirit+5);text=First(a)+" наконец засыпает без кошмаров. Сказались те несколько минут разговора.";break;
    case 3:beat.waterAddress=world.WaterAddress(a.cell)+1;text="На карте отмечен адрес со столба.";break;
    case 4:rep--;text="По радио теперь предупреждают о нашей группе. Люди запомнили украденный рюкзак.";break;
    default:parts++;text="Приёмник снова ловит соседей. Запасную деталь получилось сберечь.";break;
   }
   LockEvent(8);a.mind.Log(text);Tell(text);teller.next=Mathf.Max(teller.next,clock+13);return;
  }
  if(clock<teller.next||clock<teller.quiet||!team.Exists(u=>!u.dead&&u.Moving&&!u.mind.errand))return;
  teller.next=clock+6;
  var candidates=team.FindAll(u=>!u.dead&&u.Moving&&!u.mind.errand);
  if(candidates.Count==0)return;
  Unit a1=candidates[dice.Next(candidates.Count)];
  foreach(var u in candidates)if(u.mind.stress>a1.mind.stress+22||u.injury>a1.injury)a1=u;
  lead=a1;other=null;
  foreach(var u in team)if(Near(lead,u,8)&&(other==null||lead.mind.trust[u.mind.id]<lead.mind.trust[other.mind.id]))other=u;
  bool duo=other!=null,walking=lead.Moving,night=daylight<.4f,baseHere=AtCamp(lead);
  var m=lead.mind;
  int[] weights={
   walking&&water>0?6:0,night&&baseHere?6:0,duo&&m.stress>35?10:0,walking&&world.SeePole(lead.cell)&&world.WaterAddress(lead.cell)>=0?7:0,
   duo&&food>0&&food<=Living()?8:0,night?7:0,lead.injury>0&&med>0?12:0,m.griefEnd>clock?16:0,
   baseHere&&parts>0?8:0,duo&&m.trust[other.mind.id]<0?11:0,
   baseHere?3:0,duo&&baseHere?4:0,world.land[lead.cell]==3?18:0,lead.kills>0?6:0,
   baseHere&&timber>0?5:0,duo&&m.trust[other.mind.id]>=12?7:0,
   walking&&world.land[lead.cell]==0&&lead.s.job=="Лесник"?7:0,night&&baseHere&&duo?10:0
  };
  for(int i=0;i<weights.Length;i++)if(i!=3&&i!=12)weights[i]=0;
  tale=teller.Choose(weights,dice);if(tale<0)return;
  string who=First(lead),friend=duo?First(other):"";
  void Offer(string title,string body,string l,string r){caption=title;sceneText=body;yes=l;no=r;}
  switch(tale){
   case 0:Offer("Пустая фляга","Впереди появляется женщина в форме почтальона. Просит глоток воды. На ремне у неё рация, и кто-то по ту сторону повторяет её имя.","Отдать бутылку","Не останавливаться");break;
   case 1:Offer("Не гасите свет","Из темноты под навесом виден только край дороги. "+who+" предлагает обозначить лагерь для тех, кто отстал. На звук могут прийти и другие.","Подать сигнал","Соблюдать тишину");break;
   case 2:Offer("Я всё ещё там",who+" в третий раз проверяет один карман. "+friend+" наконец откладывает вещи и спрашивает, что случилось. "+(m.subject==""?m.souvenir:m.subject),"Дать им поговорить","Оставить в покое");break;
   case 3:Offer("Стрелка мелом","На столбе у обочины — знак эвакуации. Рядом другая рука вывела номер дома и слово «питьевая». Чернила свежие.","Запомнить адрес","Стереть подсказку");break;
   case 4:Offer("Кому достанется ужин",friend+" предлагает в следующий раз делить еду поровну. "+who+" хочет отдать первую порцию тому, кто сегодня пойдёт впереди.","Разделить остатки","Поддержать разведчика");break;
   case 5:Offer("В темноте","Где-то вдали скулит собака. На мгновение становится тихо, потом цепь снова бьёт по железу. "+(lead.s.past.Contains("собаку")?m.souvenir:"Похоже, хозяева не вернулись."),"Позвать собаку","Не выдавать себя");break;
   case 6:Offer("Пятно на рукаве",who+" прячет руку за спину. На манжете проступает тёмное пятно. В рюкзаке ещё есть перевязочный набор.","Потратить набор","Приберечь для других");break;
   case 7:Offer("Лишняя кружка",who+" по привычке ставит на землю лишнюю кружку. Раньше ею пользовался другой человек. На боку ещё видно имя — "+m.loss+".","Вспомнить вместе","Убрать кружку");break;
   case 8:Offer("Помехи","Старая рация под навесом трещит при каждом движении. Между щелчками слышно название реки. Можно пустить на неё одну деталь.","Починить рацию","Разобрать корпус");break;
   case 9:Offer("Рюкзак между нами",friend+" отказывается оставить вещи рядом с "+lead.s.name+". Впервые за этот путь кто-то собирается ночевать отдельно.","Поговорить о недоверии","Дать им пространство");break;
   case 10:Offer("Пять минут тишины",m.souvenir+"\n\n"+who+" достаёт из кармана старую вещь. Впервые за весь день никто не торопит.","Выделить время на отдых","Взять улицу под наблюдение");break;
   case 11:Offer("На обороте карты",friend+" рисует на обороте карты дом. «Если выберемся, вот тут будет сад». "+who+" придвигается поближе.","Дорисовать дом вместе","Обсудить путь до приюта");break;
   case 12:Offer("Под мостом","Под настилом застряла сумка. Пряжка царапает опору. Внутри может быть что-то полезное, но придётся пошуметь.","Достать сумку","Идти дальше");break;
   case 13:Offer("После первого раза",who+" трет ладони о куртку. «У него в кармане был проездной. Такой же, как у меня».","Сохранить имя в блокноте","Заставить себя забыть");break;
   case 14:Offer("Ветер под навесом","Ветер приподнял край навеса. Один из ящиков промок. Осталась сухая доска, но она пригодилась бы для стенки.","Пустить доску на настил","Оставить для ремонта");break;
   case 15:Offer("Условный знак",friend+" и "+who+" уже понимают друг друга без слов. Осталось решить, чему посвятить передышку.","Поделиться опытом","Вместе отдохнуть");break;
   case 16:Offer("Под ногами","В траве видны знакомые листья. Раньше "+who+" показывал эти листья туристам. Рядом видны свежие следы.","Собрать съедобное","Запомнить следы");break;
   default:Offer("Два силуэта у огня",who+" засыпает на посту. "+friend+" молча протягивает ладонь за фонарём.","Сменить часового","Пусть дежурят вместе");break;
  }
  page=8;
 }
 void Decide(bool left){
  var a=lead;carrier=a;var m=a.mind;var b=other;string result="";
  void Link(int n){if(b!=null){m.Bond(b.mind.id,n);b.mind.Bond(m.id,n);}}
  void Lift(int n){a.s.spirit=Heart.Cap(a.s.spirit+n);m.stress=Heart.Limit(m.stress-n);}
  switch(tale){
   case 0:if(left){water--;EchoAfter(0,a);result="Оставили воду. Женщина спросила нашу частоту.";}else result="Фляга осталась пустой.";WitnessChoiceForStory(a,left);break;
   case 1:case 5:if(left){Loud(a);EchoAfter(1,a);result="Звук разошёлся по улице.";}else{m.stress=Heart.Limit(m.stress+3);result="Остались в тишине.";}break;
   case 2:case 7:case 13:if(left){EchoAfter(2,a);Link(7);Lift(3);result="Теперь об этом можно говорить.";}else{Lift(a.s.belief=="Любой ценой"?2:-4);result="Разговор оборвался.";}break;
   case 3:if(left){beat.waterAddress=world.WaterAddress(a.cell)+1;result="Адрес отмечен на карте. Проверьте крыльцо.";}else{rep--;result="Указатель стёрт. Репутация −1.";}break;
   case 4:if(left){Link(5);if(food>0){food--;m.hunger=Heart.Limit(m.hunger-23);b.mind.hunger=Heart.Limit(b.mind.hunger-23);}result="Договорились делить поровну.";}else{Link(-6);if(food>0){food--;m.hunger=Heart.Limit(m.hunger-46);}result="Разведчику дали приоритет. Доверие пошатнулось.";}break;
   case 6:if(left){med--;a.injury--;Lift(4);result="Набор израсходован. Ранений −1.";}else{Lift(-5);result="Рана осталась. Дух −5.";}break;
   case 8:if(left){parts--;EchoAfter(5,a);result="В эфире снова слышны голоса.";}else{parts++;result="Сохранена деталь.";}break;
   case 9:case 11:Link(left?9:2);Lift(left?4:1);if(!left)b.mind.tired=Heart.Limit(b.mind.tired-12);result=left?"Они стали ближе.":"Каждому нужно немного времени.";break;
   case 10:if(left){m.tired=Heart.Limit(m.tired-18);Lift(3);result="Удалось перевести дух.";}else{m.watchCount++;m.alert=clock+8;m.watchBonus=true;result="На восемь секунд увеличен обзор.";}break;
   case 12:if(left){Loud(a);med++;water++;result="Набор и бутылка воды. Сумка громко ударилась о настил.";}else result="Сумку оставили на месте.";break;
   case 14:if(left){timber--;foreach(var u in team)if(!u.dead&&AtCamp(u))u.mind.tired=Heart.Limit(u.mind.tired-17);result="Под навесом теперь сухо.";}else{integrity=Mathf.Max(1,integrity-5);result="Ветер повредил навес. Прочность −5.";}break;
   case 15:if(left){m.Teach(b.mind,b.s);result=First(b)+" получает урок.";}else{m.tired=Heart.Limit(m.tired-22);b.mind.tired=Heart.Limit(b.mind.tired-22);result="Оба отдохнули.";}Link(4);break;
   case 16:if(left){food+=2;result="Знание леса принесло два пайка.";}else{m.watchBonus=true;m.alert=clock+18;result="Временно увеличен обзор.";}break;
   default:m.tired=Heart.Limit(m.tired-(left?26:9));b.mind.tired=Heart.Limit(b.mind.tired+(left?11:4));Link(left?5:3);result="Дежурство продолжается.";break;
  }
  a.xp++;m.Log(caption+" • "+result);if((tale==2||tale==4||tale==9||tale==11||tale==15||tale==17)&&b!=null){b.xp++;b.mind.Log(caption+" • "+result);}
  carrier=null;LockEvent(10);Tell(caption+" • "+result);teller.next=clock+140+dice.Next(91);page=2;
 }
 void WitnessChoiceForStory(Unit a,bool help){
  foreach(var u in team)if(!u.dead&&(u==a||Near(a,u,8))){
   int n=(u.s.belief=="Помогать каждому"?5:u.s.belief=="Свои важнее"?-2:0)*(help?1:-1);
   u.s.spirit=Heart.Cap(u.s.spirit+n);u.mind.Bond(a.mind.id,n);
  }
 }
 void Decision(){
  Panel(230,136,820,452,ink);Panel(230,136,5,452,gold);
  L(276,164,730,35,lead.s.name+"    /    "+lead.s.belief,17,mint);
  L(276,208,730,60,caption,34,paper);L(276,271,722,147,sceneText,21,paper);
  if(B(276,436,730,51,yes)){Decide(true);return;}
  if(B(276,502,730,51,no))Decide(false);
 }
}
}
