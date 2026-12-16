using System;
namespace TheEmpire {
public static class SpeechLayout {
 public struct Box {
  public float x,y,w,h;
  public Box(float x,float y,float w,float h){this.x=x;this.y=y;this.w=w;this.h=h;}
  public bool Hits(Box b)=>x<b.x+b.w&&x+w>b.x&&y<b.y+b.h&&y+h>b.y;
  public bool Contains(float px,float py)=>px>=x&&px<=x+w&&py>=y&&py<=y+h;
 }
 public static float Duration(int length)=>Math.Max(2.4f,Math.Min(6.6f,1.35f+length*.048f));
 public static bool Place(float x,float y,float width,float height,Box[] avoid,int count,out Box box){
  box=default;
  if(x<0||x>1280||y<0||y>720||width>300||height>90)return false;
  float best=float.MaxValue;
  // Keep the speaker pointer inside the rounded edge. Never dock a stray line in a corner.
  for(int rise=0;rise<=36;rise+=12)for(int slide=0;slide<=8;slide++){
   float offset=((slide+1)/2)*(slide%2==1?-1:1)*width*.105f;
   float left=Math.Max(6,Math.Min(1274-width,x-width/2+offset));
   if(left+12>x||left+width-12<x)continue;
   var r=new Box(left,y-height-11-rise,width,height);
   if(r.y<6||r.y+height>714)continue;
   float score=rise*2+Math.Abs(left+width/2-x);
   if(score>=best)continue;
   bool blocked=false;
   for(int j=0;j<count;j++)if(r.Hits(avoid[j])){blocked=true;break;}
   if(blocked)continue;
   best=score;box=r;
   if(best<.01f)return true;
  }
  return best<float.MaxValue;
 }
}
}
