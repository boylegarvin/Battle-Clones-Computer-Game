using System;
using System.IO;
using System.Linq;
using BattleClones;
partial class Functional {
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static Game Create(int seed=46,bool heavy=false){
  var map=Files.Read<Mission>("Content/pack.json");
  var g=new Game(map,Files.Read<Kit>("Content/kit.json"),new State());
  g.Configure(Files.Read<Scenario>("Content/dust.json"),map,Files.Read<Mission>("Content/vault.json"));
  g.rules=Files.Read<WatchRules>("Content/watch.json");g.Fresh(seed);g.AttachTour();g.Commission(false,heavy:heavy);g.Op.screen="bay";return g;
 }
 static Unit Landing(Game g){
  g.J.landing="Contested";g.J.patrol=new Wave{enabled=true,round=5};g.J.response=new Wave();g.J.distress=new Wave();
  if(!g.Prepare())throw new Exception("Manifest rejected");
  g.Op.screen="";g.Deploy();g.s.phase="squad";g.s.packFirst=false;
  foreach(var v in g.Squad)v.ap=2;
  return g.Squad.First();
 }
 static void Return(Game g){
  g.J.kind="Defend";g.Op.triggered=true;g.Resolve(false);
 }
 static Game Lane(string response="Alarm",string role="Raptor"){
  var g=Create();g.J.landing="Covert";g.J.patrol=new Wave{enabled=response=="Scheduled"};g.J.response=new Wave{enabled=response=="Alarm"};g.J.distress=new Wave{enabled=response=="Distress"};g.J.jammer=false;
  g.J.faction="Remade";g.J.enemies=new[]{role};g.J.starts=new[]{g.b.P(12,10)};g.J.relay=g.b.P(9,10);
  g.Op.sentries[2]=true;
  if(!g.Prepare())throw new Exception("fixture issue");
  g.b.terrain=Enumerable.Repeat("open",g.b.N).ToArray();g.b.edges.Clear();
  int i=0;foreach(var v in g.Squad)v.pos=g.b.P(4,10+i++);
  g.b.Index(g.s);g.Op.screen="";g.Deploy();return g;
 }
 static void Infiltration(){
  Check(Game.ValidStats(new[]{4,2,2})&&Game.ValidStats(new[]{2,3,3})&&!Game.ValidStats(new[]{1,3,4})&&!Game.ValidStats(new[]{3,3,3})&&!Game.ValidStats(new[]{5,2,1}),"Eight dice, limits 2 to 4");
  var g=Create();g.SetRole(0,"Sniper");g.SetRole(1,"Heavy");int before=g.Price;
  g.T.research=4;g.Op.wraith[0]=true;g.Op.shells[1]=true;
  Check(g.Price==before+2,"One LP for each specialist suit");
  g.Op.extra[0]=6;g.Op.extra[1]=7;g.Op.extra[2]=5;
  var u=Landing(g);var h=g.s.units[1];var tech=g.s.units[2];
  Check(g.Silent(u)&&h.kit.smoke==2&&tech.kit.tracker&&g.Price==before+5&&g.Radius(h,"Move")==7,"Issue suppressor, two smoke and tracker at one LP each");
  int dice=g.SneakDice(u,u.pos,false);u.kit.armour="standard";
  Check(g.SneakDice(u,u.pos,false)==dice-1&&g.SneakDice(u,u.pos,true)==dice,"Wraith and careful step each add one stealth die");
  u.line.feats.Add("Stealth Master");Check(g.SneakRange(u)==4&&g.SneakDice(u,u.pos,false)==dice,"Stealth Master movement and dice");
  g=Lane();u=g.Selected;var z=g.Pack.Single();int origin=u.pos;
  Check(g.Inserting&&g.J.insertion==1&&g.s.round==0&&g.Visibility(u)=="HIDDEN","Covert landing precedes combat clock");
  Check(g.Radius(u,"Burst")==16&&g.Radius(u,"Sneak")==0&&g.Radius(u,"Move")==5&&g.Hears(origin,origin+4,5),"Movement and gunfire have different radii");
  g.b.terrain[origin+2]="wall";Check(!g.Hears(origin,origin+4,5)&&g.Hears(origin,origin+4,9),"Wall attenuation");
  g.b.terrain[origin+2]="open";
  for(int i=1;i<=3;i++){
   g.End();int ticks=0;while(g.Inserting&&g.s.phase=="pack"&&ticks++<30)g.Enemy();
   if(i<3&&(!g.Inserting||g.J.insertion!=i+1||g.s.round!=0))throw new Exception("Approach clock");
  }
  Check(!g.Inserting&&g.s.round==1&&!g.J.alarm&&g.J.limit==10,"Three quiet patrol phases leave ten full combat rounds");
  g=Lane();u=g.Selected;z=g.Pack.Single();int ammo=u.Gun.rounds;
  Check(g.Act(g.Preview(u,"Fire",z.pos))&&!g.Inserting&&g.s.round==1&&g.s.phase=="squad"&&u.ap==1&&u.Gun.rounds==ammo-1&&g.J.response.round==3,"Ambush spends first combat AP and alarm starts a two-round timer");
  g.Noise(u.pos,50);g.s.round=2;g.PatrolEnd();Check(g.J.response.sent&&g.J.response.round==3,"Alarm fires only once");
  g=Lane("Alarm","Canine");u=g.Selected;z=g.Pack.Single();z.stats["Command"]=30;ammo=u.Gun.rounds;
  Check(g.Act(g.Preview(u,"Fire",z.pos))&&g.s.phase=="pack"&&g.J.initiativePending&&u.Gun.rounds==ammo,"Heightened senses force initiative and hold a losing shot");
  g=Lane();u=g.Selected;z=g.Pack.Single();z.pos=u.pos+2;z.hidden=true;g.UpdateSight();
  Check(z.unseen&&g.SeenAt(z.pos)==null&&!g.Preview(u,"Fire",z.pos).Valid&&g.Preview(u,"Sneak",z.pos).Valid&&g.b.Fit(u,z.pos)==0,"Concealed enemy hidden in previews but physically present");
  Check(g.Act(g.Preview(u,"Sneak",z.pos))&&g.b.D(u.pos,origin)==1&&g.b.D(u.pos,z.pos)==1&&!z.unseen&&g.Visibility(u)=="EXPOSED"&&g.J.alarm,"Hidden blocker interrupts without overlap");
  g=Lane();u=g.Selected;z=g.Pack.Single();u.kit.smoke=2;
  Check(g.Act(g.Preview(u,"Smoke",origin+4))&&g.b.smoke[origin+4]>=2&&g.b.smoke[origin+4]<=4&&g.b.Sight(origin,z.pos)<0&&g.b.Physical(origin,z.pos)>=0&&z.unseen&&z.marker==z.pos&&g.Op.grenades==1,"Smoke breaks visibility, preserves last contact and counts ordnance");
  u.kit.tracker=true;u.stats["Control"]=40;
  Check(g.Act(g.Preview(u,"Scan",u.pos))&&z.tracked>=g.Op.clock&&z.unseen,"Motion tracker pings through smoke without granting line of fire");
  g=Lane();u=g.Selected;z=g.Pack.Single();z.buried=1;z.hidden=true;g.UpdateSight();
  Check(!g.Blast(z.pos,3).Contains(z)&&!g.Preview(u,"Fire",z.pos).Valid,"Buried units cannot be hit");
  g=Lane();u=g.Selected;z=g.Pack.Single();z.hidden=true;g.UpdateSight();u.stats["Control"]=40;
  Check(g.Act(g.Preview(u,"Search",u.pos))&&!z.unseen&&u.ap==1,"Control search reveals a concealed contact");
  g=Lane();u=g.Selected;z=g.Pack.Single();
  Check(g.Act(g.Preview(u,"Move",origin+1))&&z.spotted.Contains(u.id)&&g.Squad.Skip(1).All(a=>!z.spotted.Contains(a.id)),"Walking in sight exposes only the mover");
  g.b.terrain[origin+3]="wall";g.UpdateSight();
  Check(g.Visibility(u)=="CONCEALED"&&z.interest==origin+1,"Breaking sight retains last position only");
  g=Lane();tech=g.s.units[2];int p=tech.pos+1;
  Check(g.Act(g.Preview(tech,"Set up",p))&&g.Guns.Single().hold&&g.SentryTarget(g.Guns.Single())==null,"Covert sentries hold fire");
  Check(g.Act(g.Preview(tech,"Release",tech.pos))&&!g.Guns.Single().hold&&g.SentryTarget(g.Guns.Single())!=null,"Owner releases the sentry");
  g=Lane("Distress");z=g.Pack.Single();g.StartContact(true);g.Noise(g.Selected.pos,16);
  g.End();int count=0;while(g.s.phase=="pack"&&count++<20)g.Enemy();
  Check(z.caller&&g.b.D(z.pos,g.J.relay)<=1&&g.J.distress.round==0,"Distress caller reaches relay before sending");
  g.End();count=0;while(g.s.phase=="pack"&&count++<20)g.Enemy();
  Check(!g.LinkLive&&g.J.distress.round==4,"Successful SOS schedules backup two rounds later");
  g=Lane("Distress");g.Damage(g.Pack.Single(),50,g.Selected);
  Check(g.J.distress.cut&&g.J.distress.round==0,"Eliminating caller prevents transmission");
  g=Lane("Distress");tech=g.s.units[2];tech.pos=g.J.relay-1;tech.stats["Control"]=40;g.UpdateSight();
  Check(g.Act(g.Preview(tech,"Cut link",tech.pos))&&g.J.distress.cut&&tech.objectives==1,"Technical action disables the relay");
  g=Lane("Distress");g.J.relayHP=1;u=g.Selected;u.stats["Combat"]=40;
  Check(g.Act(g.Preview(u,"Sabotage",u.pos))&&g.J.distress.cut&&g.J.relayHP==0,"Destroying the relay prevents the wave");
 }
 static void ContactFixtures(){
  int tested=0;
  foreach(var family in new[]{"Star Spiders","Convergence","Lamentarii","Remade"}){
   foreach(var role in Game.Family(family)){
    var g=Lane("Scheduled",role);g.J.faction=family;g.J.patrol.round=5;
    var z=g.Pack.Single();var u=g.Selected;z.pos=u.pos+4;
    g.StartContact(true);z.spotted.Add(u.id);z.awareness=2;z.interest=u.pos;g.UpdateSight();
    if(g.s.phase=="squad")g.End();
    int n=0;while(g.s.phase=="pack"&&n++<16)g.Enemy();
    if(n>=16||g.s.units.Where(v=>!v.dead&&!v.Mounted).SelectMany(v=>g.b.Cells(v,v.pos)).GroupBy(p=>p).Any(a=>a.Count()>1||g.b.Solid(a.Key)))throw new Exception("Activation "+role);
    tested++;
   }
  }
  Check(tested==36,"One bounded enemy phase for each of 36 unit types across four factions");
  var tour=Create(47);
  int maps=0;
  foreach(var j in tour.T.route.SelectMany(a=>a.next==null?new[]{a}:new[]{a,a.next})){
   var g=Create(47);g.T.route[0]=Game.Copy(j);g.T.route[0].visited=0;g.Assign();
   if(!g.Prepare())throw new Exception("Landing "+j.title);
   g.Op.screen="";g.Deploy();
   if((j.landing=="Covert")!=g.Inserting||g.s.round!=(g.Inserting?0:1))throw new Exception("Landing clock "+j.title);
   if(g.LinkLive&&g.Pack.Count(z=>z.caller)!=1)throw new Exception("SOS assignment");
   if(g.s.phase=="squad")g.End();
   int n=0;while(g.s.phase=="pack"&&!g.J.initiativePending&&n++<150)g.Enemy();
   if(n>=150||g.s.units.Where(v=>!v.dead&&!v.Mounted).SelectMany(v=>g.b.Cells(v,v.pos)).GroupBy(p=>p).Any(a=>a.Count()>1||g.b.Solid(a.Key)))throw new Exception("Patrol "+j.title);
   maps++;
  }
  Check(maps==24,"Opening phase on 20 independent assignments and four follow-on maps");
 }
 static void UpdateChecks(){
  var g=Create();var u=Landing(g);var medic=g.s.units[1];var heavy=g.s.units[3];
  Check(g.Squad.Sum(a=>a.kit.frags+a.kit.loaded)==10&&u.kit.frags==2&&u.kit.loaded==2,"Default fireteam carries ten frags including launcher loads");
  Check(medic.kit.frags==0&&medic.kit.loaded==2&&!g.Menu(medic).Contains("Throw")&&!g.Preview(medic,"Throw",medic.pos).Valid,"Medic cannot throw a chambered frag");
  Check(heavy.kit.frags==2&&heavy.kit.loaded==0&&g.Menu(heavy).Contains("Throw")&&!g.Menu(heavy).Contains("Launch"),"Non-launcher weapon leaves both grenades loose");
  g=Create();g.T.research=3;g.Op.alt[0]=g.Op.alt[1]=true;u=Landing(g);
  Check(u.kit.frags==4&&u.kit.loaded==0&&g.s.units[1].kit.frags==2&&g.s.units[1].kit.loaded==0,"Carbine swap preserves both class allowances");
  g=Create();g.Op.extra[0]=2;Check(!g.Prepare(),"Retired extra frag cannot be requisitioned");
  g=Create();g.T.route[0]=Game.Copy(g.T.route.First(j=>!g.front.interiors.Contains(j.site)));g.T.route[0].visited=0;g.Assign();
  g.T.research=7;g.Op.frames[0]=Rig.Grunt;u=Landing(g);
  Check(u.frame&&u.kit.frags==4&&u.kit.loaded==2&&g.Squad.Sum(a=>a.kit.frags+a.kit.loaded)==12,"Grunt-X4 adds two loose grenades once");
  g=Lane();g.StartContact(true);u=g.Selected;int aim=u.pos+10;
  Check(g.Preview(u,"Sneak",u.pos+3).Valid&&!g.Preview(u,"Sneak",u.pos+4).Valid,"Sneak range three");
  u.line.feats.Add("Stealth Master");
  Check(g.Preview(u,"Sneak",u.pos+4).Valid&&!g.Preview(u,"Sneak",u.pos+5).Valid,"Stealth Master range four");
  Check(g.Act(g.Preview(u,"Launch",aim))&&!g.Menu(u).Contains("Load tube")&&g.Act(g.Preview(u,"Launch",aim))&&u.kit.loaded==0&&u.kit.frags==2,"Launcher expends its own two rounds before reloading");
  u.ap=2;Check(g.Act(g.Preview(u,"Throw",aim))&&u.kit.frags==1&&g.Op.grenades==3,"Throw spends loose grenade and counts for replenishment");
  u.ap=2;Check(g.Act(g.Preview(u,"Load tube",u.pos))&&u.kit.frags==0&&u.kit.loaded==1&&g.Op.grenades==3&&!g.Menu(u).Contains("Throw"),"Last loose grenade loads without charge or duplication");
  u.ap=2;Check(g.Act(g.Preview(u,"Launch",aim))&&!g.Menu(u).Any(k=>k=="Throw"||k=="Launch"||k=="Load tube"),"No grenade buttons once depleted");
  Check(!g.Special("DVR")&&!g.Preview(u,"DVR",u.pos).Valid,"Retired Scout action unavailable");
  g=Lane("Distress");g.J.patrol=new Wave{enabled=true,round=4};g.J.response.enabled=true;
  g.StartContact(true);g.Noise(g.Selected.pos,16);
  for(int round=1;round<=3;round++){
   g.End();int guard=0;while(g.s.phase=="pack"&&guard++<50)g.Enemy();
   if(guard>=50)throw new Exception("Stalled notification");
   if(round==2)Check(g.J.response.sent&&g.J.distress.round==4&&!g.J.patrol.sent&&g.Incoming()=="PATROL + SOS","Alarm arrives R3 and both other sources warn for R4");
  }
  Check(g.Pack.Count()==4&&g.J.patrol.sent&&g.J.response.sent&&g.J.distress.sent&&g.Pack.Select(a=>a.id).Distinct().Count()==4,"Triple response through ordinary round transitions, unique IDs");
  g=Lane("Distress");g.J.patrol=new Wave{enabled=true,round=5};g.J.response.enabled=g.J.jammer=true;
  g.StartContact(true);g.Noise(g.Selected.pos,16);g.TakeCache(g.Selected,false);
  Check(g.J.patrol.cut&&g.LinkLive&&g.J.response.round==3,"Tagged cache cancels patrol only");
  g.StopSignal();g.s.round=2;g.PatrolEnd();
  Check(g.J.response.sent&&g.J.distress.cut&&g.Pack.Count()==2,"Stopping SOS cannot cancel alarm");
  g=Lane("Distress");g.J.patrol=new Wave{enabled=true,round=4};g.StopSignal();g.s.round=3;g.PatrolEnd();
  Check(g.J.patrol.sent&&g.Pack.Count()==2,"Stopping SOS cannot cancel patrol");
  g=Lane("Scheduled");g.StartContact(true);g.J.kind="Eliminate";g.J.patrol.round=5;g.Damage(g.Pack.Single(),99,g.Selected,true);g.Finish();
  Check(g.Op.triggered&&!g.J.patrol.sent,"Eliminate clears before pending wave");
  g.s.round=4;g.PatrolEnd();Check(!g.Op.triggered&&g.Pack.Any(),"Eliminate reopens if patrol arrives before extraction");
  g=Create();u=Landing(g);int initial=g.Pack.Count();
  g.J.response=new Wave{enabled=true,round=5};g.J.distress=new Wave{enabled=true,round=5};g.s.round=4;g.PatrolEnd();g.PatrolEnd();
  Check(g.Pack.Count()==4*initial&&g.Pack.All(e=>Game.Family(g.J.faction).Contains(e.role))&&g.s.units.SelectMany(e=>g.b.Cells(e,e.pos)).Distinct().Count()==g.s.units.Sum(e=>e.width*e.height),"Three simultaneous full waves arrive exactly once without overlap");
 }
 static void Maintenance(){
  var g=Lane();var a=g.Selected;var z=g.Pack.Single();
  Check(g.Menu(a).Contains("Search")&&!g.Menu(a).Contains("Scan"),"Search without a tracker");
  a.kit.tracker=true;
  Check(g.Menu(a).Contains("Scan")&&!g.Menu(a).Contains("Search")&&!g.Preview(a,"Search",a.pos).Valid,"Scan replaces Search including preview");
  g.J.kind="Recon";g.J.points=new[]{a.pos};g.J.progress=0;
  Check(g.Verb=="Survey"&&g.Preview(a,"Work",a.pos).Valid&&g.Preview(a,"Scan",a.pos).Valid,"Survey and tracker Scan are distinct");
  z.buried=1;g.UpdateSight();g.Act(g.Preview(a,"Move",a.pos+1));
  Check(g.Inserting&&z.spotted.Count==0&&!g.J.alarm,"Buried foes have no visual acquisition");
  g=Lane();a=g.Selected;z=g.Pack.Single();z.hidden=true;
  g.Create("Stalker B","Raptor",z.pos+1,null).hidden=true;g.UpdateSight();
  g.Act(g.Preview(a,"Move",a.pos+1));
  Check(g.Pack.All(e=>e.spotted.Contains(a.id))&&g.s.events.Count(m=>m.Contains("unknown observer"))==1,"One hidden sighting message preserves individual detection");
  g=Create();a=Landing(g);g.J.kind="Rescue";g.Op.carrier=a.id;g.Op.courier=a.id;
  Check(g.CarrierStatus(a).Contains("ESCORT + DATA")&&g.CargoName=="survivor","Dual carrier shows both escort and plans");
  g.J.kind="Recover";Check(g.CargoName=="pod"&&g.CarrierStatus(a).Contains("POD"),"Pod carrier on recovery jobs");
  int outcomes=0;
  foreach(int i in new[]{1,2,48,49,97,98}){
   g=Create();g.T.seats[0].line.stress=2;g.T.seats[1].line.stress=1;g.T.seats[3].line.stress=1;g.T.seats[4].line.stress=2;
   a=Landing(g);g.s.units[1].line.stress++;g.s.units[3].dead=true;g.s.units[3].hp=0;
   g.s.rng=(uint)i;Return(g);var l=g.T.seats[0].line;
   if(a.stressRoll<1||a.stressRoll>6||l.stress!=(a.stressRoll>=4?1:2)||a.line.stress!=l.stress||g.T.journal.Last().crew[0].stress!=l.stress)throw new Exception("Stress record");
   outcomes|=1<<(a.stressRoll-1);
   if(g.Squad.Skip(1).Any(u=>u.stressRoll!=0)||g.T.seats[4].line.stress!=1)throw new Exception("Ineligible recovery");
   uint rng=g.s.rng;g.Settle();if(g.s.rng!=rng)throw new Exception("Double recovery");
  }
  Check(outcomes==63,"Stress recovery all six faces, 4+ success, zero/increased/KIA/reserve excluded");
  Files.Commit(g.s);var saved=Files.Resume("watch",g.m);
  Check(saved.units[0].stressRoll==a.stressRoll&&saved.units[0].line.stress==a.line.stress,"Stress and recovery die survive debrief reload");
  g=Create();g.T.seats[0].line.stress=1;a=Landing(g);g.Resolve(false);
  Check(a.stressRoll==0&&a.line.stress==2,"Withdrawal Stress blocks recovery");
  g=Create();g.T.route[0]=Game.Copy(g.T.route.First(v=>v.next!=null));g.T.route[0].visited=0;g.Assign();
  g.T.seats[0].line.stress=g.T.seats[1].line.stress=1;a=Landing(g);g.s.units[1].line.stress++;Return(g);
  Check(a.stressRoll==0&&g.BossStage,"No recovery at major-operation midpoint");
  g.Op.screen="";g.Deploy();g.s.phase="squad";Return(g);
  Check(a.stressRoll>0&&g.s.units[1].stressRoll==0,"One check covering both maps and prior Stress");
 }
 static void Steel(){
  var g=Create();
  foreach(string role in Game.Roles){
   g.SetRole(0,role);g.Op.special[0]="shotgun";
   if(!g.IssueOK(0)||g.WeaponCost(0)!=0)throw new Exception(role);
   g.SelectPrimary(0,"flamer");if(!g.IssueOK(0)||g.Primary(0)!="flamer"||g.WeaponCost(0)!=1)throw new Exception(role);
  }
  Check(true,"All five classes can take shotgun or flamer");
  g=Create();g.Op.special[1]="psycho";Check(!g.Prepare(),"Incendiary shotgun requires research");
  g.T.research=5;g.Op.screen="technology";int balance=g.Op.lp;
  Check(g.Online(Game.Incendiaries)&&g.Op.lp==balance&&g.CostOf(1)==2,"Psycho research and issue priced once");
  g.Op.special[0]="flamer";g.Op.special[2]="shotgun";g.Op.extra[0]=6;
  Check(!g.Prepare(),"Silencer incompatible with flamer");g.Op.extra[0]=0;
  var a=Landing(g);
  Check(a.Gun.rounds==10&&g.s.units[1].Gun.rounds==18&&g.s.units[2].Gun.rounds==8&&a.kit.frags==4&&a.kit.loaded==0&&g.s.units[1].kit.frags==2,"Special primaries issue full magazines and loose frags");
  g=Lane();g.StartContact(true);a=g.Selected;var z=g.Pack.Single();
  a.Gun.id="flamer";a.Gun.rounds=10;a.stats["Combat"]=20;
  z.pos=a.pos+1;z.role="Spider";z.hp=z.max=100;z.stats["Control"]=0;z.kit.armour="none";g.b.Index(g.s);
  int end=a.pos+6;var order=g.Preview(a,"Fire",end);
  Check(order.Valid&&order.cone.Count==12&&order.cone.Contains(end+g.b.W)&&!g.Menu(a).Contains("Aim")&&!g.Menu(a).Contains("Burst"),"Flame cone shape and no aimed or burst mode");
  g.b.terrain[a.pos+3]="wall";Check(!g.Preview(a,"Fire",end).Valid&&g.Preview(a,"Fire",a.pos+1).cone.Count==2,"Walls clip flame cone");
  g.b.terrain[a.pos+3]="open";g.b.edges.Add(a.pos*g.b.N+(a.pos+1));
  var friend=g.s.units[1];friend.pos=end;friend.hp=friend.max=100;friend.kit.armour="none";friend.stats["Control"]=0;g.b.Index(g.s);
  order=g.Preview(a,"Fire",end);
  Check(order.pool==20&&order.info.Contains("DANGER")&&g.Act(order)&&friend.hp<100&&z.hp<100&&z.burn==1&&friend.burn==1,"Cover ignored, friendly danger preview and ignition");
  Check(!g.s.events.Any(t=>t.Contains("Dodge acid"))&&a.Gun.rounds==9&&g.J.response.round==3,"Flame cauterizes Spider and alarms once");
  g.Act(g.Preview(a,"Fire",z.pos));Check(z.burn==1,"Repeated flames do not stack");
  z.hp=1;g.End();
  Check(z.dead&&a.kills==1&&!g.s.events.Any(t=>t.Contains("Dodge acid")),"Delayed fire kill credited without acid splash");
  g=Lane();g.StartContact(true);a=g.Selected;z=g.Pack.Single();z.role="Spider";z.pos=a.pos+1;
  g.Damage(z,100,a,true);Check(g.s.events.Any(t=>t.Contains("Dodge acid")),"Conventional damage still splashes");
  g=Lane();g.StartContact(true);a=g.Selected;z=g.Pack.Single();z.role="Pede";z.pos=a.pos+1;
  g.Damage(z,100,a,true,true);Check(g.s.events.Any(t=>t.Contains("Dodge acid")),"Arachnopede death burst survives fire");
  g=Lane();g.StartContact(true);a=g.Selected;z=g.Pack.Single();a.Gun.id="shotgun";a.stats["Combat"]=20;
  z.hp=100;z.pos=a.pos+3;z.stats["Control"]=0;g.b.Index(g.s);
  int ammo=a.Gun.rounds;
  Check(g.Act(g.Preview(a,"Spread",z.pos))&&z.pos==a.pos+4&&a.Gun.rounds==ammo-1&&g.s.events.Count(s=>s.StartsWith("Spread ["))==1,"Spread rolls once and pushes one square");
  a.Gun.id="psycho";z.pos=a.pos+1;g.b.Index(g.s);z.kit.armour="none";
  int hp=z.hp;ammo=a.Gun.rounds;
  Check(g.Act(g.Preview(a,"Burst",z.pos))&&a.Gun.rounds==ammo-3&&z.burn>0&&hp-z.hp==2*int.Parse(g.s.events.Last(t=>t.StartsWith("Psycho auto")).Split('=').Last()),"Psycho burst uses three, doubles point blank damage and ignites");
  g=Lane();g.StartContact(true);a=g.Selected;g.Suit(a);int start=a.pos;
  Check(!g.Preview(a,"Jet",start+13).Valid&&g.Act(g.Preview(a,"Jet",start+12))&&a.pos==start+12&&a.ap==1&&!g.Menu(a).Contains("Jet")&&g.J.alarm,"Jet twelve, one AP, loud and once per deployment");
  a.burn=1;a.stats["Control"]=20;
  Check(g.Act(g.Preview(a,"Extinguish",a.pos))&&a.burn==0&&a.ap==0,"Clone spends one AP to extinguish");
  z=g.Pack.Single();z.role="Wight";z.burn=1;z.max=30;z.hp=20;z.stats["Control"]=20;
  g.End();Check(z.hp<=19&&z.hp>=17&&z.burn==1,"Burning deals d3 and suppresses regeneration");
  g.Enemy();Check(z.burn==0&&z.ap==1,"Hostile extinguishes using AP");
  g=Create();a=Landing(g);var pack=g.Pack.ToArray();foreach(var e in pack)e.seen=false;pack[0].seen=true;Return(g);
  Check(g.T.archive.Count==1&&g.T.archive[pack[0].role][0]==1&&g.Op.discoveries.Count==1&&g.T.firstContact.Count==1,"Unseen contacts stay out of the archive");
  Files.Commit(g.s);Check(Files.Resume("watch",g.m).tour.archive.Count==1&&Create().T.archive.Count==0,"Contact file persists only on this watch");
  Check(Enumerable.Range(0,100).GroupBy(Game.SupplyValue).Select(v=>v.Count()).SequenceEqual(new[]{20,20,15,15,10,10,5,5}),"Weighted salvage distribution");
  g=Create();g.T.route[0]=Game.Copy(g.T.route.First(v=>v.next!=null));g.T.route[0].visited=0;g.Assign();g.J.salvage=9;g.J.next.salvage=10;
  a=Landing(g);g.Op.cache=true;Return(g);g.Op.screen="";g.Deploy();g.s.phase="squad";g.Op.cache=true;Return(g);
  Check(g.Op.earned==25,"Major operation pays both caches plus six LP");
  g=Create(23005616);Check(g.J.enemies.Length==8&&g.J.patrol.enabled&&g.J.response.enabled&&g.J.distress.enabled,"Cold Census retains its original wave schedule");
  var legacy=Path.GetFullPath("TestRuns/Legacy/watch.json");
  if(File.Exists(legacy)){
   var original=File.ReadAllText(legacy);var state=Files.Read<State>(legacy);
   g=new Game(g.yard,g.kit,state){rules=g.rules};
   var template=Create();g.Configure(template.spec,template.yard,template.vault);g.UpgradeRecord();
   var record=Game.Copy(g.T);Files.Commit(g.s);var replay=Files.Resume("watch",g.m);
   Check(replay.op.number==record.journal.Count+1&&replay.tour.archive.Count==record.archive.Count&&g.J.salvage>=3&&g.T.route.All(v=>v.salvage>=3)&&original==File.ReadAllText(legacy),"4.8.1 checkpoint upgrades and round trips in isolation");
  }
 }
 static void Main(){
  Files.Profile=Path.GetFullPath("TestRuns/Rules");
  var g=Create();var line=new Line{kills=3,wins=2,objectives=1};
  Check(line.XP==1,"No partial groups of kills or missions");
  line.wins++;line.kills++;
  Check(line.XP==5,"Third win, fourth kill and one objective give five XP");
  g.SetRole(0,"Tech");g.SetRole(1,"Heavy");g.T.seats[0].line.first="Terra";
  g.T.research=4;g.Op.sentries[0]=true;g.Op.shells[1]=true;
  var u=Landing(g);
  Check(u.name.StartsWith("Terra")&&u.kit.packed.Count==1&&g.s.units[2].kit.gear=="Tech kit"&&g.s.units[1].kit.armour=="tortoise"&&g.s.units[3].kit.armour=="standard","Custom names, duplicate roles, individual gear");
  g.T.seats[4].hp=1;g.T.seats[4].trauma=true;g.T.seats[4].line.stress=2;
  g.Op.grenades=8;u.kills=24;int balance=g.Op.lp;Return(g);g.Settle();
  Check(g.T.seats[4].hp==g.Maximum(g.T.seats[4].line)&&!g.T.seats[4].trauma&&g.T.seats[4].line.stress==1,"Reserve heals fully and clears trauma");
  Check(g.Op.grenadeCost==2&&g.Op.lp==balance-2&&g.T.journal.Count==1,"Debrief bills only complete groups once");
  Check(g.Dock()&&g.Promote(0,0,"Tech Savvy")&&g.T.seats[0].line.level==2&&!g.Promote(0,1,"Rapid Reload"),"12 XP in one mission only grants level two");
  Files.Commit(g.s);g.s=Files.Resume("watch",g.m);
  Check(!g.Eligible(g.T.seats[0])&&g.T.seats[0].line.XP==12,"Banked XP and promotion gate survive reload");
  g.Op.chosen=new[]{true,true,true,true,false,false};Landing(g);Return(g);g.Dock();
  Check(g.T.seats[0].line.level==3&&!g.Eligible(g.T.seats[0]),"Next deployment grants one automatic level");
  g.Op.chosen=new[]{true,true,true,true,false,false};Landing(g);Return(g);g.Dock();
  Check(g.Promote(0,1,"Rapid Reload")&&g.T.seats[0].line.level==4&&!g.Eligible(g.T.seats[0]),"Final promotion on third assignment, cap four");
  g=Create();g.Op.screen="technology";
  Check(!g.Research()&&Enumerable.Range(0,7).All(i=>!g.Online(i)),"All seven projects require data, no LP shortcut");
  int[] follow=new int[18];
  int layouts=0;var late=new int[3];var mixes=new bool[8];
  for(int seed=1;seed<=100;seed++){
   var watch=Create(seed);
   var cards=watch.T.calendar.Where(x=>x>=0).ToArray();
   if(cards.Length<6||cards.Length>8||cards.Select(id=>Game.Deck[id].dept).Distinct().Count()!=cards.Length||watch.T.calendar[1]!=-1||watch.T.calendar[20]!=-1)throw new Exception("Incident schedule");
   SurveyRoute(watch,follow);var route=watch.T.route;var offers=route.Where(j=>j.data>=0).ToArray();
   if(route.Count(j=>j.landing=="Covert")!=10||route.Count(j=>j.landing=="Contested")!=6||route.Count(j=>j.landing=="Hot")!=4)throw new Exception("Mission mix");
   foreach(var j in route.Take(19).SelectMany(j=>j.next==null?new[]{j}:new[]{j,j.next})){
    if(j.salvage<3||j.salvage>10||j.forecast==6&&j.salvage<8)throw new Exception("Supply schedule");
    mixes[(j.patrol.enabled?1:0)+(j.response.enabled?2:0)+(j.distress.enabled?4:0)]=true;
    if(j.patrol.enabled?(j.patrol.round<4||j.patrol.round>6):j.patrol.round!=0||j.jammer)throw new Exception("Patrol timing");
    var sites=j.points.Concat(new[]{j.cache}).ToList();
    if(j.data>=0)sites.Add(j.data);
    if(j.distress.enabled)sites.Add(j.relay);
    if(sites.Distinct().Count()!=sites.Count)throw new Exception("Marker collision on watch "+seed+" at "+j.title);
    if(!j.distress.enabled)continue;
    var map=new Board(g.maps[j.site]);
    if(map.Solid(j.relay)||j.distress.round!=0||j.starts.Contains(j.relay)||j.points.Contains(j.relay)||!j.enemies.Any(r=>r!="Pede"&&g.kit.roles[r].size==1))throw new Exception("Distress schedule");
   }
   if(route.Take(16).Count(j=>j.data>=0)!=12||offers.Length>15||route.Last().data!=-1)throw new Exception("Schedule");
   for(int i=0;i<4;i++)if(route.Skip(4*i).Take(4).Count(j=>j.data>=0)!=3)throw new Exception("Uneven research schedule");
   for(int i=0;i<3;i++)if(route[16+i].data>=0)late[i]++;
   foreach(var j in offers){
    var b=new Board(g.maps[j.site]);
    if(b.Solid(j.data)||b.D(j.data,j.cache)<7||j.points.Contains(j.data)||j.starts.Contains(j.data))throw new Exception("Bad tech site");
    if(route.IndexOf(j)<16)layouts++;
   }
  }
  Check(mixes.All(v=>v),"All eight combinations of independent wave sources generated");
  Check(late.All(total=>total>0&&total<100),"All three late missions can roll both outcomes");
  Check(layouts==1200,"Distinct pickups at 1200 scheduled sites across 100 route layouts");
  g=Create();u=Landing(g);g.J.data=u.pos;g.J.jammer=true;
  Check(g.Act(g.Preview(u,"Plans",u.pos))&&!g.Op.cache&&!g.J.patrol.cut,"Generic data spends two AP without consuming LP cache or cutting wave");
  var other=g.s.units[1];g.J.cache=other.pos;
  Check(g.Act(g.Preview(other,"Salvage",other.pos))&&g.J.patrol.cut,"Salvage remains available and cuts the signal");
  Return(g);
  Check(g.Op.delivered&&g.Op.earned>=3&&g.T.seats[0].line.XP==1&&g.T.seats[1].line.XP==1,"Independent plans and salvage rewards with individual XP");
  g.Dock();g.Op.screen="technology";
  Check(g.Online(0)&&g.T.research<=2,"Automatic research survives docking");
  g.T.research=7;g.J.site=2;g.Op.frames[0]=Rig.Grunt;
  Check(g.Online(Game.Frames)&&g.Prepare()&&g.Squad.First().frame,"Fabrication authorizes outdoor issue");
  g=Create();u=Landing(g);g.J.data=u.pos;g.Act(g.Preview(u,"Plans",u.pos));u.pos=g.J.starts[0];Return(g);
  Check(!g.Op.delivered&&g.T.research==0,"Lost plans carrier grants no research");
  g=Create();u=Landing(g);g.J.kind="Activate";g.J.points=new[]{u.pos};g.Op.number=11;var tech=g.s.units[2];
  Check(g.Need==2&&g.WorkDice(tech)==5&&g.WorkDice(u)==2,"Late technical work favors Tech with kit");
  g.J.kind="Rescue";Check(g.WorkDice(tech)==2&&g.WorkDice(u)==3,"Command uses operator Command without Tech bonuses");
  g.s.rng=1;u.reroll=0;u.stats["Command"]=2;
  Check(g.Act(g.Preview(u,"Work",u.pos))&&g.J.progress==0&&u.objectives==0&&u.ap==1,"Failed Command check spends AP but scores nothing");
  u.stats["Command"]=5;for(uint seed=2;seed<100&&!g.Op.triggered;seed++){u.ap=2;g.s.rng=seed;g.Act(g.Preview(u,"Work",u.pos));}
  Check(g.Op.triggered&&u.objectives==1&&!g.Preview(u,"Work",u.pos).Valid,"Successful retry scores one objective once");
  g=Create();u=Landing(g);int n=g.Pack.Count();g.s.round=g.J.patrol.round-1;g.PatrolEnd();g.PatrolEnd();
  Check(g.Pack.Count()==2*n&&g.Pack.All(v=>Game.Family(g.J.faction).Contains(v.role)),"Single full-strength same-family wave");
  g=Create();u=Landing(g);g.Op.lp=0;g.Op.grenades=12;Return(g);Check(g.Op.lp==0,"No negative LP");
  g=Create();u=Landing(g);u.kit.rocket=true;
  int aim=Enumerable.Range(0,g.b.N).First(q=>!g.b.Solid(q)&&g.b.Sight(u.pos,q)>=0&&g.b.D(u.pos,q)>=8&&g.b.D(u.pos,q)<=12);
  Check(g.Act(g.Preview(u,"LATW",aim))&&g.Op.grenades==0,"LATW excluded from grenade spending");
  u.ap=2;Check(g.Act(g.Preview(u,"Throw",aim))&&g.Act(g.Preview(u,"Launch",aim))&&g.Op.grenades==2,"Thrown and rifle grenades counted at use");
  g=Create();u=Landing(g);g.Op.grenades=2;Return(g);Check(g.Op.grenadeCost==0,"Two grenades do not cost LP");
  g=Create();g.T.route[0]=Game.Copy(g.T.route.First(j=>j.next!=null));g.Assign();u=Landing(g);
  g.Op.grenades=2;u.objectives=2;Return(g);
  Check(g.BossStage&&g.Op.grenades==2&&g.T.journal.Count==0,"No mid-operation billing or promotion");
  g.Op.screen="";g.Deploy();g.s.phase="squad";g.Op.grenades++;u.kills=4;Return(g);
  Check(g.Op.grenadeCost==1&&g.T.seats[0].line.XP==4&&g.Eligible(g.T.seats[0]),"Two maps combine grenade use, objective XP and kills");
  Infiltration();ContactFixtures();UpdateChecks();Maintenance();Steel();Heavy();Applied();Powered();HeavyMetal();NewFrontiers(follow);LongWatch();
  Console.WriteLine("Functional checks complete");
 }
}
