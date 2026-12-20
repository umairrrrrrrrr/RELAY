using UnityEngine;
using static UnityEngine.Mathf;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 GUIStyle type;
 float scale,ox,oy;
 static readonly C paper=Hex(0xf4f6fb),mutedText=Hex(0xb3bdd2),panel=Hex(0x13182a),inkUI=Hex(0x090d18);
 static readonly string[] tabs={"ROUTES","SHOP","CONTROLS"};
 static readonly string[] grade={"INTRO","NORMAL","HARD","EXPERT"};
 static readonly string[] keys={"A    D","SPACE","S","S   +   SPACE","J","K","SHIFT","R    /    ESC"};
 static readonly string[] help={"Run left or right. Vault cyan crates at speed.","Jump gaps and electric coils.","Slide on foot or drop strike from the air.","Jump out of a slide after a shutter.","Chain three strikes or kick while airborne.","Parry just before the yellow bar fills.","Dash through enemies and purple walls.","Retry the route or pause."};
 Rect Area(float a,float b,float w,float h)=>new(Round(ox+a*scale),Round(oy+b*scale),Ceil(w*scale),Ceil(h*scale));
 void Box(float a,float b,float w,float h,C c){
  if(Event.current.type!=EventType.Repaint||w<=0)return;
  GUI.color=c;GUI.DrawTexture(Area(a,b,w,h),Texture2D.whiteTexture);GUI.color=C.white;
 }
 void Text(float a,float b,string s,int size,C c,int align=0,bool bold=true){
  if(Event.current.type!=EventType.Repaint)return;
  type.fontSize=Max(6,RoundToInt(size*scale));type.normal.textColor=c;
  type.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
  type.alignment=align==0?TextAnchor.MiddleLeft:align==1?TextAnchor.MiddleCenter:TextAnchor.MiddleRight;
  GUI.Label(Area(a-align*540,b-size*.85f,1080,size*1.7f),s,type);
 }
 bool Over(float a,float b,float w,float h)=>Area(a,b,w,h).Contains(Event.current.mousePosition);
 bool Tap(float a,float b,float w,float h){
  var e=Event.current;
  if(e.type!=EventType.MouseUp||e.button!=0||!Over(a,b,w,h))return false;
  e.Use();return true;
 }
 void Slash(float a,float b,float w,float h,float angle,C color){
  var matrix=GUI.matrix;GUIUtility.RotateAroundPivot(angle,Area(a,b,1,1).position);
  Box(a,b,w,h,color);GUI.matrix=matrix;
 }
 void Emblem(float a,float b,C color){
  for(int i=0;i<3;i++)Slash(a+12+i*12,b,8,27,24,color);
 }
 void Pip(float a,float b,C color){
  Slash(a,b-9,13,13,45,color);Slash(a,b-4,6,6,45,inkUI);
 }
 bool Button(float a,float b,float w,string title,bool chosen){
  bool hover=Over(a,b,w,52);
  C fill=hover?paper:chosen?Accent:Hex(0x22283b),fg=hover||chosen?inkUI:paper;
  Box(a,b,w,52,fill);Text(a+20,b+26,title,18,fg);
  Slash(a+w-31,b+17,12,3,41,fg);Slash(a+w-21,b+26,12,3,139,fg);
  return Tap(a,b,w,52);
 }
 void OnGUI(){
  if(!Application.isPlaying||foes==null)return;
  type??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),wordWrap=false,richText=false,clipping=TextClipping.Overflow};
  scale=Min(Screen.width/1280f,Screen.height/720f);
  if(scale<.01f)return;
  ox=(Screen.width-1280*scale)*.5f;oy=(Screen.height-720*scale)*.5f;
  if(Front)Home();else if(paused||won)Summary();else HUD();
 }
 void Home(){
  // Keep the art visible on ultrawide displays and under the transparent fade.
  Box(-2000,-900,5000,985,Hex(0x080c16,.95f));
  Emblem(47,29,Accent);Text(103,42,"R E L A Y",24,paper);
  for(int i=0;i<3;i++){
   float a=276+i*153;
   bool active=(int)page==(i==2?3:i);
   Text(a+70,43,tabs[i],18,active?Accent:Over(a,0,140,85)?paper:mutedText,1);
   if(active)Box(a+15,81,110,4,Accent);
   if(Tap(a,0,140,85)){Show(i==2?Page.Guide:(Page)i);return;}
  }
  Text(951,42,muted?"B    SOUND OFF":"B    SOUND ON",15,muted?mutedText:paper,1);
  if(Tap(866,12,170,60))ToggleAudio();
  Pip(1109,42,gold);Text(1229,42,credits+" CR",22,gold,2);
  if(page==Page.Routes)RoutesUI();else if(page==Page.Shop)ShopUI();else GuideUI();
  if(page!=Page.Routes){
   Text(941,623,page==Page.Shop?gear[selected].ToUpperInvariant():"CINDER DIVISION",26,paper,1);
   Text(941,659,page==Page.Shop?"LIVE PREVIEW":"RUNNER   /   01",15,Accent,1);
  }
 }
 void RoutesUI(){
  Text(51,131,"CAMPAIGN    /    01   —   04",16,Accent);
  Text(47,181,"Select a route",48,paper);
  for(int i=0;i<4;i++){
   var item=routes[i];float t=230+i*78;bool sel=i==level;
   bool hover=Over(50,t,498,68);C fg=sel?inkUI:paper;
   Box(50,t,498,68,sel?Accent:hover?Hex(0x30374b):panel);
   if(!sel)Box(50,t,3,68,Hex(0x343b50));
   Text(70,t+34,"0"+(i+1),23,sel?inkUI:mutedText);
   Text(129,t+23,item.name,23,fg);
   Text(130,t+48,item.district.ToUpperInvariant(),14,sel?Hex(0x303543):mutedText);
   Text(521,t+24,grade[i],14,fg,2);
   for(int j=0;j<4;j++)Box(453+j*18,t+44,14,5,i>=j?fg:sel?Hex(0x111122,.25f):Hex(0x444959));
   if(Tap(50,t,498,68))Choose(i);
  }
  if(Button(50,572,498,"START ROUTE      /      ENTER",true)){Show(Page.Run);return;}
  Text(51,664,"A / D    Select         TAB    Shop         H    Controls",17,mutedText);
  Box(669,568,564,123,Hex(0x090d18,.95f));Box(669,568,4,123,Accent);
  Text(699,594,End+" M     /     "+guards.Length+" GUARDS     /     TARGET  "+route.target+" S",16,Accent);
  Text(699,628,route.lesson,17,paper,0,false);
  Text(699,661,best>0?"BEST    "+best.ToString("F2")+" s":"NO TIME SET",16,mutedText);
  int stars=PlayerPrefs.GetInt(Key+"Stars"+level);
  for(int i=0;i<3;i++)Pip(1134+i*28,661,stars>i?gold:Hex(0x4e5569));
 }
 void ShopUI(){
  Text(51,125,"RUNNER GEAR    /    SHOP",16,Accent);Text(48,168,"Loadout",44,paper);
  for(int row=0;row<2;row++){
   float h=234+row*147;
   Text(51,h-19,row==0?"SCARF & CUFFS":"COMBAT GEAR",15,mutedText);
   for(int i=0;i<4;i++){
    int n=i+4*row;float a=50+i*126;
    bool equipped=n==wrap||n==weapon,sel=n==selected;
    Box(a,h,119,104,sel?Hex(0x333c53):Over(a,h,119,104)?Hex(0x252c40):panel);
    if(sel)Box(a,h+101,119,3,Accent);
    if(row==0){
     Slash(a+33,h+27,43,8,-13,fabrics[n]);Slash(a+45,h+37,39,5,-13,fabrics[n]);
    }else if(n==4||n==7){
     for(int q=0;q<4;q++)Box(a+41+q*10,h+14+Abs(2-q)*2,8,15, n==7?Fabric:paper);
     Box(a+44,h+31,32,6,n==7?Fabric:paper);
    }else{
     Slash(a+40,h+34,44,6,-33,Fabric);Slash(a+40,h+34,11,6,-33,mutedText);
     if(n==6)Slash(a+43,h+11,44,6,33,paper);
    }
    Text(a+59,h+58,gear[n],16,paper,1);
    Text(a+59,h+83,equipped?"EQUIPPED":Own(n)?"OWNED":prices[n]+" CR",14,equipped?ice:Own(n)?mutedText:gold,1);
    if(Tap(a,h,119,104)){selected=n;toastTime=0;}
   }
  }
  Text(50,521,descriptions[selected],18,paper,0,false);
  bool equippedNow=selected==wrap||selected==weapon;
  if(Button(50,559,498,equippedNow?"EQUIPPED":Own(selected)?"EQUIP":"BUY & EQUIP     /     "+prices[selected]+" CR",!equippedNow)&&!equippedNow)Equip();
  Text(50,643,toastTime>0?toast:"Arrow keys    Browse      Enter    Equip      Esc    Back",17,toastTime>0?Accent:mutedText);
  Text(50,677,"Earn credits by finishing routes and collecting signals.",16,mutedText,0,false);
 }
 void GuideUI(){
  Text(50,140,"Field manual",43,paper);
  for(int i=0;i<keys.Length;i++){
   float h=211+i*46;
   Box(50,h-16,128,32,panel);Text(114,h,keys[i],15,Accent,1);Text(195,h,help[i],17,paper,0,false);
  }
  Text(50,594,"Clear all guards and reach the lift. Collect gold signals",17,mutedText,0,false);
  Text(50,619,"over gaps. Earn medals for speed and a no-retry run.",17,mutedText,0,false);
  if(Button(50,647,245,steady?"C    SHAKE OFF":"C    SHAKE ON",false)){steady=!steady;SaveProfile();}
  if(Button(303,647,245,hideHints?"T    HINTS OFF":"T    HINTS ON",false)){hideHints=!hideHints;SaveProfile();}
 }
 void Summary(){
  Box(-2000,-900,5000,2500,Hex(0x050813,.78f));
  Box(319,104,642,512,inkUI);Box(319,104,642,5,Accent);
  Text(640,157,"0"+(level+1)+"    /    "+route.name.ToUpperInvariant(),19,Accent,1);
  Text(640,221,won?level==3?"Summit reached":"Route clear":"Paused",55,paper,1);
  if(won){
   Text(640,288,$"{elapsed:F2} s     /     {score} PTS     /     {falls} RETRIES     /     +{earned} CR",20,gold,1);
   Text(640,332,$"{rank} / 3 MEDALS      ·      BEST  {best:F2} s      ·      {CountTokens()} / {collected.Length} SIGNALS",16,mutedText,1);
  }else{
   Text(640,288,"Defeat every guard and reach the lift.",21,paper,1);
   Text(640,331,"J   Strike      K   Counter      Shift   Dash      S   Slide / Drop",17,mutedText,1);
  }
  if(Button(441,375,398,won?level==3?"BACK TO ROUTES":"NEXT ROUTE":"RESUME",focus==0)){OverlayAction(0);return;}
  if(Button(441,440,398,"RETRY",focus==1)){OverlayAction(1);return;}
  if(!(won&&level==3)&&Button(441,505,398,"ROUTES",focus==2)){OverlayAction(2);return;}
  Text(640,585,"W / S   Select      Enter   Confirm      M   Routes",15,mutedText,1);
 }
 void HUD(){
  int left=0;float first=End;bool counter=false;
  foreach(var g in foes)if(g.hp>0){left++;first=Min(first,g.x);if(g.wind>0&&g.wind<.24f)counter=true;}
  Box(30,26,282,87,Hex(0x080c19,.94f));Box(30,26,4,87,Accent);
  Text(51,50,"0"+(level+1)+"   /   "+route.name.ToUpperInvariant(),18,paper);
  for(int i=0;i<5;i++)Box(53+i*48,72,43,9,i<life?paper:Hex(0x42253a));
  Box(53,91,235,6,deep);Box(53,91,flow*2.35f,6,flow>=30?ice:mutedText);
  for(int i=1;i<=3;i++)Box(53+i*70,90,3,8,black);
  Box(968,26,282,87,Hex(0x080c19,.94f));
  Text(989,51,elapsed.ToString("00.00")+" s",22,paper);Text(1229,51,score.ToString("D5")+" PTS",17,Accent,2);
  Text(989,87,left+" GUARDS",15,mutedText);Pip(1162,87,gold);Text(1229,87,CountTokens()+" / "+collected.Length,16,gold,2);
  Box(393,43,494,6,inkUI);Box(393,43,494*Clamp01(x/End),6,ice);
  foreach(var g in foes)Box(393+494*g.home/End,39,6,14,g.hp<=0?ice:red);
  if(notice>0){
   Box(498,75,284,36,inkUI);Text(640,93,message+(streak>1?"    ×"+Min(5,streak):""),16,Accent,1);
  }
  string tip=first<x-3?"GUARD BEHIND   /   GO LEFT":left==0?"REACH THE LIFT":"";
  foreach(var r in roofs)if(x>r.b-5&&x<r.b+.2f&&ground)tip=slide>0?"SPACE   /   SLIDE LAUNCH":"SPACE   /   JUMP";
  foreach(float a in gates)if(a>x&&a-x<4.6f&&slide==0)tip="S   /   SLIDE";
  foreach(float a in crates)if(a>x&&a-x<4)tip="RUN   /   AUTO VAULT";
  foreach(var g in foes)if(g.hp>0&&Abs(g.x-x)<3.5f)tip=counter?"K   /   COUNTER NOW":!ground?"S   /   DROP STRIKE":"J   /   CHAIN STRIKES";
  foreach(float a in route.coils)if(a>x&&a-x<4.6f&&ground)tip="SPACE   /   LIVE COIL";
  for(int i=0;i<passed.Length;i++)if(!passed[i]&&route.screens[i]>=x&&route.screens[i]-x<3)tip="SHIFT   /   PHASE WALL";
  if(!started)tip="D   /   RUN RIGHT";
  if(tip!=""&&(!hideHints||!started)){Box(485,573,310,42,inkUI);Text(640,594,tip,18,counter?gold:ice,1);}
  Box(-2000,657,5000,300,Hex(0x090d18,.95f));
  Text(640,688,"A/D   Move       SPACE   Jump       S   Slide / Drop       J   Strike       K   Parry       SHIFT   Dash       R   Retry       ESC   Pause",17,paper,1);
  if(Tap(1140,657,140,63)){paused=true;focus=0;}
 }
}
}
