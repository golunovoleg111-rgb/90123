using System;
using System.Collections.Generic;
namespace TheEmpire {
public partial class District {
 // Sample without replacement. Never wrap rows at the edge of the district.
 public List<int> Migration(int origin,int size,Random rng,HashSet<int> occupied){
  var pool=new List<int>();
  int x=origin%W,y=origin/W;
  for(int ring=0;ring<=35;ring++){
   for(int dz=-ring;dz<=ring;dz++)for(int dx=-ring;dx<=ring;dx++){
    if(Math.Max(Math.Abs(dx),Math.Abs(dz))!=ring)continue;
    int u=x+dx,v=y+dz;
    if(u<2||u>=W-2||v<2||v>=H-2)continue;
    int q=At(u,v);
    if(!wall[q]&&land[q]!=2&&fog[q]!=2&&!occupied.Contains(q))pool.Add(q);
   }
   if(ring>=14&&pool.Count>=size)break;
  }
  if(pool.Count<size){pool.Clear();return pool;}
  for(int j=0;j<size;j++){
   int r=rng.Next(j,pool.Count),tmp=pool[j];pool[j]=pool[r];pool[r]=tmp;
  }
  pool.RemoveRange(size,pool.Count-size);return pool;
 }
}
}
