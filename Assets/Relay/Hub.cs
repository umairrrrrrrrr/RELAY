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
 void ContractRow(float row,string symbol,string task,int value,int target,int reward){
  bool done=value>=target;
  EmblemIcon(72,row,32,done?"check":symbol,(float)value/target,Accent);
  Text(101,row-9,task,17,done?mutedText:paper);
  Text(101,row+13,done?"Completed":Min(value,target)+" / "+target+"     +"+reward+" CR",14,done?Accent:mutedText);
 }
 bool Nav(string icon,string name,string key,float row){
  bool over=Over(909,row,332,58);if(over)Plate(909,row,332,58,Hex(0x394666,.76f));
  Icon(icon,931,row+16,25,Accent);Text(975,row+28,name,18,paper);
  Text(1188,row+29,key,15,over?Accent:mutedText,1);return Tap(909,row,332,58);
 }
 void Lobby(){
  Color dark=Hex(0x090e19,.77f);Atmosphere(true);
  Box(39,76,1202,1,Hex(0xd9eeff,.27f));Emblem(39,25,Accent);Text(97,37,"RELAY",32,paper);
  Icon("diamond",889,24,26,gold);Text(926,36,credits+" CR",23,gold);
  Icon(muted?"volume-x":"volume-2",1093,24,25,paper);
  if(Tap(1070,5,67,64))ToggleAudio();
  Box(1136,20,1,34,panel);Icon("settings",1157,23,28,Over(1140,0,61,76)?Accent:paper);
  Icon("circle-power",1220,23,27,Over(1202,0,76,76)?red:paper);if(Tap(1202,0,76,76)){quitting=true;return;}if(Tap(1140,0,61,76)){Show(Page.Options);return;}
  Text(56,197,"DAILY MISSIONS",25,paper);
  Box(56,222,46,3,Accent);
  ContractRow(272,"map",routes[DailyRoute].name+"   ·   3 signals",Today<=claimDay?1:0,1,75);
  ContractRow(341,"swords","Defeat 8 opponents",dailyKills,8,50);
  ContractRow(410,"shield","Land 3 counters",dailyParries,3,50);
  Text(931,195,names[runner].ToUpperInvariant(),36,paper);
  Text(1210,197,"MASTERY  "+Master,15,Accent,2);
  Box(931,222,279,3,panel);Box(931,222,279*(Master==5?1:mastery[runner]%120/120f),3,Accent);
  if(Nav("user-round","Change runner","C",246))ChangeRunner(1);
  if(Nav("shopping-bag","Loadout","TAB",303)){Show(Page.Shop);return;}
  if(Nav("zap","Skills","U",360)){Show(Page.Skills);return;}
  if(Nav("keyboard","Field manual","H",417)){Show(Page.Guide);return;}
  Text(56,617,"0"+(level+1)+"   /   "+route.district.ToUpperInvariant(),23,paper);
  Text(56,648,arena?"Gauntlet   ·   5 waves":practice?"Personal best   "+recordPractice+" m":grade[level]+"   ·   "+End+" m   ·   "+Bits(badges[level])+"/3 goals",16,mutedText);
  Icon("award",931,621,24,Accent);
  Text(967,634,trailTitles[Tier]+"   ·   "+Tier+"/4 seals",17,mutedText);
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
  Text(50,143,"SETTINGS",46,paper);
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
