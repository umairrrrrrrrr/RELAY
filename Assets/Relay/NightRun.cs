using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Relay {
[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public partial class NightRun : MonoBehaviour {
 public Camera lens;
 public Shader ink;
 public struct Roof {
  public float a,b,h;
  public Roof(float start,float end,float y){a=start;b=end;h=y;}
 }
 // Visual response runs independently of guard AI stun and armor.
 struct Reaction {
  public float age,power;
  public int side;
  public bool low,blocked;
  public void Begin(int direction,float strength,bool sweep=false,bool guard=false){
   age=0;power=strength;side=direction;low=sweep;blocked=guard;
  }
  public float Weight=>power*Pulse(age,-.021f,.057f,.075f,blocked?.19f:.29f);
 }
 Reaction runnerReaction;
 float cameraKick;
 void CombatBeat(float pause,float push,int direction){
  freeze=Max(freeze,pause);
  if(Abs(cameraKick)<push)cameraKick=direction*push;
 }
 void GuardContact(Guard g,bool opening){
  g.reaction.Begin(dir,.45f,false,true);
  CombatBeat(opening?.035f:.019f,.031f,dir);
  Fx("block",opening?.54f:.4f);
  Burst(g.x-dir*.34f,g.y+1.26f,opening?10:6,ice);
  Note(opening?"GUARD BROKEN":"GUARD UP");
 }
 void ImpactTrails(float px,float py,int side,float force){
  for(int i=-2;i<=2;i++){
   float speed=force*(i==0?6.8f:4.9f);
   sparks.Add(new Spark{p=new(px,py),u=new(side*speed,i*1.74f+.7f),time=.083f+.018f*Abs(i),color=i==0?ice:gold});
  }
 }
 class Guard {
  public Reaction reaction;public bool rear;
  public int pressure;public Style style;public bool followUp;public float recovery;
  public float x,home,y,wind,wait,recoil,impactX,stun,flash,step,walk,fall;
  public bool braced;public int hp,maxHP,dir=-1;
 }
 Guard[] foes;
 float x,y,v,vy,clock,elapsed,cam,camY,follow,vertical,phase,stride,air,lean,land,grace,buffer,slide,parry,cool,stun,safe,hit,chain,dash,flow,freeze,shake,notice,mantle,fromX,fromY,toX,toY,duration,death;
 int dir,life,stage,combo,score,streak,falls;
 string message;
 float fight,closeUp;
 bool airKick;
 bool ground,started,won,paused,struck,slideHit,high;
 float best,launch;
 float furthest,lastLanding,lastClimb;
 bool InGate(float at){
  foreach(float a in gates)if(Abs(at-a)<1.05f)return true;
  return false;
 }
 Mesh mesh;Material mat;
 AudioSource sound;
 AudioClip[] clips;
 static float Ease(float t)=>SmoothStep(0,1,Clamp01(t));
 float Floor(float at){foreach(var r in roofs)if(at>=r.a&&at<=r.b)return r.h;return -30;}
 void OnEnable(){
  if(!lens||!ink)return;
  mesh=new Mesh{name="Relay drawing",hideFlags=HideFlags.HideAndDontSave,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
  mesh.MarkDynamic();
  mat=new Material(ink){hideFlags=HideFlags.HideAndDontSave};
  mat.SetTexture("_Wall",Resources.Load<Texture2D>("Finish/concrete_wall_004"));
  mat.SetTexture("_Door",Resources.Load<Texture2D>("Finish/painted_metal_shutter"));
  mat.SetTexture("_Steel",Resources.Load<Texture2D>("Finish/metal_plate_02"));
  mat.SetTexture("_Rust",Resources.Load<Texture2D>("Finish/rusty_metal_02"));
  GetComponent<MeshFilter>().sharedMesh=mesh; GetComponent<MeshRenderer>().sharedMaterial=mat;
  if(Application.isPlaying){sound=GetComponent<AudioSource>();MakeAudio();LoadExtras();LoadProfile();LoadPerformers();page=Page.Routes;}
  ResetRun();Paint();
 }
 void Release(Object o){if(!o)return;if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}
 void OnDisable(){Release(gauges);ReleaseCast();StopAudio();Release(mesh);Release(mat);if(clips!=null)foreach(var c in clips)Release(c);clips=null;}
 void ResetRun(){
  savedByKit=false;chargeMeter=boostTimer=0;pathTaken=pathBonus=0;StartTrials();banked=0;expired=false;bank=StartBank;bankFlash=0;wounds=counters=completed=bonus=0;record=false;recordScore=PlayerPrefs.GetInt(ScoreKey);
  best=PlayerPrefs.GetFloat(RecordKey(level));sparks.Clear();
  collected=new bool[roofs.Length-1];passed=new bool[route.screens.Length];
  stage=score=falls=0;started=paused=won=false;lastLanding=lastClimb=-2;furthest=elapsed=clock=0;
  foes=new Guard[guards.Length];for(int i=0;i<guards.Length;i++)foes[i]=new Guard{home=guards[i],hp=i==guards.Length-1?10+level*2:i==guards.Length-2?5+level:3+(level>=2&&i%2==0?1:0)};
  for(int i=0;i<foes.Length;i++){
   var g=foes[i];
   g.style=i==0&&level==0||i==foes.Length-1?Style.Patrol:(Style)(1+(i+level)%3);
   if(g.style==Style.Enforcer)g.hp++;
   g.maxHP=g.hp;
   g.braced=g.style==Style.Enforcer||level>=1&&(i>=foes.Length-2||level>=2&&i%3==1);
  }
  Spawn();round=0;knockout=false;rest=0;
  if(arena&&page==Page.Run){stage=posts.Length-1;variant=(variant+1)%3;StartRound();}
 }
 void Spawn(){
  runnerReaction=default;cameraKick=0;
  hanging=false;releaseLock=holdTime=0;arrival=flight=0;boostTimer=0;ResetFork();ClearPowers();x=posts[stage];y=Floor(x);cam=x+3.35f;camY=y+1.65f;
  v=vy=follow=vertical=phase=stride=air=lean=land=buffer=slide=parry=cool=stun=safe=hit=chain=dash=freeze=shake=notice=launch=mantle=death=0;
  struck=slideHit=false;dive=queuedSlide=queuedBlock=queuedBoost=false;attackBuffer=shock=tokenTime=0;
  closeUp=fight=0;airKick=false;life=5;dir=1;streak=combo=0;ground=true;grace=.12f;flow=35;
  foreach(var g in foes){g.reaction=default;g.rear=false;g.followUp=false;g.recovery=0;g.x=g.home;g.y=Floor(g.x);g.recoil=g.stun=g.wind=g.walk=g.flash=0;g.wait=.4f;g.fall=g.hp<=0?1:0;}
 }
 void Note(string s){notice=1.15f;message=s;}
 void Gain(int n,string s){chargeMeter=Min(100,chargeMeter+Clamp(n*.45f,6,24)*(kit==9?1.25f:1));streak++;score+=n*Min(streak,5);flow=Min(100,flow+n*.45f);Note(s);}
 void Burst(float a,float b,int amount,Color c){
  for(int i=0;i<amount;i++)sparks.Add(new Spark{p=new(a,b),u=new(Sin(i*17+clock)*5,Cos(i*31)*3+2),time=.2f+.17f*Abs(Sin(i)),color=c});
 }
 void Hurt(int side)=>TakeHit(side,1);
 void TakeHit(int side,int damage,bool lowBlow=false){
  if(safe>0||dash>0||death>0)return;
  if(barrier>0){barrier=0;safe=.55f;Burst(x,y+1,16,ice);Fx("block",.58f);Note("ABSORBED");return;}
  runnerReaction.Begin(side,damage>1?1.08f:.83f,lowBlow);
  CombatBeat(damage>1?.065f:.039f,damage>1?.115f:.07f,side);
  attackBuffer=chain=0;combo=0;
  wounds++;life=Max(0,life-damage);streak=0;flow=Max(0,flow-15);stun=.3f;safe=1.1f;shake=.045f;v=side*4;hit=slide=0;
  Burst(x,y+(lowBlow?.43f:1.22f),11,red);Fx("hurt",.78f,0,true);Note("HIT");if(life<=0){
   if(kit==11&&!savedByKit){savedByKit=true;life=1;safe=1.8f;Burst(x,y+1,18,ice);Fx("block",.45f);Note("FAILSAFE");}
   else death=.64f;
  }
 }
 void Strike(Guard g,int damage,int side){
  if(g.hp<=0||death>0)return;
  g.braced=false;if(!ground||dash>0||slide>0||drive>0)g.pressure=0;
  if(drive>0)damage+=Max(1,tiers[3]);
  g.hp-=damage;if(g.hp<=0){Deposit(1);Mission(false);}g.flash=.13f;if(!Boss(g)){
   bool committed=g.wind>0&&(g.style==Style.Enforcer||g.style==Style.Sweeper&&g.wind<.21f);
   if(!committed||g.hp<=0){
    g.stun=g.style==Style.Patrol?.39f:g.style==Style.Enforcer?.1f:.18f;
    g.wind=g.recovery=0;g.wait=g.style==Style.Patrol?.54f:.18f;g.followUp=false;
   }
  }else if(g.hp<=0){g.wind=0;burstTime=0;Fx("finish",.28f);}
  float old=g.x;g.impactX=g.x;g.x=GuardStep(g,g.x+side*(damage==1?.36f:.7f));g.recoil+=g.x-old;
  if(weapon==7)flow=Min(100,flow+9);
  bool finish=g.hp<=0,strong=damage>1;
  float force=finish?1.14f:strong?.97f:combo==2?.78f:.64f;
  g.reaction.Begin(side,force*(Boss(g)?.62f:g.wind>0?.45f:1),slide>0);
  CombatBeat(finish?.074f:strong?.054f:combo==2?.036f:.028f,force*.092f,side);
  Contact(g,damage);
  float point=g.impactX-side*.19f,zone=g.y+(slide>0?.4f:dash>0?.94f:combo==3?1.21f:1.38f);
  Burst(point,zone,strong?9:5,gold);ImpactTrails(point,zone,side,force);
  Gain(g.hp<=0?70:22,g.hp<=0?"TAKEDOWN":dash>0?"PHASE STRIKE":slide>0?"SWEEP":!ground?"FLYING KICK":combo==3?"ROUNDHOUSE":"STRIKE");
 }
 float GuardStep(Guard g,float target){
  if(arena&&!Boss(g))return Clamp(target,Fork+30.2f,End-.4f);
  if(g==Chief)return g.wind>0?g.x:Clamp(Lerp(g.x,target,.28f),Fork+31,End-.6f);float a=Clamp(target,g.home-3.2f,g.home+2.6f);
  if(Abs(Floor(a)-g.y)>.1f||InGate(a))return g.x;
  foreach(var wall in route.screens)if((g.home-wall)*(a-wall)<0||Abs(a-wall)<.65f)return g.x;
  foreach(var crate in crates)if(Abs(a-crate)<.82f)return g.x;
  return a;
 }
 void Traverse(float a,float b,bool climb){
  fromX=x;fromY=y;toX=a;toY=b;high=climb;duration=climb?.62f:.45f;mantle=duration;
  hit=slide=dash=0;vy=0;ground=false;Play(Cue.Jump,.39f);if(a>furthest&&a>lastClimb+.08f){lastClimb=a;if(kit==10)flow=Min(100,flow+12);Gain(24,climb?"LEDGE CATCH":"SPEED VAULT");}
 }
 void PauseRun(){
  paused=true;focus=0;attackBuffer=buffer=0;
  queuedSlide=queuedBoost=queuedBlock=false;
 }
 void SaveDistance(){
  if(!practice||page!=Page.Run)return;
  int metres=practiceMeters+FloorToInt(Max(x,furthest));
  if(metres>recordPractice){recordPractice=metres;SaveProfile();}
 }
 void OnApplicationQuit(){SaveDistance();}
 void OnApplicationFocus(bool focused){
  if(!focused&&Application.isPlaying&&page==Page.Run&&started&&!won&&!expired){PauseRun();SaveDistance();}
 }
 void Update(){
  if(!mesh||!lens)return;
  if(!Application.isPlaying){Paint();return;}
  Mix();var k=Keyboard.current;if(k==null)return;
  if(quitting){if(k.escapeKey.wasPressedThisFrame)quitting=false;else if(k.enterKey.wasPressedThisFrame)QuitGame();return;}
  if(page==Page.Routes&&k.escapeKey.wasPressedThisFrame){quitting=true;return;}
  if(won&&arrival>0){FinishShot(Min(.067f,Time.unscaledDeltaTime),k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame);return;}
  if(k.bKey.wasPressedThisFrame)ToggleAudio();
  float dt=Min(Time.unscaledDeltaTime,.0667f);
  if(page!=Page.Run||expired||won||paused||k.rKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame){MenuInput(k,dt);return;}
  int move=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
  bool jump=k.spaceKey.wasPressedThisFrame,low=k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame;
  bool attack=k.jKey.wasPressedThisFrame,block=k.kKey.wasPressedThisFrame,boost=k.leftShiftKey.wasPressedThisFrame;
  started|=move!=0||jump||attack||low||boost;
  if(started){
   elapsed+=Time.unscaledDeltaTime;
   if(timed){
    bank=Max(0,bank-Time.unscaledDeltaTime);Dec(ref bankFlash,dt);
    if(bank<=0){expired=true;Play(Cue.Collapse);return;}
   }
  }
  if(attack)attackBuffer=.17f;
  queuedSlide|=low;queuedBlock|=block;queuedBoost|=boost;
  if(k.xKey.wasPressedThisFrame)Signature();if(k.qKey.wasPressedThisFrame)Power(0);
  if(k.eKey.wasPressedThisFrame)Power(1);
  if(k.fKey.wasPressedThisFrame)Power(3);
  climbInput=k.wKey.isPressed||k.upArrowKey.isPressed;if(jump){buffer=.16f;if(!onWall&&!ground&&grace<=0&&(flight<=0||flight>.16f)&&vy>=-4.8f&&mantle<=0&&(vy>=0||y-Floor(x)>.78f))Power(2);}
  if(freeze>0){float held=Min(dt,freeze);freeze-=held;dt-=held;if(dt<=0)return;}
  int steps=Max(1,CeilToInt(dt*120));
  for(int i=0;i<steps&&!won;i++){
   Tick(dt/steps,move,i==0&&queuedSlide,attackBuffer>0,i==0&&queuedBlock,i==0&&queuedBoost);
   Dec(ref attackBuffer,dt/steps);
   if(freeze>0)break;
  }
  queuedSlide=queuedBlock=queuedBoost=false;
  Paint();
 }
 static void Dec(ref float f,float dt){f=Max(0,f-dt);}
 float compression;
 void SettleFeet(float speed){
  compression=Lerp(.32f,1.04f,Ease((speed-2)/11));
  land=.26f;
 }
 void Tick(float dt,int move,bool low,bool attack,bool block,bool boost){
  runnerReaction.age+=dt;cameraKick*=Exp(-20*dt);
  clock+=dt;Dec(ref boostTimer,dt);AdvanceSkills(dt);Dec(ref burstTime,dt);
  furthest=Max(furthest,x);Dec(ref launch,dt);Dec(ref notice,dt);Dec(ref shake,dt);Dec(ref safe,dt);Dec(ref stun,dt);Dec(ref hit,dt);Dec(ref chain,dt);
  Dec(ref parry,dt);Dec(ref cool,dt);Dec(ref dash,dt);Dec(ref slide,dt);Dec(ref buffer,dt);Dec(ref land,dt);
  for(int i=sparks.Count-1;i>=0;i--){var p=sparks[i];p.time-=dt;p.u.y-=14*dt;p.p+=p.u*dt;if(p.time<0)sparks.RemoveAt(i);else sparks[i]=p;}
  if(death>0){death-=dt;if(death<=0){if(arena){EndArena(false);return;}falls++;Spawn();Note("RECONNECTED");}return;}
  if(arena&&!started)return;
  if(arena&&rest>0){Dec(ref rest,dt);foreach(var down in foes)down.fall=Min(1,down.fall+dt*3);if(rest<=0){if(round==5)EndArena(true);else StartRound();}return;}
  BeforeFork(dt,move);float oldY=y;Dec(ref releaseLock,dt);
  if(onWall)WallStep(dt,move);else if(low&&LowerAtEdge(move)){}else if(hanging&&HangStep(dt,move,low)){}else if(mantle>0){
   if(!high&&buffer>0&&mantle>duration*.56f&&Abs(toY-fromY)<.1f){
    // Keep the current takeoff point and redirect only the remaining travel.
    toX-=dir*1.43f;toY=Floor(toX)+.91f;buffer=0;Note("STEP UP");
   }
   float before=mantle;Dec(ref mantle,dt);if(!high&&before>duration*.78f&&mantle<=duration*.78f)Play(Cue.Grip,.64f);float t=1-mantle/duration;
   float travel=high?Ease((t-.29f)/.71f):t;
   if(!high&&toY>fromY+.5f)x=MoveTowards(x,toX,Abs(toX-x)*Min(1,dt/Max(dt,before)));
   else x=Lerp(fromX,toX,travel);
   y=high?Lerp(fromY,toY,Ease((t-.185f)/.69f))+.14f*Sin(PI*Clamp01((t-.185f)/.815f)):Lerp(fromY,toY,Ease((t-.09f)*1.63f))+Sin(PI*t)*.71f*Ease((1-t)*3.4f);
   if(mantle==0){ground=true;SettleFeet(high?3:5);v=move==0?0:dir*Speed;Play(StepSound,.49f);}
  }else{
   if(ground)grace=.11f;else Dec(ref grace,dt);
   if(stun<=0){
    if(move!=0&&slide<=0&&dash<=0&&hit<=0)dir=move;
    if(block&&cool<=0&&slide<=0){parry=weapon==6?.32f:.24f;cool=.56f;Play(Cue.Punch,.32f);}
    if(boost&&flow>=30&&dash==0&&!UnderGate){flow-=30;dash=.18f;vy=0;slide=0;Play(Cue.Rush);Note("PHASE");}
    if(low&&!ground&&!dive&&dash==0&&grace<=0){dive=true;vy=-15;Play(Cue.Rush,.52f);}
    if(low&&ground&&slide<=0&&buffer<=0&&dash<=0){slide=.72f;slideHit=false;Play(Cue.Slide);}
    if(buffer>0&&grace>0&&!UnderGate&&dash<=0){
     if(slide>0){slide=0;launch=.32f;Note("SLIDE LAUNCH");Play(Cue.Rush,.38f);}
     vy=10.1f;if(!AimClimb(move))TargetJump(move);ground=false;buffer=grace=0;Play(Cue.Jump);Burst(x,y,6,gold);
    }
    if(attack&&hit<.09f&&slide<=0&&dash<=0){
     airKick=!ground;attackBuffer=0;combo=chain>0?combo%3+1:1;hit=.34f;chain=.7f;struck=false;Play(airKick||combo==3?Cue.Kick:weapon==5?Cue.Baton:Cue.Punch);
     float nearest=Reach+.12f;
     foreach(var g in foes)if(g.hp>0&&Abs(g.y-y)<1.7f&&Abs(g.x-x)<nearest){
      nearest=Abs(g.x-x);dir=g.x>x?1:-1;
     }
    }
    v=MoveTowards(v,move*Speed*(runner==0&&boostTimer>0?1.14f:1),dt*(ground?40:move*v<0?32:21));
    if(UnderGate&&ground&&(slide>0||dash>0))slide=Max(slide,.16f);
    if(slide>0)v=dir*Speed;
    if(launch>0)v=dir*(Speed+launch*6);
    if(dash>0)v=dir*15;
   }else v=MoveTowards(v,0,dt*13);
   AimStep(dt,move);float nx=Clamp(x+v*dt,arena?Fork+30:-3,arena?End-.45f:End);
   foreach(var a in crates)if(Abs(nx-a)<1.38f&&(a-x)*dir>0&&Abs(v)>1&&ground&&slide==0&&y<Floor(a)+.24f){Traverse(a+dir*1.43f,Floor(a),false);break;}
   foreach(var a in gates)if(Abs(nx-a)<.95f&&flight<=0&&y<Floor(a)+Hatch-.04f&&slide<=0&&(dash<=0||!ground)){
    nx=a+Sign(x-a)*.96f;v=0;Note("SHUTTER");
   }
   if(mantle==0){
    float f=Floor(nx);
    if(f>y+.04f){
     int approach=nx>x?1:-1;
     if(!ground&&releaseLock<=0&&y>f-1.84f&&vy<2&&move!=-approach){
      dir=approach;
      float face=nx;foreach(var r in roofs)if(nx>=r.a&&nx<=r.b){face=dir==1?r.a:r.b;break;}
      if(Abs(face-x)<.3f)GrabEdge(face,f);else v=0;nx=x;
     }
     else{nx=x;v=0;}
    }
    x=nx;f=Support(x,y);
    // Keep a supported rider grounded. AfterFork handles the initial touchdown.
    if(ground&&f<y-.04f&&!(deck!=0&&deck==DeckAt(x)))ground=false;
    if(!ground&&mantle==0){
     if(dash<=0)vy-=24*dt;
     y+=vy*dt;
     if(y<=f&&vy<=0){
      if(dive&&Abs(v)>4&&move==dir){slide=.38f;slideHit=false;launch=.21f;Play(Cue.Slide,.35f);}
      if(dive){shock=.26f;shake=.1f;Burst(x,f+.05f,15,Fabric);foreach(var foe in foes)if(foe.hp>0&&Abs(foe.x-x)<2.3f&&Abs(foe.y-f)<.5f)Strike(foe,2,foe.x>x?1:-1);dive=false;Note("DROP STRIKE");}
      if(f>Floor(x)+.5f){flight=0;v=move*Min(Speed,Max(2,Abs(v)));Burst(x,f,6,ice);Play(Cue.Grip,.37f);if(x>lastLanding+1.5f&&x>=furthest)Gain(12,"STEP UP");lastLanding=Max(lastLanding,x);}y=f;ground=true;SettleFeet(-vy);Play(Cue.Land,Clamp(-vy*.057f,.27f,.83f));Play(StepSound,.31f);Burst(x,y,7,gold);if(vy< -7&&Abs(v)>5&&x>=furthest&&x>lastLanding+1.5f){lastLanding=x;Gain(15,"CLEAN LANDING");}vy=0;}
    }
    if(y< -5){death=.36f;streak=0;Play(Cue.Collapse);}
   }
  }
  if(ground||mantle>0)dive=false;
  if(death>0)return;
  if(!hanging&&!arena){
   AfterFork(oldY);if(death>0)return;
   RunTrials(dt);if(death>0)return;
   Specials(dt);if(death>0)return;
  }
  bool engaged=false;
  int live=0;
  foreach(var g in foes){
   g.reaction.age+=dt;g.recoil*=Exp(-16*dt);
   if(g.hp<=0){g.fall=Min(1,g.fall+dt*2.6f);continue;}
   live++;float diff=x-g.x,dist=Abs(diff);
   if(dist<2.85f&&Abs(g.y-y)<1.54f)engaged=true;
   Dec(ref g.stun,dt);Dec(ref g.wait,dt);Dec(ref g.flash,dt);
   Dec(ref g.recovery,dt);
   if(Boss(g))Duel(g,dt);else Rival(g,diff,dist,dt);
   if(death>0)return;
   if(g.hp<=0||Abs(y-g.y)>1.7f||mantle>0)continue;
   if(dash>0&&dist<1&&g.flash<=0&&g.stun<=0)Strike(g,2,dir);
   else if(slide>0&&!slideHit&&dist<1.3f){slideHit=true;Strike(g,2,dir);}
   else if(hit>.09f&&hit<(airKick||combo==3?.18f:.255f)&&!struck&&dist<Reach&&diff*dir<.45f){
    struck=true;
    if(arena&&ground&&drive<=0&&g.pressure>=2&&combo!=3){
     GuardContact(g,false);
    }else if(g.braced&&ground&&combo!=3&&drive<=0){
     g.braced=false;GuardContact(g,true);
    }else{
     if(combo==3)g.pressure=0;
     Strike(g,airKick||combo==3?2:1,dir);
     if(arena&&ground&&drive<=0&&combo!=3)g.pressure++;
    }
   }
  }
  fight=MoveTowards(fight,engaged?1:0,dt*6);
  if(arena&&live==0)rest=.85f;
  for(int i=stage+1;i<posts.Length;i++)if(x>=posts[i]&&ground){
   bool clear=true;foreach(var g in foes)if(g.hp>0&&g.home<posts[i])clear=false;
   if(clear||practice){stage=i;life=Min(5,life+1);RewardPost(i);Play(Cue.Checkpoint,.36f);}
  }
  if(!arena&&x>=End-.1f&&ground&&!won){
   if(practice){NextPractice();return;}else if((live==0||OpenExit)&&death<=0){Finish();arrival=1.48f;fromX=cam;fromY=camY;hit=dash=slide=land=lean=air=shake=0;dir=1;}
   else Note("CLEAR GUARDS   /   "+live+" LEFT");
  }
  stride=MoveTowards(stride,Clamp01(Abs(v)/Speed),dt*6);
  air=MoveTowards(air,ground||mantle>0?0:1,dt*(ground?7.6f:9));
  lean=MoveTowards(lean,slide>0?1:0,dt*8);
  closeUp=Lerp(closeUp,noZoom?0:fight*(1-stride*.47f),1-Exp(-6*dt));
  float prev=phase;phase+=Min(Abs(v)*1.57f,12.6f)*dt;
  if((ground||onWall)&&slide==0&&FloorToInt((prev+.27f)/PI)!=FloorToInt((phase+.27f)/PI))Play(StepSound,.39f,Sin(phase)*.12f);
  cam=SmoothDamp(cam,x+dir*Lerp(2.25f+stride*1.1f,.64f,closeUp),ref follow,.24f,35,dt);
  camY=SmoothDamp(camY,hanging?toY+.37f:(x>Fork&&x<Fork+30?BaseY+Max(0,y-BaseY)*.88f:Max(-.5f,y*.35f+Max(0,Floor(x))*.65f)+.42f*Max(0,y-Floor(x)-2)*Clamp01(Floor(x)+1))+1.65f-.39f*closeUp,ref vertical,.28f,15,dt);
 }
}
}
