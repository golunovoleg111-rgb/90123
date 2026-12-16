using UnityEngine;
using K=TheEmpire.TaskKind;
namespace TheEmpire {
public sealed partial class Road {
 bool Shift(Unit a){
  var m=a.mind;int d=m.duty;
  if(d==0||siege||!m.voluntary)return false;
  if(d==6){if(m.tired<5){m.duty=0;return false;}m.Begin(K.Rest,clock,9);return true;}
  if(d==5){m.Begin(m.tired>69?K.Rest:K.Watch,clock,14);return true;}
  if((a.pos-home).sqrMagnitude>=64||level==0&&settlement.plan==0)return false;
  if(m.tired>69){m.Begin(K.Rest,clock,11);return true;}
  K task;
  if(d==1&&settlement.plan>0)task=K.Build;
  else if(d==1&&level>0&&integrity<45+20*level&&timber>0)task=K.Repair;
  else if(d==2&&Has(4)&&food>0&&water>0&&clock>=settlement.meal&&team.Exists(x=>!x.dead&&AtCamp(x)&&x.mind.hunger>32))task=K.Cook;
  else if(d==3&&Has(5)&&clock>=settlement.collect)task=K.Filter;
  else if(d==4&&Has(6)&&settlement.signal<3&&clock>=settlement.radio)task=K.Radio;
  else if(d==7&&med>0&&team.Exists(x=>!x.dead&&AtCamp(x)&&x.injury>0))task=K.Nurse;
  else return false;
  Vector3 station=home+new Vector3(d==2?-1.42f:d==3?1.42f:d==4?-.6f:(m.id%3-1)*1.24f,0,d==4?.53f:d==7?2.45f:-1.64f);
  if(task==K.Build){
   switch(settlement.plan){
    case 2: station=home+new Vector3(m.id%2==0?1.67f:-1.67f,0,.4f);break;
    case 3: station=home+new Vector3(1,0,2.42f);break;
    case 4: station=home+new Vector3(-1.42f,0,-1.64f);break;
    case 5: station=home+new Vector3(1.42f,0,-1.64f);break;
    case 6: station=home+new Vector3(-1.58f,0,2.4f);break;
   }
  }
  if((a.pos-station).sqrMagnitude>1.55f&&!Occupied(station,.85f)&&world.Walkable(Flat(a.pos),Flat(station))){
   Travel(a,station,null);if(a.Moving){m.errand=true;return true;}
  }
  Face(a,d==4?home+new Vector3(-1.3f,0,.96f):station+new Vector3(0,0,d==7?-1:1));
  if(task==K.Build&&settlement.plan==2)Face(a,station+(m.id%2==0?Vector3.right:Vector3.right*(-1)));
  else if(task==K.Build&&(settlement.plan==3||settlement.plan==6))Face(a,home);
  m.Begin(task,clock,task==K.Build?30:task==K.Radio?14:8);
  return true;
 }
 void SettleShift(Unit a){
  var m=a.mind;if(!AtCamp(a)||siege)return;
  string result="";
  if(m.task==K.Cook&&clock>=settlement.meal&&food>0&&water>0){
   food--;water--;settlement.meal=clock+135;
   foreach(var b in team)if(!b.dead&&AtCamp(b)){
    b.mind.hunger=Heart.Limit(b.mind.hunger-(a.s.job=="Повар"?44:30));b.mind.thirst=Heart.Limit(b.mind.thirst-18);
    b.mind.Bond(m.id,2);b.mind.stress=Heart.Limit(b.mind.stress-5);
   }
   result="Горячий ужин • −1 паёк, −1 вода";
  }else if(m.task==K.Filter&&clock>=settlement.collect){
   int amount=settlement.weather==1&&settlement.end>clock?4:2;
   water+=amount;settlement.collect=clock+118;result="Водосбор • вода +"+amount;
  }else if(m.task==K.Radio&&clock>=settlement.radio&&settlement.signal<3){
   settlement.signal++;settlement.radio=clock+74;noise=home;noiseTime=clock+9;
   result=new[]{"","Слышны позывные. Повторить сеанс.","Переправа отвечает. Запросили координаты.","Координаты приняты. Соберитесь у навеса."}[settlement.signal];
  }else if(m.task==K.Nurse&&med>0){
   Unit patient=null;
   foreach(var b in team)if(!b.dead&&AtCamp(b)&&b.injury>0&&(patient==null||b.injury>patient.injury))patient=b;
   if(patient!=null){med--;patient.injury=Mathf.Max(0,patient.injury-(level==3||a.s.job=="Фельдшер"?2:1));patient.mind.Bond(m.id,9);patient.mind.Log("Перевязка • "+First(a));result="Помощь • "+First(patient);}
  }
  if(result!=""){m.Log(result);m.shifts++;Tell(First(a)+" • "+result);}
 }
}
}
