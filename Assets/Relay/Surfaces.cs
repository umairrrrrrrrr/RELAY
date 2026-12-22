using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 const float Hatch=1.88f,ScanTop=2.54f,PhaseTop=3.84f,PhaseStep=1.92f;
 const float ShelfOffset=1.44f,ShelfHalf=.64f,CapHalf=.74f;
 // One-way tops, including the two approach shelves on each live phase gate.
 float TrialSupport(float at,float feet,float h){
  if(level==1){
   foreach(float a in Stations)if(Abs(at-a)<=.88f&&feet>=h+ScanTop-.04f)return h+ScanTop;
  }
  for(int i=0;i<passed.Length;i++){
   if(passed[i])continue;
   float d=Abs(at-route.screens[i]);
   if(d<=CapHalf&&feet>=h+PhaseTop-.04f)return h+PhaseTop;
   if(Abs(d-ShelfOffset)<=ShelfHalf&&feet>=h+PhaseStep-.04f)return h+PhaseStep;
  }
  return h;
 }
 int jumpHeading;
 float arrival,aimX,flight,flightDuration,hopOrigin;
 bool quitting;
 bool OpenExit {
  get { if(practice)return true;foreach(var g in foes)if(g.hp>0)return false;return true; }
 }
 // Roof height stays independent of one-way landings, AI and checkpoints.
 float Support(float at,float feet){
  float h=Floor(at);
  if(feet<h+.75f)return h;
  foreach(float a in crates)if(Abs(a-at)<=.60f&&feet>=h+.87f)return h+.91f;
  foreach(float a in gates)if(Abs(a-at)<=.86f&&feet>=h+Hatch-.04f)return h+Hatch;
  if(level==0)for(int i=0;i<Stations.Length;i++)
   if((broken&(1<<i))==0&&Abs(Stations[i]-at)<.43f&&feet>=h+1.40f)return h+1.44f;
  return TrialSupport(at,feet,h);
 }
 bool UnderGate { get { if(y>=Floor(x)+Hatch-.05f)return false;foreach(float a in gates)if(Abs(x-a)<.94f)return true;return false;} }
 void TargetJump(int move){
  flight=0;
  if(dash>0||deck!=0)return;if(move==0)move=dir;
  float best=4.85f,top=0,goal=0;
  void Pick(float a,float height){
   float d=(a-x)*move;
   float rise=Floor(a)+height-y;
   if(d<.24f||d>=best||rise< -3.05f||rise>ScanTop+.03f||Abs(Floor(a)-Floor(x))>.12f)return;
   if(Abs(rise)<.08f&&d<1.1f)return;
   if(rise<0&&d<1.12f)return;
   best=d;top=rise;goal=a;
  }
  foreach(float a in crates)Pick(a,.91f);
  foreach(float a in gates)Pick(a,Hatch);
  if(level==0)for(int i=0;i<Stations.Length;i++)if((broken&(1<<i))==0)Pick(Stations[i],1.44f);
  if(level==1)foreach(float a in Stations)Pick(a,ScanTop);
  for(int i=0;i<passed.Length;i++){
   if(passed[i])continue;
   float a=route.screens[i];
   // A runner pressed against the field can spring straight up to its near shelf.
   if(Abs(a-x)<ShelfOffset+.76f&&y<Floor(a)+.2f&&(a-x)*move>0){
    goal=a-Sign(a-x)*ShelfOffset;best=Abs(goal-x);top=PhaseStep;break;
   }
   if(y<Floor(a)+PhaseStep-.1f)Pick(a-move*ShelfOffset,PhaseStep);
   Pick(a,PhaseTop);
  }
  if(best==4.85f)return;
  aimX=goal;hopOrigin=x;jumpHeading=move;
  flight=flightDuration=Clamp(best/Speed,top>2.1f?.66f:top>1.5f?.58f:.49f,.67f);
  // Carry a shallow jump down from a higher cap to the next reachable object.
  if(top<0)flight=flightDuration=Max(flight,(5+Sqrt(25-48*top))/24);
  vy=top/flight+12*flight+.11f;launch=0;
 }
 void AimStep(float dt,int move){
  if(flight<=0)return;
  if(dive||dash>0||stun>0||move*jumpHeading<0||death>0){flight=0;return;}
  Dec(ref flight,dt);
  float u=1-flight/flightDuration;
  float horizontal=(aimX-hopOrigin);
  // Delay forward travel on close jumps until the toes clear the lip.
  float scaled=Lerp(u,u*u*u,Clamp01(1-Abs(horizontal)/4.85f));
  // Ease onto short tops without a last-frame burst of forward speed.
  if(Abs(horizontal)<2.8f)scaled=Lerp(scaled,Ease(u),.72f);
  v=(hopOrigin+horizontal*scaled-x)/dt;
 }
 void FinishShot(float dt,bool skip){
  float before=arrival;
  arrival=skip?0:Max(0,arrival-dt);
  float t=1-arrival/1.48f;
  clock+=dt;float old=x;
  x=Lerp(End-.1f,End+1.27f,Ease(t*2.2f));
  phase+=(x-old)*1.57f;stride=1-Ease(t*2.2f);dir=1;
  cam=Lerp(fromX,End+1.17f,Ease(t*1.8f));camY=Lerp(fromY,BaseY+1.58f,Ease(t*1.7f));
  closeUp=noZoom?0:.63f*Ease(t*1.9f);
  if(before>.59f&&arrival<=.59f)Play(Cue.Grip,.58f);
  Paint();
 }
 void ExitUI(){
  if(arrival<=0)return;
  Box(-2000,-900,5500,3000,Hex(0x070913,.82f*Ease((.36f-arrival)/.36f)));
  Box(461,85,358,46,inkUI);Text(640,107,"EXTRACTION   /   0"+(level+1),23,Accent,1);
 }
 void QuitUI(){
  Box(-2000,-900,5500,3000,Hex(0x060918,.84f));
  Box(354,234,572,252,inkUI);Box(354,234,572,4,Accent);
  Text(640,291,"EXIT RELAY?",40,paper,1);
  Text(640,342,"Your progress is saved on this PC.",19,mutedText,1);
  if(Button(385,394,244,"STAY    /    ESC",true))quitting=false;
  if(Button(648,394,244,"EXIT    /    ENTER",false))QuitGame();
 }
 void QuitGame(){
  SaveProfile();quitting=false;
  #if UNITY_EDITOR
  UnityEditor.EditorApplication.isPlaying=false;
  #else
  Application.Quit();
  #endif
 }
 // A length outside the unit normal range flags a tiled surface for the Ink pass.
 void Skin(float a,float h,float w,float size,int texture,C tint){
  Rect(a,h,w,size,tint);
  for(int j=normals.Count-4;j<normals.Count;j++)normals[j]=new Vector3(0,0,10+texture);
 }
 void Bolt(float px,float py){
  Oval(new(px,py),.041f,.041f,black,7);Oval(new(px-.008f,py+.009f),.024f,.024f,Hex(0xb8bfcb),7);
 }
 void Cargo(float a,float h){
  Rect(a-.6f,h,1.2f,.91f,black);
  Skin(a-.545f,h+.075f,1.09f,.775f,2,Hex(0x8c9dae));
  for(int s=-1;s<=1;s+=2){
   Rect(a+s*.47f-.048f,h+.04f,.096f,.79f,Hex(0x283449));

   Bolt(a+s*.47f,h+.75f);Bolt(a+s*.47f,h+.15f);
  }
  TrimCase(a,h);
  for(int sign=-1;sign<=1;sign+=2){
   Line(new(a+sign*.39f,h+.16f),new(a-sign*.39f,h+.75f),.062f,Hex(0x1c2333));
   Line(new(a+sign*.39f,h+.18f),new(a-sign*.39f,h+.77f),.013f,Hex(0xccdae1,.76f));
   Rect(a+sign*.42f-.14f,h+.012f,.28f,.064f,Hex(0x414456));
   Line(new(a+sign*.24f,h+.61f),new(a,h+.76f),.034f,ice);
  }
  Rect(a-.16f,h+.35f,.32f,.19f,black);
  for(int i=0;i<3;i++)Rect(a-.1f+i*.08f,h+.39f,.044f,.096f,ice);
  Rect(a-.6f,h+.84f,1.2f,.07f,ice);Grad(a-.55f,h+.91f,1.1f,.18f,Hex(0x65f6ea,.19f),Hex(0x65f6ea,0));
 }
 void Shutter(float a,float h){
  for(int k=-1;k<=1;k+=2){
   Rect(a+k*.72f-.058f,h,.116f,.89f,Hex(0x282534,.71f));
   Rect(a+k*.72f-.11f,h,.22f,.087f,black);
  }
  Rect(a-.86f,h+.87f,1.72f,Hatch-.87f,black);
  Skin(a-.79f,h+.96f,1.58f,.85f,1,Palette(0xdf9863,0x4691bb,0xd16139,0xb0cedf));
  Grad(a-.78f,h+.96f,1.56f,.85f,Hex(0x0c1221,.82f),Hex(0x131b25,.13f));
  for(int j=-3;j<=3;j++)Rect(a-.66f,h+1.35f+j*.105f,1.32f,.017f,Hex(0x0a0f1d,.56f));
  Glow(a,h+.86f,1.34f,.28f,Hex(0xff3b29,.52f));
  for(int s=-1;s<=1;s+=2){
   Rect(a+s*.71f-.067f,h+.94f,.134f,.86f,deep);
   Grad(a+s*.72f-.036f,h+.13f,.072f,.68f,Hex(0x263643,.55f),Hex(0xc6d6e0,.75f));
   Rect(a+s*.72f-.09f,h+.68f,.18f,.18f,Hex(0x252839));
   Rect(a+s*.72f-.072f,h+.76f,.144f,.035f,red);
   Bolt(a+s*.71f,h+1.65f);Bolt(a+s*.71f,h+1.08f);
   for(int j=0;j<2;j++)Line(new(a+s*.24f,h+1.49f+j*.18f),new(a,h+1.28f+j*.18f),.063f,gold);
  }
  for(int j=-1;j<=1;j++)Rect(a+j*.52f-.075f,h+.954f,.15f,.042f,red);
  Rect(a-.86f,h+.87f,1.72f,.07f,red);
  Rect(a-.86f,h+Hatch-.06f,1.72f,.06f,ice);
 }
 void Lift(){
  float a=End+1.27f,h=BaseY;
  if(a-cam>14)return;
  bool open=OpenExit;
  C lamp=open?ice:red;
  float gap=open?Ease((x-End+5)/3)*(won?1-Ease((.93f-arrival)/.39f):1):0;
  float up=won?Ease((.53f-arrival)/.53f)*4.6f:0;
  Rect(a-1.76f,h,3.52f,4.35f,black);
  Skin(a-1.66f,h,3.32f,4.22f,3,Hex(0x535d71));
  Rect(a-1.28f,h,2.56f,3.25f,deep);
  Grad(a-1.16f,h,2.32f,3.1f,Hex(0x334353),Hex(0x111922));
  for(int s=-1;s<=1;s+=2){
   float p=a+s*1.47f;
   Rect(p-.07f,h+.14f,.14f,3.01f,black);
   Rect(p-.037f,h+.28f,.074f,2.76f,lamp);
   for(int j=0;j<5;j++)Bolt(p,h+3.3f+j*.16f);
   Rect(a+s*1.66f,h+4,.08f,5,deep);
  }
  Rect(a-1.19f,h+3.3f,2.38f,.76f,black);
  for(int j=0;j<3;j++)for(int s=-1;s<=1;s+=2){
   float p=a+(j-1)*.59f;
   Line(new(p-.16f,h+3.68f-s*.14f),new(p+.015f,h+3.68f),.075f,lamp);
  }
  if(!open){Rect(a-.95f,h+3.6f,1.9f,.14f,red);}
  Rect(a-1.2f,h+3.12f,2.4f,.063f,sun);
  Doors(a,h,gap);
  if(up>0)Rect(a-1.1f,h+Min(2.96f,up),2.2f,.055f,ice);if(up>0)Grad(a-1,h,2,3.07f,Hex(0x71dedf,.22f),Hex(0x71dedf,0));
 }

 void Doors(float a,float h,float gap){
  float size=1.24f*(1-gap);
  if(size<.005f)return;
  for(int j=0;j<2;j++){
   float p=j==0?a-1.24f:a+1.24f-size;
   Skin(p,h,size,3.11f,1,Hex(0x8c99a9));
   Rect(p,h+1.25f,size,.29f,deep);
   Rect(j==0?p+size-.04f:p,h,.04f,3.11f,black);
   for(float u=.05f;u<size-.18f;u+=.23f)
    Line(new(p+u,h+1.27f),new(p+u+.15f,h+1.52f),.08f,gold);
  }
 }
}
}
