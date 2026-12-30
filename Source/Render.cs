using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Media.Imaging;
namespace BattleClones {
 public partial class Table {
  DrawingContext d;
  const string ink="11171C",panel="1A2229",box="242F37",line="39464D",white="F3F0E7",soft="B3C2C7",amber="FFC062",red="FF624F",mint="78E0D3",dark="0B1014";
  Dictionary<string,SolidColorBrush> brushes=new Dictionary<string,SolidColorBrush>();
  Dictionary<string,Typeface> types=new Dictionary<string,Typeface>();
  SolidColorBrush Brush(string color){
   SolidColorBrush r;if(brushes.TryGetValue(color,out r))return r;
   r=new SolidColorBrush((Color)ColorConverter.ConvertFromString("#"+color));r.Freeze();brushes[color]=r;return r;
  }
  Pen Pen(string color,double w=1){return new Pen(Brush(color),w);}
  void Box(double x,double y,double w,double h,string c,string stroke=null,double width=1){
   if(w<=0||h<=0)return;
   d.DrawRectangle(c==null?null:Brush(c),stroke==null?null:Pen(stroke,width),new Rect(x,y,w,h));
  }
  void Line(double x,double y,double a,double b,string c,double w=1){d.DrawLine(Pen(c,w),new Point(x,y),new Point(a,b));}
  void Oval(double x,double y,double w,double h,string c,string edge=null,double width=1){
   d.DrawEllipse(c==null?null:Brush(c),edge==null?null:Pen(edge,width),new Point(x,y),w,h);
  }
  void Txt(string text,double x,double y,double size,string c=white,string font="bold",double max=0,bool center=false,bool wrap=false){
   Typeface face;
   if(!types.TryGetValue(font,out face)){
    face=new Typeface(new FontFamily(font=="mono"?"Consolas":font=="title"?"Bahnschrift":font=="icon"?"Segoe UI Symbol":"Segoe UI"),
    FontStyles.Normal,font=="bold"||font=="title"?FontWeights.Bold:FontWeights.Normal,FontStretches.Normal);types[font]=face;
   }
   var f=new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,face,size,Brush(c),VisualTreeHelper.GetDpi(this).PixelsPerDip);
   if(max>0){f.MaxTextWidth=max;if(!wrap){f.MaxLineCount=1;f.Trimming=TextTrimming.CharacterEllipsis;}}
   if(center){f.TextAlignment=TextAlignment.Center;if(max>0)x-=max/2;}
   d.DrawText(f,new Point(Math.Round(x),Math.Round(y)));
  }
  void Image(string file,double x,double y,double w,double h){d.DrawImage(art[file],new Rect(x,y,w,h));}
  void Portrait(Unit u,double x,double y,double w,double h){
   var file=u.frame?"rig"+u.rig:(u.line!=null&&u.line.sprite!=null?u.line.sprite:game.Role(u).sprite)+".png";var a=art[file];
   d.PushClip(new RectangleGeometry(new Rect(x,y,w,h)));
   Box(x,y,w,h,"38424A");
   double height=h*(u.frame?1.49:2.3),width=height*a.PixelWidth/a.PixelHeight;
   Image(file,x+w*.5-width*(u.frame?.50:u.role=="Assault"?.45:u.role=="Heavy"?.43:.57),y+1,width,height);
   d.Pop();
  }
  void Hit(double x,double y,double w,double h,Action action,string help=""){
   var rect=new Rect(x,y,w,h);buttons.Add(Tuple.Create(rect,action,help));
   if(rect.Contains(pointer))tip=help;
  }
  void Button(double x,double y,double w,double h,string label,Action a,bool hot=false,string hint="",bool active=false){
   bool over=new Rect(x,y,w,h).Contains(pointer);
   Box(x,y,w,h,hot?(over?"FFDB9C":amber):over?"3B4A53":active?"344147":box,hot?amber:active?mint:line);
   Txt(label,x+w/2,y+h/2-(hot?11:9),hot?16:13,hot?ink:active?mint:white,"bold",w-6,true);
   Hit(x,y,w,h,a,hint);
  }
  Point Center(int p){return new Point(dx+cell*(p%B.W+.5),dy+cell*(p/B.W+.5));}
  void Tile(int p,string fill,string rim=null,double w=1){
   if(p<0)return;Point t=Center(p);Box(t.X-cell/2,t.Y-cell/2,cell,cell,fill,rim,w);
  }
  void Camera(){
   cell=zoom*Math.Min(bw/27.8,bh/14.6);
   double a=bw/cell*.5,h=bh/cell*.5;
   cx=a>B.W/2.0?B.W/2.0:Math.Max(a,Math.Min(B.W-a,cx));
   cy=h>B.H/2.0?B.H/2.0:Math.Max(h,Math.Min(B.H-h,cy));
   dx=bw/2-cx*cell;dy=58+bh/2-cy*cell;
   hover=modal==""?Square(pointer):-1;
  }
  void BoardArt(Order o){
   d.PushClip(new RectangleGeometry(new Rect(0,58,bw,bh)));
   Box(0,58,bw,bh,dark);
   Image(game.m.floor,dx,dy,cell*B.W,cell*B.H);
   if(grid){
    for(int j=0;j<=B.H;j++)Line(dx,dy+cell*j,dx+B.W*cell,dy+cell*j,"610F151B",1);
    for(int j=0;j<=B.W;j++)Line(dx+cell*j,dy,dx+cell*j,dy+B.H*cell,"610F151B",1);
    for(int j=0;j<B.N;j++)if(B.terrain[j]=="fence"||B.terrain[j]=="slow"||B.terrain[j]=="low"){
     var p=Center(j);double x=p.X-cell*.4,y=p.Y+cell*.38;
     if(B.terrain[j]=="low")Box(x,y-3,cell*.34,4,amber);
     else {Line(x,y,x+4,y-5,white,1.6);Line(x+4,y,x+8,y-5,white,1.6);}
    }
   }
   MissionTiles();
   if(ours&&mode=="Exit")for(int p=0;p<B.N;p++)if(game.ExitCell(p))Tile(p,"685CDAD2",mint,1.4);
   if(ours&&mode=="Jet")for(int p=0;p<B.N;p++)if(B.D(U.pos,p)<=12&&p!=U.pos&&B.Fit(U,p,true)>0)Tile(p,"3248EADC",B.D(U.pos,p)==12?mint:null,1);
   if(o!=null&&o.Valid)foreach(int p in o.cone){
    var mark=game.SeenAt(p);bool friend=mark!=null&&!mark.enemy;
    Tile(p,friend?"BBDC2737":mark!=null?"AAFF9124":"56FF8121",friend?"FF3035":"FBA145",friend?3:1);
   }
   if(ours&&(mode=="Set up"||mode=="Pack up")){
    for(int p=0;p<B.N;p++)if(B.D(U.pos,p)==1&&game.Preview(U,mode,p).Valid)Tile(p,"5578E0D3",mint,2);
   }
   if(game.Field&&ours&&noiseView){
    string key=o!=null&&o.Valid?o.key:mode;int radius=game.Radius(U,key);
    for(int p=0;p<B.N;p++)if(!B.Solid(p)){
     bool heard=o!=null&&o.Valid&&Game.Walk(key)?o.path.Any(q=>game.Hears(q,p,radius)):game.Hears(U.pos,p,radius);
     if(o!=null&&o.Valid&&Game.Explosive(key)&&game.Hears(o.cell,p,24))heard=true;
     if(heard)Tile(p,"35FFB540","47FFB540");
    }
   }
   var sentry=game.SeenAt(hover);
   int origin=sentry!=null&&sentry.Sentry?hover:o!=null&&o.Valid&&o.key=="Set up"?o.cell:-1;
   if(origin>=0){
    for(int p=0;p<B.N;p++)if(!B.Solid(p)&&B.D(origin,p)<=12&&B.Sight(origin,p)>=0)Tile(p,"1878E0D3");
    if(sentry!=null&&sentry.Sentry){var shot=game.SentryTarget(sentry);if(shot!=null)Tile(shot.cell,"66FF624F",red,2);}
    else Image("sentry.png",Center(origin).X-cell*.40,Center(origin).Y-cell*.7,cell*.80,cell*.98);
   }
   if(deploy||paths!=null&&ours){
    var tiles=new HashSet<int>();
    for(int p=0;p<B.N;p++)if(deploy?B.zone[p]:paths.cost[p]<=game.Stride(mode=="Drive"?game.APC:U))tiles.Add(p);
    foreach(int p in tiles){
     string c=deploy?amber:mint;Tile(p,(deploy?"27":"29")+c);
     var t=Center(p);double x=t.X-cell/2,y=t.Y-cell/2;
     if(!tiles.Contains(p-B.W))Line(x,y,x+cell,y,c,2);
     if(!tiles.Contains(p+B.W))Line(x,y+cell,x+cell,y+cell,c,2);
     if(!tiles.Contains(p-1))Line(x,y,x,y+cell,c,2);
     if(!tiles.Contains(p+1))Line(x+cell,y,x+cell,y+cell,c,2);
    }
   }
   foreach(int p in S.corpses){
    var t=Center(p);Oval(t.X,t.Y,cell*.39,cell*.24,"9943211A");
    Line(t.X-5,t.Y-5,t.X+5,t.Y+5,"B8E4B495",2);Line(t.X-5,t.Y+5,t.X+5,t.Y-5,"B8E4B495",2);
   }
   if(o!=null&&o.Valid&&!Game.Immediate(o.key)&&(!game.Special(o.key)||o.key=="Strike")){
    if(o.key=="Smoke")for(int j=0;j<B.N;j++)if(B.D(j,o.cell)<=3&&B.Physical(o.cell,j)>=0)Tile(j,"71A3BBCF","87CBD6E2");
    if(Game.Explosive(o.key)||o.key=="Rockets"){
     int rad=game.kit.weapons[o.weapon].blast;
     for(int j=0;j<B.N;j++)if(B.D(j,o.cell)<=rad&&B.Physical(o.cell,j)>=0)Tile(j,o.weapon=="incendiary"?"A8F07616":"69ED3726","96FFBB86");
     if(o.key!="LATW"&&o.key!="Missile"&&o.key!="Rockets")for(int j=1;j<=6;j++)for(int r=1;r<=(o.key=="Launch"?3:6);r++){
      int q=game.Scatter(o.cell,j,r);if(q<0)break;var t=Center(q);Oval(t.X,t.Y,3,3,amber,ink);
     }
    }
    if(o.key=="Drive")foreach(int dest in B.Cells(game.APC,o.cell))Tile(dest,"6D31D3CC",white,1.6);
    var start=Center(o.from);
    foreach(int p in o.path.Count>0?o.path:new List<int>{o.cell}){
     var t=Center(p);Line(start.X,start.Y,t.X,t.Y,ink,5);Line(start.X,start.Y,t.X,t.Y,mint,2.6);
     Oval(t.X,t.Y,3,3,white);start=t;
    }
    Tile(o.cell,"33F6E492",white,2);
   }
   if(hover>=0&&!over)Tile(hover,"25FFFFFF",o!=null&&!o.Valid&&game.SeenAt(hover)==null?red:white,1.5);
   var living=S.units.Where(z=>!z.Mounted&&(!z.dead||z.Vehicle)&&!z.unseen).OrderBy(z=>z.pos).ToList();
   foreach(var u in living){
    var t=Moving(u);double x=t.X,y=t.Y;bool selected=u==U&&S.phase!="pack";
    if(u.Vehicle){VehiclePiece(u);continue;}
    if(u.width>1){BigStandee(u);continue;}
    string c=selected?amber:u.enemy?red:u.Ready?mint:"FFD2B0";
    if(selected)Tile(u.pos,"46FFC062",amber,2.5);
    var file=u.frame?"rig"+u.rig:(u.line!=null&&u.line.sprite!=null?u.line.sprite:game.Role(u).sprite)+".png";var a=art[file];
    double height=cell*.95*Math.Min(1,(double)a.PixelHeight/a.PixelWidth),width=height*a.PixelWidth/a.PixelHeight;
    if(flash!=null&&flash.actor==u&&u.enemy)Oval(x,y,cell*.55,cell*.55,null,amber,2);
    if(!u.Ready){height*=.55;width*=.55;}
    double foot=y+height*.42;
    Oval(x+3,foot+5,cell*.55,cell*.24,"770A0605");
    Oval(x,foot+2,cell*.48,cell*.2,dark,dark,2);
    Oval(x,foot,cell*.43,cell*.11,panel,c,2.5);
    bool fade=hover==u.pos;
    if(u.shield||u.cloaked)Oval(x,y,cell*.51,cell*.51,u.shield?"3330BBFF":"369477FE",u.shield?"6ECCFF":"CDA5FF",2);
    if(u.hidden||u.cloaked)d.PushOpacity(u.cloaked?.50:.72);if(fade)d.PushOpacity(hover==u.pos?.91:.45);
    Image(file,x-width/2,foot-height,width,height);
    if(fade)d.Pop();if(u.hidden||u.cloaked)d.Pop();
   }
   foreach(var u in living){
    if(u.width>1)continue;
    var t=Moving(u);double x=t.X,y=t.Y+cell*.39,w=cell*.82;
    if(O.carrier==u.id){Box(x+cell*.18,y-19,16,16,mint,ink);Txt("C",x+cell*.18+8,y-20,12,ink,"bold",0,true);}
    string c=u.enemy?red:u==U?amber:mint;
    Box(x-w/2-1,y-1,w+2,6,dark);
    if(!u.Ready)Box(x-w/2,y,w,4,red);
    else Box(x-w/2,y,w*u.hp/u.max,4,c);
    for(int j=1;j<(u.enemy?3:2);j++)Box(x-w/2+w*j/(u.enemy?3:2),y,1,4,dark);
    if(game.Field&&u.enemy){
      string icon=game.LinkLive&&u.caller?"SOS":u.awareness==0?"·":u.awareness==1?"?":"!";
      string tint=icon=="!"?red:icon=="·"?mint:amber;
      double xx=x+cell*.34,yy=y-cell*.68;
      Oval(xx,yy,icon=="SOS"?15:8,8,ink,tint);
      Txt(icon,xx,yy-8,12,tint,"bold",0,true);
     }
     if(!u.enemy||cell>30&&!living.Any(v=>v!=u&&B.D(u.pos,v.pos)==1)){
     double xx=x-cell*.37,yy=y-cell*.29;
     Oval(xx,yy,u.enemy?10:8.5,8.5,ink,c,1.4);
     Txt(u.Sentry?"S":!u.Ready?"+":(u.enemy?u.name.Split(' ').Last():(S.units.IndexOf(u)+1).ToString()),xx,yy-8,12,white,"bold",0,true);
    }
   }
   foreach(var u in living){
    var pt=Moving(u);
    if(u.burn>0&&u.Ready)BurnMark(pt);
    if(o!=null&&o.Valid&&o.cone.Count>0&&B.Cells(u,u.pos).Any(o.cone.Contains))
     Oval(pt.X,pt.Y,cell*.49,cell*.49,null,u.enemy?amber:"FF3236",3);
   }
   if(flash!=null){
    double t=Math.Max(0,Math.Min(1,(flashEnd-DateTime.UtcNow).TotalMilliseconds/duration));
    var a=Center(flash.from);var v=Center(Game.Explosive(flash.key)&&game.lastImpact>=0?game.lastImpact:flash.cell);
    if(flash.actor.enemy&&flash.weapon!=null){double px=Math.Min(bw-298,Math.Max(12,v.X-130));Box(px,v.Y-51,280,26,ink,amber);Txt(readout,px+6,v.Y-47,13,amber,"bold",268);}
    d.PushOpacity(flash.weapon=="flamer"||flash.key=="Jet"?Math.Min(1,t*5):t);
    if(WeaponFlash(flash,a,v,1-t)){}
    else if(flash.actor.Sentry)foreach(var shot in tracers){
     var start=Center(shot.from);var end=Center(shot.cell);
     Line(start.X,start.Y,end.X,end.Y,mint,4);Line(start.X,start.Y,end.X,end.Y,white,1);
     Oval(end.X,end.Y,cell*.35,cell*.35,"66FFC062",amber,2);
    }
    else if(flash.weapon!=null){Line(a.X,a.Y,v.X,v.Y,amber,4);Line(a.X,a.Y,v.X,v.Y,white,1.5);
     double rad=cell*(1.12-t)*(Game.Explosive(flash.key)?3:.58);
     Oval(v.X,v.Y,rad,rad,"6AFF8A36",amber,2);}
    else if(flash.path.Count>0)foreach(var p in flash.path){var q=Center(p);Oval(q.X,q.Y,4,4,mint);}
    d.Pop();
   }
   d.Pop();
  }
  protected override void OnRender(DrawingContext dc){Draw(dc,ActualWidth,ActualHeight);}
  void Draw(DrawingContext dc,double width,double height){
   if(width<=0||height<=0)return;
   d=dc;buttons.Clear();tip="";
   scale=Math.Min(width/1320,height/744);W=width/scale;H=height/scale;bw=W-318;bh=H-58-162;
   d.PushTransform(new ScaleTransform(scale,scale));Box(0,0,W,H,ink);if(Scene)Story();else{Camera();
   var o=pending;
   if(o==null&&ours&&mode!=""&&hover>=0&&!Game.Immediate(mode))o=game.Preview(U,mode,hover,paths);
   if(pending==null&&o!=null&&Game.Walk(mode)&&o.target!=null&&o.target.enemy){
    o=game.Preview(U,AutoFire(),hover);
   }
   BoardArt(o);Header();Side();Orders(o);}
   if(modal!=""){buttons.Clear();tip="";Dialog();}
   if(notice!=""){
    Box(bw/2-226,105,452,37,ink,amber);Txt(notice,bw/2,113,14,white,"bold",436,true);
   }
   if(!Scene&&modal=="")WaveBanner();
   if(tip!=""&&modal==""){
    double w=Math.Min(500,tip.Length*7.5+30),x=Math.Max(5,Math.Min(W-w-5,pointer.X-w/2)),y=pointer.Y>160?pointer.Y-48:pointer.Y+32;
    Box(x,y,w,34,dark,line);Txt(tip,x+w/2,y+7,13,white,"normal",w-10,true);
   }
   Cursor=drag?Cursors.SizeAll:buttons.Any(t=>t.Item1.Contains(pointer))?Cursors.Hand:!Scene&&OnBoard(pointer)&&modal==""?Cursors.Cross:Cursors.Arrow;
   d.Pop();
  }
 }
}
