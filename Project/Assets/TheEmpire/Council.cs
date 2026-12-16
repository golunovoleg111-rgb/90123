using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 bool OverStrip()=>Mouse.y<88&&Mouse.x>=180&&Mouse.x<=1082;
 void Strip(){
  Panel(184,9,888,70,ink);L(196,13,142,25,DayTime,15,paper);
  L(196,39,144,30,WeatherName,14,mint);
  for(int j=0;j<team.Count;j++){
   var a=team[j];int x=337+111*j;
   if(a.dead)GUI.color=Color.gray;
   GUI.DrawTexture(new Rect(x,15,43,43),Portrait(a.s));GUI.color=Color.white;
   L(x+45,13,65,21,First(a),14,a.dead?red:paper);
   L(x+44,34,66,21,a.dead?(a.s.profile.gone?"Ушёл":"Погиб"):a.injury>0?"Раны "+a.injury:"Дух "+a.s.spirit,12,a.injury>0?red:mint);
   Panel(x,59,101,3,dark);Panel(x,59,a.energy,3,mint);
   if(!a.dead&&(mask==0?selected==j:(mask&(1<<j))!=0))Panel(x,70,101,2,gold);
   if(!a.dead&&GUI.Button(new Rect(x,12,107,63),new GUIContent("",a.s.name+" • "+StateOf(a)),GUIStyle.none)){
    selected=j;mask=0;follow=true;
   }
  }
  if(B(898,14,164,27,"Лагерь   F6"))OpenExtra(10);
  if(B(898,46,164,27,"Люди   F7"))OpenExtra(11);
  if(settlement.plan>0||siege||level>0&&integrity<30||settlement.end>clock){
   Panel(440,80,400,29,ink);
   L(440,80,400,29,siege?CampInfo():settlement.plan>0?projects[settlement.plan]+"   "+(int)settlement.work+" %":settlement.end>clock?WeatherName+"   "+(int)(settlement.end-clock)+" с":CampInfo(),15,gold,true);
  }
  if(eyes)L(500,585,280,35,"ПКМ + мышь    •    F8 выйти",15,paper,true);
 }
 int peer;
 void OpenExtra(int n){
  drag=false;info="";page=n;peer=team.FindIndex(b=>b!=active&&!b.dead&&Near(active,b,6));
  if(peer<0)peer=team.FindIndex(b=>b!=active&&!b.dead);
 }
 void Board(){
  Panel(60,28,1160,664,ink);
  L(91,44,550,48,"Совет лагеря   /   "+DayTime,27,paper);
  L(641,43,540,47,"Доски "+timber+"     Детали "+parts+"     Еда "+food+"     Вода "+water+"     Мед. "+med,18,gold);
  L(92,94,550,30,CampInfo()+"     •     Эфир "+settlement.signal+" / 3",17,mint);
  L(643,94,540,30,"Выберите строителя слева, затем объект",16,mint);
  for(int i=0;i<team.Count;i++){
   var a=team[i];var m=a.mind;int y=140+i*68;
   GUI.DrawTexture(new Rect(92,y,50,50),Portrait(a.s));
   if(a.dead){L(155,y,415,50,a.s.name+" • погиб",17,red);continue;}
   if(B(151,y,174,48,a.s.name,a==active)){selected=i;mask=0;}
   if(B(333,y,140,48,roles[m.duty]+" ›")){
    OrderDuty(a,(m.duty+1)%roles.Length);info="Приоритет • "+roles[m.duty]+". Занятия возобновятся при наличии условий.";
   }
   L(486,y-4,141,55,StateOf(a)+"\nУсталость "+(int)m.tired,14,mint);
  }
  for(int k=1;k<=6;k++){
   int y=139+(k-1)*58;
   if(Has(k))L(642,y,184,47,"✓ "+projects[k],18,mint);
   else if(settlement.plan==k){if(B(642,y,184,47,"Отмена "+(int)settlement.work+" %"))CancelBuild();}
   else if(B(642,y,184,47,projects[k]))StartBuild(k);
   L(845,y,335,48,benefit[k]+"\n"+(Has(k)?"Построено":boards[k]+" доск.    "+hardware[k]+" дет."),15,paper);
  }
  L(92,485,1060,61,"Смена по нажатию на роль. Работа в пределах 8 м от навеса. Кухня тратит по единице еды и воды, уход расходует аптечку. Для обмена нужны 3 сеанса связи и все выжившие у лагеря.",16,paper);
  L(92,548,1096,39,info==""?"Смена приостанавливается в опасности. Чтобы помочь, назначьте ещё одного строителя.":info,17,gold);
  if(B(92,604,230,54,"К лагерю")&&(level>0||settlement.plan>0)){focus=home;follow=false;page=2;ExitEyes();}
  if(B(343,604,237,54,"Личное дело"))OpenExtra(11);
  if(B(600,604,293,54,"Принять припасы",CanLeave())){
   if(CanLeave()){settlement.signal=0;food+=3;med++;info="Доставка • три порции и меднабор.";}
   else info="Проверьте связь и соберите группу у лагеря.";
  }
  if(B(918,604,258,54,"К игре"))page=2;
 }
 void Conversation(){
  var a=active;var m=a.mind;
  Panel(105,43,1070,634,ink);GUI.DrawTexture(new Rect(137,75,92,92),Portrait(a.s));
  L(252,71,580,46,a.s.name+"   /   "+a.s.age+"   /   "+a.s.job,26,paper);
  L(252,120,810,34,a.s.trait+"     •     "+a.s.flaw+"     •     "+a.s.belief,18,mint);
  if(B(940,76,197,40,"Следующий ›")){selected=(team.IndexOf(a)+1)%team.Count;while(team[selected].dead)selected=(selected+1)%team.Count;mask=0;OpenExtra(11);return;}
  L(140,173,751,50,a.s.past,17,paper);
  if(B(903,174,230,41,m.choice==0?"Довериться":m.resolved?"Воспоминание":"Личная история")){
   if(m.choice!=0||!ConversationBusy()&&peer>=0&&m.voluntary&&team[peer].mind.voluntary&&Near(a,team[peer],6)&&!Risk(a)&&!Risk(team[peer])){page=12;return;}
   info=ConversationBusy()?"Вернитесь в игру и дождитесь конца разговора.":"Включите свободные занятия в журнале и остановитесь рядом с собеседником.";
  }
  L(140,224,990,32,(m.stage==1?"Выполнено   •   ":"Хочу   •   ")+wishes[m.goal]+"      /      Смены "+m.shifts+"      /      Одиночество "+(int)m.lonely,17,gold);
  L(140,258,990,38,"Дух "+a.s.spirit+"       Стресс "+(int)m.stress+"       Голод "+(int)m.hunger+"       Жажда "+(int)m.thirst+"       Усталость "+(int)m.tired,17,mint);
  int j=0;
  foreach(var other in team)if(!other.dead&&a!=other){
   int id=other.mind.id;
   if(B(140+j++*249,313,236,45,First(other)+"  /  "+m.trust[id]+(m.confidant==id?"  ★":""),peer==id)){peer=id;info="";}
  }
  if(peer>=0){
   var b=team[peer];var n=b.mind;var tie=n.With(m.id);
   L(140,368,994,45,First(b)+"   •   "+(n.promise[m.id]>0?"Ждёт вас ещё "+(int)(n.promise[m.id]-clock)+" с":tie.Describe()!=""?tie.Describe():n.memory.Count>0?n.memory[0]:b.s.past),17,paper);
   for(int k=0;k<4;k++)if(B(140+249*k,428,236,49,new[]{"Поговорить","Поделиться едой","Быть рядом","Помириться"}[k])){
    if(ConversationBusy())info="Вернитесь в игру и дождитесь конца разговора.";
    else if(!m.voluntary||!n.voluntary)info="Включите свободные занятия обоим в журнале.";
    else if(!Near(a,b,6)||Risk(a)||Risk(b))info="Для разговора остановитесь рядом в безопасном месте.";
    else if(clock<m.privateAfter||clock<n.privateAfter)info="Дайте обоим немного времени.";
    else if(k==1&&food==0)info="Запасы еды исчерпаны.";
    else if(k==2&&team.Exists(u=>!u.dead&&u.mind.promise[m.id]>clock))info="Сначала выполните уже данное обещание.";
    else if(k==3&&!tie.CanApologize(clock))info="Сейчас важнее поступки. Попробуйте побыть рядом.";
    else if(k==3&&!tie.hurt&&n.trust[m.id]>=0&&m.trust[n.id]>=0)info="Между ними сейчас нет конфликта.";
    else{
     BreakOff(a);BreakOff(b);if(k==0)Paired(a,b);else StartPair(a,b,TaskKind.Talk);m.privateAfter=n.privateAfter=clock+36;
     if(k!=0){
      m.task=TaskKind.Talk;n.task=TaskKind.Listen;
      if(k==1){food--;n.AidFrom(m.id,clock,0,n.hunger,First(a));n.hunger=Heart.Limit(n.hunger-48);Say(a,"Съешь мою порцию. Я подожду до вечера.");m.answer="Давай хотя бы последние крошки пополам.";n.Log("Паёк от "+First(a));}
      if(k==2){m.roamAfter=clock;n.promise[m.id]=Mathf.CeilToInt(clock+30);Say(a,"Побуду с тобой ещё полминуты. Обещаю.");m.answer="Тогда можно мне просто помолчать?";}
      if(k==3){m.repairTalk=true;Say(a,tie.hurt?"Прости, что меня тогда не было рядом.":"Прости. Мне стоило тебя выслушать.");m.answer=tie.hurt?"Тогда побудь со мной в следующий раз.":"Я помню. Но давай попробуем ещё раз.";}
     }
     page=2;follow=true;
    }
   }
  }
  L(140,493,990,63,info!=""?info:peer<0?"Пока некому ответить.": "Выберите собеседника. Число рядом с именем показывает доверие. Обещание проверяется через 30 секунд в радиусе 7 м.",17,mint);
  if(B(140,585,290,50,"Совет лагеря"))OpenExtra(10);
  if(B(452,585,328,50,"Глазами героя   F8")){page=2;EnterEyes();}
  if(B(803,585,330,50,"Вернуться"))page=2;
 }
}
}
