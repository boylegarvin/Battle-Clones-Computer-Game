using System;
using System.Linq;
using BattleClones;
partial class Functional {
 static Game Contact(int seed=47){
  var g=Create(seed,true);g.Recommend();Landing(g);return g;
 }
 static Unit Tank(Game g){return g.Pack.First(z=>z.Vehicle);}
 static void Clearances(Game g){
  var cells=g.s.units.Where(z=>!z.Mounted&&(!z.dead||z.Vehicle)).SelectMany(v=>g.b.Cells(v,v.pos)).ToArray();
  if(cells.Distinct().Count()!=cells.Length||cells.Any(q=>q<0||q>=g.b.N||g.b.Solid(q)))throw new Exception("Overlap "+string.Join(",",cells.GroupBy(a=>a).Where(p=>p.Count()>1).Select(p=>p.Key))+" terrain "+string.Join(",",cells.Where(q=>g.b.Solid(q)))+" site "+g.J.site+" watch "+g.s.seed);
  if(g.s.phase!="deploy")return;
  var points=g.J.points.Concat(new[]{g.J.data,g.J.cache,g.J.relay});
  if(g.s.units.Where(z=>z.Vehicle).SelectMany(v=>g.b.Cells(v,v.pos)).Intersect(points).Any())throw new Exception("Marker covered");
 }
 static void Heavy(){
  var g=Contact();var h=g.APC;var tank=Tank(g);
  Check(h.hp==10&&tank.hp==18&&h.width*h.height==6&&tank.width*tank.height==8&&g.Squad.Count()==4&&g.Pack.Count()==4,"Two rectangular vehicles with four separate clone records");
  var d=g.Crew("Driver");var a=g.Crew("Gunner");var tech=g.Squad.First(z=>z.role=="Tech");var sniper=g.Squad.First(z=>z.role=="Heavy");
  Check(h.ap==0&&g.Squad.Count(z=>z.Mounted)==2&&g.b.Cells(h,h.pos).All(p=>g.At(p)==h)&&g.Squad.All(g.Aboard),"Occupied transport takes no AP pool and extracts all mounted clones");
  Check(g.Price==0&&tech.kit.rocket&&sniper.Gun.id=="amr"&&sniper.Gun.rounds==5&&g.T.ordnance==false,"Local AMR and rocket issue without permanent research");
  Check(!g.Preview(d,"Fire",tank.pos).Valid&&!g.Preview(a,"Drive",h.pos-1).Valid&&!g.Preview(d,"Cannon",tank.pos).Valid&&!g.Preview(a,"Salvage",a.pos).Valid,"Personal actions and cross-station orders blocked");
  Check(!g.Preview(sniper,"Fire",tank.pos).Valid&&g.Preview(sniper,"Aim",tank.pos).ap==2&&g.Preview(sniper,"Aim",tank.pos).Valid,"Heavy anti-materiel rifle needs two-action Aim");
  var aimed=g.Preview(sniper,"Aim",g.b.P(17,7));
  Check(aimed.Valid&&aimed.pool==sniper.stats["Combat"]+1-aimed.cover,"Equal-tier Aim has no cross-tier penalty");
  var soft=g.Pack.First(z=>!z.Vehicle&&g.Preview(sniper,"Aim",z.pos).Valid);
  var anti=g.Preview(sniper,"Aim",soft.pos);
  Check(anti.pool==sniper.stats["Combat"]-anti.cover&&anti.mods.Contains("vs T1"),"Aiming the T2 rifle at infantry costs one die");
  Check(g.Preview(a,"Salvo",tank.pos).pool==a.stats["Combat"]+1&&g.Preview(a,"Cannon",g.b.Cells(tank,tank.pos).Last()).Valid,"Gunner dice, six-round burst and targeting far hull tile");
  Check(g.Act(g.Preview(a,"Salvo",tank.pos))&&a.ap==1&&d.ap==2&&h.Gun.rounds==66&&a.Gun.rounds==36,"Salvo charges gunner AP and APC ammunition only");
  Check(!g.Preview(d,"Drive",sniper.pos).Valid&&!g.Preview(d,"Drive",g.b.N-1).Valid&&!g.Preview(d,"Drive",tank.pos).Valid,"Drive rejects occupied, off-map and distant destinations");
  int dest=g.b.P(13,18);
  Check(g.Act(g.Preview(d,"Drive",dest))&&h.pos==dest&&d.pos==dest&&a.pos==dest&&d.ap==1&&a.ap==1,"Vehicle drive synchronizes crew");
  Check(tank.reaction==g.s.round&&tank.kit.guns[1].rounds==94,"Coaxial overwatch fires at end of a move inside twelve");
  Check(g.Act(g.Preview(d,"Exit",g.b.P(14,20)))&&tank.kit.guns[1].rounds==94&&!d.Mounted&&g.Crew("Driver")==null,"Exit to legal tile and no second overwatch in same round");
  d.ap=2;Check(g.Act(g.Preview(d,"Board",d.pos))&&d.Mounted&&d.ap==1&&g.Crew("Driver")==d,"Reboard for one action and reclaim the empty station");
  Check(!g.Blast(h.pos,3).Any(v=>v.Mounted)&&g.Blast(h.pos,3).Count(v=>v==h)==1,"Blast hits a hull once and protects riders");
  g=Contact();h=g.APC;tank=Tank(g);a=g.Crew("Gunner");d=g.Crew("Driver");tech=g.Squad.First(u=>u.role=="Tech");
  tech.pos=g.b.P(19,21);g.b.Index(g.s);tech.stats["Control"]=60;h.hp=9;
  Check(g.Act(g.Preview(tech,"Patch",tech.pos))&&h.hp==h.max&&h.patched&&tech.ap==0,"Field repair restores Hull up to capacity for two Tech AP");
  h.hp=9;tech.ap=2;Check(!g.Preview(tech,"Patch",tech.pos).Valid,"Single patch attempt per drop");
  Check(g.Act(g.Preview(tech,"Board",tech.pos))&&tech.station=="Passenger"&&!g.Preview(tech,"Salvo",tank.pos).Valid,"Passengers cannot operate an occupied gun");
  Check(g.Act(g.Preview(a,"Exit",g.b.P(19,21)))&&g.Act(g.Preview(tech,"Gunner",tech.pos))&&g.Crew("Gunner")==tech,"Change to a vacant gunner station");
  h.kit.armour="none";g.Damage(h,7,tank,true);Check(h.hp==6,"T1 vs T2 rounds odd raw damage down");
  h.kit.armour="apc";g.Damage(h,4,tank,true);Check(h.hp==6,"T1 piercing still faces vehicle armour");
  g.Damage(h,99,tank,true,false,2);Clearances(g);
  Check(h.dead&&!g.Squad.Any(v=>v.Mounted)&&g.At(h.pos)==h&&g.Squad.All(v=>!g.Menu(v).Contains("Board")),"APC wreck blocks movement and all occupants dismount");
  var v1=g.Pack.First(z=>!z.Vehicle);v1.kit.armour="plate";v1.hp=v1.max=14;
  g.Damage(v1,3,a,false,false,2);Check(v1.hp==8,"T2 doubles damage and bypasses personal armour");
  tank.kit.armour="none";g.Damage(tank,3,a,false,false,2);Check(tank.hp==15,"T2 vs T2 applies normal damage");
  g.Damage(tank,20,a,false,false,2);Check(tank.dead&&g.At(tank.pos)==tank&&a.kills==1&&!g.Pack.Contains(tank),"Tank kill awards credit and leaves a blocking wreck");
  g=Contact();tank=Tank(g);g.s.round=4;g.PatrolEnd();g.PatrolEnd();Clearances(g);
  Check(g.Pack.Count()==7&&g.Pack.Count(z=>z.Vehicle)==1,"Three-unit patrol does not duplicate the tank");
  g=Contact();g.Op.triggered=true;g.J.timeout=true;g.Resolve(false);
  Check(g.Op.evac.Count==4&&g.T.archive.ContainsKey("ShockTank")&&g.T.journal.Count==1,"Deadline extracts riders and records a tank in this campaign");
  g=Create(47,true);g.Recommend();g.Prepare();g.AssignPost(g.Squad.Last(),0);g.AssignPost(g.Squad.First(),1);
  var crew=g.DropCrew();Files.Commit(g.s);var record=Files.Resume("watch",g.m);var restored=new Game(g.m,g.kit,record);
  Check(crew[0].role=="Heavy"&&crew[1].role=="Assault"&&restored.DropCrew().Select(v=>v.id).SequenceEqual(crew.Select(v=>v.id))&&restored.APC.hp==10,"Assigned crew and vehicle deployment survive a checkpoint");
  int count=0,tours=0,issue=0;
  for(int i=1;i<=100;i++){
   g=Create(i,true);g.Recommend();if(!g.Prepare())throw new Exception("Demo");
   Clearances(g);g.Formation(1);Clearances(g);
   g=Create(i);if(g.T.route.Any(j=>j.tank>=0))tours++;
   for(int j=0;j<20;j++){
    var item=g.T.route[j];if(item.tank<0){
     if(item.parks.Any(p=>p>=0)){
      g.Op.number=j+1;g.Assign();g.Recommend();g.T.research=9;
      foreach(var hull in Game.Assets.Where(g.CanAsset)){
       g.Op.asset=hull;
       if(!g.Prepare())throw new Exception("Infantry support "+i);
       Clearances(g);g.Formation(1);Clearances(g);issue++;
      }
     }
     continue;
    }
    if(j<3||j>=19||!Game.Family(item.faction).Skip(7).Contains(item.heavy))throw new Exception("Armour schedule");
    g.Op.number=j+1;g.Assign();g.Recommend();g.T.research=9;
    foreach(var id in Game.Assets.Concat(new[]{""})){
     if(!g.CanAsset(id))continue;
     g.Op.asset=id;
     if(!g.Prepare())throw new Exception("Armoured assignment "+i);
     Clearances(g);g.Formation(1);Clearances(g);
     if(g.Pack.Count(u=>u.tier==2)!=1||g.APC!=null&&g.b.Cells(g.APC,g.APC.pos).All(q=>!g.b.zone[q]))throw new Exception("Heavy drop");
    }
    count++;
   }
  }
  Check(issue>0,issue+" legal paid hull placements without enemy heavies, both formations");
  Check(count>0,"100 openers and "+count+" normal armoured assignments in "+tours+" of 100 patrols validated in both formations");
  g=Lane("Alarm","Canine");var dog=g.Pack.Single();var victim=g.Squad.First();
  dog.pos=victim.pos+1;g.s.phase="pack";dog.ap=2;g.b.Index(g.s);
  Check(g.Preview(dog,"Bite",victim.pos).pool==2,"Isolated Remade Canine rolls two Combat dice");
  g.Create("Wing","Canine",dog.pos+2,null);g.b.Index(g.s);
  Check(g.Preview(dog,"Bite",victim.pos).pool==3,"Nearby Pack Hunter increases the attack to three dice");
  g=Contact();tank=Tank(g);h=g.APC;g.s.phase="pack";tank.ap=2;h.hp=h.max=100;tank.stats["Combat"]=12;
  foreach(var unit in g.Pack.Where(z=>!z.Vehicle))unit.ap=0;
  g.Enemy();g.Enemy();
  Check(tank.kit.guns[0].rounds==17&&tank.ap==0,"Tank limited to one shock cannon charge in a round");
  g=Contact();h=g.APC;tank=Tank(g);d=g.Crew("Driver");
  g.b.terrain[g.b.P(13,18)]="slow";d.stats["Control"]=0;
  Check(g.Act(g.Preview(d,"Drive",g.b.P(13,18)))&&d.ap==1&&h.pos==g.J.apc&&tank.reaction==-1,"Failed rough-ground drive spends AP without moving or triggering a reaction");
  g=Contact();h=g.APC;tank=Tank(g);g.s.round=10;g.J.timeout=true;h.pos=g.b.P(21,22);
  foreach(var rider in g.Squad.Where(u=>u.Mounted))rider.pos=h.pos;
  Check(g.Squad.Where(u=>u.Mounted).All(g.Aboard),"A single hull square in the zone is enough for extraction");
  h.pos=g.b.P(22,22);foreach(var rider in g.Squad.Where(u=>u.Mounted))rider.pos=h.pos;
  g.Resolve(false);
  Check(g.Op.evac.Count==2&&g.Squad.Where(u=>u.Mounted).All(u=>!g.Op.evac.Contains(u.id)),"Deadline leaves an out-of-zone APC crew behind");
  g=Create();g.Recommend();int price=g.Price;Check(!g.SelectPrimary(3,"amr")&&!g.CanRocket,"Ordinary drop requires ordnance research");
  g.T.research=2;Check(g.SelectPrimary(3,"amr")&&g.Price==price+2&&g.CanRocket,"AMR costs two LP once unlocked");
 }
}
