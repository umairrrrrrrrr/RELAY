using UnityEngine;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 Font display,bodyFont;
 static readonly string[] names={"Kira","Vale","Rook"};
 static readonly string[] powers={"Slipstream","Iron guard","Aftershock"};
 static readonly string[] effectsText={"Speed and protection","Shield and attack boost","Blast nearby enemies"};
 int runner,dayStamp,dailyKills,dailyParries,practiceMeters,recordPractice;
 readonly int[] mastery=new int[3];
 bool practice,noZoom;
 float chargeMeter,boostTimer;
 int Master=>Min(5,1+mastery[runner]/120);
 void ReadHub(){
  display=Resources.Load<Font>("Headline");bodyFont=Resources.Load<Font>("Body");
  runner=Clamp(PlayerPrefs.GetInt(Key+"Runner"),0,2);
  for(int j=0;j<3;j++)mastery[j]=PlayerPrefs.GetInt(Key+"Master"+j);
  dayStamp=PlayerPrefs.GetInt(Key+"Day");
  dailyKills=PlayerPrefs.GetInt(Key+"Hunts");dailyParries=PlayerPrefs.GetInt(Key+"Blocks");
  noZoom=PlayerPrefs.GetInt(Key+"NoZoom")==1;recordPractice=PlayerPrefs.GetInt(Key+"Practice");
  arenaWins=PlayerPrefs.GetInt(Key+"ArenaWins");for(int i=0;i<4;i++)records[i]=PlayerPrefs.GetFloat(Key+"ArenaBest"+i);RefreshDay();
 }
 void RefreshDay(){if(Today>dayStamp){dayStamp=Today;dailyKills=dailyParries=0;}}
 void WriteHub(){
  PlayerPrefs.SetInt(Key+"ArenaWins",arenaWins);for(int i=0;i<4;i++)PlayerPrefs.SetFloat(Key+"ArenaBest"+i,records[i]);
  PlayerPrefs.SetInt(Key+"Runner",runner);
  for(int j=0;j<3;j++)PlayerPrefs.SetInt(Key+"Master"+j,mastery[j]);
  PlayerPrefs.SetInt(Key+"Day",dayStamp);PlayerPrefs.SetInt(Key+"Hunts",dailyKills);PlayerPrefs.SetInt(Key+"Blocks",dailyParries);
  PlayerPrefs.SetInt(Key+"NoZoom",noZoom?1:0);PlayerPrefs.SetInt(Key+"Practice",recordPractice);
 }
 void Mission(bool block){
  if(practice||arena)return;
  RefreshDay();int n=block?dailyParries:dailyKills,goal=block?3:8;
  if(n>=goal)return;
  if(block)dailyParries++;else dailyKills++;
  if(n+1==goal){credits+=50;banked+=50;Fx("upgrade",.41f);Note("DAILY   +50 CR");}
  SaveProfile();
 }
 void Signature(){
  if(chargeMeter<100||death>0||onWall||mantle>0||stun>0)return;
  float duration=2.6f+Master*.47f;
  if(runner==0){boostTimer=duration;safe=Max(safe,duration);}
  if(runner==1){barrier=Max(barrier,duration);drive=Max(drive,duration);boostTimer=duration;}
  if(runner==2){
   bool found=false;
   foreach(var g in foes)if(g.hp>0&&Abs(g.x-x)<=5&&Abs(g.y-y)<2.3f){Strike(g,3+Master,g.x<x?-1:1);found=true;}
   if(!found){Note("MOVE CLOSER");return;}
   wave=.4f;xWave=x;yWave=y+1;
  }
  chargeMeter=0;Burst(x,y+1,26,Accent);Fx("drive",.55f);Note(powers[runner].ToUpperInvariant());
 }
 void NextPractice(){
  practiceMeters+=(int)End;recordPractice=Max(recordPractice,practiceMeters);
  level=(level+1)%4;ResetRun();started=true;Note("PRACTICE   /   "+practiceMeters+" M");SaveProfile();
 }
 void ChangeRunner(int d){runner=(runner+3+d)%3;panelTime=0;Play(Cue.Select,.25f);SaveProfile();}
 void SwitchPractice(){bool wasArena=arena;arena=practice;practice=!wasArena&&!arena;Play(Cue.Select,.28f);}
 void MissionCard(float y0,string symbol,string label,string desc,int value,int target,int prize){
  bool done=value>=target;
  EmblemIcon(65,y0+24,37,done?"check":symbol,(float)value/target,done?Accent:gold);
  Text(91,y0+17,label,21,paper);Text(344,y0+17,done?"DONE":"+"+prize+" CR",15,done?Accent:gold,2);
  Text(91,y0+44,desc,16,mutedText);Text(345,y0+44,value+"/"+target,15,paper,2);
  Box(91,y0+65,254,4,panel);Box(91,y0+65,254*Clamp01((float)value/target),4,Accent);
 }
 bool Nav(string icon,string name,string key,float row){
  bool over=Over(909,row,332,58);if(over)Plate(909,row,332,58,Hex(0x394666,.76f));Box(931,row+57,287,1,Hex(0xcceeff,.21f));
  Icon(icon,931,row+16,25,Accent);Text(975,row+28,name,23,paper);
  Plate(1162,row+15,53,28,Hex(0x33415a,.76f));Text(1188,row+29,key,15,over?Accent:mutedText,1);return Tap(909,row,332,58);
 }
 void Lobby(){
  Color dark=Hex(0x090e19,.77f);Atmosphere(true);
  Box(39,76,1202,1,Hex(0xd9eeff,.27f));Emblem(39,25,Accent);Text(97,37,"R E L A Y",29,paper);
  Box(238,21,2,33,panel);Icon("award",263,24,26,gold);
  Text(300,36,trailTitles[Tier].ToUpperInvariant(),21,paper);
  Text(460,37,Tier+" / 4   SEALS",15,mutedText);
  Icon("diamond",889,24,26,gold);Text(926,36,credits+" CR",23,gold);
  Icon(muted?"volume-x":"volume-2",1093,24,25,paper);
  if(Tap(1070,5,67,64))ToggleAudio();
  Box(1136,20,1,34,panel);Icon("settings",1157,23,28,Over(1140,0,61,76)?Accent:paper);
  Icon("circle-power",1220,23,27,Over(1202,0,76,76)?red:paper);if(Tap(1202,0,76,76)){quitting=true;return;}if(Tap(1140,0,61,76)){Show(Page.Options);return;}
  Box(52,133,75,3,Accent);Icon("target",54,149,24,Accent);
  Text(89,160,"DAILY MISSIONS",24,paper);Text(345,160,"UTC   "+(System.DateTime.UtcNow.Date.AddDays(1)-System.DateTime.UtcNow).ToString(@"hh\:mm"),15,mutedText,2);
  Box(54,188,291,1,panel);
  MissionCard(204,"map",routes[DailyRoute].name,"Finish with 3 signals",Today<=claimDay?1:0,1,75);
  MissionCard(296,"swords","Clean sweep","Defeat 8 opponents",dailyKills,8,50);
  MissionCard(388,"shield","Read the strike","Perfect counters",dailyParries,3,50);
  Box(931,133,75,3,Accent);
  Text(931,158,"RUNNER   /   MASTERY "+Master,15,Accent);
  Text(931,194,names[runner].ToUpperInvariant(),44,paper);
  Text(1218,197,Master==5?"MAX":mastery[runner]%120+" / 120 XP",15,mutedText,2);
  Box(931,229,286,6,panel);Box(931,229,286*(Master==5?1:mastery[runner]%120/120f),6,Accent);
  if(Nav("user-round","Change runner","C",270))ChangeRunner(1);
  if(Nav("shopping-bag","Loadout","TAB",336)){Show(Page.Shop);return;}
  if(Nav("zap","Skills","U",402)){Show(Page.Skills);return;}
  if(Nav("keyboard","Controls","H",468)){Show(Page.Guide);return;}
  Box(931,549,288,1,panel);Icon(runner==0?"flame":runner==1?"shield":"bolt",931,571,24,gold);
  Text(968,582,"X    "+powers[runner].ToUpperInvariant(),21,paper);
  Text(931,616,effectsText[runner],17,mutedText);
  Text(931,646,"Charge with parkour and takedowns",15,Accent);
  Box(56,511,289,2,Accent);
  Text(56,539,"DISTRICT   0"+(level+1)+"    /    "+grade[level],16,Accent);
  Text(56,571,route.district.ToUpperInvariant(),29,paper);
  Text(56,604,arena?"5 waves    /    Final boss   "+calls[level]:practice?"Personal best    "+recordPractice+" m":End+" m    /    Boss   "+calls[level]+"    /    "+Limit+" s",17,mutedText);
  int paths=pathBook>>(level*2);
  Text(56,637,arena?"Win   +"+((arenaWins&(1<<level))==0?220:75)+" CR      /     +60 XP":practice?"Endless rotation    /    No credit rewards":"Street "+((paths&1)!=0?"done":"+75")+"     Sky "+((paths&2)!=0?"done":"+75")+"     "+((seals&(1<<level))!=0?"Seal earned":"Seal +100"),16,gold);
  if(arena)Text(56,660,records[level]>0?"Best   "+records[level].ToString("F2")+" s":"Break guard with kicks, counters or dash",14,mutedText);else if(!practice)Text(56,660,"Goals    "+Bits(badges[level])+"/3      Best    "+(best>0?best.ToString("F2")+" s":"—")+"      "+PlayerPrefs.GetInt(MedalKey)+"/3 medals",14,mutedText);
  Plate(428,488,424,38,dark);Icon(arena?"swords":practice?"infinity":"flag",452,496,22,Accent);
  Text(640,507,arena?"GAUNTLET":practice?"ENDLESS PRACTICE":"CAMPAIGN",21,paper,1);Text(826,507,"V",16,Accent,2);
  if(Tap(428,488,424,38))SwitchPractice();RouteStrip();

  Icon("chevron-left",443,552,30,Accent);Icon("chevron-right",806,552,30,Accent);
  Text(640,567,route.name.ToUpperInvariant(),33,paper,1);
  if(Tap(428,548,212,48))Choose(level-1);else if(Tap(640,548,212,48))Choose(level+1);
  Plate(428,602,424,69,Over(428,602,424,69)?paper:Accent);
  for(int j=0;j<3;j++)Slash(473+j*11,619,6,31,23,inkUI);Text(640,635,"START",39,inkUI,1);Icon("chevrons-right",775,620,32,inkUI);
  if(Tap(428,602,424,69))Show(Page.Run);
 }

 void SettingsUI(){
  Text(50,143,"Settings",46,paper);
  Text(52,201,"CAMERA AND FEEDBACK",17,Accent);
  if(Button(50,229,480,noZoom?"Combat zoom     OFF":"Combat zoom     ON",false)){noZoom=!noZoom;SaveProfile();}
  if(Button(50,292,480,steady?"Screen shake     OFF":"Screen shake     ON",false)){steady=!steady;SaveProfile();}
  if(Button(50,355,480,hideHints?"Action alerts     OFF":"Action alerts     ON",false)){hideHints=!hideHints;SaveProfile();}
  if(Button(50,418,480,muted?"Sound     OFF":"Sound     ON",false))ToggleAudio();
  if(Button(50,481,480,Screen.fullScreen?"Display     Fullscreen":"Display     Windowed",false))Screen.fullScreen=!Screen.fullScreen;
  if(Button(50,590,480,"MAIN MENU    /    ESC",true))Show(Page.Routes);
  Mixer();
 }

}
}
