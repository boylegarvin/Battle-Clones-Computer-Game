using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public class Routes {
  public int[] cost,prior;
  public List<int> Path(int p){
   var a=new List<int>();if(p<0||cost[p]==int.MaxValue)return a;
   while(prior[p]!=-1){a.Add(p);p=prior[p];}
   a.Reverse();return a;
  }
 }
 public class Board {
  public int W,H,N;
  public string[] terrain,title;
  public bool[] zone;
  public int[] occupancy,smoke,fire;
  public Unit[] fireSource;
  public int activeFire;
  public bool[] unknown;
  public HashSet<int> edges=new HashSet<int>();
  public Board(Mission m){
   W=m.width;H=m.height;N=W*H;
   terrain=Enumerable.Repeat("open",N).ToArray();title=Enumerable.Repeat("Open ground",N).ToArray();
   unknown=new bool[N];smoke=new int[N];fire=new int[N];fireSource=new Unit[N];zone=new bool[N];occupancy=new int[N];
   foreach(var t in m.terrain)for(int x=(int)t[1];x<=(int)t[3];x++)for(int y=(int)t[2];y<=(int)t[4];y++){
    terrain[P(x,y)]=(string)t[0];title[P(x,y)]=(string)t[5];
   }
   foreach(var z in m.zones)for(int x=z[0];x<=z[2];x++)for(int y=z[1];y<=z[3];y++)zone[P(x,y)]=true;
   foreach(var e in m.coverEdges)edges.Add(P(e[0],e[1])*N+P(e[2],e[3]));
  }
  public int P(int x,int y){return x<0||x>=W||y<0||y>=H?-1:x+W*y;}
  public string Label(int p){return p<0?"off board":(p%W+1).ToString("00")+" / "+(p/W+1).ToString("00");}
  public int D(int p,int q){return Math.Max(Math.Abs(p%W-q%W),Math.Abs(p/W-q/W));}
  public IEnumerable<int> Cells(Unit u,int p){
   for(int j=0;j<u.height;j++)for(int i=0;i<u.width;i++)yield return p<0?-1:P(p%W+i,p/W+j);
  }
  public void Index(State s){
   Array.Clear(occupancy,0,N);Array.Clear(unknown,0,N);
   for(int i=0;i<s.units.Count;i++)if(!s.units[i].Mounted&&(!s.units[i].dead||s.units[i].Vehicle))foreach(int p in Cells(s.units[i],s.units[i].pos)){occupancy[p]=i+1;unknown[p]=!s.units[i].dead&&s.units[i].enemy&&s.units[i].unseen;}
  }
  public bool Solid(int p){return p<0||p>=N||terrain[p]=="wall"||terrain[p]=="water"||terrain[p]=="low";}
  public int Cost(int p){return terrain[p]=="slow"||terrain[p]=="fence"?2:1;}
  public int Fit(Unit u,int p,bool fog=false){
   if(p<0||p>=N||p%W+u.width>W||p/W+u.height>H)return 0;
   int c=1,own=occupancy[u.pos];
   for(int j=0;j<u.height;j++)for(int i=0;i<u.width;i++){
    int q=p+j*W+i;if(Solid(q)||(occupancy[q]!=0&&occupancy[q]!=own&&!(unknown[q]&&fog)))return 0;
    if(!u.unstoppable)c=Math.Max(c,Cost(q));
   }
   return c;
  }
  // Called on empty terrain, so temporary troop positions never disconnect a lane.
  public Routes LandingRoutes(Unit body){
   int start=Enumerable.Range(0,N).First(p=>zone[p]&&Fit(body,p)>0);
   body.pos=start;
   return Paths(body,N*2);
  }
  // Bounded integral edge weights allow a bucket queue with stable direction ties.
  public Routes Paths(Unit u,int limit,bool fog=false){
   var r=new Routes{cost=Enumerable.Repeat(int.MaxValue,N).ToArray(),prior=new int[N]};
   var queue=new List<int>[limit+1];r.cost[u.pos]=0;r.prior[u.pos]=-1;
   queue[0]=new List<int>{u.pos};
   for(int d=0;d<limit;d++)if(queue[d]!=null)foreach(int a in queue[d]){
    if(r.cost[a]!=d)continue;
    int x=a%W,y=a/W;
    for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
     int p=P(x+i,y+j);if(p<0||r.cost[p]<=d+1)continue;
     int step=Fit(u,p,fog),v=d+step;if(step==0||v>limit||v>=r.cost[p])continue;
     if(i*j!=0&&(Fit(u,P(x+i,y),fog)==0||Fit(u,P(x,y+j),fog)==0))continue;
     r.cost[p]=v;r.prior[p]=a;
     if(queue[v]==null)queue[v]=new List<int>();queue[v].Add(p);
    }
   }
   return r;
  }
  // Integer centre ray, including both side cells on an exact corner crossing.
  public int Sight(int a,int b){return Ray(a,b,true);}
  public int Physical(int a,int b){return Ray(a,b,false);}
  int Ray(int a,int b,bool vision){
   if(a<0||b<0)return -1;
   int x=a%W,y=a/W,dx=b%W-x,dy=b/W-y,sx=Math.Sign(dx),sy=Math.Sign(dy);
   dx=Math.Abs(dx);dy=Math.Abs(dy);int i=0,j=0,mask=0;
   if(vision&&D(a,b)>1&&(smoke[a]>0||smoke[b]>0))return -1;
   while(i<dx||j<dy){
    int f=(2*i+1)*dy-(2*j+1)*dx;
    if(f==0){
     if(!Trace(P(x+sx,y),ref mask)||!Trace(P(x,y+sy),ref mask))return -1;
    }
    int prev=P(x,y);
    if(f<=0){x+=sx;i++;}if(f>=0){y+=sy;j++;}
    if(edges.Contains(prev*N+P(x,y)))mask|=1;
    if(!Trace(P(x,y),ref mask)||vision&&smoke[P(x,y)]>0&&D(a,b)>1)return -1;
   }
   return (mask&1)+(mask>>1);
  }
  bool Trace(int p,ref int mask){
   if(p<0||terrain[p]=="wall")return false;
   if(terrain[p]=="low")mask|=1;if(terrain[p]=="fence")mask|=2;
   return true;
  }
  public bool Adj(Unit u,int p,Unit v){
   foreach(int a in Cells(u,p))foreach(int b in Cells(v,v.pos))
    if(D(a,b)==1&&Sight(a,b)>=0&&
      (a%W==b%W||a/W==b/W||(!Solid(P(a%W,b/W))&&!Solid(P(b%W,a/W)))))return true;
   return false;
  }
 }
}
