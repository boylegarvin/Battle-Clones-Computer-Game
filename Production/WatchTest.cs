using System;
using System.Linq;
using BattleClones;

partial class Functional {
 static void LongWatch(){
  var g=Create();
  Check(Game.Dialogue.Count>=24&&Game.Dialogue.All(k=>k.Value.Distinct().Count()==6),"Each Mentor has a line for every new cue");
  for(int i=0;i<6;i++){
   g.Op.voice=i;
   foreach(var k in Game.Dialogue.Keys)if(g.Voice(k,"Test",5).Contains("{"))throw new Exception("Voice "+k);
  }
  Check(Game.Deck.Length==36&&Game.Deck.All(q=>Game.Dialogue.ContainsKey(q.dept))&&Game.Deck.Select(q=>q.title).Distinct().Count()==36,"36 distinct incident cards");
  var rng=g.s.rng;int chances=0;
  for(int i=0;i<Game.Deck.Length;i++)for(int pick=0;pick<2;pick++){
   g.Op.number=5;g.Op.screen="bay";g.Op.lp=10;g.T.spare=10;g.T.research=0;
   g.T.calendar[5]=i;g.T.decisions.Clear();g.T.seats[0].hp=1;g.T.seats[0].line.stress=2;
   var card=Game.Deck[i];var o=card.choices[pick];
   if(!g.Respond(pick)||g.Incident>=0||g.Respond(1-pick)||g.T.decisions.Count!=1||
      g.Op.lp!=10+o.lp||g.T.spare!=10+o.body||g.Op.kitCredit!=o.kit||g.s.rng!=rng||
      g.T.seats[0].hp!=1+o.heal||g.T.seats[0].line.stress!=2-o.rest)throw new Exception(card.title);
   if(o.study>0)chances+=g.T.research;
  }
  Check(chances>0&&chances<Game.Deck.Sum(q=>q.choices.Count(c=>c.study>0)),"All 72 orders settle once with exact costs, stable combat RNG and both lab outcomes");
  g=Create();var relief=Game.Deck[8].choices[0];
  Check(g.PreviewOrder(relief)=="No recovery needed","Full-health rested squad receives a no-benefit warning");
  g.T.seats[1].hp--;g.T.seats[1].line.stress=3;g.T.seats[2].hp=0;g.T.seats[2].lost=true;
  Check(g.PreviewOrder(relief).Contains("+1 HP")&&g.PreviewOrder(relief).Contains("−1 Stress"),"Incident recovery preview respects caps and excludes casualties");
  g=Create();g.Op.number=5;g.T.calendar[5]=1;g.Op.lp=0;g.T.spare=0;
  Check(!g.Respond(0)&&!g.Respond(1)&&g.Incident==1&&!g.T.decisions.Any(),"Cannot spend a missing body or overdraw LP");
  g.T.spare=1;g.T.seats[0].lost=g.T.seats[1].lost=g.T.seats[2].lost=true;
  Check(!g.Respond(1),"Protect the fourth deployable body");
  g=Create();g.Op.number=5;g.T.calendar[5]=4;g.T.research=9;
  Check(!g.Respond(0)&&g.Respond(1),"Completed lab refuses redundant research but allows the alternative");
  g=Create();g.Op.number=5;g.T.calendar[5]=6;int bank=g.Op.lp;
  Check(g.Respond(0)&&g.Op.lp==bank-1,"Issue credit paid at the bay");
  Files.Commit(g.s);g.s=Files.Resume("watch",g.m);
  Check(g.Incident<0&&!g.Respond(1)&&g.T.decisions.Single().card==6&&g.Op.kitCredit==5,"Signed order and discount survive checkpoint without duplicate rewards");
  g.Op.extra[0]=1;g.Op.chosen[4]=true;
  Check(g.KitPrice>0&&g.Price==1,"Kit discount cannot pay for a fifth soldier");
  g.Op.number=1;Landing(g);Return(g);g.Dock();
  Check(g.Op.kitCredit==0,"Unused discount expires on next assignment");
  g=Create();g.T.calendar[1]=0;Landing(g);
  Check(g.T.decisions.Single().order=="No intervention"&&!g.Respond(0),"Unanswered orders close on actual deployment");
  g=Create(2);var hero=Landing(g);var spider=g.Pack.First(t=>t.role=="Spider");
  g.Damage(spider,200,hero,true,true);Return(g);
  Check(g.T.seats[0].line.spiders==1&&g.T.journal.Single().kills==1&&g.T.journal[0].highlight.Contains(hero.name),"First kill announcement and Star Spider credit");
  g=MetalDrop("Goliath");hero=g.Crew("Driver");g.Damage(Tank(g),200,hero,true,false,2);Return(g);
  Check(g.T.seats.First(a=>a.line.id==hero.line.id).line.tierKills==1,"Walker pilot keeps Tier 2 kill");
  g=Create();var seat=g.T.seats[0];seat.ended=true;seat.lost=true;seat.line.kills=26;
  Check(g.Replace(0)&&g.T.retired.Single()==seat&&g.Honours(seat).Contains(0)&&g.T.seats[0].line.kills==0&&g.T.decants==1,"Retired line keeps decorations, new recruit starts clean");
  g=Create();var l=g.T.seats[0].line;
  l.stabilized=3;l.spiders=15;l.tierKills=2;l.drops=20;l.kills=25;
  for(int i=1;i<=5;i++){
   var e=new Entry{number=i};e.crew.Add(new Record{body="b"+i,lineId=l.id});g.T.journal.Add(e);
  }
  l.iteration=5;g.T.ending="Tour complete";
  Check(g.Honours(g.T.seats[0]).SequenceEqual(new[]{0,1,3,4,5,6})&&!g.Honours(g.T.seats[1]).Any(),"Award thresholds, five served bodies and reserve exclusion");
  g=Create();g.T.route[0]=Game.Copy(g.T.route.First(t=>t.next!=null));g.Assign();hero=Landing(g);
  int original=g.J.site;hero.pos=g.J.starts[0];g.Op.cache=true;Return(g);
  g.Op.screen="";g.Deploy();g.s.phase="squad";g.Op.cache=true;Return(g);
  var major=g.T.journal.Single();
  Check(major.caches==2&&major.firstSite==original&&major.finalSite!=original&&major.crew.First().site==original,"Both caches and exact casualty site survive a two-map operation");
  g.Dock();g.J.site=original;
  Check(g.IntelMemory().Contains(hero.name),"Revisit names the body lost on the first map");
  for(int variant=0;variant<3;variant++){
   g=Create(13);int maps=0;
   for(int n=1;n<=20;n++){
    if(g.Incident>=0&&!g.Respond(1))g.Respond(0);
    for(int i=0;i<6;i++)if(g.Eligible(g.T.seats[i])){
     var line=g.T.seats[i].line;
     if(!g.Promote(i,line.improved.Count,g.Options(line).First()))throw new Exception("Promotion "+n);
    }
    g.Recommend();Landing(g);maps++;
    if(variant==1||variant==2&&n==20){g.Op.triggered=false;g.Resolve(false);}
    else {
     Return(g);
     if(g.BossStage){g.Op.screen="";g.Deploy();g.s.phase="squad";maps++;Return(g);}
    }
    if(!g.Dock())throw new Exception("Dock "+n);
    Files.Commit(g.s);g.s=Files.Resume("watch",g.m);
    if(g.T.ending!="")break;
   }
   string end=new[]{"Tour complete","Seven failures","Finale lost"}[variant];
   Check(g.T.ending==end&&g.Op.screen=="ending"&&g.T.journal.Count==(variant==1?7:20)&&
    (variant!=0||maps==24&&g.T.decisions.Count>=6&&g.Honours(g.T.seats[0]).Contains(2)),"Controlled patrol with checkpoint at each dock / "+end+" / "+maps+" maps");
  }
  g=Create();g.T.spare=0;Landing(g);foreach(var casualty in g.Squad.Take(3))casualty.pos=g.J.starts[0];Return(g);
  Check(g.T.ending=="Crew depleted"&&g.LostBodies==3&&g.Originals==3&&g.Rating==5,"Crew depletion, loss penalty and original line counts");
 }
}
