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
 class Guard {
  public float x,home,y,wind,wait,recoil,impactX,stun,flash,step,walk,fall;
  public int hp,maxHP,dir=-1;
 }
 Guard[] foes;
 float x,y,v,vy,clock,elapsed,cam,camY,follow,vertical,phase,stride,air,lean,land,grace,buffer,slide,parry,cool,stun,safe,hit,chain,dash,flow,freeze,shake,notice,mantle,fromX,fromY,toX,toY,duration,death;
 int dir,life,stage,combo,score,streak,falls;
 string message;
 float fight,closeUp;
 bool airKick;
 bool ground,started,won,paused,struck,slideHit,high;
 float best,launch;
 float furthest;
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
  GetComponent<MeshFilter>().sharedMesh=mesh; GetComponent<MeshRenderer>().sharedMaterial=mat;
  if(Application.isPlaying){sound=GetComponent<AudioSource>();MakeAudio();LoadProfile();LoadPerformers();page=Page.Routes;}
  ResetRun();Paint();
 }
 void Release(Object o){if(!o)return;if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}
 void OnDisable(){ReleaseCast();StopAudio();Release(mesh);Release(mat);if(clips!=null)foreach(var c in clips)Release(c);clips=null;}
 void ResetRun(){
  best=PlayerPrefs.GetFloat(RecordKey(level));sparks.Clear();
  collected=new bool[roofs.Length-1];passed=new bool[route.screens.Length];
  stage=score=falls=0;started=paused=won=false;furthest=elapsed=clock=0;
  foes=new Guard[guards.Length];for(int i=0;i<guards.Length;i++)foes[i]=new Guard{home=guards[i],hp=i==guards.Length-1?5+level:3+(level>=2&&i%2==0?1:0)};
  foreach(var g in foes)g.maxHP=g.hp;
  Spawn();
 }
 void Spawn(){
  x=posts[stage];y=Floor(x);cam=x+3.35f;camY=y+1.65f;
  v=vy=follow=vertical=phase=stride=air=lean=land=buffer=slide=parry=cool=stun=safe=hit=chain=dash=freeze=shake=notice=launch=mantle=death=0;
  struck=slideHit=false;dive=queuedSlide=queuedBlock=queuedBoost=false;attackBuffer=shock=tokenTime=0;
  closeUp=fight=0;airKick=false;life=5;dir=1;streak=combo=0;ground=true;grace=.12f;flow=35;
  foreach(var g in foes){g.x=g.home;g.y=Floor(g.x);g.recoil=g.stun=g.wind=g.walk=g.flash=0;g.wait=.4f;g.fall=g.hp<=0?1:0;}
 }
 void Note(string s){notice=1.15f;message=s;}
 void Gain(int n,string s){streak++;score+=n*Min(streak,5);flow=Min(100,flow+n*.45f);Note(s);}
 void Burst(float a,float b,int amount,Color c){
  for(int i=0;i<amount;i++)sparks.Add(new Spark{p=new(a,b),u=new(Sin(i*17+clock)*5,Cos(i*31)*3+2),time=.2f+.17f*Abs(Sin(i)),color=c});
 }
 void Hurt(int side){
  if(safe>0||dash>0||death>0)return;
  life--;streak=0;flow=Max(0,flow-15);stun=.3f;safe=1.1f;shake=.19f;v=side*4;hit=slide=0;
  Burst(x,y+1,15,red);Play(Cue.Impact);Note("HIT");if(life<=0)death=.64f;
 }
 void Strike(Guard g,int damage,int side){
  g.hp-=damage;g.flash=.13f;g.stun=.45f;g.wind=0;g.wait=.64f;
  float old=g.x;g.impactX=g.x;g.x=GuardStep(g,g.x+side*(damage==1?.36f:.7f));g.recoil+=g.x-old;
  if(weapon==7)flow=Min(100,flow+9);
  freeze=.052f;shake=.115f;Play(g.hp<=0||damage>1?Cue.Heavy:Cue.Impact,.76f,(g.x-x)*.16f);if(weapon==5&&ground&&hit>0)Play(Cue.Clang,.26f);Burst(g.impactX-side*.13f,g.y+1.26f,17,gold);
  Gain(g.hp<=0?70:22,g.hp<=0?"TAKEDOWN":dash>0?"PHASE STRIKE":slide>0?"SWEEP":!ground?"FLYING KICK":combo==3?"ROUNDHOUSE":"STRIKE");
 }
 float GuardStep(Guard g,float target){
  float a=Clamp(target,g.home-3.2f,g.home+2.6f);
  if(Abs(Floor(a)-g.y)>.1f||InGate(a))return g.x;
  foreach(var wall in route.screens)if((g.home-wall)*(a-wall)<0||Abs(a-wall)<.65f)return g.x;
  foreach(var crate in crates)if(Abs(a-crate)<.82f)return g.x;
  return a;
 }
 void Traverse(float a,float b,bool climb){
  fromX=x;fromY=y;toX=a;toY=b;high=climb;duration=climb?.5f:.39f;mantle=duration;
  hit=slide=dash=0;vy=0;ground=false;Play(Cue.Jump,.39f);if(a>furthest)Gain(24,climb?"LEDGE CATCH":"SPEED VAULT");
 }
 void Update(){
  if(!mesh||!lens)return;
  if(!Application.isPlaying){Paint();return;}
  Mix();var k=Keyboard.current;if(k==null)return;
  if(k.bKey.wasPressedThisFrame)ToggleAudio();
  float dt=Min(Time.unscaledDeltaTime,.0667f);
  if(page!=Page.Run||won||paused||k.rKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame){MenuInput(k,dt);return;}
  int move=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
  bool jump=k.spaceKey.wasPressedThisFrame,low=k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame;
  bool attack=k.jKey.wasPressedThisFrame,block=k.kKey.wasPressedThisFrame,boost=k.leftShiftKey.wasPressedThisFrame;
  started|=move!=0||jump||attack||low||boost;
  if(started)elapsed+=Time.unscaledDeltaTime;
  if(attack)attackBuffer=.17f;
  queuedSlide|=low;queuedBlock|=block;queuedBoost|=boost;
  if(jump)buffer=.16f;
  if(freeze>0){freeze-=dt;return;}
  int steps=Max(1,CeilToInt(dt*120));
  for(int i=0;i<steps&&!won;i++){
   Tick(dt/steps,move,i==0&&queuedSlide,attackBuffer>0,i==0&&queuedBlock,i==0&&queuedBoost);
   Dec(ref attackBuffer,dt/steps);
  }
  queuedSlide=queuedBlock=queuedBoost=false;
  Paint();
 }
 static void Dec(ref float f,float dt){f=Max(0,f-dt);}
 void Tick(float dt,int move,bool low,bool attack,bool block,bool boost){
  clock+=dt;
  furthest=Max(furthest,x);Dec(ref launch,dt);Dec(ref notice,dt);Dec(ref shake,dt);Dec(ref safe,dt);Dec(ref stun,dt);Dec(ref hit,dt);Dec(ref chain,dt);
  Dec(ref parry,dt);Dec(ref cool,dt);Dec(ref dash,dt);Dec(ref slide,dt);Dec(ref buffer,dt);Dec(ref land,dt);
  for(int i=sparks.Count-1;i>=0;i--){var p=sparks[i];p.time-=dt;p.u.y-=14*dt;p.p+=p.u*dt;if(p.time<0)sparks.RemoveAt(i);else sparks[i]=p;}
  if(death>0){death-=dt;if(death<=0){falls++;Spawn();Note("RECONNECTED");}return;}
  if(mantle>0){
   float before=mantle;Dec(ref mantle,dt);if(before>duration*.78f&&mantle<=duration*.78f)Play(Cue.Grip,.64f);float t=1-mantle/duration;
   x=Lerp(fromX,toX,high?Ease(t):t);y=Lerp(fromY,toY,Ease(t*1.6f))+Sin(PI*t)*(high?.27f:.686f);
   if(mantle==0){ground=true;land=.21f;v=dir*Speed;Play(StepSound,.49f);}
  }else{
   if(ground)grace=.11f;else Dec(ref grace,dt);
   if(stun<=0){
    if(move!=0&&slide<=0&&dash<=0&&hit<=0)dir=move;
    if(block&&cool<=0&&slide<=0){parry=weapon==6?.32f:.24f;cool=.56f;Play(Cue.Punch,.32f);}
    if(boost&&flow>=30&&dash==0&&!InGate(x)){flow-=30;dash=.18f;vy=0;slide=0;Play(Cue.Rush);Note("PHASE");}
    if(low&&!ground&&!dive&&dash==0&&grace<=0){dive=true;vy=-15;Play(Cue.Rush,.52f);}
    if(low&&ground&&slide<=0&&buffer<=0&&dash<=0){slide=.72f;slideHit=false;Play(Cue.Slide);}
    if(buffer>0&&grace>0&&!InGate(x)&&dash<=0){
     if(slide>0){slide=0;launch=.32f;Note("SLIDE LAUNCH");Play(Cue.Rush,.38f);}
     vy=10.1f;ground=false;buffer=grace=0;Play(Cue.Jump);Burst(x,y,6,gold);
    }
    if(attack&&hit<.09f&&slide<=0){
     airKick=!ground;attackBuffer=0;combo=chain>0?combo%3+1:1;hit=.34f;chain=.7f;struck=false;Play(airKick||combo==3?Cue.Kick:weapon==5?Cue.Baton:Cue.Punch);
     foreach(var g in foes)if(g.hp>0&&Abs(g.x-x)<Reach+.12f){dir=g.x>x?1:-1;break;}
    }
    v=MoveTowards(v,move*Speed,dt*(ground?40:21));
    if(InGate(x)&&ground&&(slide>0||dash>0))slide=Max(slide,.16f);
    if(slide>0)v=dir*Speed;
    if(launch>0)v=dir*(Speed+launch*6);
    if(dash>0)v=dir*15;
   }else v=MoveTowards(v,0,dt*13);
   float nx=Clamp(x+v*dt,-3,End);
   foreach(var a in crates)if(Abs(nx-a)<1.38f&&(a-x)*dir>0&&Abs(v)>1&&ground&&slide==0){Traverse(a+dir*1.43f,Floor(a),false);break;}
   foreach(var a in gates)if(Abs(nx-a)<.95f&&slide<=0&&(dash<=0||!ground)){
    nx=a+Sign(x-a)*.96f;v=0;Note("S   /   SLIDE");
   }
   if(mantle==0){
    float f=Floor(nx);
    if(f>y+.04f){
     if(!ground&&y>f-1.55f&&vy<2&&move==dir)Traverse(nx+dir*.88f,f,true);
     else{nx=x;v=0;}
    }
    x=nx;f=Floor(x);
    if(ground&&f<y-.04f)ground=false;
    if(!ground&&mantle==0){
     if(dash<=0)vy-=24*dt;
     y+=vy*dt;
     if(y<=f&&vy<=0){
      if(dive){shock=.26f;shake=.1f;Burst(x,f+.05f,15,Fabric);foreach(var foe in foes)if(foe.hp>0&&Abs(foe.x-x)<2.3f&&Abs(foe.y-f)<.5f)Strike(foe,2,foe.x>x?1:-1);dive=false;Note("DROP STRIKE");}
      y=f;ground=true;land=.21f;Play(Cue.Land,Clamp(-vy*.057f,.27f,.83f));Play(StepSound,.31f);Burst(x,y,7,gold);if(vy< -7&&Abs(v)>5&&x>=furthest)Gain(15,"CLEAN LANDING");vy=0;}
    }
    if(y< -5){death=.36f;streak=0;Play(Cue.Collapse);}
   }
  }
  if(ground||mantle>0)dive=false;
  Specials(dt);
  bool engaged=false;
  int live=0;
  foreach(var g in foes){
   g.recoil*=Exp(-24*dt);
   if(g.hp<=0){g.fall=Min(1,g.fall+dt*2.6f);continue;}
   live++;float diff=x-g.x,dist=Abs(diff);
   if(dist<2.85f&&Abs(g.y-y)<1.54f)engaged=true;
   Dec(ref g.stun,dt);Dec(ref g.wait,dt);Dec(ref g.flash,dt);
   if(dist<5&&Abs(y-g.y)<2.6f&&g.stun<=0){
    if(g.wind<=0)g.dir=diff>0?1:-1;
    if(g.wind>0){
     Dec(ref g.wind,dt);
     if(g.wind==0){
      g.wait=1.12f-level*.12f;Play(Cue.Punch,.35f,-diff*.14f);
      if(dist<1.86f&&Abs(y-g.y)<1.25f&&slide<=0){
       if(parry>0){Strike(g,weapon==6?4:3,-g.dir);Note("PERFECT COUNTER");Play(Cue.Parry,.67f);}
       else Hurt(g.dir);
      }
     }
    }else if(dist>1.22f){
     float a=GuardStep(g,g.x+g.dir*dt*(2.5f+.25f*level));
     if(Abs(Floor(a)-g.y)<.1f){float oldPhase=g.step;g.step+=Abs(a-g.x)*3.2f;
      if(FloorToInt((g.step+1)/PI)!=FloorToInt((oldPhase+1)/PI))Play(StepSound,.15f,-diff*.17f);g.x=a;}
    }else if(g.wait<=0){g.wind=Wind;Play(Cue.Warning,.28f,diff*-.18f);}
   }else g.wind=0;
   g.walk=MoveTowards(g.walk,dist<5&&dist>1.22f&&g.wind<=0&&g.stun<=0&&Abs(GuardStep(g,g.x+g.dir*.015f)-g.x)>.001f?1:0,dt*7);
   if(g.hp<=0||Abs(y-g.y)>1.7f||mantle>0)continue;
   if(dash>0&&dist<1&&g.flash<=0&&g.stun<=0)Strike(g,2,dir);
   else if(slide>0&&!slideHit&&dist<1.3f){slideHit=true;Strike(g,2,dir);}
   else if(hit>.09f&&hit<(airKick||combo==3?.18f:.255f)&&!struck&&dist<Reach&&diff*dir<.45f){struck=true;Strike(g,!ground||combo==3?2:1,dir);}
  }
  fight=MoveTowards(fight,engaged?1:0,dt*6);
  for(int i=stage+1;i<posts.Length;i++)if(x>=posts[i]&&ground){
   bool clear=true;foreach(var g in foes)if(g.hp>0&&g.home<posts[i])clear=false;
   if(clear){stage=i;life=Min(5,life+1);Note("CHECKPOINT");Play(Cue.Checkpoint,.36f);}
  }
  if(x>=End-.1f&&ground&&!won){
   if(live==0)Finish();
   else Note("CLEAR GUARDS   /   "+live+" LEFT");
  }
  stride=MoveTowards(stride,Clamp01(Abs(v)/Speed),dt*6);
  air=MoveTowards(air,ground||mantle>0?0:1,dt*9);
  lean=MoveTowards(lean,slide>0?1:0,dt*8);
  closeUp=Lerp(closeUp,fight*(1-stride*.74f),1-Exp(-6*dt));
  float prev=phase;phase+=Min(Abs(v)*1.57f,12.6f)*dt;
  if(ground&&slide==0&&FloorToInt((prev+.27f)/PI)!=FloorToInt((phase+.27f)/PI))Play(StepSound,.39f,Sin(phase)*.12f);
  cam=SmoothDamp(cam,x+dir*Lerp(2.25f+stride*1.1f,.64f,closeUp),ref follow,.24f,35,dt);
  camY=SmoothDamp(camY,Max(-.5f,y*.35f+Max(0,Floor(x))*.65f)+1.65f-.39f*closeUp,ref vertical,.28f,15,dt);
 }
}
}
