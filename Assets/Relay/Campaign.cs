using UnityEngine;
using static UnityEngine.Mathf;
using UnityEngine.InputSystem;

namespace Relay {
public partial class NightRun {
 // Course coordinates are metres. Checkpoints start on safe roof sections.
 sealed class Course {
  public string name, district, lesson;
  public float exit, target;
  public Roof[] surfaces;
  public float[] vaults, tunnels, checkpoints, patrols, coils, screens;
  public Course(string title,string zone,string hint,float end,float par,Roof[] r,float[] c,float[] gates,float[] posts,float[] guards,float[] hazards,float[] walls){
   name=title;district=zone;lesson=hint;exit=end;target=par;surfaces=r;vaults=c;tunnels=gates;checkpoints=posts;patrols=guards;coils=hazards;screens=walls;
  }
 }
 readonly Course[] routes={
  new("Cinder Line","South viaduct","Vault blue crates automatically. Slide under shutters.",121,32,
   new Roof[]{new(-16,19,0),new(22,39,.5f),new(43,57,.5f),new(60,78,1.65f),new(82,101,1),new(104,128,1)},
   new float[]{8,34,48,71,87},new float[]{14,53,75,96},new float[]{0,24,45,63,84,106},new float[]{30,68,92,111,116},
   new float[]{},new float[]{}),
  new("Night Current","Flood district","Jump the live coils. Strike in midair to kick.",146,39,
   new Roof[]{new(-16,23,0),new(27,46,.75f),new(50,72,.25f),new(76,94,1.1f),new(98,119,.25f),new(123,152,1)},
   new float[]{6,32,57,89,105,128}, new float[]{18,42,68,115},new float[]{0,29,52,78,100,125},
   new float[]{37,62,83,109,133,138,142},new float[]{12,53,101},new float[]{}),
  new("Blast Furnace","Smelter complex","Use Shift to phase through energy walls. Pads refill your dash.",169,48,
   new Roof[]{new(-16,24,0),new(28,49,1),new(53,76,.45f),new(80,103,1.4f),new(107,130,1),new(134,151,1.7f),new(155,176,1)},
   new float[]{6,43,58,84,114,142},new float[]{20,71,99,126,147},new float[]{0,30,55,82,109,136,157},
   new float[]{34,39,65,91,96,120,139,161,165},new float[]{62,111},new float[]{13,87,117}),
  new("White Silence","Summit arrays","Chain slide launches and phase strikes. Watch for faster counters.",194,58,
   new Roof[]{new(-16,22,0),new(26.4f,48,.6f),new(52.4f,76,1.35f),new(80.5f,103,.6f),new(107.5f,131,1.45f),new(135.5f,155,.8f),new(159.5f,176,1.6f),new(180.5f,201,1)},
   new float[]{6,33,54.25f,85,114,141,164},new float[]{18,44,72,99,127,151,172},new float[]{0,29,55,83,110,138,162,182},
   new float[]{36,41,65,69,93,118,123,146,168,186,190},new float[]{12,57.7f,89,138},new float[]{30,62,111,144,184})
 };
 int level;
 bool steady,hideHints;
 Course route=>routes[level];
 Roof[] roofs=>route.surfaces;
 float[] crates=>route.vaults;
 float[] gates=>route.tunnels;
 float[] posts=>route.checkpoints;
 float[] guards=>route.patrols;
 float End=>route.exit;
 const float Speed=7.6f;
 enum Page { Routes,Shop,Run,Guide }
 Page page;
 const string Key="Relay.Campaign.1.";
 int credits,owned,wrap,weapon,selected,earned,rank,focus,cleared;
 bool[] collected,passed;
 float panelTime,attackBuffer,shock,tokenTime,previewClock;
 bool queuedSlide,queuedBoost,queuedBlock,dive;
 string toast;
 float toastTime;
 static readonly string[] gear={"Glacier","Solar flare","Orchid","Limewire","Bare hands","Arc baton","Twin tonfa","Pulse wraps"};
 static readonly string[] descriptions={
  "Classic sea-glass scarf and cuffs.","Vermilion scarf and cuffs.","Violet scarf with matching cuffs.","Acid-green scarf and cuffs.",
  "The original three-hit combination.","Longer reach on grounded punches.","Wider parry window and stronger counters.","Hits generate extra dash energy."};
 static readonly int[] prices={0,80,120,150,0,180,240,160};
 static readonly Color[] fabrics={Hex(0x65f6ea),new(1,.37f,.18f),new(.83f,.51f,1),new(.73f,1,.28f)};
 Color Fabric=>fabrics[page==Page.Shop&&selected<4?selected:wrap];
 int Weapon=>page==Page.Shop&&selected>=4?selected:weapon;
 float Wind=>.58f-level*.065f;
 float Reach=>weapon==5&&ground&&combo!=3?2.33f:1.92f;
 float StartX(int i)=>(roofs[i].b+roofs[i+1].a)*.5f;
 float StartY(int i)=>Max(roofs[i].h,roofs[i+1].h)+1.55f;
 string RecordKey(int i)=>i==0?"Relay.Roofs.v1":Key+"Time"+i;
 void LoadProfile(){
  steady=PlayerPrefs.GetInt(Key+"Steady")==1;hideHints=PlayerPrefs.GetInt(Key+"Hints")==1;
  credits=Max(0,PlayerPrefs.GetInt(Key+"Credits",120));owned=PlayerPrefs.GetInt(Key+"Owned")|17;
  wrap=Clamp(PlayerPrefs.GetInt(Key+"Wrap"),0,3);weapon=Clamp(PlayerPrefs.GetInt(Key+"Weapon",4),4,7);
  cleared=PlayerPrefs.GetInt(Key+"Clear");level=Clamp(PlayerPrefs.GetInt(Key+"Route"),0,3);
 }
 void SaveProfile(){
  if(!isActiveAndEnabled||!Application.isPlaying)return;
  PlayerPrefs.SetInt(Key+"Steady",steady?1:0);PlayerPrefs.SetInt(Key+"Hints",hideHints?1:0);
  PlayerPrefs.SetInt(Key+"Credits",credits);PlayerPrefs.SetInt(Key+"Owned",owned);
  PlayerPrefs.SetInt(Key+"Wrap",wrap);PlayerPrefs.SetInt(Key+"Weapon",weapon);
  PlayerPrefs.SetInt(Key+"Route",level);PlayerPrefs.SetInt(Key+"Clear",cleared);PlayerPrefs.Save();
 }
 bool Own(int i)=>(owned&(1<<i))!=0;
 void Equip(){
  if(!Own(selected)){
   if(credits<prices[selected]){toast="Finish a route to earn more credits.";toastTime=2;return;}
   credits-=prices[selected];owned|=1<<selected;
  }
  if(selected<4)wrap=selected;else weapon=selected;
  toast=gear[selected]+" equipped";toastTime=2;Play(Cue.Equip,.33f);SaveProfile();
 }
 void Finish(){
  won=true;Play(Cue.Finish,.52f);
  rank=1+(falls==0?1:0)+(elapsed<=route.target?1:0);
  earned=45+level*20+rank*10+CountTokens()*5+((cleared&(1<<level))==0?40:0);
  cleared|=1<<level;credits+=earned;
  if(!isActiveAndEnabled||!Application.isPlaying)return;
  if(best<=0||elapsed<best){best=elapsed;PlayerPrefs.SetFloat(RecordKey(level),best);}
  PlayerPrefs.SetInt(Key+"Stars"+level,Max(rank,PlayerPrefs.GetInt(Key+"Stars"+level)));
  SaveProfile();
 }
 int CountTokens(){int n=0;foreach(bool t in collected)if(t)n++;return n;}
 void Show(Page p){
  Play(Cue.Select,.18f);page=p;paused=won=false;panelTime=toastTime=0;focus=0;selected=wrap;
  ResetRun();if(p==Page.Run)SaveProfile();
 }
 void Choose(int n){level=(n+4)%4;panelTime=0;ResetRun();Play(Cue.Select,.23f);}
 void MenuInput(Keyboard k,float dt){
  previewClock+=dt;panelTime+=dt;toastTime-=dt;
  bool back=k.escapeKey.wasPressedThisFrame,ok=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;
  int horizontal=(k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame?1:0)-(k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame?1:0);
  int verticalKey=(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame?1:0)-(k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame?1:0);
  if(page!=Page.Run){
   clock=previewClock;
   if(page==Page.Guide&&k.cKey.wasPressedThisFrame){steady=!steady;SaveProfile();}
   if(page==Page.Guide&&k.tKey.wasPressedThisFrame){hideHints=!hideHints;SaveProfile();}
   if(k.tabKey.wasPressedThisFrame)Show(page==Page.Shop?Page.Routes:Page.Shop);
   else if(k.hKey.wasPressedThisFrame)Show(page==Page.Guide?Page.Routes:Page.Guide);
   else if(back&&page!=Page.Routes)Show(Page.Routes);
   else if(page==Page.Routes){
    if(horizontal+verticalKey!=0)Choose(level+horizontal+verticalKey);
    if(ok)Show(Page.Run);
   }else if(page==Page.Shop){
    selected=(selected+8+horizontal+4*verticalKey)%8;
    if(ok)Equip();
   }else if(ok)Show(Page.Routes);
   Paint();return;
  }
  if(k.rKey.wasPressedThisFrame){Show(Page.Run);return;}
  if(back&&!won){paused=!paused;focus=0;return;}
  if(won||paused){
   if(k.mKey.wasPressedThisFrame||back){Show(Page.Routes);return;}
   int count=won&&level==3?2:3;
   focus=(focus+horizontal+verticalKey+count)%count;
   if(ok)OverlayAction(focus);
  }
 }
 void OverlayAction(int i){
  if(i==0){
   if(!won){paused=false;return;}
   if(level==3){Show(Page.Routes);return;}
   level++;Show(Page.Run);
  }else if(i==1)Show(Page.Run);
  else Show(Page.Routes);
 }
 void Specials(float dt){
  Dec(ref shock,dt);Dec(ref tokenTime,dt);
  for(int i=0;i<collected.Length;i++){
   if(!collected[i]&&Abs(x-StartX(i))<.68f&&Abs(y+.58f-StartY(i))<1.28f){
    collected[i]=true;tokenTime=.45f;Gain(26,"SIGNAL  +5 CR");Burst(x,y+.72f,12,ice);Play(Cue.Pickup,.22f);
   }
  }
  foreach(float a in route.coils)if(Abs(x-a)<.78f&&y<Floor(a)+.45f&&safe<=0&&dash<=0){Hurt(-dir);Play(Cue.Coil,.52f);Note("LIVE COIL");}
  for(int i=0;i<route.screens.Length;i++){
   float a=route.screens[i],d=Abs(a-x);
   if(!passed[i]&&d>.36f&&d<2.75f&&flow<30)flow=30;
   if(d<.36f){
    if(dash>0){
     if(!passed[i]){passed[i]=true;Play(Cue.Phase,.51f);Gain(35,"PHASE BREAK");Burst(x,y+1,16,ice);}
    }else if(!passed[i]){
     x=a-.38f;v=0;flow=Max(30,flow);
    }
   }
  }
 }
}
}
