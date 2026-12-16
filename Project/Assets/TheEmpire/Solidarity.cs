namespace TheEmpire {
public sealed partial class Road {
 bool KeepCompany(Unit a){
  var m=a.mind;
  if(m.duty!=0||m.tired>=90||m.roamAfter>clock||m.errand||a.quiet)return false;
  foreach(var friend in team){
   if(friend==a||friend.dead||friend.mind.promise[m.id]<=clock||!Near(a,friend,10))continue;
   var toward=friend.pos-a.pos;
   if(toward.sqrMagnitude>16){
    var dest=Ground(friend.pos-toward.normalized*2.4f);
    if(!Occupied(dest,1)&&world.Walkable(Flat(a.pos),Flat(dest))){
     Travel(a,dest,null);m.errand=a.Moving;if(m.errand)return true;
    }
   }
   Face(a,friend.pos);m.Begin(TaskKind.Watch,clock,2);return true;
  }
  return false;
 }
 bool OfferSupplies(Unit a){
  var m=a.mind;
  if(m.offerAfter>clock||m.duty!=0||a.quiet||m.tired>=90||clock<beat.block)return false;
  Unit receiver=null;int item=-1;float highest=0;bool urgent=false;
  foreach(var b in team){
   if(!Near(a,b,2.4f)||Risk(b)||b.mind.task!=TaskKind.Free||b.s.profile.tree>=0||b.quiet)continue;
   for(int k=0;k<2;k++){
    float need=k==0?b.mind.hunger:b.mind.thirst;
    if(b.s.profile.pack[k]>0)continue;
    bool critical=need>=92;
    float score=m.With(b.mind.id).Priority(m.trust[b.mind.id],need,b.mind.stress,b.mind.griefEnd>clock);
    if(urgent&&!critical||urgent==critical&&score<=highest)continue;
    if(!Instinct.Shares(a.s,m,b.mind.id,a.s.profile.pack[k],need,k==0?m.hunger:m.thirst))continue;
    urgent=critical;highest=score;item=k;receiver=b;
   }
  }
  if(receiver==null||!a.s.profile.Give(receiver.s.profile,item))return false;
  Face(a,receiver.pos);Face(receiver,a.pos);
  var n=receiver.mind;n.AidFrom(m.id,clock,item,item==0?n.hunger:n.thirst,First(a));m.offerAfter=clock+120;
  n.next=clock;
  string msg=First(a)+" делится "+(item==1?"водой":"едой")+" с товарищем по группе • "+First(receiver);
  m.Log(msg);n.Log(msg);Tell(msg);m.Begin(TaskKind.Pack,clock,3);LockEvent(5);return true;
 }
}
}
