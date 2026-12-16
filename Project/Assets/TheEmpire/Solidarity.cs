namespace TheEmpire {
public sealed partial class Road {
 bool OfferSupplies(Unit a){
  var m=a.mind;
  if(m.offerAfter>clock||m.duty!=0||a.quiet||m.tired>=90||clock<beat.block)return false;
  Unit receiver=null;int item=-1;float highest=0;
  foreach(var b in team){
   if(!Near(a,b,2.4f)||Risk(b)||b.mind.task!=TaskKind.Free||b.s.profile.tree>=0||b.quiet)continue;
   for(int k=0;k<2;k++){
    float need=k==0?b.mind.hunger:b.mind.thirst;
    if(need<=highest||b.s.profile.pack[k]>0)continue;
    if(!Instinct.Shares(a.s,m,b.mind.id,a.s.profile.pack[k],need,k==0?m.hunger:m.thirst))continue;
    highest=need;item=k;receiver=b;
   }
  }
  if(receiver==null||!a.s.profile.Give(receiver.s.profile,item))return false;
  Face(a,receiver.pos);Face(receiver,a.pos);
  var n=receiver.mind;n.Bond(m.id,8);m.Bond(n.id,2);m.offerAfter=clock+120;
  n.stress=Heart.Limit(n.stress-6);n.next=clock;
  string msg=First(a)+" делится "+(item==1?"водой":"едой")+" с товарищем по группе • "+First(receiver);
  m.Log(msg);n.Log(msg);Tell(msg);m.Begin(TaskKind.Pack,clock,3);LockEvent(5);return true;
 }
}
}
