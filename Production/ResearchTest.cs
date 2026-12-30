using System;
using System.Linq;
using BattleClones;
partial class Functional {
 static void Applied(){
  Check(Enumerable.Range(1,100).Count(n=>Game.AdvanceCount(0,n)==2)==15&&Game.AdvanceCount(3,15)==2&&Game.AdvanceCount(3,16)==1,"Double breakthrough on exactly 15 of 100 results");
  Check(Game.AdvanceCount(6,15)==1&&Game.AdvanceCount(7,1)==0,"Breakthrough never exceeds final project");
  var g=Create(2);var a=Landing(g);g.J.data=a.pos;g.Act(g.Preview(a,"Plans",a.pos));int bank=g.Op.lp;
  Check(g.T.research==0&&g.Op.researchRoll==0,"Carrying the data alone does not roll or unlock anything");
  Return(g);g.RecoverPlans(true);
  Check(g.Op.delivered&&g.Op.discoveriesMade==2&&g.T.research==2&&g.Op.researchRoll==11&&g.Op.lp==bank,"Seed 2 delivers two consecutive projects once at no cost");
  Check(g.Dock()&&g.AntiIssue&&g.CanRocket&&!g.Online(Game.Energy),"Both projects active at next briefing");
  g=Create(2);g.T.research=6;a=Landing(g);g.J.data=a.pos;g.TakeCache(a,true);Return(g);
  Check(g.Op.discoveriesMade==1&&g.T.research==7&&g.Dock()&&g.J.data==-1&&g.FindPlans()<0,"Last project caps a double and removes future data");
  g=Create(2);a=Landing(g);g.J.data=a.pos;g.TakeCache(a,true);g.Op.triggered=false;g.Resolve(false);
  Check(!g.Op.delivered&&g.Op.evac.Contains(a.id)&&g.T.research==0&&g.Op.researchRoll==0,"Withdrawal does not grant research even with the carrier");
  g=Create();g.J.next=g.T.route.First(j=>j.next!=null).next;a=Landing(g);g.J.data=a.pos;g.TakeCache(a,true);Return(g);
  Check(g.Op.screen=="drop"&&g.T.research==0&&g.Op.courier==a.id&&g.FindPlans()<0,"Major operation keeps courier and defers research until the second lift");
  g.Op.screen="";g.J.landing="Contested";g.Deploy();g.s.phase="squad";Return(g);
  Check(g.Op.delivered&&g.T.research==1,"One ordinary unlock on final successful extraction");
  g=Create();g.Op.grenadier[0]=true;
  Check(!g.IssueOK(0)&&!g.Prepare()&&!g.SelectPrimary(0,"psycho")&&!g.SelectPrimary(3,"alt"),"Locked issue rejected in equipment and deployment");
  g.T.research=1;g.Op.incendiary[0]=true;
  Check(!g.IssueOK(0)&&!g.AntiIssue&&!g.CanRocket,"Sidearms alone grant neither incendiaries nor anti-armour weapons");
  g.Op.incendiary[0]=false;g.T.research=3;g.Op.shells[3]=true;
  Check(!g.IssueOK(3)&&g.SelectPrimary(3,"alt")&&g.Primary(3)=="beam","Energy available one project before advanced armour");
  g.T.research=4;
  Check(g.IssueOK(3)&&!g.SelectPrimary(0,"psycho"),"Armour online before incendiaries");
  g=Create();g.T.research=5;g.Op.incendiary[0]=g.Op.grenadier[0]=g.Op.grenadier[1]=true;g.Op.extra[0]=7;
  Check(g.CostOf(0)==3&&g.CostOf(1)==1,"Incendiary conversion, smoke and grenade pistol each cost 1 LP per clone");
  a=Landing(g);var m=g.s.units[1];
  Check(a.kit.incendiary&&a.kit.smoke==2&&a.kit.frags==1&&a.kit.loaded==2&&a.kit.LooseOrLoaded==4,"Assault carries one loose and three loaded incendiaries plus separate smoke");
  Check(!m.kit.incendiary&&m.kit.loaded==1&&m.kit.LooseOrLoaded==2&&!g.Menu(m).Contains("Throw"),"Medic splits two frags between pistol and rifle with none throwable");
  var b=g.b;b.terrain=Enumerable.Repeat("open",b.N).ToArray();b.edges.Clear();
  int p=b.P(14,10);a.pos=b.P(4,10);m.pos=b.P(10,11);
  var z=g.Pack.First();z.pos=p;z.hidden=false;z.max=z.hp=100;z.stats["Control"]=0;
  b.Index(g.s);g.UpdateSight();a.stats["Combat"]=30;
  Check(g.Preview(a,"Throw",p).weapon=="incendiary"&&g.Preview(a,"Launch",p).weapon=="incendiary"&&g.Preview(m,"Launch",p).weapon=="frag","One selection applies to throws and rifle launches for this clone only");
  a.kit.slot=1;
  Check(!g.Menu(a).Intersect(new[]{"Aim","Burst","Fire","Sabotage"}).Any()&&g.Preview(a,"Launch",b.P(16,10)).Valid&&!g.Preview(a,"Launch",b.P(17,10)).Valid,"Pistol allows launch only, maximum range 12");
  var o=g.Preview(a,"Launch",p);
  Check(o.Valid&&o.weapon=="incendiary"&&g.Act(o)&&g.lastImpact==p&&g.Op.grenades==1&&a.Gun.rounds==0&&a.kit.loaded==2,"Pistol uses one matching round and counts it once for replenishment");
  int duration=b.fire[p];
  Check(z.burn>0&&z.hp<100&&duration>=1&&duration<=3&&b.fire[p+3]>0&&b.fire[p+4]==0,"Incendiary radius three, failed Control ignites, ground burns for d3 rounds");
  int hp=m.hp;var move=g.Preview(m,"Move",b.P(12,11));
  Check(move.Valid&&g.CrossesFire(m,move.path)&&g.Act(move)&&hp>m.hp&&hp-m.hp<=3,"A friendly crossing into the flames takes one d3 hit");
  a.ap=2;g.Refill();a.line.feats.Add("Rapid Reload");
  Check(a.Gun.rounds==0&&g.Act(g.Preview(a,"Reload",a.pos))&&a.Gun.rounds==1&&a.kit.frags==0&&a.ap==0&&!g.Menu(a).Contains("Throw"),"Resupply cannot create grenades and pistol reload consumes one loose round and two AP");
  a.Gun.rounds=0;a.ap=2;
  Check(!g.Preview(a,"Reload",a.pos).Valid&&!g.Menu(a).Contains("Launch"),"Empty grenade pistol cannot take rounds from the rifle");
  z.burn=0;hp=z.hp;g.End();
  Check(z.hp<hp&&hp-z.hp<=3,"Burning ground hurts a stationary hostile on its turn");
  g.End();for(int i=1;i<duration;i++){g.End();g.End();}
  Check(b.activeFire==0&&b.fire.All(n=>n==0)&&b.fireSource.All(u=>u==null),"Ground fire and ownership expire on schedule");
  g=Create();g.J.site=2;g.T.research=7;g.Op.frames[0]=Rig.Grunt;g.Op.incendiary[0]=true;
  a=Landing(g);Check(a.frame&&a.kit.incendiary&&a.kit.LooseOrLoaded==6&&a.kit.guns[1].id=="flamer","Frame adds two matching incendiaries and supplies its own sidearm");
 }
}
