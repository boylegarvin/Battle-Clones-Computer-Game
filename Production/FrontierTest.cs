using System;
using System.IO;
using System.Linq;
using BattleClones;
partial class Functional {
 static void SurveyRoute(Game g,int[] follow){
  var route=g.T.route;
  if(route.Count!=20||route.Take(18).Select(j=>j.site).Distinct().Count()!=18||
     route[18].site==5||route.Last().site!=5||route.Count(j=>j.next!=null)!=4)
   throw new Exception("Patrol coverage "+g.s.seed);
  for(int i=0;i<route.Count;i++){
   var j=route[i];
   if(i>0&&route[i-1].site==j.site)throw new Exception("Repeated landing");
   if(j.next!=null){
    if(j.next.site==j.site||j.next.site==route[i+1].site||j.next.faction!=j.faction)
     throw new Exception("Follow-on map");
    if(follow[j.next.site]++==0&&j.next.site>=9){
     var transfer=Create(g.s.seed);transfer.Op.number=i+1;transfer.Assign();
     transfer.Recommend();Landing(transfer);Return(transfer);
     if(!transfer.BossStage||transfer.J.site!=j.next.site||transfer.s.round!=0||
        transfer.J.limit!=10||!transfer.Pack.Any(z=>z.role==j.next.boss))
      throw new Exception("Boss transfer "+j.next.site);
     Clearances(transfer);transfer.Formation(1);Clearances(transfer);
    }
   }
   int limit=g.front.maxHullWidth[j.site];
   if(j.heavy!=null&&j.faction=="Convergence"&&g.kit.roles[j.heavy].span>limit)
    throw new Exception("Oversized enemy vehicle");
   for(int k=0;k<4;k++)if(j.parks[k]>=0&&(j.next!=null||g.kit.roles[Game.Assets[k]].span>limit))
    throw new Exception("Oversized support");
  }
 }
 static void NewFrontiers(int[] follow){
  Check(follow.Skip(9).All(n=>n>0)&&follow.Sum()==400,"100 tours cover 18 primary sites, four operations each and Kestrel finale. Transferred to a boss fight on each new site");
  var g=Create();
  Check(g.maps.Length==18&&g.maps.Select(m=>m.floor).Distinct().Count()==18,"18 distinct patrol paintings");
  foreach(var m in g.maps){
   if(m.width!=36||m.height!=27||!File.Exists(Path.Combine("Assets",m.floor)))throw new Exception("Art or scale "+m.name);
  }
  int[] seeds={13,9,5,15,7,124,3,32,24};
  for(int id=9;id<18;id++){
   g=Create(seeds[id-9]);var m=g.m;var b=new Board(m);
   if(g.J.site!=id||m.entries.Length!=3||m.formations.Length!=2||
      string.IsNullOrEmpty(m.detail)||string.IsNullOrEmpty(m.echo)||string.IsNullOrEmpty(m.transmission))
    throw new Exception("Missing survey "+id);
   var lane=b.Paths(new Unit{pos=b.P(m.formations[0][0],m.formations[0][1])},2*b.N);
   if(m.entries.Concat(m.interactions).Any(x=>lane.cost[b.P(x[0],x[1])]==int.MaxValue)||
      Enumerable.Range(0,b.N).Any(p=>b.zone[p]&&(b.Solid(p)||lane.cost[p]==int.MaxValue)))
    throw new Exception("Disconnected site "+m.name);
   g.T.research=9;
   if(g.Outdoor!=(id!=14&&id!=17)||Game.Assets.Any(a=>g.CanAsset(a)!=g.Outdoor))
    throw new Exception("Hull clearance "+m.name);
   g.Recommend();g.Op.chosen=Enumerable.Repeat(true,6).ToArray();
   if(!g.Prepare())throw new Exception("Drop "+m.name);
   Clearances(g);g.Formation(1);Clearances(g);
   g.Op.screen="";g.Deploy();
   for(int i=0;i<3;i++)for(int n=0;n<4;n++)g.Spawn(Game.Family(g.J.faction)[0],"Survey",i);
   Clearances(g);
   Check(g.Squad.Count()==6&&g.Pack.Count()==12+g.J.enemies.Length,m.name+" / connected anchors, hulls, six clones, both formations and three crowded entries");
  }
 }
}
