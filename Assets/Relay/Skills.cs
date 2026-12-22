using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
// A timed replay is unlocked per completed route. Keep the campaign's existing save keys.
 bool timed,expired;
 float bank,bankFlash;
 string MedalKey=>Key+"Crossing."+(timed?"RushStars":"Stars")+level;
 string ScoreKey=>Key+"Crossing."+(timed?"RushScore":"Score")+level;
 bool Available=>(cleared&(1<<level))!=0;
 float Limit=>timed?Round(route.target*.87f):route.target;
 float StartBank=>newBank[level]+12;
 static readonly float[] newBank={18,20,23,28};
 int[] paidPosts=new int[4];
 int banked;
 float effectsLevel=1,ambientLevel=1;
 void RewardPost(int i){if(practice){Note("CHECKPOINT");return;}
  if((paidPosts[level]&(1<<i))!=0){Note("CHECKPOINT");return;}
  paidPosts[level]|=1<<i;credits+=10;banked+=10;
  Note("CHECKPOINT   +10 CR");SaveProfile();
 }
 void Mixer(){
  Box(663,556,561,134,inkUI);
  for(int row=0;row<3;row++){
   float h=579+row*43;
   float vol=row==0?effectsLevel:row==1?ambientLevel:musicLevel;
   Text(689,h,row==0?"Effects":row==1?"Ambience":"Music",17,paper);
   for(int j=0;j<10;j++)Box(829+j*27,h-6,22,12,j<RoundToInt(vol*10)?Accent:panel);
   Text(1176,h,RoundToInt(vol*100)+"%",16,mutedText,2);
   if(Tap(803,h-21,302,42)){
    vol=Clamp01(Round(((Event.current.mousePosition.x-ox)/scale-816)/27)*.1f);
    if(row==0)effectsLevel=vol;else if(row==1)ambientLevel=vol;else musicLevel=vol;
    SaveProfile();Play(Cue.Select,.4f);
   }
  }
 }
 // Rooftop structures stay below the playable surface so silhouettes read clearly.
 void Facade(float left,float right){
  foreach(var roof in roofs){
   if(roof.b<left||roof.a>right)continue;
   float h=roof.h;
   Color cold=Palette(0x5c384e,0x26406a,0x72353a,0x436280);
   if(level==3){
    Rect(roof.a,h-.08f,roof.b-roof.a,.08f,Hex(0xbbdaed));
    for(float p=roof.a;p<roof.b-.1f;p+=.29f)if(p>left&&p<right){
     float drop=Hash((int)(p*37))*.31f;
     Line(new(p,h-.06f),new(p,h-.09f-drop),.075f,Hex(0x829fb8),0);
    }
   }
   for(float p=roof.a+1.65f;p<roof.b-1.18f;p+=4.08f){
    if(p<left-2||p>right+2)continue;
    if(level==2){
     Rect(p-1.4f,h-2.18f,2.8f,1.03f,black);
     Grad(p-1.34f,h-2.13f,2.68f,.95f,Hex(0xff703c),Hex(0x672630));
     for(int j=0;j<10;j++)Rect(p-1.3f+j*.28f,h-2.16f,.119f,1.05f,black);
     Grad(p-1.42f,h-1.14f,2.84f,.71f,Hex(0xff5625,.26f),Hex(0xf58321,0));
    }else if(level==1||Hash((int)p)>.5f){
     float cy=h-1.74f;
     Oval(new(p,cy),.74f,.74f,black,24);Oval(new(p,cy),.63f,.63f,cold,24);Oval(new(p,cy),.58f,.58f,inkUI,24);
     for(int j=0;j<6;j++){
      float d=clock*(level==1?3:1.5f)+j*PI/3;
      Line(new(p,cy),new(p+.47f*Cos(d),cy+.47f*Sin(d)),.041f,cold,.219f);
     }
     Oval(new(p,cy),.122f,.122f,black);
     for(int j=-2;j<=2;j++)Rect(p-.58f,cy+j*.15f,1.16f,.029f,black);
    }else{
     for(int j=0;j<3;j++)Rect(p-.96f+j*.65f,h-2.12f,.5f,.62f,Hex(0xffaa6c,.21f+.1f*j));
    }
   }
  }
 }
 int rushClear;
 void Deposit(float t){
  if(!timed||expired)return;
  bank+=t;bankFlash=.64f;
 }
 readonly Dictionary<string,Texture2D> icons=new();
 readonly Dictionary<string,AudioClip> effects=new();
 static readonly string[] skillNames={"Shockwave","Aegis","Air step","Overdrive"};
 static readonly string[] symbols={"waves","shield","wind","zap"};
 static readonly string[] binds={"Q","E","SPACE ×2","F"};
 static readonly string[] cues={"pulse","guardup","lift","drive"};
 static readonly string[] details={
  "Hit every guard in range with a radial blast.",
  "Block one incoming hit before the shield expires.",
  "Jump again in midair. Land to recharge.",
  "Power up your strikes for a short burst."};
 static readonly int[] entry={100,90,120,150};
 static readonly float[] recharge={8,11,0,14};
 readonly int[] tiers=new int[4],badges=new int[4];
 readonly float[] cds=new float[4];
 int skill,counters,wounds,bonus,completed,recordScore;
 float barrier,drive,wave,xWave,yWave,airTrail,previous;
 bool stepped,record;
 int Price=>entry[skill]+tiers[skill]*80;
 int GoalMask=>(CountTokens()==collected.Length?1:0)|(counters>=1+level?2:0)|(wounds==0&&falls==0?4:0);
 static int Bits(int mask)=>(mask&1)+((mask>>1)&1)+((mask>>2)&1);
 string Effect(int i,int t)=>i==0?$"{t+1} damage   /   {2.5f+.5f*t:F1} m radius":i==1?$"{1+t} s protection   /   {12-t} s cooldown":i==2?$"{6+t} m/s upward boost":$"+{t} damage   /   {2+t} s duration";
 void LoadProgress(){
  musicLevel=Clamp01(PlayerPrefs.GetFloat(Key+"Music",1));effectsLevel=Clamp01(PlayerPrefs.GetFloat(Key+"Effects",1));ambientLevel=Clamp01(PlayerPrefs.GetFloat(Key+"Ambient",1));
  for(int i=0;i<4;i++)paidPosts[i]=PlayerPrefs.GetInt(Key+"Paid"+i);
  rushClear=PlayerPrefs.GetInt(Key+"RushCleared");
  for(int i=0;i<4;i++){tiers[i]=Clamp(PlayerPrefs.GetInt(Key+"Skill"+i),0,3);badges[i]=PlayerPrefs.GetInt(Key+"Goals"+i)&7;}
 }
 void SaveProgress(){
  PlayerPrefs.SetFloat(Key+"Music",musicLevel);PlayerPrefs.SetFloat(Key+"Effects",effectsLevel);PlayerPrefs.SetFloat(Key+"Ambient",ambientLevel);
  for(int i=0;i<4;i++)PlayerPrefs.SetInt(Key+"Paid"+i,paidPosts[i]);
  PlayerPrefs.SetInt(Key+"RushCleared",rushClear);
  for(int i=0;i<4;i++){PlayerPrefs.SetInt(Key+"Skill"+i,tiers[i]);PlayerPrefs.SetInt(Key+"Goals"+i,badges[i]);}
 }
 void Purchase(){
  if(tiers[skill]>=3)return;
  toastTime=2;
  if(credits<Price){toast="Need "+(Price-credits)+" more credits. Finish a route.";return;}
  credits-=Price;tiers[skill]++;
  toast=skillNames[skill]+"   /   Rank "+tiers[skill]+" active";
  SaveProfile();Fx("upgrade",.45f);
 }
 void ClearPowers(){
  for(int i=0;i<4;i++)cds[i]=0;
  barrier=drive=wave=airTrail=0;stepped=false;
 }
 void Power(int i){
  if(death>0||stun>0||mantle>0||freeze>0||cds[i]>0)return;
  int t=tiers[i];
  if(t==0){if(i!=2)Note("LOCKED   /   SKILLS");return;}
  if(i==2){
   if(stepped||ground||grace>0||dash>0||dive||vy>6)return;
   flight=0;airTrail=.32f;stepped=true;vy=6+t;buffer=0;Burst(x,y,12,ice);
  }
  if(i==0){
   bool found=false;float radius=2.5f+.5f*t;
   foreach(var g in foes)if(g.hp>0&&Abs(g.x-x)<=radius&&Abs(g.y-y)<1.75f){
    Strike(g,t+1,g.x<x?-1:1);found=true;
   }
   if(!found){Note("NO TARGET");return;}
   xWave=x;yWave=y+.9f;wave=.4f;shake=.14f;
  }
  if(i==1)barrier=Max(barrier,t+1);
  if(i==3)drive=Max(drive,t+2);
  cds[i]=i==1?12-t:recharge[i];started=true;Fx(cues[i],.55f);Note(skillNames[i].ToUpperInvariant());
 }
 void AdvanceSkills(float dt){
  for(int i=0;i<4;i++)Dec(ref cds[i],dt);
  Dec(ref barrier,dt);Dec(ref drive,dt);Dec(ref airTrail,dt);Dec(ref wave,dt);
  if(ground)stepped=false;
 }
 void LoadExtras(){
  icons.Clear();effects.Clear();
  foreach(var clip in Resources.LoadAll<AudioClip>("ScoreFX"))effects[clip.name]=clip;
  foreach(var t in Resources.LoadAll<Texture2D>("Icons"))icons[t.name]=t;
  foreach(var s in Resources.LoadAll<AudioClip>("Foley"))effects[s.name]=s;
 }
 void Fx(string id,float volume,float pan=0,bool vary=false){
  if(muted||voices==null)return;
  if(vary)id+=variation.Next(3);
  if(!effects.TryGetValue(id,out var clip))return;
  Emit(clip,volume,pan,vary||id.EndsWith("Air")||id.EndsWith("Tail"));
 }
 string Armament=>weapon==5?"baton":weapon==6?"tonfa":weapon==7?"wrap":"fist";
 void Contact(Guard g,int damage){
  float pan=(g.x-x)*.15f;
  bool melee=hit>0&&dash==0&&slide==0;
  string sound=melee&&ground&&combo!=3?Armament:"fist";
  Fx(sound,combo==2?.43f:.36f,pan,true);
  Fx(sound+"Tail",damage>1?.35f:.27f,pan);
  Fx(g.maxHP>=5?"armor":"guard",damage>1?.26f:.2f,pan,true);
  if(g.hp<=0||damage>1)Play(Cue.Heavy,g.hp<=0?.35f:.29f,pan);
 }
 void PowerArt(){
  void Ring(float a,float b,float rx,float ry,Color c,float thickness){
   for(int i=0;i<36;i++){
    float u=i*PI/18,v=(i+1)*PI/18;
    Line(new(a+Cos(u)*rx,b+Sin(u)*ry),new(a+Cos(v)*rx,b+Sin(v)*ry),thickness,c);
   }
  }
  if(wave>0){
   float phase=1-wave/.4f;
   for(int j=0;j<3;j++){
    float t=phase-.084f*j;if(t<=0)continue;
    float radius=(2.5f+.5f*tiers[0])*t;
    float opacity=(1-phase)*(1-j*.25f);
    Ring(xWave,yWave,radius,.73f*radius,Hex(0x7ddedb,.19f*opacity),.14f);
    Ring(xWave,yWave,radius,.73f*radius,Hex(0xe4fffa,opacity),.034f);
   }
  }
  if(barrier>0)Ring(x,y+.88f,.66f,1.03f,Hex(0x8ddfff,.6f+.18f*Sin(clock*8)),.032f);
  if(airTrail>0)Ring(x,y-.17f,.5f,.085f,Hex(0xb6fffe,airTrail*3),.044f);
  if(drive>0)for(int i=0;i<7;i++){float h=Repeat(clock*2+i*.31f,1.7f),a=x+.47f*Sin(i*43+clock*4);Line(new(a,y+h),new(a-dir*.09f,y+h+.19f),.035f,gold);}
 }
 void Icon(string name,float a,float b,float width,Color color){
  if(Event.current.type!=EventType.Repaint||!icons.TryGetValue(name,out var t))return;
  GUI.color=color;GUI.DrawTexture(Area(a,b,width,width),t);GUI.color=Color.white;
 }
 void SkillsUI(){
  Text(50,134,"Skills",44,paper);Text(50,181,"Permanent upgrades    /    Use any unlocked skill",17,mutedText);
  for(int i=0;i<4;i++){
   float t=211+70*i;bool sel=skill==i;
   Color c=sel?inkUI:paper;
   Plate(50,t,503,61,sel?Accent:Over(50,t,503,61)?Hex(0x30374b):panel);
   Icon(symbols[i],79,t+15,31,sel?inkUI:Accent);
   Text(120,t+30,skillNames[i],20,c);Text(348,t+31,binds[i],15,c,1);
   for(int j=0;j<3;j++)Box(439+j*31,t+27,25,7,j<tiers[i]?c:sel?Hex(0x182333,.27f):Hex(0x424a5d));
   if(Tap(50,t,503,61)){skill=i;toastTime=0;}
  }
  int n=tiers[skill];Text(50,517,details[skill],17,paper,0,false);
  Text(50,552,(n==3?"MAX   /   ":"NEXT   /   ")+Effect(skill,Min(n+1,3)),17,Accent);
  string buy=n==3?"MAX RANK":(n==0?"UNLOCK":"UPGRADE TO RANK "+(n+1))+"     /     "+Price+" CR";
  if(Button(50,583,503,buy,n<3)&&n<3)Purchase();
  Text(50,667,toastTime>0?toast:"W / S    Browse       Enter    Buy       Esc    Back",16,toastTime>0?Accent:mutedText);
  Box(691,548,523,133,inkUI);Icon(symbols[skill],717,577,49,Accent);
  Text(791,584,skillNames[skill]+"    /    "+n+" of 3",23,paper);
  Text(791,620,n>0?Effect(skill,n):"Unlock to activate during a run",16,mutedText);
  Text(791,652,binds[skill]+(skill==2?"   /   Press again near the apex":"   /   "+(skill==1?12-Max(1,n):recharge[skill])+" s cooldown"),15,Accent);
 }

}
}
