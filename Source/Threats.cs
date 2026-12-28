using System;
using System.Collections.Generic;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  // A straight special ends in contact. Every swept footprint, including both
  // sides of a diagonal, must fit before the enemy can commit.
  public IEnumerable<List<int>> Lanes(Unit u,bool fog=false){
   if(u.role!="Raptor"&&u.role!="Behemoth")yield break;
   bool big=u.role=="Behemoth";int min=big?4:3,max=big?6:3;
   for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
    if(dx==0&&dy==0)continue;
    int from=u.pos;var path=new List<int>();int cost=0;
    for(int n=1;n<=max;n++){
     int x=from%b.W,y=from/b.W;
     int p=b.P(x+dx,y+dy);int step=b.Fit(u,p,fog);
     if(step==0||(dx*dy!=0&&(b.Fit(u,b.P(x+dx,y),fog)==0||b.Fit(u,b.P(x,y+dy),fog)==0)))break;
     cost+=step;if(cost>Role(u).stride)break;
     path.Add(p);from=p;if(n>=min)yield return new List<int>(path);
    }
   }
  }
  public Order Rush(Unit u,List<Unit> live){
   if(u.role=="Canine")return null;
   var options=from path in Lanes(u) from target in live
    where b.Adj(u,path.Last(),target)
    orderby path.Count,Distance(u,target) select new {path,target};
   var pick=options.FirstOrDefault();if(pick==null)return null;
   int origin=u.pos;Travel(u,pick.path);
   if(!u.Ready){Finish();return new Order{actor=u,key="Move",cell=u.pos,from=origin,path=pick.path.TakeWhile(p=>p!=u.pos).Concat(new[]{u.pos}).ToList()};}
   var hit=PreviewEnemy(u,u.role=="Raptor"?"Pounce":"Gore",pick.target);
   hit.from=origin;hit.path=pick.path;u.ap--;s.contact++;
   Log(u.name+" • "+kit.weapons[hit.weapon].name+" • "+pick.path.Count+" straight • −1 AP");
   Attack(hit);Finish();return hit;
  }
  void Knockback(Unit u,Unit target,int limit=2){
   int near=b.Cells(u,u.pos).OrderBy(a=>b.D(a,target.pos)).ThenBy(a=>Math.Abs(a%b.W-target.pos%b.W)+Math.Abs(a/b.W-target.pos/b.W)).First();
   int dx=Math.Sign(target.pos%b.W-near%b.W),dy=Math.Sign(target.pos/b.W-near/b.W);
   int count=0;
   for(int j=0;j<limit;j++){
    int x=target.pos%b.W,y=target.pos/b.W,p=b.P(x+dx,y+dy);
    if(b.Fit(target,p)==0||(dx*dy!=0&&(b.Fit(target,b.P(x+dx,y))==0||b.Fit(target,b.P(x,y+dy))==0)))break;
    Travel(target,new[]{p});count++;if(!target.Ready)break;
   }
   Log(target.name+" pushed "+count+" squares");
  }
  public HashSet<int> Danger(Unit u){
   var result=new HashSet<int>();
   foreach(var path in Lanes(u,true))foreach(int q in path)foreach(int p in b.Cells(u,q))result.Add(p);
   foreach(int p in b.Cells(u,u.pos))
    for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){int a=b.P(p%b.W+i,p/b.W+j);if(!b.Solid(a)&&b.Sight(p,a)>=0)result.Add(a);}
   return result;
  }
 }
}
