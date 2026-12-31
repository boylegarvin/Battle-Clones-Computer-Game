using System;
using System.Linq;
using BattleClones;
partial class Functional {
 static Game MetalDrop(string asset,int enemy=3){
  var g=Create(47,true);g.T.research=9;g.TrialEnemy(enemy);g.Recommend();g.Op.screen="kit";
  if(!g.Requisition(asset))throw new Exception("Trial issue "+asset);
  int lp=g.Op.lp-g.Price;
  Landing(g);Clearances(g);
  if(g.Op.lp!=lp||g.Squad.Any(a=>!g.Aboard(a)))throw new Exception("Crew landing");
  return g;
 }
 static void HeavyMetal(){
  Check(string.Join(",",Enumerable.Range(1,20).Select(Game.HeavyChance))=="0,0,0,5,5,15,15,15,15,15,30,30,30,30,30,45,45,45,45,0","Heavy chances by assignment, including reserved finale");
  var g=Create(47,true);g.Op.screen="kit";g.Recommend();
  Check(Game.Projects.Length==9&&g.Price==0&&g.CanAsset("APC")&&!g.Requisition("MBT")&&!g.Requisition("Goliath"),"Kestrel APC entitlement preserves both research locks");
  g.J.issued=false;g.T.research=8;
  Check(g.Requisition("APC")&&g.Price==6&&g.Requisition("MBT")&&g.Price==9&&!g.Requisition("Manticore"),"Heavy Vehicles unlocks two exclusive hulls");
  g.T.research=9;
  Check(g.Requisition("Manticore")&&g.Price==10&&g.Requisition("Goliath")&&g.Price==12&&g.Requisition("")&&g.Price==0,"Project 09 walker rates and infantry replacement");
  g.Op.lp=8;Check(!g.Requisition("MBT")&&g.Op.asset=="","Cannot overspend on a hull");
  g.J.parks[0]=-1;g.Op.asset="APC";Check(!g.Prepare(),"Manifest rejects unavailable landing clearance");
  int count=0;
  foreach(string id in Game.Assets)for(int i=0;i<8;i++){
   g=MetalDrop(id,i);var family=Game.Family(g.J.faction);
   if(g.Pack.Any(w=>!family.Contains(w.role))||g.Pack.Count(e=>e.tier==2)!=1||
      g.WaveParty().Any(r=>!family.Contains(r)||g.kit.roles[r].tier==2))throw new Exception("Trial faction "+i);
   if(g.Squad.Count(u=>u.Mounted)!=(Game.Walker(g.APC)?1:2))throw new Exception("Station count");
   if(g.Requisition("")||g.Treat(0))throw new Exception("Post-launch changes");
   var foe=g.Pack.Single(e=>e.tier==2);foe.spotted.Add(g.APC.id);
   g.End();int budget=40;
   while(g.s.phase=="pack"&&budget-->0)g.Enemy();
   if(budget<=0)throw new Exception("Stalled opponent "+i);Clearances(g);count++;
  }
  Check(count==32,"All 32 matchups deploy, preserve faction, exclude heavies from waves and resolve an enemy phase");
  g=MetalDrop("Goliath");var pilot=g.Crew("Driver");var h=g.APC;var z=Tank(g);z.max=z.hp=200;
  Check(g.Menu(pilot).Contains("Drive")&&g.Menu(pilot).Contains("Cannon")&&!g.Menu(pilot).Contains("Gunner")&&!g.Vacancy(h),"One walker pilot drives and fires without passengers");
  Check(g.Act(g.Preview(pilot,"Cannon",z.pos))&&h.Gun.rounds==9&&h.breech&&!g.Preview(pilot,"Cannon",z.pos).Valid&&!g.Preview(pilot,"Breech",pilot.pos).Valid,"Railgun requires two AP to cycle");
  Check(g.Act(g.Preview(pilot,"Rockets",z.pos))&&h.kit.guns[1].rounds==6&&g.Op.grenades==0,"Goliath spends two missiles without charging grenade LP");
  pilot.ap=2;Check(g.Act(g.Preview(pilot,"Breech",pilot.pos))&&pilot.ap==0&&!h.breech&&h.Gun.rounds==9,"Rail cycle uses both AP without creating ammunition");
  Check(!g.ReactionZone(z,pilot.pos),"Siege walker has no shock tank overwatch");
  g=MetalDrop("MBT");var gun=g.Crew("Gunner");z=Tank(g);z.hp=100;
  Check(g.Act(g.Preview(gun,"Cannon",z.pos))&&!g.Preview(gun,"Cannon",z.pos).Valid&&g.Act(g.Preview(gun,"Coax",z.pos))&&g.APC.kit.guns[1].rounds==94,"Tank shock cannon once per round plus six-round coax burst");
  g=MetalDrop("Manticore");pilot=g.Crew("Driver");z=Tank(g);z.hp=100;
  Check(g.Act(g.Preview(pilot,"Rockets",z.pos))&&!g.Preview(pilot,"Rockets",z.pos).Valid&&g.APC.kit.guns[1].rounds==11,"Manticore fires one missile per round");
  g.Damage(g.APC,90,z,true,false,2);Clearances(g);
  Check(!pilot.Mounted&&g.APC.dead,"Destroyed walker ejects the pilot to a free square");
  g=Lane("Scheduled","Spider");var a=g.Selected;g.J.quiet=false;g.s.round=1;
  Check(g.Act(g.Preview(a,"Switch",a.pos))&&a.ap==1&&a.kit.slot==1&&g.Act(g.Preview(a,"Switch",a.pos))&&a.kit.slot==0&&a.ap==0,"One AP switching to sidearm and one AP back");
  g=Lane("Scheduled","Canine");a=g.Selected;z=g.Pack.Single();z.spotted.Add(a.id);int pos=a.pos;
  Check(!g.Menu(a).Contains("Hide")&&!g.Preview(a,"Hide",pos).Valid&&!g.Preview(a,"Sneak",pos).Valid,"No separate Hide or disappearing in the open");
  g.b.smoke[pos]=2;
  Check(g.Act(g.Preview(a,"Sneak",pos))&&a.ap==1&&a.pos==pos&&!z.spotted.Contains(a.id),"Sneak on own square breaks pursuit in smoke");
  g=Create();g.Op.screen="kit";var seat=g.T.seats[0];seat.hp=1;seat.line.stress=1;seat.trauma=true;
  int bank=g.Op.lp;
  Check(g.Treat(0)&&seat.hp==g.Maximum(seat.line)&&seat.line.stress==1&&seat.trauma&&!g.Treat(0)&&g.Op.lp==bank-1,"Full preflight treatment costs one LP exactly once and only restores HP");
  seat.hp=3;seat.lost=true;Check(!g.Treat(0),"Cannot purchase treatment for a lost clone");
  seat.lost=false;g.Op.lp=0;Check(!g.Treat(0)&&seat.hp==3,"Medbay cannot create debt");
  g=Lane();a=g.Selected;g.J.quiet=false;g.s.round=1;var patient=g.Squad.Skip(1).First();patient.hp=0;patient.burn=1;patient.cauterized=true;patient.igniter="fire";a.kit.gel=2;
  a.stats["Control"]=0;a.reroll=0;
  Check(g.Act(g.Preview(a,"Stabilize",patient.pos))&&a.line.stabilized==0&&patient.burn==1&&patient.hp==0,"Failed stabilization leaves casualty burning");
  a.stats["Control"]=40;a.ap=2;
  Check(g.Act(g.Preview(a,"Stabilize",patient.pos))&&a.line.stabilized==1&&patient.burn==0&&patient.hp==1&&patient.igniter==null&&!patient.cauterized,"Successful stabilization also clears fire and attribution");
  g=Lane("Scheduled","Spider");a=g.Selected;z=g.Pack.Single();z.kit.armour="none";z.hp=100;g.J.quiet=false;g.s.round=1;
  a.reroll=0;a.focus=0;
  var preview=g.Preview(a,"Fire",z.pos);if(!preview.Valid)throw new Exception(preview.error);
  uint seed=1;
  for(;seed<10000;seed++){
   g.s.rng=seed;if(Enumerable.Range(0,preview.pool).Count(j=>g.Die()>=5)==3)break;
  }
  int roll=g.Die();g.s.rng=seed;
  Check(seed<10000&&a.Gun.id=="rifle"&&g.Act(preview)&&z.hp==100-roll-2,"Three rifle successes against a Star Spider resolve as d6 + 2");
  g.s.rng=seed;z.hp=100;z.dodge=2;
  Check(g.Act(g.Preview(a,"Fire",z.pos))&&z.hp==100-roll,"After dodge, a single success deals base damage");
  Check(!g.Options(a.line).Contains("Follow Through"),"Follow Through unavailable to non-snipers");
  a.role=a.line.role="Sniper";a.stats["Combat"]=40;
  Check(g.Options(a.line).Contains("Follow Through"),"Sniper promotion offers Follow Through");
  a.line.feats.Add("Follow Through");a.ap=2;z.hp=100;
  Check(g.Act(g.Preview(a,"Aim",z.pos))&&a.ap==0&&z.Ready,"Aimed nonlethal hits give no AP");
  a.ap=2;z.hp=1;
  Check(g.Act(g.Preview(a,"Aim",z.pos))&&z.dead&&a.ap==1,"Sniper Aim kill returns exactly one AP");
 }
}
