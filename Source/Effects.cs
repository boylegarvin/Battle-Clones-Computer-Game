using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Media;
using System.IO;
namespace BattleClones {
 public partial class Table {
  void Symbol(string key,double x,double y,string c){
   d.PushTransform(new TranslateTransform(x,y));
   switch(key){
    case "Sneak":case "Move":case "Break":case "Force":case "Stand":
     for(int i=-3;i<=3;i+=6){Line(i-3,-6,i+2,0,c,2);Line(i+2,0,i-3,6,c,2);}break;
    case "Fire":case "Aim":
     Oval(0,0,6,6,null,c,1.5);Line(-9,0,-3,0,c,1.5);Line(3,0,9,0,c,1.5);
     Line(0,-9,0,-3,c,1.5);Line(0,3,0,9,c,1.5);if(key=="Aim")Oval(0,0,2,2,c);break;
    case "Burst":case "Reload":case "Load tube":
     for(int i=-5;i<=5;i+=5){Box(i-1,-3,3,8,c);Box(i-1,6,3,1,c);Line(i+.5,-5,i+.5,-3,c,1.8);}break;
    case "Switch":
     Line(-8,-4,8,-4,c,2);Line(8,-4,4,-8,c,2);Line(8,4,-8,4,c,2);Line(-8,4,-4,8,c,2);break;
    case "Inject":case "Dispense":case "Stabilize":case "Stimgel":case "Rally":case "Assist":
     Box(-2,-7,4,14,c);Box(-7,-2,14,4,c);if(key=="Stabilize")Oval(0,0,9,9,null,c);break;
    case "Missile":case "Launch":case "Throw":
     Oval(-1,2,5,6,c);Box(-3,-6,5,2,c);Line(2,-5,7,-1,c,1.5);Oval(4,-6,2,2,null,c);break;
    case "Plasma":case "Knife":
     Line(-7,7,5,-5,c,3);Line(-6,0,0,6,c,1.8);Line(5,-5,8,-8,c,1.5);break;
    default:
     Line(-6,-6,6,-6,c,1.8);Line(-6,-6,-6,2,c,2);Line(6,-6,6,2,c,2);Line(-6,2,0,8,c,2);Line(6,2,0,8,c,2);break;
   }
   d.Pop();
  }
  bool audioOn=true;
  Dictionary<string,byte[]> sounds=new Dictionary<string,byte[]>();
  // Short offline mono PCM cues. This noise source cannot touch tactical dice.
  void Effects(Order o){
   if(!audioOn)return;
   if(o.weapon=="rail"||o.weapon=="pods"||o.weapon=="rack"){PlayCue("blast");return;}
   if(o.weapon=="blaster"){PlayCue("kit");return;}
   if(o.key=="Jet"){PlayCue("jets");return;}
   if(o.weapon=="flamer"||o.weapon=="shotgun"||o.weapon=="psycho"){
    PlayCue(o.weapon=="flamer"?"flame":o.weapon=="shotgun"?"buck":o.ammo>1?"volley":"psycho");return;
   }
   PlayCue(o.weapon=="shockgun"?"blast":o.weapon=="coax"?"burst":o.key=="Drive"?"step":Game.Explosive(o.key)?"blast":o.actor.enemy&&o.weapon!=null?"claw":o.ammo>1?"burst":o.ammo>0?"shot":Game.Walk(o.key)?"step":"kit");
  }
  void PlayCue(string name){
   try{
    if(!sounds.ContainsKey(name)&&(name=="jets"||name=="flame"||name=="buck"||name=="psycho"||name=="volley"))
     sounds[name]=File.ReadAllBytes(Path.Combine(Files.Root,"Content","Cues",name+".wav"));
    if(!sounds.ContainsKey(name)){
     var stream=new MemoryStream();var w=new BinaryWriter(stream);
     int count=name=="blast"?15000:name=="burst"?8300:name=="step"?3950:5200;
     w.Write(0x46464952);w.Write(36+count*2);w.Write(0x45564157);w.Write(0x20746D66);w.Write(16);
     w.Write((short)1);w.Write((short)1);w.Write(22050);w.Write(44100);w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(count*2);
     Random noise=new Random(233);double last=0;
     for(int i=0;i<count;i++){
      double t=(name=="burst"&&i<4400?i%2200:name=="burst"?i-4400:i)/22050.0;
      double n=noise.NextDouble()*2-1;last=.85*last+.15*n;
      double v=name=="blast"?Math.Exp(-6*t)*(last*2+.28*Math.Sin(310*t)):
       name=="claw"?Math.Exp(-18*t)*(.4*n+.5*Math.Sin(2100*t-4000*t*t)):
       name=="step"?Math.Exp(-31*t)*(.3*last+.25*Math.Sin(500*t)):
       name=="kit"?Math.Exp(-32*t)*.2*Math.Sin(4700*t):
       Math.Exp(-33*t)*(.6*n+.4*Math.Sin(820*t+120*Math.Sqrt(t)));
      w.Write((short)(v*10500*Math.Min(1,(count-i)/250.0)));
     }
     w.Flush();stream.Position=0;sounds[name]=stream.ToArray();
    }
    if(!testing)PlayBuffer(sounds[name]);
   }catch(Exception e){Notify(e.Message);}
  }
 }
}
