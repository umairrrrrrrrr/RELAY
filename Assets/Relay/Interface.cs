using UnityEngine;
using static UnityEngine.Mathf;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 GUIStyle type;
 float scale,ox,oy;
 static readonly C paper=Hex(0xf4f6fb),mutedText=Hex(0xb3bdd2),panel=Hex(0x13182a),inkUI=Hex(0x090d18);
 static readonly string[] tabs={"HOME","SHOP","SKILLS","CONTROLS"};
 static readonly string[] grade={"INTRO","NORMAL","HARD","EXPERT"};
 static readonly string[] keys={"A    D","SPACE","S","S   +   SPACE","J","K","L","SHIFT","R    /    ESC","LEDGES","WALL KICK"};
 static readonly string[] help={"Move. Hold W + D at marked walls to run up.","Jump onto cyan tops. Jump again to launch.","Slide on foot or drop strike from the air.","Jump out of a slide after a shutter.","Jab, cross, uppercut. Punch in the air.","Roundhouse, push kick. Kick in the air.","Defend just before impact to counter.","Dash through enemies and purple walls.","Retry the route or pause.","Hold forward to climb. Release to hang. S drops.","From a hang, jump away from the wall."};
 Rect Area(float a,float b,float w,float h)=>new(Round(ox+a*scale),Round(oy+b*scale),Ceil(w*scale),Ceil(h*scale));
 void Box(float a,float b,float w,float h,C c){
  if(Event.current.type!=EventType.Repaint||w<=0)return;
  GUI.color=c;GUI.DrawTexture(Area(a,b,w,h),Texture2D.whiteTexture);GUI.color=C.white;
 }
 void Text(float a,float b,string s,int size,C c,int align=0,bool bold=true){
  if(Event.current.type!=EventType.Repaint)return;
  type.fontSize=Max(6,RoundToInt(size*scale));type.normal.textColor=c;
  // Barlow Condensed for headings, Barlow SemiBold for labels and readings.
  type.font=bold&&size>=20?display:bodyFont;type.fontStyle=FontStyle.Normal;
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
  Plate(a,b,w,52,fill);Text(a+27,b+26,title,18,fg);
  Slash(a+w-31,b+17,12,3,41,fg);Slash(a+w-21,b+26,12,3,139,fg);
  return Tap(a,b,w,52);
 }
 Texture2D skyShade,sideShade,cutEdge;
 Texture2D FadeMask(int w,int h,System.Func<float,float,float> opacity){
  var mask=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,hideFlags=HideFlags.HideAndDontSave};
  for(int j=0;j<h;j++)for(int i=0;i<w;i++)mask.SetPixel(i,j,new C(1,1,1,Clamp01(opacity(i/(w-1f),j/(h-1f)))));
  mask.Apply(false,true);return mask;
 }
 void Atmosphere(bool lobby){
  if(Event.current.type!=EventType.Repaint)return;
  if(!skyShade)skyShade=FadeMask(2,144,(u,t)=>Max(.98f*Ease((t-.78f)/.143f),.87f*Ease((.19f-t)/.185f)));
  if(!sideShade)sideShade=FadeMask(256,2,(u,t)=>.96f*Ease((Abs(u-.5f)-.108f)/.148f));
  GUI.color=Hex(0x050916);
  GUI.DrawTexture(Area(0,0,1280,720),skyShade);
  if(lobby)GUI.DrawTexture(Area(0,0,1280,720),sideShade);
  else if(Front){
   GUI.DrawTextureWithTexCoords(Area(0,0,820,720),sideShade,new Rect(.04f,0,.37f,1));
   if(page==Page.Guide||page==Page.Options)Box(0,0,1280,720,Hex(0x050a16,.53f));
  }
  GUI.color=C.white;
 }
 // The same angled end as the three rooftop lane markings.
 void Plate(float a,float b,float w,float h,C tint){
  if(Event.current.type!=EventType.Repaint)return;
  if(!cutEdge)cutEdge=FadeMask(96,128,(u,t)=>.5f+(t-u)*54);
  float bevel=Min(w*.23f,h*.36f);
  Box(a+bevel,b,w-2*bevel,h,tint);
  GUI.color=tint;
  GUI.DrawTexture(Area(a+w-bevel,b,bevel,h),cutEdge);
  GUI.DrawTextureWithTexCoords(Area(a,b,bevel,h),cutEdge,new Rect(1,1,-1,-1));
  GUI.color=C.white;
 }
 void RouteStrip(){
  Box(497,536,286,2,Hex(0x50586c));
  for(int i=0;i<4;i++){
   float px=497+i*95.33f;
   C color=i==level?Accent:Hex(0x7b8699);
   if(i<level)Box(px,536,96,2,Accent);
   Dial(px,537,i==level?15:8,1,color,true);
   if(i==level)Dial(px,537,7,1,inkUI,true);
   if(Tap(px-28,526,56,22))Choose(i);
  }
 }
 void OnGUI(){
  if(!Application.isPlaying||foes==null)return;
  type??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),wordWrap=false,richText=false,clipping=TextClipping.Overflow};
  scale=Min(Screen.width/1280f,Screen.height/720f);
  if(scale<.01f)return;
  ox=(Screen.width-1280*scale)*.5f;oy=(Screen.height-720*scale)*.5f;
  if(quitting){QuitUI();return;}if(Front)Home();else if(arrival>0)ExitUI();else if(paused||won)Summary();else HUD();
 }
 void Home(){if(page==Page.Routes){Lobby();return;}
  // Keep the art visible on ultrawide displays and under the transparent fade.
  Atmosphere(false);Box(-2000,-900,5000,985,Hex(0x080c16,.48f));Box(47,84,1182,1,Hex(0xd9eeff,.22f));
  Emblem(47,29,Accent);Text(103,42,"RELAY",24,paper);
  for(int i=0;i<4;i++){
   float a=245+i*146;
   bool active=(int)page==(i==2?4:i);
   Text(a+70,43,tabs[i],18,active?Accent:Over(a,0,140,85)?paper:mutedText,1);
   if(active)Box(a+15,81,110,4,Accent);
   if(Tap(a,0,140,85)){Show(i==2?Page.Skills:(Page)i);return;}
  }
  Icon(muted?"volume-x":"volume-2",847,31,22,mutedText);Text(951,42,muted?"B    SOUND OFF":"B    SOUND ON",15,muted?mutedText:paper,1);
  if(Tap(866,12,170,60))ToggleAudio();
  Pip(1109,42,gold);Text(1229,42,credits+" CR",22,gold,2);
  if(page==Page.Options){SettingsUI();return;}if(page==Page.Shop)ShopUI();else if(page==Page.Skills){SkillsUI();return;}else GuideUI();
  if(page==Page.Guide){Mixer();return;}
  if(page==Page.Shop){
   Text(941,623,page==Page.Shop?gear[selected].ToUpperInvariant():"CINDER DIVISION",26,paper,1);
   Text(941,659,page==Page.Shop?"LIVE PREVIEW":"RUNNER   /   01",15,Accent,1);
  }
 }
 void Goals(float a,float b,int mask){
  for(int i=0;i<3;i++){
   bool done=(mask&(1<<i))!=0;
   string title=i==0?"All signals":i==1?(level+1)+(level==0?" counter":" counters"):"No damage";
   float px=a+i*178;
   Icon(done?"circle-check":i==0?"diamond":i==1?"swords":"heart",px,b-9,18,done?gold:mutedText);
   Text(px+25,b,title,15,done?gold:paper);
  }
 }
 void ShopUI(){
  Text(50,125,"Loadout",38,paper);
  Text(546,126,"EQUIP ONE PER ROW",15,Accent,2);
  for(int row=0;row<3;row++){
   float h=190+row*115;
   Text(51,h-17,row==0?"ACCENTS":row==1?"COMBAT GEAR":"RUNNER MODULE",15,mutedText);
   for(int i=0;i<4;i++){
    int n=i+4*row;float a=50+i*126;
    bool equipped=n==wrap||n==weapon||n==kit,sel=n==selected;
    Box(a,h,119,82,sel?Hex(0x353f55):Over(a,h,119,82)?Hex(0x283147):panel);
    if(sel){Box(a,h+79,119,3,Accent);Slash(a+9,h+5,4,12,22,Accent);}
    if(row==0){
     for(int k=0;k<3;k++)Slash(a+46+k*11,h+7,7,19,23,fabrics[n]);
    }else{
     string glyph=n==4?"swords":n==5?"zap":n==6?"chevrons-up":n==7?"waves":n==8?"circle-dot":n==9?"bolt":n==10?"footprints":"shield";
     Icon(glyph,a+47,h+5,24,sel?Accent:paper);
    }
    Text(a+59,h+43,gear[n],16,paper,1);
    Text(a+59,h+65,equipped?"EQUIPPED":Own(n)?"OWNED":prices[n]+" CR",13,equipped?ice:Own(n)?mutedText:gold,1);
    if(Tap(a,h,119,82)){selected=n;toastTime=0;}
   }
  }
  Text(50,531,descriptions[selected],17,paper,0,false);
  bool current=selected==wrap||selected==weapon||selected==kit;
  if(Button(50,563,498,current?"EQUIPPED":Own(selected)?"EQUIP":"BUY & EQUIP     /     "+prices[selected]+" CR",!current)&&!current)Equip();
  Text(50,653,toastTime>0?toast:"Arrow keys    Browse       Enter    Equip       Esc    Back",17,toastTime>0?Accent:mutedText);
 }
 void Technique(float row,string icon,string key,string name,string desc){
  Icon(icon,676,row-17,34,Accent);Text(726,row,key,15,Accent);
  Text(865,row-11,name.ToUpperInvariant(),22,paper);Text(865,row+14,desc,16,mutedText);
 }
 void GuideUI(){
  Text(50,140,"FIELD MANUAL",43,paper);
  Box(663,108,561,441,Hex(0x080e1b,.87f));
  Text(674,140,"STREET TECHNIQUES",26,Accent);
  Technique(204,"fist","J  J  J","Uppercut","Finish a jab and cross with a rising punch.");
  Technique(282,"boot-kick","K  K","Push kick","Follow a roundhouse with a shove.");
  Technique(360,"shield","L","Counter","Time your defense as a strike lands.");
  Technique(438,"chevrons-right","SPACE","Ledge catch","Jump close to a shutter or striped board.");
  Technique(510,"wind","S","Low route","Slide under the first step, then jump.");
  for(int i=0;i<keys.Length;i++){
   float h=190+i*36;
   Plate(50,h-16,128,32,panel);Text(114,h,keys[i],15,Accent,1);Text(195,h,help[i],17,paper,0,false);
  }
  Text(50,594,"S at a standstill near an edge lowers you into a hang.",17,Accent,0,false);
  Text(50,619,"X    Signature power. Hold W + D on the striped wall.",17,mutedText,0,false);
  if(Button(50,647,245,steady?"C    SHAKE OFF":"C    SHAKE ON",false)){steady=!steady;SaveProfile();}
  if(Button(303,647,245,hideHints?"T    ALERTS OFF":"T    ALERTS ON",false)){hideHints=!hideHints;SaveProfile();}
 }
 void PauseTools(){
  Box(48,153,224,2,Accent);
  Text(49,190,"ABILITIES",26,paper);
  for(int row=0;row<5;row++){
   int i=row<2?row:row-1;bool special=row==2,locked=!special&&tiers[i]==0;
   float h=245+row*61;
   Icon(special?(runner==0?"flame":runner==1?"shield":"bolt"):symbols[i],48,h-14,27,locked?mutedText:Accent);
   Text(86,h-7,special?powers[runner]:skillNames[i],19,paper);
   string state=special?FloorToInt(chargeMeter)+"% charge":locked?"Locked":cds[i]>0?cds[i].ToString("0.0")+" s":i==2&&stepped?"Land to reset":"Ready";
   Text(86,h+14,state,15,mutedText);
   Text(274,h,special?"X":binds[i],14,Accent,2);
  }
  Box(1005,153,224,2,Accent);
  Text(1006,190,"RUN SETTINGS",26,paper);
  if(Button(1004,223,228,muted?"Sound   OFF":"Sound   ON",false))ToggleAudio();
  if(Button(1004,285,228,steady?"Shake   OFF":"Shake   ON",false)){steady=!steady;SaveProfile();}
  if(Button(1004,347,228,noZoom?"Zoom   OFF":"Zoom   ON",false)){noZoom=!noZoom;SaveProfile();}
  if(Button(1004,409,228,hideHints?"Alerts   OFF":"Alerts   ON",false)){hideHints=!hideHints;SaveProfile();}
  Text(1005,499,arena?"Wave "+round+" of 5":"Checkpoint "+(stage+1)+" of "+posts.Length,17,paper);
  Text(1005,524,arena?"One life":practice?"Best   "+Max(recordPractice,practiceMeters+(int)furthest)+" m":"Target   "+Limit+" s",16,Accent);
 }
 void Summary(){
  if(arena&&won){ArenaResult();return;}
  Box(-2000,-900,5000,2500,Hex(0x050813,.78f));
  if(paused&&!won)PauseTools();
  Box(319,104,642,512,Hex(0x080e1b,.59f));Box(319,104,205,2,Accent);Box(756,104,205,2,Accent);
  Text(640,120,won?names[runner]+"   /   Mastery "+Master+"   /   "+mastery[runner]+" XP":arena?"GAUNTLET":practice?"ENDLESS PRACTICE":"CAMPAIGN",14,gold,1);Text(640,157,"0"+(level+1)+"    /    "+route.name.ToUpperInvariant(),19,Accent,1);
  Text(640,202,won?level==3?"Summit reached":"Route clear":"Paused",55,paper,1);
  if(won){Text(640,311,(promoted?trailTitles[Tier].ToUpperInvariant()+"   /   SEAL +100 CR":"CLEAN PASSES   "+CleanCount+" / "+Stations.Length)+(dailyPaid?"     DAILY +75 CR":"")+(pathBonus>0?(pathTaken==1?"    STREET +75":"    SKY +75"):""),15,Accent,1);
   Text(640,251,$"{elapsed:F2} s     /     {score} PTS     /     {falls} RETRIES     /     +{earned} CR",20,gold,1);
   Text(640,282,(record?"NEW BEST   ":"BEST   ")+best.ToString("F2")+" s     /     "+rank+" OF 3 MEDALS     /     "+(bonus>0?"GOALS +"+bonus+" CR":"BEST SCORE "+recordScore),16,mutedText,1);
   Goals(402,343,GoalMask);
  }else{
   Text(640,288,arena?"Wave "+round+" / 5    ·    "+calls[level]:practice?"Practice    /    "+(practiceMeters+Max(0,(int)x))+" m":"Clear all guards     /     "+banked+" CR banked",21,paper,1);
   Text(640,331,CountTokens()+" / "+collected.Length+" SIGNALS       "+counters+" / "+(level+1)+" COUNTERS      "+wounds+" HITS TAKEN",16,mutedText,1);
  }
  if(Button(441,375,398,won?level==3?"MAIN MENU":"NEXT ROUTE":"RESUME",focus==0)){OverlayAction(0);return;}
  if(Button(441,440,398,"RETRY",focus==1)){OverlayAction(1);return;}
  if(!(won&&level==3)&&Button(441,505,398,"MAIN MENU",focus==2)){OverlayAction(2);return;}
  if(won&&level==3&&Button(441,505,398,"SKILLS   /   U",focus==2)){Show(Page.Skills);return;}
  Text(640,585,won?"Enter   Confirm        U   Skills        M   Home":"W / S   Select      Enter   Confirm      M   Home",15,mutedText,1);
 }

}
}
