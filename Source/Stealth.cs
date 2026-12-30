using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public bool Inserting{get{return Field&&J.quiet;}}
  public IEnumerable<Unit> Visible{get{return Pack.Where(v=>!v.unseen);}}
  public Unit SeenAt(int p){var v=At(p);return v!=null&&v.unseen?null:v;}
  public int SneakRange(Unit u){return u.Has("Stealth Master")?4:3;}
  public string Visibility(Unit u){
   if(!Field||u.enemy||u.Sentry||!u.Ready)return "";
   if(u.cloaked)return "CLOAKED";if(u.shield)return "SHIELDED";
   if(u.Mounted)return Walker(APC)?"PILOT":u.station.ToUpperInvariant();
   if(u.Vehicle)return "HULL";
   return Pack.Any(e=>e.spotted.Contains(u.id))?"EXPOSED":u.exposed?"CONCEALED":"HIDDEN";
  }
  public static string Awareness(Unit e){return e.awareness==0?"Unaware":e.awareness==1?"Suspicious":"Alerted";}
  public bool Silent(Unit u){return !u.enemy&&!u.Sentry&&(u.Gun.id=="blaster"||u.Gun.id=="carbine"||u.kit.silenced&&u.kit.slot==0);}
  public int Radius(Unit u,string key){
   switch(key){
    case "Move":case "Break":case "Force":return u.kit.armour=="tortoise"?7:5;
    case "Pack up":case "Set up":return 5;
    case "Reload":case "Load tube":case "Switch":case "Work":case "Plans":case "Salvage":case "Dispense":case "Stimgel":case "Stabilize":case "Cut link":return 2;
    case "Smoke":case "Throw":case "Knife":case "Plasma":return 2;
    case "Coax":case "Rockets":case "Drive":case "Cannon":case "Salvo":case "Strike":case "Missile":case "LATW":return 50;
    case "Launch":return 16;
    case "Supply":return 12;
    case "Jet":return 12;
    case "Spread":case "Fire":case "Aim":case "Burst":case "Sabotage":
     if(Silent(u))return 0;
     if(u.Gun.id=="cannon"||u.Gun.id=="beam")return 20;
     if(key=="Burst")return 16;
     return u.Gun.id=="pistol"||u.Gun.id=="auto"?8:12;
   }
   return 0;
  }
  public bool Hostile(string key){return new[]{"Fire","Spread","Burst","Aim","Knife","Throw","Launch","Missile","Plasma","Strike","LATW","Cannon","Salvo","Coax","Rockets","Sabotage"}.Contains(key);}
  public bool Hears(int p,int q,int radius){return radius>=50||radius>0&&b.D(p,q)+(b.Physical(p,q)<0?5:0)<=radius;}
  public void Noise(int p,int radius){
   if(!Field||p<0||radius==0)return;
   if(radius>=8)AlarmRaised(p);
   foreach(var e in Pack)if(Hears(p,e.pos,radius+(e.role=="Canine"||e.role=="Hound"?2:0))){
    e.awareness=Math.Max(e.awareness,radius>=8?2:1);
    e.interest=p;e.searchAge=0;
   }
  }
  bool Sighted(Unit e,int p){
   return e.buried==0&&b.Cells(e,e.pos).Any(q=>b.D(q,p)<=(e.awareness==2?24:12)&&b.Sight(q,p)>=0);
  }
  public bool CanHide(Unit u){
   return b.smoke[u.pos]>0||!Pack.Any(e=>!e.unseen&&Sighted(e,u.pos)&&b.Sight(e.pos,u.pos)==0);
  }
  public int SneakDice(Unit v,int at,bool careful){
   if(v.Sentry)return 0;
   int pool=v.stats["Control"]-Penalty(v)+(careful?1:0);
   if(v.role=="Sniper"||v.role=="Raptor"||v.role=="Stalker"||v.role=="Assassin")pool++;
   if(v.kit.armour=="wraith")pool++;
   if(v.Has("Stealth Specialist"))pool++;
   if(v.Has("Stealth Master"))pool++;
   if(b.smoke[at]>0||b.terrain[at]=="fence"||Field&&front.darkSites.Contains(J.site))pool++;
   return pool;
  }
  public int Detection(Unit u){
   return Math.Max(0,u.stats["Control"]-Penalty(u)+(u.Has("Alertness")?1:0)+(u.role=="Canine"||u.role=="Hound"?1:0));
  }
  bool Beats(Unit eye,Unit mover,int p,bool careful,int extra){
   int cover=b.Sight(eye.pos,p);
   int sneak=SneakDice(mover,p,careful)+(cover>0?1:cover==0&&b.D(eye.pos,p)<=6?-1:0);
   if(sneak<=0)return true;
   int a=Hits(Dice(sneak)),d=Hits(Dice(Detection(eye)+extra));
   if(!eye.unseen&&!mover.unseen)Log(eye.name+" • detect "+d+" vs "+mover.name+" stealth "+a+(d>a?" • spotted":" • undetected"));
   return d>a;
  }
  void Spot(Unit e,Unit u){
   if(u.cloaked)return;
   if(!e.spotted.Contains(u.id)){
    e.spotted.Add(u.id);u.exposed=true;
    if(!e.unseen||!Pack.Any(a=>a!=e&&a.unseen&&a.spotted.Contains(u.id)))Log(u.name+" spotted • "+(e.unseen?"unknown observer":e.name));
    foreach(var other in Pack.Where(z=>z!=e&&b.D(z.pos,e.pos)<=(e.role=="Drone"&&z.role=="Drone"?20:e.role=="Vitarch"||e.role=="Shaper"?15:6))){
     other.awareness=2;other.interest=u.pos;other.searchAge=0;
    }
   }
   e.awareness=2;e.interest=u.pos;e.searchAge=0;J.contact=true;AlarmRaised(u.pos);
  }
  public void UpdateSight(){
   if(!Field)return;
   var team=Ground.ToArray();
   foreach(var e in Pack){
    e.spotted.RemoveAll(id=>!team.Any(u=>!u.cloaked&&u.id==id&&Sighted(e,u.pos)));
    bool near=team.Any(u=>Distance(e,u)<=1&&b.Sight(u.pos,e.pos)>=0);
    if(near&&e.buried==0)e.hidden=false;
    bool see=e.buried==0&&(!e.hidden||e.tracked>=Op.clock)&&team.Any(u=>b.Cells(u,u.pos).Any(q=>b.Cells(e,e.pos).Any(p=>b.D(q,p)<=30&&b.Sight(q,p)>=0)));
    if(s.phase=="deploy"&&!Op.locked){e.seen=false;e.marker=-1;}
    if(!see&&!e.unseen&&e.seen)e.marker=e.memory;
    e.unseen=!see;
    if(see){e.seen=true;e.memory=e.pos;e.marker=-1;}
    else if(e.marker>=0&&team.Any(u=>b.D(u.pos,e.marker)<=1)&&e.pos!=e.marker)e.marker=-1;
   }
   b.Index(s);
  }
  void Observe(Unit u,Order o){
   if(!Field||u.enemy||!u.Ready)return;
   int n=Radius(u,o.key);bool walk=Walk(o.key),sneak=o.key=="Sneak",hide=sneak&&CanHide(u);
   if(walk&&o.path.Count==0)return;
   var cells=walk?o.path:new List<int>{u.pos};
   foreach(int p in cells)Noise(p,n);
   if(u.cloaked||o.weapon=="blaster"||!walk&&!hide&&n==0&&!Hostile(o.key))return;
   foreach(var e in Pack){
    bool lost=hide&&e.spotted.Remove(u.id);
    if(e.spotted.Contains(u.id)){foreach(int q in cells)if(Sighted(e,q))e.interest=q;continue;}
    int point=(lost?new List<int>{u.pos}:cells).Where(p=>Sighted(e,p)).OrderBy(p=>b.Sight(e.pos,p)).DefaultIfEmpty(-1).First();
    if(point<0)continue;
    bool obvious=!hide&&!sneak&&(walk||n>=8||o.key=="Jet");
    if(obvious||b.D(e.pos,point)<=1||Beats(e,u,point,sneak&&o.path.Count==1,0)){
     Spot(e,u);e.interest=cells.Last(q=>Sighted(e,q));
    }
   }
   if(hide)Log(u.name+" • "+Visibility(u));
  }
  void Listen(Unit e){
   if(e.searched)return;
   e.searched=true;
   foreach(var u in Ground){
    if(u.cloaked||!Sighted(e,u.pos))continue;
    if(e.spotted.Contains(u.id)){e.interest=u.pos;continue;}
    if(u.Vehicle||Distance(e,u)<=1||u.Sentry&&!u.hold||(e.awareness>0||Distance(e,u)<=4)&&Beats(e,u,u.pos,false,0))Spot(e,u);
   }
  }
  void PatrolDetection(Unit e,int start){
   if(!e.hidden||e.buried>0||e.pos==start)return;
   foreach(var v in Squad.Where(u=>u.Ready&&!u.Mounted&&Distance(u,e)<=8&&b.Sight(u.pos,e.pos)>=0)){
    if(Beats(v,e,e.pos,false,0)){
     e.hidden=false;Log(v.name+" detected movement at "+b.Label(e.pos));return;
    }
   }
  }
  void Search(Unit u,bool tracker){
   int count=0;
   var targets=Pack.Where(e=>e.unseen&&Distance(e,u)<=(tracker?12:8)&&b.Physical(u.pos,e.pos)>=0).ToList();
   if(tracker){
    int pool=Detection(u)+1+(u.Has("Enhanced Detection")?1:0);
    int n=Test(u,pool,"Motion tracker",false);
    if(n<3){Log(n==0?"Scan failed":targets.Count==0?"No signatures":n==1?"Motion detected":targets.Count+" concealed contacts");return;}
   }
   foreach(var e in targets){
    if(!tracker&&(b.Sight(u.pos,e.pos)<0||e.buried>0||!Beats(u,e,e.pos,false,0)))continue;
    count++;e.tracked=Op.clock+1;e.marker=e.pos;
    if(!tracker)e.hidden=false;
    Log((e.buried>0?"Underground":e.name)+" • "+b.Label(e.pos));
   }
   if(count==0)Log("No contacts identified");
   UpdateSight();
  }
  void Smoke(Order o){
   o.actor.kit.smoke--;Op.grenades++;
   int life=Die(3)+1;
   for(int q=0;q<b.N;q++)if(!b.Solid(q)&&b.D(o.cell,q)<=3&&b.Physical(o.cell,q)>=0)b.smoke[q]=Math.Max(b.smoke[q],life);
   Log("Smoke • radius 3 • "+life+" rounds");
  }
  // True positions are checked only after an order has been committed.
  bool Intercept(Order o){
   var u=o.actor;
   if(!Field||u.enemy||!(Walk(o.key)||o.key=="Jet"||o.key=="Set up"))return false;
   var path=Walk(o.key)?o.path:new List<int>{o.cell};
   int prev=u.pos;
   for(int i=0;i<path.Count;i++){
    int p=path[i];var blocker=At(p);
    if(Walk(o.key)&&prev%b.W!=p%b.W&&prev/b.W!=p/b.W){
     foreach(int side in new[]{prev/b.W*b.W+p%b.W,p/b.W*b.W+prev%b.W})
      if(b.unknown[side])blocker=At(side);
    }
    if(blocker!=null&&blocker.unseen){
     if(blocker.buried>0){blocker.buried=0;}
     blocker.hidden=false;blocker.tracked=Op.clock+1;blocker.marker=blocker.pos;
     if(Walk(o.key))Travel(u,path.Take(i));if(u.Ready)Spot(blocker,u);UpdateSight();Log("Movement interrupted • contact");
     return true;
    }
    if(Walk(o.key))prev=p;
   }
   return false;
  }
 }
}
