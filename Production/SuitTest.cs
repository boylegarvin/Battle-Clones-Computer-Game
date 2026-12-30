using System;
using System.Linq;
using BattleClones;
partial class Functional {
 static Game SuitRange(int first,int second){
  var g=Create(2);g.T.research=7;
  if(!g.SelectSuit(0,first)||!g.SelectSuit(1,second))throw new Exception("Range issue");
  g.J.enemies=new[]{"Raptor"};g.J.starts=new[]{g.b.P(13,10)};
  g.J.faction="Remade";g.J.kind="Defend";g.J.hold=8;
  Landing(g);g.s.round=1;
  g.b.terrain=Enumerable.Repeat("open",g.b.N).ToArray();g.b.edges.Clear();
  int i=0;foreach(var u in g.Squad)u.pos=g.b.P(4,10+i++);
  var z=g.Pack.Single();z.hp=z.max=150;z.stats["Control"]=0;z.kit.armour="none";
  g.b.Index(g.s);g.UpdateSight();
  return g;
 }
 static void Powered(){
  var g=Create(2);g.T.research=6;
  for(int first=1;first<=4;first++)for(int second=1;second<=4;second++){
   var pair=Create(2);pair.T.research=7;pair.Op.incendiary[0]=true;
   if(!pair.SelectSuit(0,first)||!pair.SelectSuit(1,second)||!pair.Prepare()||
      pair.Price!=Rig.Cost[first]+Rig.Cost[second]+1||pair.s.units[0].rig!=first||pair.s.units[1].rig!=second||
      pair.s.units[0].kit.LooseOrLoaded!=(first==Rig.Grunt?6:4))throw new Exception("Frame pair "+first+"/"+second);
  }
  Check(true,"All 16 ordered suit pairs including duplicate patterns can deploy with correct ammunition and price");
  Check(!g.SelectSuit(0,Rig.Hammer),"All frame patterns require project 07");
  g.Op.frames[0]=Rig.Medic;Check(!g.Prepare(),"No forged research bypass");
  g.T.research=7;g.J.site=4;
  Check(!g.SelectSuit(1,Rig.Shadow)&&!g.Prepare(),"Indoor manifest rejects all frame types");
  g=Create(2);g.T.research=7;g.Op.grenadier[0]=true;
  Check(g.SelectSuit(0,Rig.Shadow)&&!g.Op.grenadier[0]&&g.SelectSuit(1,Rig.Medic)&&g.Price==8,"Shadow and Medic cost 4 LP each and replace sidearm");
  Check(!g.SelectSuit(2,Rig.Grunt)&&!g.SelectSuit(5,Rig.Medic)&&g.Suits==2,"Reject third suit or unassigned pilot");
  g.Op.frames[2]=Rig.Grunt;Check(!g.Prepare(),"Two-slot limit enforced outside UI");g.Op.frames[2]=0;
  Check(g.SelectSuit(0,Rig.Hammer)&&g.Price==10&&g.SelectSuit(0,0)&&g.Price==4,"Changing and removing powered armour reprices the manifest");
  g.Op.shells[3]=true;Check(g.SelectSuit(3,Rig.Grunt)&&!g.Op.shells[3]&&g.Price==8,"Suit removes Tortoise armour and cost");
  g.Op.auto[1]=true;Check(!g.Prepare(),"Sidearm conflict rejected");g.Op.auto[1]=false;
  g.Op.lp=7;Check(!g.Prepare()&&g.Op.lp==7,"Insufficient LP never deducts partial issue");
  g=Create(47,true);g.T.research=7;g.Recommend();g.SelectSuit(0,Rig.Hammer);g.SelectSuit(1,Rig.Shadow);
  int bank=g.Op.lp;var a=Landing(g);var m=g.s.units[1];
  Check(g.Squad.Count(u=>u.Mounted)==2&&g.Squad.All(u=>u.Mounted!=u.frame)&&!g.Menu(a).Contains("Board"),"Two pilots stay outside the APC and the other two crew it");
  Check(g.Op.lp==bank-10&&g.Op.spend==10&&a.tier==1&&m.tier==1,"Only issue fees charged and both pilots stay Tier 1");
  Check(a.max==18&&m.max==12&&a.hp==18&&a.kit.armour=="warsuit"&&m.kit.armour=="lightframe","Starhammer +6 HP and Shadow +2 HP on original clones");
  Check(g.kit.armour["warsuit"].SequenceEqual(new[]{2,2,2,2,99,99})&&g.kit.armour["lightframe"].SequenceEqual(new[]{1,1,1,1,1,99}),"Heavy and light armour use published X/Y profiles");
  var tank=Tank(g);g.b.terrain=Enumerable.Repeat("open",g.b.N).ToArray();g.b.edges.Clear();
  m.pos=tank.pos+g.b.W*3;g.b.Index(g.s);
  Check(g.Act(g.Preview(m,"Cloak",m.pos))&&g.Act(g.Preview(m,"Move",m.pos+1))&&tank.reaction!=g.s.round&&!tank.spotted.Contains(m.id),"Cloak prevents tank reaction fire and direct sighting");
  g=SuitRange(Rig.Hammer,Rig.Medic);a=g.s.units[0];m=g.s.units[1];var z=g.Pack.Single();
  Check(g.Act(g.Preview(a,"Shield",a.pos))&&a.shield&&a.charges==1&&!g.Menu(a).Contains("Shield"),"Shield arms for 1 AP and cannot stack");
  int hp=a.hp;g.Damage(a,1,null,true,attack:false);
  Check(a.shield&&a.hp==hp-1,"Environmental damage bypasses a waiting shield without consuming it");
  g.Damage(a,4,z,true);Check(!a.shield&&a.hp==hp-1,"Small hit consumes shield and is fully absorbed");
  g.Act(g.Preview(a,"Shield",a.pos));g.Damage(a,4,z,false,false,2);
  Check(a.hp==hp-4&&!a.shield&&a.charges==0&&!g.Menu(a).Contains("Shield"),"Tier 2 doubles first, shield absorbs five, armour bypassed");
  a.ap=2;int pool=a.stats["Combat"];a.Gun.id="amr";a.Gun.rounds=5;
  Check(g.Preview(a,"Aim",z.pos).pool==pool+1-1,"Stable AMR aim retains T1 target penalty only");
  a.stats["Combat"]=22;
  var near=g.Preview(a,"Missile",a.pos+18);
  Check(near.Valid&&!g.Preview(a,"Missile",a.pos+19).Valid&&near.info.Contains("blast 3"),"Micromissile reaches 18 squares with blast 3");
  hp=z.hp;int clips=a.Gun.rounds;
  Check(g.Act(g.Preview(a,"Missile",z.pos))&&hp-z.hp>=2&&hp-z.hp<=12&&a.Gun.rounds==clips&&a.kit.guns[1].rounds==1&&a.ap==1,"Missile deals 2d6 and consumes only the suit round");
  Check(!g.Preview(a,"Missile",z.pos).Valid&&!g.Menu(a).Contains("Switch")&&g.Op.grenades==0,"No second missile in this round and no grenade charge");
  g.End();g.End();
  Check(g.Act(g.Preview(a,"Missile",z.pos))&&a.kit.guns[1].rounds==0,"One more missile next round");
  g.Refill();Check(a.kit.guns[1].rounds==0&&!g.Menu(a).Contains("Missile")&&a.charges==0,"Resupply cannot replace missiles or shield charges");
  z.pos=a.pos+1;z.kit.armour="plate";g.b.Index(g.s);hp=z.hp;
  var blade=g.Preview(a,"Plasma",z.pos);
  Check(blade.Valid&&g.kit.weapons[blade.weapon].pierce&&g.Act(blade)&&z.burn>0&&z.hp<hp&&!g.Menu(a).Contains("Knife"),"Plasma blade bypasses armour and forces ignition on failed Control");
  g=SuitRange(Rig.Medic,Rig.Grunt);a=g.s.units[0];m=g.s.units[1];z=g.Pack.Single();
  Check(a.hp==16&&m.hp==13&&m.kit.guns[1].rounds==10&&m.kit.LooseOrLoaded==4&&g.Menu(m).Contains("Jet")&&!g.Menu(a).Contains("Jet"),"Grunt retains jet, ten fuel and two bonus grenades • Medic +4 HP");
  Check(!g.Preview(m,"Inject",m.pos).Valid&&!g.Preview(a,"Dispense",m.pos).Valid,"No wasted treatments at full health");
  int gel=m.kit.gel;m.ap=0;m.hp=1;
  Check(g.Act(g.Preview(m,"Inject",m.pos))&&m.hp>=5&&m.hp<=10&&m.charges==1&&m.ap==0&&m.kit.gel==gel,"Free d6+3 Grunt injection uses no personal gel even after last AP");
  m.hp=1;g.Act(g.Preview(m,"Inject",m.pos));
  Check(!g.Menu(m).Contains("Inject")&&m.charges==0,"Only two injections per assignment");
  a.hp--;a.kit.gel=0;
  Check(!g.Preview(a,"Dispense",a.pos).Valid&&!g.Preview(a,"Dispense",g.s.units[2].pos).Valid,"Suit dispenser cannot treat self or a distant patient");
  for(int i=0;i<5;i++){a.ap=2;m.hp=1;if(!g.Act(g.Preview(a,"Dispense",m.pos))||a.ap!=1||m.hp<5)throw new Exception("Treatment "+i);}
  Check(a.charges==0&&!g.Menu(a).Contains("Dispense")&&a.kit.gel==0,"Five adjacent 1 AP treatments independent of personal medical supplies");
  m.hp=0;a.ap=2;a.kit.gel=1;
  var med=g.Preview(a,"Stabilize",m.pos);
  Check(med.Valid&&med.pool==a.stats["Control"]+1&&med.ap==2,"Diagnostic scanner grants one medical Control die without replacing Stabilize");
  m.hp=1;
  Check(g.Act(g.Preview(a,"Switch",a.pos))&&a.Gun.id=="pulse"&&a.Gun.rounds==30,"Medic pulse rifle is the integrated secondary");
  a.ap=2;Check(g.Act(g.Preview(a,"Burst",z.pos))&&a.Gun.rounds==24&&!g.Menu(a).Contains("Reload"),"Pulse burst spends six rounds and no spare magazines are invented");
  g=SuitRange(Rig.Shadow,Rig.Grunt);a=g.s.units[0];z=g.Pack.Single();
  z.spotted.Add(a.id);z.pos=a.pos+1;g.b.Index(g.s);
  Check(g.Act(g.Preview(a,"Cloak",a.pos))&&a.ap==1&&!z.spotted.Contains(a.id)&&!g.Engaged(a)&&g.Visibility(a)=="CLOAKED","Cloak breaks existing visual contact even in melee");
  Check(g.Act(g.Preview(a,"Move",a.pos-1))&&z.interest==a.pos&&!z.spotted.Contains(a.id),"Movement can be heard without exposing the cloaked pilot");
  g.Damage(a,1,z);Check(a.cloaked,"Armour-negated hit preserves cloak");
  g.Damage(a,1,z,true);Check(!a.cloaked,"Actual HP loss ends cloak");
  a.ap=2;a.kit.slot=1;a.stats["Combat"]=20;g.Act(g.Preview(a,"Cloak",a.pos));
  Check(g.Act(g.Preview(a,"Fire",z.pos))&&!a.cloaked&&a.Gun.rounds==19&&!z.spotted.Contains(a.id)&&g.Radius(a,"Fire")==0,"Blaster breaks cloak silently without disclosing position");
  a.ap=2;
  Check(!g.Menu(a).Contains("Cloak")&&g.Preview(a,"Aim",z.pos).pool==22&&g.kit.weapons["blaster"].range==16,"Two cloaks and one enhanced targeting die");
  z.pos=a.pos+16;g.b.Index(g.s);g.UpdateSight();
  var edge=g.Preview(a,"Aim",z.pos);
  z.pos++;g.b.Index(g.s);g.UpdateSight();
  Check(edge.Valid&&edge.range==16&&!g.Preview(a,"Aim",z.pos).Valid,"Blaster targets stop at sixteen squares");
  g=Create(2);g.T.research=7;g.Op.chosen=Enumerable.Repeat(true,6).ToArray();
  g.Op.wraith[4]=true;
  Check(g.SelectSuit(4,Rig.Medic)&&g.SelectSuit(5,Rig.Shadow)&&!g.Op.wraith[4]&&g.Price==11&&g.Prepare()&&g.s.units[4].kit.guns[1].id=="pulse","Full team with Sniper and sixth pilot pays both deployment fees and no duplicate armour");
  g=Create(2);g.T.research=7;g.J.next=g.T.route.First(j=>j.next!=null).next;
  g.SelectSuit(0,Rig.Hammer);g.SelectSuit(1,Rig.Medic);bank=g.Op.lp;
  a=Landing(g);m=g.s.units[1];a.charges=0;a.kit.guns[1].rounds=1;m.charges=2;m.kit.guns[1].rounds=12;
  Return(g);
  Check(g.Op.screen=="drop"&&g.Op.locked&&a.kit.guns[1].rounds==1&&m.charges==2,"Transfer preserves spent missiles and medical supply");
  g.Op.screen="";g.Deploy();g.s.phase="squad";
  Check(g.Op.lp==bank-10&&g.Squad.First().max==18&&m.kit.guns[1].rounds==12&&a.charges==0,"Second insertion never bills, upgrades or rearms the pilots twice");
  Return(g);Check(g.T.seats[0].hp==12&&g.T.seats[1].hp==10&&g.Dock()&&g.Suits==0,"Crew loses temporary suit HP and next manifest starts empty");
 }
}
