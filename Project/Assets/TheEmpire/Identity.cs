using System;
using System.Collections.Generic;
namespace TheEmpire {
[Serializable] public class Identity {
 public bool female,gone,armed,ready;
 public int skin,hair,cut,background,trait,story,roll,tree=-1,stage;
 public float infection,progress,despair,sick;
 public int[] pack=new int[5],skills=new int[6];
 public float[] shape=new float[10];
 public static readonly string[] jobs={"Фельдшер","Лесник","Курьер","Повар","Механик","Учитель"};
 public static readonly string[] traits={"Зоркость","Хладнокровие","Выносливость","Чуткость"};
 public static readonly string[] stories={"При эвакуации пришлось оставить собаку.","Всё ещё ношу связку ключей от сгоревшего дома.","Уже неделю ищу сестру. Она обещала ждать у воды.","Записываю в блокнот имена погибших.","Помню деревянные перила старого моста.","Последний звонок матери оборвался на полуслове.","В кармане список тех, кто не успел в последний автобус."};
 public static int Limit(int d)=>new[]{5,3,2}[d];
 public void Set(Survivor s,Random r=null){
  if(r!=null){
   female=r.Next(2)==0;skin=r.Next(6);hair=r.Next(6);cut=r.Next(3);roll=r.Next();
   background=r.Next(6);trait=r.Next(4);story=r.Next(stories.Length);
   for(int i=0;i<shape.Length;i++)shape[i]=(float)r.NextDouble();
  }
  s.job=jobs[background];s.trait=traits[trait];s.past=stories[story];
  s.coat=(background+trait*2+story)%6;armed=background==1;
  var gen=new Random(roll);
  for(int i=0;i<6;i++)skills[i]=gen.Next(1,4)+(i==background?3:0)+(i==new[]{1,4,2,0}[trait]?1:0);
  s.skill=skills[background];
 }
 public Identity Clone(){var b=(Identity)MemberwiseClone();b.pack=(int[])pack.Clone();b.skills=(int[])skills.Clone();b.shape=(float[])shape.Clone();return b;}
 public bool Give(Identity b,int k){
  if(b==null||b==this||k<0||k>=5||pack[k]<1)return false;
  pack[k]--;b.pack[k]++;return true;
 }
}
[Serializable] public class Rhythm {
 public float thought=-1,world=-1,block,until;
 public int who=-1,waterAddress; // cell + 1, zero means no lead
 public List<int> trees=new List<int>(),posts=new List<int>(),farms=new List<int>();
 public List<float> ripe=new List<float>();
 public static int Nights(float clock)=>Math.Max(0,(int)Math.Floor((clock+120)/1440));
 public void Tick(float seconds,int nights,Random rng){
  if(nights>=2){if(thought<0)thought=rng.Next(300,3001);else thought=Math.Max(0,thought-seconds);}
  if(nights>=5){if(world<0)world=rng.Next(600,4801);else world=Math.Max(0,world-seconds);}
 }
 public int Next(bool free)=>!free?0:world==0?2:thought==0?1:0;
 public void Start(int kind,float now,int id,Random rng){
  if(kind==1){who=id;until=now+18;thought=rng.Next(1800,3001);block=until+6;}
  if(kind==2){world=rng.Next(600,4801);block=now+24;}
 }
}
}
