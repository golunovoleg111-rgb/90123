using System;
using System.Collections.Generic;
namespace TheEmpire {
public partial class District {
 [System.Serializable] public struct Point {
  public float x,z;
  public Point(float x,float z){this.x=x;this.z=z;}
  public int Cell=>At((int)((x+1)*.5f),(int)((z+1)*.5f));
  public float Distance(Point b){float dx=b.x-x,dz=b.z-z;return (float)Math.Sqrt(dx*dx+dz*dz);}
 }
 public static Point Center(int p)=>new Point(2*(p%W),2*(p/W));
 // Radius plus a safety margin against each occupied cell.
 public bool Free(Point a){
  if(a.x<3.41f||a.z<3.41f||a.x>W*2-5.41f||a.z>H*2-5.41f)return false;
  int i=(int)((a.x+.6f)*.5f),j=(int)((a.z+.6f)*.5f);
  int u=(int)((a.x+1.4f)*.5f),v=(int)((a.z+1.4f)*.5f);
  return !(wall[At(i,j)]||wall[At(i,v)]||wall[At(u,j)]||wall[At(u,v)]);
 }
 public bool Walkable(Point a,Point b){
  int steps=1+(int)(a.Distance(b)*5);
  for(int j=1;j<=steps;j++){float t=(float)j/steps;if(!Free(new Point(a.x+(b.x-a.x)*t,a.z+(b.z-a.z)*t)))return false;}
  return true;
 }
 readonly List<int> raw=new List<int>();
 public bool Plan(Point a,Point b,List<Point> path){
  path.Clear();
  if(!Free(a)||b.x<0||b.z<0||b.x>2*W-2||b.z>2*H-2)return false;
  if(Free(b)&&Walkable(a,b)){path.Add(b);return true;}
  if(!Route(a.Cell,b.Cell,raw))return false;
  if(!Free(b))b=Center(raw.Count==0?a.Cell:raw[raw.Count-1]);
  raw.Insert(0,a.Cell);
  int i=0;
  while(i<raw.Count){
   if(Walkable(a,b)){path.Add(b);return true;}
   int last=-1;
   for(int k=i;k<raw.Count;k++){
    if(!Walkable(a,Center(raw[k])))break;last=k;
   }
   if(last<0){path.Clear();return false;}
   a=Center(raw[last]);path.Add(a);i=last+1;
  }
  if(!Walkable(a,b)){path.Clear();return false;}
  path.Add(b);return true;
 }
 public bool Separate(ref Point a,ref Point b){
  float d=a.Distance(b);
  if(d>=.87f)return false;
  float x=d<.0001f?1:(b.x-a.x)/d,z=d<.0001f?0:(b.z-a.z)/d;
  float shift=.871f-d;
  Point left=new Point(a.x-x*shift*.5f,a.z-z*shift*.5f),right=new Point(b.x+x*shift*.5f,b.z+z*shift*.5f);
  bool okL=Free(left),okR=Free(right);
  if(!okL)right=new Point(b.x+x*shift,b.z+z*shift);
  if(!okR)left=new Point(a.x-x*shift,a.z-z*shift);
  if(Free(left))a=left;if(Free(right))b=right;
  return true;
 }
}
public static class Dial {
 public static int Pick(float dx,float dy){
  double r=dx*dx+dy*dy;
  if(r<83*83||r>196*196)return -1;
  double angle=Math.Atan2(dx,-dy)*2.5/Math.PI+5.5;
  return ((int)angle)%5;
 }
}
}
