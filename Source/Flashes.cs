using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
namespace BattleClones {
 public partial class Table {
  string[] banner;
  DateTime bannerUntil;
  void WaveBanner(){
   DateTime now=DateTime.UtcNow;
   if(banner!=null&&now>bannerUntil)banner=null;
   if(banner==null&&game.alerts.Count>0){
    banner=game.alerts.Dequeue();bannerUntil=now.AddSeconds(3);
   }
   if(banner==null)return;
   double x=bw/2,y=notice!=""?149:104;
   string color=banner[0].Contains("SILENCED")?mint:amber;
   Box(x-235,y,470,60,"F210171D",color);Box(x-235,y,5,60,color);
   Txt(banner[0],x,y+7,18,color,"title",453,true);
   Txt(banner[1],x,y+32,15,white,"normal",450,true);
  }
  void BurnMark(Point pt){
   double time=DateTime.UtcNow.TimeOfDay.TotalSeconds;
   double x=pt.X-cell*.31,y=pt.Y-cell*.25;
   Oval(x,y,9,9,"D4211514","FF8930");
   for(int i=-1;i<=1;i++){
    double h=5+2*Math.Sin(time*13+i*4)+2*(1-Math.Abs(i));
    Oval(x+3*i,y+3-h*.56,3,h,"FF5621");
    Oval(x+3*i,y+3-h*.35,1.6,h*.54,"FFF591");
   }
  }
  bool WeaponFlash(Order o,Point a,Point v,double t){
   var rng=new Random(733);double unit=cell;
   if(o.weapon=="rail"||o.weapon=="shockgun"){
    string tint=o.weapon=="rail"?"75F6FF":"C39AFF";
    Vector dir=v-a;if(dir.Length>0)dir.Normalize();Vector cross=new Vector(-dir.Y,dir.X);
    Point head=a+(v-a)*Math.Min(1,t*3.8);
    Line(a.X,a.Y,head.X,head.Y,"4848C7FF",12);
    Line(a.X,a.Y,head.X,head.Y,tint,4);
    Line(a.X,a.Y,head.X,head.Y,white,1.7);
    for(int k=0;k<9;k++){
     Point p=a+(head-a)*((k+t)/9);double r=(.09+.21*t)*unit;
     Line(p.X-cross.X*r,p.Y-cross.Y*r,p.X+cross.X*r,p.Y+cross.Y*r,tint,1.6);
    }
    if(t>.26)Oval(v.X,v.Y,unit*t,unit*t,"456D99DF",white,2);
    return true;
   }
   if(o.weapon=="pods"||o.weapon=="rack"){
    for(int k=0;k<o.ammo;k++){
     double f=Math.Min(1,Math.Max(0,(t-k*.14)*1.8));
     Point last=a;
     for(int j=1;j<=18;j++){
      double p=j*f/18;
      Point cur=a+(v-a)*p;cur.Y-=unit*(k==0?2.1:1.25)*Math.Sin(Math.PI*p);
      Line(last.X,last.Y,cur.X,cur.Y,j<16?"76CCD8DA":"FF8544",j<16?3:4);
      last=cur;
     }
     Oval(last.X,last.Y,4,4,white,amber,1);
     if(f==1){
      double r=(t-.52)*unit*game.kit.weapons[o.weapon].blast;
      Oval(v.X,v.Y,r,r,"88FF6B16",amber,3);
      Oval(v.X,v.Y,r*.65,r*.65,"90FFBB58",white,1.5);
     }
    }
    return true;
   }
   if(o.key=="Shield"||o.key=="Cloak"||o.key=="Inject"||o.key=="Dispense"){
    bool heal=o.key=="Inject"||o.key=="Dispense";
    string tint=heal?mint:o.key=="Cloak"?"C89AFF":"85E1FF";
    double r=unit*(.29+.6*t);
    Oval(v.X,v.Y,r,r,null,tint,3);
    if(heal){Box(v.X-3,v.Y-14,6,28,tint);Box(v.X-14,v.Y-3,28,6,tint);}
    else Oval(v.X,v.Y,r*.77,r*.77,null,tint,1);
    return true;
   }
   if(o.weapon=="plasma"||o.weapon=="pulse"||o.weapon=="blaster"){
    string tint=o.weapon=="blaster"?"D6AEFF":o.weapon=="pulse"?"72FFE1":"79DFFF";
    int bolts=o.ammo>1?3:1;
    for(int i=0;i<bolts;i++){
     double f=Math.Max(0,Math.Min(1,1.8*t-.19*i)),g=Math.Max(0,f-(o.weapon=="plasma"?.9:.35));
     var tail=a+(v-a)*g;var head=a+(v-a)*f;
     Line(tail.X,tail.Y,head.X,head.Y,tint,o.weapon=="plasma"?8:3);
     Line(tail.X,tail.Y,head.X,head.Y,white,1.4);
     if(f==1)Oval(v.X,v.Y,t*unit*.38,t*unit*.38,null,tint,2);
    }
    return true;
   }
   if(o.key=="Jet"){
    var p=Moving(o.actor);
    for(int i=0;i<32;i++){
     double r=rng.NextDouble(),f=rng.NextDouble()-.5;
     Oval(p.X+unit*(f*r*.75+(i%2==1?.21:-.21)),p.Y+unit*(.32+r*.76),unit*.07,unit*.13,r>.65?"7C38BFFF":"DBBDF9FF");
     double h=t<.65?t:(t-.65)*2.8;Point q=t<.65?a:v;
     Oval(q.X+f*unit*h*3,q.Y+r*unit*.45-h*unit*.3,unit*r*.4,unit*r*.2,"48C7B198");
    }
    return true;
   }
   if(o.weapon=="flamer"){
    // The same wall-clipped footprint used for targeting masks the jet.
    var mask=new GeometryGroup{FillRule=FillRule.Nonzero};
    foreach(int q in o.cone){var p=Center(q);mask.Children.Add(new RectangleGeometry(new Rect(p.X-unit*.51,p.Y-unit*.51,unit*1.02,unit*1.02)));}
    d.PushClip(mask);
    var glow=new RadialGradientBrush(Color.FromArgb(220,255,168,14),Color.FromArgb(0,255,71,0));
    Vector aim=v-a;aim.Normalize();Vector right=new Vector(-aim.Y,aim.X);
    double length=unit/Math.Max(Math.Abs(aim.X),Math.Abs(aim.Y))*6;
    double front=Math.Min(1,t*2.1),back=Math.Max(0,(t-.56)*2.3);
    for(int layer=0;layer<3;layer++){
     for(int k=0;k<62;k++){
      double phase=(k/62.0+t*1.48)%1;
      double f=back+phase*(front-back);
      double radius=unit*(.15+f*.98)*Math.Min(1,(1.05-f)*4.3);
      double drift=Math.Sin(f*14-t*12)*radius*.12;
      Point p=a+aim*(length*f*.99)+right*(drift+(rng.NextDouble()-.5)*radius*(2.1-layer*.72));
      double r=radius*(.20+rng.NextDouble()*.29)/(1+layer*.28);
      if(layer==0)d.DrawEllipse(glow,null,p,r*2.6,r*2.6);
      var plume=new StreamGeometry();
      using(var ctx=plume.Open()){
       var side=p+right*r;var tip=p+aim*(r*(1.6+rng.NextDouble()*2.2))+right*(r*Math.Sin(k+t*20));
       ctx.BeginFigure(side,true,true);
       ctx.QuadraticBezierTo(p+aim*(r*2),tip,true,true);
       ctx.QuadraticBezierTo(p+aim*r,p-right*r,true,true);
       ctx.QuadraticBezierTo(p-aim*(r*2),side,true,true);
      }
      d.DrawGeometry(Brush(layer==0?"80FF3909":layer==1?"A6FF8312":"85FFF59A"),null,plume);
     }
    }
    for(int k=0;k<50;k++){
     double f=(rng.NextDouble()+t*1.8)%1;if(f>front)continue;
     var p=a+aim*(length*f)+right*((rng.NextDouble()-.5)*unit*(.7+3*f));
     if(f<back)d.DrawEllipse(new RadialGradientBrush(Color.FromArgb(120,60,49,44),Colors.Transparent),null,p,unit*.7,unit*.9);
     else {var end=p+aim*(unit*.17);Line(p.X,p.Y,end.X,end.Y,"FFFFDE93",1.5);}
    }
    d.Pop();
    var nozzle=a+aim*unit*.62;Line(a.X,a.Y,nozzle.X,nozzle.Y,"FFFFA12A",unit*.19);Line(a.X,a.Y,nozzle.X,nozzle.Y,white,unit*.08);return true;
   }
   if(o.weapon!="psycho"&&o.weapon!="shotgun")return false;
   double pulse=t*(o.ammo>1?3:1)%1;
   foreach(int q in o.cone.Count==0?new[]{o.cell}:o.cone.ToArray()){
    var end=Center(q);if(o.cone.Count>0&&B.D(o.from,q)<4)continue;
    for(int i=0;i<5;i++){
     Vector ray=end-a+new Vector(unit*(rng.NextDouble()-.5),unit*(rng.NextDouble()-.5));
     var head=a+ray*Math.Min(1,pulse*3.5);var tail=a+ray*Math.Max(0,Math.Min(.93,pulse*3.5-.38));
     Line(tail.X,tail.Y,head.X,head.Y,o.weapon=="psycho"?"FF843A":"FFF7CE",1.8);
     if(pulse>.24)Oval(head.X,head.Y,unit*.11,unit*.11,o.weapon=="psycho"?"FFFF6830":"FFFBD89A");
    }
   }
   double size=unit*(1-pulse);Oval(a.X,a.Y,size*.4,size*.4,"A6FF9C3D");Oval(a.X,a.Y,size*.26,size*.26,"FFF5BE");return true;
  }
 }
}
