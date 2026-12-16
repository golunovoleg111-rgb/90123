using System;
using System.Collections.Generic;
namespace TheEmpire {
[System.Serializable] public class Survivor {
 public string name,job,past,trait,belief,flaw; public int age,skill,spirit,coat;
 public bool locked; public Identity profile=new Identity();
 public static Survivor Roll(Random r){
  string Pick(string s){var a=s.Split('|');return a[r.Next(a.Length)];}
  return new Survivor{
   name=Pick("Марк|Эмма|Ной|Лу|Том|Сара|Леа|Яви|Кай|Ян|Мия|Нина|Джо|Реми|Люк|Ирис|Адель|Жюль|Эли|Зоя|Дани|Фред|Ник|Роуз")+" "+Pick("Моро|Кларк|Сильва|Берг|Коэн|Мейер|Грей|Чен|Рид|Ли|Дюпон|Вега|Фокс|Мартен"),
   age=r.Next(19,69),skill=r.Next(1,6),coat=r.Next(6),spirit=r.Next(60,86),
   job=Pick("Фельдшер|Лесник|Курьер|Повар|Механик|Учитель"),
   past=Pick("Последний звонок матери оборвался на полуслове. С тех пор телефон всегда под рукой.|До сих пор носит связку ключей от сгоревшего дома.|Уже неделю ищет сестру. Та обещала ждать у воды.|В кармане список тех, кто не успел в последний автобус.|Каждую ночь записывает в блокнот имена погибших.|Во время эвакуации пришлось бросить собаку. Теперь на каждый лай оборачивается.|В детстве здесь проходили летние каникулы. Тогда мост был деревянным."),
   trait=Pick("Зоркость|Хладнокровие|Выносливость|Чуткость"),
   flaw=Pick("Одышка|Тяжёлый шаг|Тревожность|Плохое зрение"),
   belief=Pick("Свои важнее|Помогать каждому|Любой ценой")};
 }
 public Survivor Copy(){var s=(Survivor)MemberwiseClone();s.profile=profile.Clone();return s;}
 public float Speed=>2.1f+(job=="Курьер"?.18f*skill:0)+(trait=="Выносливость"?.5f:0)-(flaw=="Одышка"?.55f:0);
 public int Sight=>18+(job=="Лесник"?skill:0)+(trait=="Зоркость"?4:0)-(flaw=="Плохое зрение"?4:0);
 public int Shock(int difficulty)=>belief=="Любой ценой"?0:(difficulty+2)*(trait=="Хладнокровие"?2:5)+(flaw=="Тревожность"?5:0);
}
public partial class District {
 public const int W=256,H=320,N=W*H;
 public byte[] land=new byte[N],fog=new byte[N]; // 1 asphalt, 2 river, 3 bridge, 4 sidewalk
 public bool[] wall=new bool[N];
 public struct Plot {public int p,type,skin;}
 public class Site {public int p,type;public bool done;public string Title=>titles[type];}
 static string[] titles={"Семейный универсал","Брошенный магазин","Медпункт","Сервисный фургон","Речной приют","Палатка беженцев","Дом с запиской","Фургон электрика","Забытый багаж","Записка под стеклом"};
 public List<Site> sites=new List<Site>(); public List<Plot> plots=new List<Plot>();
 public int start,second,river,exit,region;public int[] roads;
 public static int At(int x,int y)=>x+y*W;
 public static int Dist(int a,int b){int x=a%W-b%W,y=a/W-b/W;return x*x+y*y;}
 public District(int seed,int region){
  this.region=region;var r=new Random(seed+region*731);
  second=128+(r.Next(2)==0?-1:1)*r.Next(38,60);river=r.Next(145,163);
  roads=new[]{r.Next(23,39),r.Next(59,76),103,river-22,river+23,r.Next(212,226),256,292};
  start=At(r.Next(2)==0?128:second,roads[0]-10);exit=At(128,292);
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){
   int i=At(x,y),d=Math.Min(Math.Abs(x-128),Math.Abs(x-second));
   int cross=300;foreach(int j in roads)cross=Math.Min(cross,Math.Abs(y-j));
   bool wet=Math.Abs(y-river-5*Math.Sin(x*.064+region))<=5+region;
   land[i]=(byte)(wet?(d<=2?3:2):Math.Min(cross,d)<=2?1:Math.Min(cross,d)==3?4:0);
   wall[i]=land[i]==2||x<2||y<2||x>=W-2||y>=H-2;
  }
  void SiteAt(int x,int y,int t){sites.Add(new Site{p=At(x,y),type=t});}
  void Put(int x,int y,int kind,int w,int h,int skin){
   plots.Add(new Plot{p=At(x,y),type=kind,skin=skin});
   for(int a=-w;a<=w;a++)for(int b=-h;b<=h;b++)wall[At(x+a,y+b)]=true;
  }
  int sx=start%W;
  Put(sx+1,roads[0]-3,1,0,1,0);SiteAt(sx,roads[0]-3,0);
  SiteAt(128,292,4);
  foreach(int x in new[]{128,second}){
   for(int k=0;k<roads.Length;k++){
    int y=roads[k];int kind=k==0?1:k==1?(x==128?2:3):k==3?5:k==4?1:k==5?(r.Next(2)==0?2:3):6;
    Put(x-7,y+7,2,2,2,kind);SiteAt(x-4,y+7,kind);
    if(k==1&&x==second)Put(x-3,y+7,1,0,1,1);
    for(int side=-1;side<=1;side+=2)for(int j=0;j<6;j++){
     int a=x+side*(8+9*j),b=y-8;
     if(a<6||a>=W-6||r.Next(100)>(region==1?56:81))continue;
     bool ok=true;for(int u=-3;u<=3;u++)for(int v=-3;v<=3;v++)if(wall[At(a+u,b+v)]||land[At(a+u,b+v)]!=0)ok=false;
     if(ok)Put(a,b,0,3,3,r.Next(8));
    }
    for(int j=0;j<6;j++){int a=r.Next(6,W-7);if(Math.Abs(a-128)<5||Math.Abs(a-second)<5||wall[At(a,y+1)]||wall[At(a,y-1)])continue;
     if(wall[At(a-1,y+1)]||wall[At(a+1,y+1)])continue;
     int paint=r.Next(6);Put(a,y+1,3,1,0,paint);
     if(j<2)SiteAt(a,y,7+paint%3);}
   }
  }
  for(int j=0;j<1920;j++){
   int a=r.Next(4,W-4),b=r.Next(4,H-4),p=At(a,b);
   if(wall[p]||land[p]!=0||Dist(p,start)<20||sites.Exists(s=>Dist(s.p,p)<10))continue;
   if(Math.Sin(a*.13)+Math.Cos(b*.12)<.2&&r.Next(5)>0)continue;
   Put(a,b,4,0,0,r.Next(9));
  }
 }
 int[] queue=new int[N],parent=new int[N],dirs={1,-1,W,-W,W+1,W-1,-W+1,-W-1};
 public bool Route(int from,int to,List<int> path){
  path.Clear();if(to<0||to>=N||wall[from])return false;
  Array.Clear(parent,0,N);int n=1;queue[0]=from;parent[from]=-1;
  for(int i=0;i<n;i++){
   int p=queue[i];if(p==to||(wall[to]&&Dist(p,to)<=2)){
    while(p!=from){path.Add(p);p=parent[p];}path.Reverse();return true;
   }
   foreach(int d in dirs){int q=p+d;if(Math.Abs(d)!=1&&Math.Abs(d)!=W&&(wall[p+Math.Sign(d)*W]||wall[q-Math.Sign(d)*W]))continue;if(!wall[q]&&parent[q]==0){parent[q]=p;queue[n++]=q;}}
  }return false;
 }
 public int WaterAddress(int from){
  int result=-1,best=int.MaxValue;
  var route=new List<int>();
  foreach(var s in sites){
   int distance=Dist(from,s.p);
   if(s.type!=6||wall[s.p]||distance>=best||!Route(from,s.p,route))continue;
   result=s.p;best=distance;
  }
  return result;
 }
 public bool AtAddress(int from,int address){
  int q=address-1;
  return q>=0&&q<N&&Dist(from,q)<=2&&fog[q]==2&&Clear(from,q);
 }
 public bool Pole(int p)=>land[p]==4&&Math.Min(Math.Abs(p%W-128),Math.Abs(p%W-second))==3&&p/W%12==0;
 public bool SeePole(int p){
  for(int z=-2;z<=2;z++)for(int x=-2;x<=2;x++){
   int q=p+z*W+x;
   if(q>=0&&q<N&&Dist(p,q)<=4&&fog[q]==2&&Pole(q)&&Clear(p,q))return true;
  }
  return false;
 }
 public bool Clear(int p,int q){
  int x=p%W,y=p/W,a=q%W,b=q/W,dx=Math.Abs(a-x),dy=-Math.Abs(b-y),err=dx+dy;
  while(x!=a||y!=b){int twice=2*err;if(twice>=dy){err+=dy;x+=x<a?1:-1;}if(twice<=dx){err+=dx;y+=y<b?1:-1;}if(At(x,y)!=q&&wall[At(x,y)]&&land[At(x,y)]!=2)return false;}return true;
 }
 public void Look(int p,float fx,float fy,int range){
  for(int y=Math.Max(0,p/W-range);y<=Math.Min(H-1,p/W+range);y++)
  for(int x=Math.Max(0,p%W-range);x<=Math.Min(W-1,p%W+range);x++){
   int q=At(x,y),d=Dist(p,q);
   if(d<=range*range&&(d<=9||(x-p%W)*fx+(y-p/W)*fy>.38*Math.Sqrt(d))&&Clear(p,q))fog[q]=2;
  }
 }
}
}
