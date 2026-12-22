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
   name=title;district=zone;lesson=hint;exit=end+44;target=par+14;r[r.Length-1].b=exit+7;System.Array.Resize(ref posts,posts.Length+2);posts[posts.Length-2]=end;posts[posts.Length-1]=end+29;System.Array.Resize(ref guards,guards.Length+1);guards[guards.Length-1]=end+37;surfaces=r;vaults=c;tunnels=gates;checkpoints=posts;patrols=guards;coils=hazards;screens=walls;
  }
 }
 readonly Course[] routes={
  new("Cinder Line","South viaduct","Strike striped boards with J or jump over them.",121,32,
   new Roof[]{new(-16,19,0),new(22,39,.5f),new(43,57,.5f),new(60,78,1.65f),new(82,101,1),new(104,128,1)},
   new float[]{34,71},new float[]{14,53,75,96},new float[]{0,24,45,63,84,106},new float[]{30,68,92,111,116},
   new float[]{},new float[]{}),
  new("Night Current","Flood district","Slide under pink scanners. Jump over live coils.",146,39,
   new Roof[]{new(-16,23,0),new(27,46,.75f),new(50,72,.25f),new(76,94,1.1f),new(98,119,.25f),new(123,152,1)},
   new float[]{6,32,57,89,105,128}, new float[]{},new float[]{0,29,52,78,100,125},
   new float[]{37,62,83,109,133,138,142},new float[]{12,53,101},new float[]{}),
  new("Blast Furnace","Smelter complex","Jump flame vents or wait for blue. Shift through walls.",190,53,
   new Roof[]{new(-16,24,0),new(28,49,1),new(53,76,.45f),new(80,103,1.4f),new(107,130,1),new(134,151,1.7f),new(155,198,1)},
   new float[]{43,58,84,114,142,170},new float[]{20,99,147},new float[]{0,30,55,82,109,136,157,167},
   new float[]{34,39,65,91,96,120,139,161,165},new float[]{62,111,174},new float[]{13,87,117,185}),
  new("White Silence","Summit arrays","Slide into headwinds. Hold forward at the final ledge.",224,65,
   new Roof[]{new(-16,22,0),new(26.4f,48,.6f),new(52.4f,76,1.35f),new(80.5f,103,.6f),new(107.5f,131,1.45f),new(135.5f,155,.8f),new(159.5f,176,1.6f),new(180.5f,205,1),new(209,232,3.35f)},
   new float[]{33,54.25f,85,114,141,164},new float[]{18,44,127,172,200},new float[]{0,29,55,83,110,138,162,182,193,210},
   new float[]{36,41,65,69,93,118,123,146,168,186,190,219},new float[]{12,57.7f,89,138},new float[]{30,62,111,144,184,213})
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
 enum Page { Routes,Shop,Run,Guide,Skills,Options }
 Page page;
 const string Key="Relay.Campaign.1.";
 int kit=8;
 bool savedByKit;
 int credits,owned,wrap,weapon,selected,earned,rank,focus,cleared;
 bool[] collected,passed;
 float panelTime,attackBuffer,shock,tokenTime,previewClock;
 bool queuedSlide,queuedBoost,queuedBlock,dive;
 string toast;
 float toastTime;
 static readonly string[] gear={"Glacier","Solar flare","Orchid","Limewire","Bare hands","Arc baton","Twin tonfa","Pulse wraps","Standard","Flux cell","Jet soles","Failsafe"};
 static readonly string[] descriptions={
  "Classic sea-glass collar and cuffs.","Vermilion collar and cuffs.","Violet collar with matching cuffs.","Acid-green collar and cuffs.",
  "The original three-hit combination.","Longer reach on grounded punches.","Wider parry window and stronger counters.","Hits generate extra dash energy.",
  "No module. Keep your standard gear.","Gain 25% more signature charge from every action.","Vaults and ledge catches restore 12 extra Flow.","Survive one lethal strike per run with 1 HP."};
 static readonly int[] prices={0,80,120,150,0,180,240,160,0,160,190,270};
 static readonly Color[] fabrics={Hex(0x65f6ea),new(1,.37f,.18f),new(.83f,.51f,1),new(.73f,1,.28f)};
 Color Fabric=>fabrics[page==Page.Shop&&selected<4?selected:wrap];
 int Weapon=>page==Page.Shop&&selected>=4&&selected<8?selected:weapon;
 int Kit=>page==Page.Shop&&selected>=8?selected:kit;
 float Wind=>.58f-level*.065f;
 float Reach=>technique==1&&hit>0?1.54f:technique==2&&hit>0?2.12f:technique==3&&hit>0?1.85f:weapon==5&&ground&&combo!=3?2.33f:1.92f;
 float StartX(int i)=>(roofs[i].b+roofs[i+1].a)*.5f;
 // Alternate the pickup line to reward earlier jumps and slide launches.
 float StartY(int i)=>level==3&&i==roofs.Length-2?3.25f:Max(roofs[i].h,roofs[i+1].h)+(level>0&&i%2==1?2.33f:1.55f);
 string RecordKey(int i)=>Key+"Crossing."+(timed?"Rush":"Run")+i;
 void LoadProfile(){
  ReadHub();LoadProgress();pathBook=PlayerPrefs.GetInt(Key+"Paths");seals=PlayerPrefs.GetInt(Key+"Seals")&15;claimDay=PlayerPrefs.GetInt(Key+"Bounty");
  steady=PlayerPrefs.GetInt(Key+"Steady")==1;hideHints=PlayerPrefs.GetInt(Key+"Hints")==1;
  credits=Max(0,PlayerPrefs.GetInt(Key+"Credits",120));owned=PlayerPrefs.GetInt(Key+"Owned")|273;
  kit=Clamp(PlayerPrefs.GetInt(Key+"Kit",8),8,11);if(!Own(kit))kit=8;
  wrap=Clamp(PlayerPrefs.GetInt(Key+"Wrap"),0,3);weapon=Clamp(PlayerPrefs.GetInt(Key+"Weapon",4),4,7);
  cleared=PlayerPrefs.GetInt(Key+"Clear");level=Clamp(PlayerPrefs.GetInt(Key+"Route"),0,3);
 }
 void SaveProfile(){
  if(!isActiveAndEnabled||!Application.isPlaying)return;
  WriteHub();SaveProgress();PlayerPrefs.SetInt(Key+"Paths",pathBook);PlayerPrefs.SetInt(Key+"Seals",seals);PlayerPrefs.SetInt(Key+"Bounty",claimDay);PlayerPrefs.SetInt(Key+"Steady",steady?1:0);PlayerPrefs.SetInt(Key+"Hints",hideHints?1:0);
  PlayerPrefs.SetInt(Key+"Credits",credits);PlayerPrefs.SetInt(Key+"Owned",owned);
  PlayerPrefs.SetInt(Key+"Kit",kit);PlayerPrefs.SetInt(Key+"Wrap",wrap);PlayerPrefs.SetInt(Key+"Weapon",weapon);
  PlayerPrefs.SetInt(Key+"Route",level);PlayerPrefs.SetInt(Key+"Clear",cleared);PlayerPrefs.Save();
 }
 bool Own(int i)=>(owned&(1<<i))!=0;
 void Equip(){
  if(!Own(selected)){
   if(credits<prices[selected]){toast="Finish a route to earn more credits.";toastTime=2;return;}
   credits-=prices[selected];owned|=1<<selected;
  }
  if(selected<4)wrap=selected;else if(selected<8)weapon=selected;else kit=selected;
  toast=gear[selected]+" equipped";toastTime=2;Play(Cue.Equip,.33f);SaveProfile();
 }
 void Finish(){
  mastery[runner]=Min(480,mastery[runner]+40+CountTokens()*4+Min(15,counters*3));won=true;Fx("finish",.55f);
  previous=best;record=previous<=0||elapsed<previous;
  completed=GoalMask&~badges[level];bonus=Bits(completed)*50;badges[level]|=completed;
  recordScore=Max(recordScore,score);
  rank=1+(falls==0?1:0)+(elapsed<=Limit?1:0);
  earned=(timed?((rushClear&(1<<level))==0?150:50):0)+bonus+45+level*20+rank*10+CountTokens()*5+((cleared&(1<<level))==0?40:0);
  CashRoute();SettleTrials();if(timed)rushClear|=1<<level;
  cleared|=1<<level;credits+=earned;earned+=banked;
  if(!isActiveAndEnabled||!Application.isPlaying)return;
  PlayerPrefs.SetInt(ScoreKey,recordScore);
  if(best<=0||elapsed<best){best=elapsed;PlayerPrefs.SetFloat(RecordKey(level),best);}
  PlayerPrefs.SetInt(MedalKey,Max(rank,PlayerPrefs.GetInt(MedalKey)));
  SaveProfile();
 }
 int CountTokens(){int n=0;foreach(bool t in collected)if(t)n++;return n;}
 void Show(Page p){
  SaveDistance();
  Play(Cue.Select,.18f);page=p;paused=won=false;panelTime=toastTime=0;focus=0;selected=wrap;
  if(p==Page.Run){practiceMeters=0;timed=false;} ResetRun();if(p==Page.Run)SaveProfile();
 }
 void Choose(int n){level=(n+4)%4;timed=false;toastTime=0;panelTime=0;ResetRun();Play(Cue.Select,.23f);}
 void MenuInput(Keyboard k,float dt){
  previewClock+=dt;panelTime+=dt;toastTime-=dt;
  bool back=k.escapeKey.wasPressedThisFrame,ok=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;
  int horizontal=(k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame?1:0)-(k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame?1:0);
  int verticalKey=(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame?1:0)-(k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame?1:0);
  if(page!=Page.Run){
   clock=previewClock;if(page==Page.Routes)RefreshDay();
   if(page==Page.Guide&&k.cKey.wasPressedThisFrame){steady=!steady;SaveProfile();}
   if(page==Page.Guide&&k.tKey.wasPressedThisFrame){hideHints=!hideHints;SaveProfile();}
   if(k.uKey.wasPressedThisFrame)Show(page==Page.Skills?Page.Routes:Page.Skills);
   else if(k.tabKey.wasPressedThisFrame)Show(page==Page.Shop?Page.Routes:Page.Shop);
   else if(k.hKey.wasPressedThisFrame)Show(page==Page.Guide?Page.Routes:Page.Guide);
   else if(back&&page!=Page.Routes)Show(Page.Routes);
   else if(page==Page.Routes){
    if(horizontal+verticalKey!=0)Choose(level+horizontal+verticalKey);
    if(k.cKey.wasPressedThisFrame)ChangeRunner(1);else if(k.oKey.wasPressedThisFrame)Show(Page.Options);else if(k.vKey.wasPressedThisFrame)SwitchPractice();else if(ok)Show(Page.Run);
   }else if(page==Page.Skills){
    if(horizontal+verticalKey!=0){skill=(skill+4+horizontal+verticalKey)%4;toastTime=0;}
    if(ok)Purchase();
   }else if(page==Page.Shop){
    selected=(selected+12+horizontal+4*verticalKey)%12;
    if(ok)Equip();
   }else if(ok)Show(Page.Routes);
   Paint();return;
  }
  if(expired){if(ok||k.rKey.wasPressedThisFrame)Show(Page.Run);else if(back||k.mKey.wasPressedThisFrame)Show(Page.Routes);return;}
  if(k.rKey.wasPressedThisFrame){Show(Page.Run);return;}
  if(back&&!won){if(paused)paused=false;else PauseRun();return;}
  if(won||paused){
   if(won&&k.uKey.wasPressedThisFrame){Show(Page.Skills);return;}
   if(k.mKey.wasPressedThisFrame||back){Show(Page.Routes);return;}
   int count=3;
   focus=(focus+horizontal+verticalKey+count)%count;
   if(ok)OverlayAction(focus);
  }
 }
 void OverlayAction(int i){
  if(won&&arena){Show(i==0?Page.Run:i==1?Page.Routes:Page.Skills);return;}
  if(i==0){
   if(!won){paused=false;return;}
   if(level==3){Show(Page.Routes);return;}
   level++;if(!Available)timed=false;Show(Page.Run);
  }else if(i==1)Show(Page.Run);else if(won&&level==3)Show(Page.Skills);
  else Show(Page.Routes);
 }
 void Specials(float dt){
  Dec(ref shock,dt);Dec(ref tokenTime,dt);
  for(int i=0;i<collected.Length;i++){
   if(!collected[i]&&Abs(x-StartX(i))<.68f&&Abs(y+.58f-StartY(i))<(level>0&&i%2==1?.72f:1.28f)){
    collected[i]=true;Deposit(2);tokenTime=.45f;Gain(26,practice?"SIGNAL":"SIGNAL   +5 CR");Burst(x,y+.72f,12,ice);Play(Cue.Pickup,.22f);
   }
  }
  foreach(float a in route.coils)if(Abs(x-a)<.78f&&y<Floor(a)+.45f&&safe<=0&&dash<=0){Hurt(-dir);Play(Cue.Coil,.52f);Note("LIVE COIL");}
  for(int i=0;i<route.screens.Length;i++){
   float a=route.screens[i],d=Abs(a-x);
   if(!passed[i]&&d>.36f&&d<2.75f&&flow<30)flow=30;
   if(d<.36f&&y<Floor(a)+PhaseTop-.045f){
    if(dash>0){
     if(!passed[i]){passed[i]=true;Play(Cue.Phase,.51f);Gain(35,"PHASE BREAK");Burst(x,y+1,16,ice);}
    }else if(!passed[i]){
     x=a+(x<a?-.38f:.38f);v=0;flow=Max(30,flow);
    }
   }
  }
 }
}
}
