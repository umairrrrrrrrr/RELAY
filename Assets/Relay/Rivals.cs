using UnityEngine;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 enum Style { Patrol, Striker, Sweeper, Enforcer }
 bool arena,knockout;
 int round,arenaWins,variant;
 float rest;
 readonly float[] records=new float[4];
 bool BossWave=>!arena||round==5;
 bool Boss(Guard g)=>g==Chief&&BossWave;
 static readonly string[] opponent={"PATROL","STRIKER","SWEEPER","ENFORCER"};
 static readonly string[] tellNames={"PUNCH","DOUBLE JAB","LOW SWEEP","HEAVY STRIKE"};
 static readonly Color[] stripe={Hex(0xffcf80),Hex(0x6ff7ff),Hex(0xf692ff),Hex(0xff694c)};
 Color Trim(Guard g)=>stripe[(int)g.style];
 float Warning(Guard g)=>g.style==Style.Sweeper?.54f:g.style==Style.Enforcer?.74f:g.style==Style.Striker?(g.followUp?.31f:.39f):Wind;
 float Range(Guard g)=>g.style==Style.Sweeper?2.15f:g.style==Style.Enforcer?2.27f:1.86f;
 void Rival(Guard g,float diff,float dist,float dt){
  float old=g.x;
  bool low=g.style==Style.Sweeper,heavy=g.style==Style.Enforcer;
  if(g.stun<=0&&dist<(arena?17:5.6f)&&Abs(y-g.y)<2.6f){
   if(g.wind>0){
    Dec(ref g.wind,dt);
    if(g.wind==0){
     g.recovery=.23f;g.wait=heavy?1.17f:low?.83f:.92f-level*.09f;
     Play(low?Cue.Kick:Cue.Punch,.42f,-diff*.14f);
     bool connects=dist<Range(g)&&diff*g.dir>=-.18f&&(low?y-g.y<.71f:Abs(y-g.y)<1.25f&&(heavy||slide<=0));
     if(connects&&parry>0){
      counters++;Mission(true);Strike(g,weapon==6?4:3,-g.dir);
      g.stun=.54f;g.pressure=0;g.followUp=false;Note("PERFECT COUNTER");Play(Cue.Parry,.67f);
     }else{
      if(connects)TakeHit(g.dir,arena&&heavy?2:1,low);
      if(g.style==Style.Striker&&!g.followUp&&dist<2.3f){g.wait=.2f;g.followUp=true;}
      else g.followUp=false;
     }
    }
   }else{
    g.dir=diff>0?1:-1;
    bool flank=false;
    if(dist<3.6f)foreach(var other in foes)if(other!=g&&other.hp>0&&(other.x-x)*diff<0&&Abs(other.x-x)<dist-.16f){flank=true;break;}
    if(flank){
     if(dist<2.07f)g.x=GuardStep(g,g.x-g.dir*dt*1.75f);
    }else if(dist>Range(g)-.56f){
     float speed=heavy?2.3f:g.style==Style.Striker?4.4f:2.8f+level*.24f;
     g.x=GuardStep(g,g.x+g.dir*dt*speed);
    }else if(g.wait<=0){
     g.rear=heavy||g.followUp;g.wind=Warning(g);Play(Cue.Warning,.31f,diff*-.18f);
    }
   }
  }else if(g.wind>0){g.wind=0;g.followUp=false;g.wait=.22f;}
  float travel=Abs(g.x-old),prev=g.step;g.step+=travel*3.2f;
  if(FloorToInt((prev+.27f)/PI)!=FloorToInt((g.step+.27f)/PI))Play(StepSound,.15f,-diff*.17f);
  g.walk=MoveTowards(g.walk,travel>.0001f?1:0,dt*7);
 }
 void StartRound(){
  runnerReaction=default;cameraKick=freeze=0;round++;rest=0;burstTime=0;
  bool pair=round==4;
  foes=new Guard[pair?2:1];
  for(int i=0;i<foes.Length;i++){
   var g=foes[i]=new Guard();
   g.style=round==5?Style.Patrol:(Style)(1+(round-1+i+variant+level)%3);
   g.home=g.x=Fork+(i==0?40.7f:31.9f);g.y=BaseY;g.dir=i==0?-1:1;
   g.maxHP=g.hp=round==5?12+2*level:pair?4:4+level+(g.style==Style.Enforcer?2:0);
   g.braced=g.style==Style.Enforcer||round==5;g.wait=.54f+i*.34f;
  }
  x=Fork+(pair?36.3f:33);y=BaseY;dir=1;ground=true;v=vy=slide=hit=dash=chain=stun=parry=lean=air=land=buffer=attackBuffer=0;
  combo=0;dive=false;life=Min(5,life+1);flow=Max(35,flow);
  cam=x+1.4f;camY=y+1.65f;follow=vertical=0;Play(Cue.Checkpoint,.31f);
  Note(round==5?calls[level]:pair?"DOUBLE TEAM":opponent[(int)foes[0].style]);
 }
 void EndArena(bool clearedAll){
  if(won)return;
  won=true;knockout=!clearedAll;earned=0;
  if(knockout){Play(Cue.Collapse);return;}
  int bit=1<<level;
  earned=(arenaWins&bit)==0?220:75;credits+=earned;arenaWins|=bit;
  mastery[runner]=Min(480,mastery[runner]+60);
  record=records[level]<=0||elapsed<records[level];
  if(record)records[level]=elapsed;
  Fx("finish",.55f);SaveProfile();
 }
 void ArenaResult(){
  Box(-2000,-900,5500,2700,Hex(0x030711,.8f));Box(317,122,646,480,inkUI);Box(317,122,646,5,Accent);
  Text(640,170,"GAUNTLET    /    "+route.name.ToUpperInvariant(),20,Accent,1);
  Text(640,227,knockout?"Knocked out":"District champion",48,paper,1);
  Text(640,277,(knockout?round-1:5)+" / 5 WAVES     "+elapsed.ToString("F2")+" s     "+counters+" COUNTERS",19,paper,1);
  Text(640,312,knockout?"Try again with a different opponent order":(record?"NEW BEST     ":"")+"+"+earned+" CR     +60 XP",17,gold,1);
  if(Button(442,350,396,"REMATCH",focus==0))Show(Page.Run);
  else if(Button(442,414,396,"MAIN MENU",focus==1))Show(Page.Routes);
  else if(Button(442,478,396,"SKILLS",focus==2))Show(Page.Skills);
 }
 void FightReadout(){
  Guard target=null;float nearest=4;
  foreach(var g in foes)if(g.hp>0&&!Boss(g)&&Abs(x-g.x)<nearest){target=g;nearest=Abs(x-g.x);}
  if(arena&&rest>0&&round<5){Box(490,99,300,33,inkUI);Text(640,115,"WAVE CLEAR   /   +1 HEALTH",18,Accent,1);return;}
  if(target==null)return;
  int s=(int)target.style;
  Box(503,97,274,34,inkUI);
  Text(640,114,target.pressure>=2?"GUARD UP":target.wind>0?tellNames[s]:opponent[s],18,Trim(target),1);
  if(target.wind>0)Box(503,131,274*Clamp01(1-target.wind/Warning(target)),4,Trim(target));
 }
}
}
