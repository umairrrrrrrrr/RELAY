using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
namespace Relay {
public partial class NightRun {
 float Fork=>End-44;
 float BaseY=>roofs[roofs.Length-1].h;
 float RailX=>Fork+14+.67f*Sin(clock*(1.25f+.19f*level));
 float RailY=>BaseY+4.45f+.24f*Sin(clock*2+level);
 bool climbInput,onWall;
 float wallMix,railLast;
 int deck,pathTaken,pathBook,pathBonus;

 void ResetFork(){
  deck=0;wallMix=0;climbInput=onWall=false;railLast=RailX;
  burstTime=0;
 }
 void BeforeFork(float dt,int move){
  if(deck==1&&ground){x+=RailX-railLast;y=RailY;}
  railLast=RailX;
  if(!onWall&&climbInput&&!UnderStep&&deck==0&&ground&&move>0&&stun<=0&&slide<=0&&dash<=0&&x>=StepStart(3)-.38f&&x<=Fork+5){
   onWall=true;ground=false;dir=1;grace=buffer=hit=0;
   Fx("wall",.52f);Note("WALL RUN");
  }
  wallMix=MoveTowards(wallMix,onWall?1:0,dt*7);
 }
 void WallStep(float dt,int move){
  v=8;dir=1;x+=v*dt;
  // Approach from any point in the marked zone without snapping the root.
  vy=Min(8.8f,(BaseY+4.68f-y)*8/Max(.2f,Fork+10-x));
  y+=vy*dt;
  if(x>=Fork+10||move<=0||buffer>0){
   onWall=false;vy=move<=0?1:3.8f;buffer=0;Play(Cue.Jump,.4f);Burst(x,y,7,Accent);
  }
 }
 // The wall-run ribs are scenery. Render and collide with the same three ledges.
 const float StepWidth=2.74f;
 float StepCenter(int id)=>Fork+3.14f+(id-3)*2.82f;
 float DeckTop(int id)=>id==1?RailY:BaseY+(id==2?4.48f:id==3?1.12f:id==4?2.18f:3.22f);
 float StepStart(int id)=>StepCenter(id)-StepWidth*.5f;
 const float StepSkin=.2f;
 bool UnderStep=>!arena&&deck==0&&y<BaseY+.1f&&Abs(x-StepCenter(3))<StepWidth*.5f+StepSkin-.001f;
 // Block both faces of a tread until feet clear it. A slide fits the first
 // opening. The next two leave headroom for the street route.
 void StopAtStep(ref float next){
  if(arena||onWall||Abs(x-Fork-6)>5.6f||next==x)return;
  int heading=next>x?1:-1;
  for(int id=3;id<=5;id++){
   float top=DeckTop(id);
   if(y>=top-.035f||y+(slide>0?.81f:1.84f)<=top-.24f)continue;
   float edge=StepCenter(id)-heading*(StepWidth*.5f+StepSkin);
   if((x-edge)*heading>.001f||(next-edge)*heading<=0)continue;
   next=edge;v=0;
  }
 }
 bool AimClimb(int move){
  float a=x-Fork;
  if(move<0||a<-.95f||a>10.32f||arena)return false;
  int next;
  if(deck>=3)next=deck+1;
  else if(a<=5.2f&&y<BaseY+.1f)next=a<=2.65f?3:4;
  else return false;
  // Aim inside the moving deck's full travel range. Keep reverse input free to cancel.
  float goal=next==6?Fork+12.75f:StepCenter(next)+.12f;
  float rise=(next==6?BaseY+4.69f:DeckTop(next))-y;
  if(rise<=0||rise>2.2f||goal<=x)return false;
  // A jump immediately outside the low opening can rejoin the stair route.
  // Beyond the second lip the normal slide launch clears the first spike bed.
  launch=0;aimX=goal;hopOrigin=x;jumpHeading=1;
  flight=flightDuration=Clamp((goal-x)/Speed,.54f,.70f);
  vy=rise/flight+12*flight+.14f;
  return true;
 }
 int DeckAt(float px){
  if(px>Fork+1.7f&&px<Fork+10.3f)
   for(int id=3;id<=5;id++)if(Abs(px-StepCenter(id))<=StepWidth*.5f)return id;
  if(Abs(px-RailX)<3.02f)return 1;
  return px>=Fork+20&&px<=Fork+25?2:0;
 }
 void AfterFork(float oldY){
  if(onWall||death>0)return;
  float a=x-Fork;
  int surface=DeckAt(x);
  float top=DeckTop(surface);
  if(surface!=0&&vy<=0&&oldY>=top-.046f&&y<=top+.002f){
   if(!ground){flight=0;grace=.11f;stepped=false;SettleFeet(-vy);Play(Cue.Land,.5f);Burst(x,top,6,Accent);}
   y=top;ground=true;deck=surface;vy=0;dive=false;
  }else deck=0;
  if(a<0||a>28)return;
  if(y<BaseY+.84f&&(Abs(a-8)<.64f||Abs(a-18)<.64f)&&dash==0&&safe==0){
   Hurt(-dir);Play(Cue.Coil,.43f);
  }
  if(pathTaken==0&&Abs(a-22.5f)<.85f){
   if(deck==2)pathTaken=2;
   else if(y<BaseY+1.55f)pathTaken=1;
   if(pathTaken!=0){
    Gain(85,pathTaken==2?"SKY CACHE":"STREET CACHE");
    Deposit(2);flow=100;Play(Cue.Pickup);Burst(x,y+1,15,gold);
   }
  }
 }
 void CashRoute(){
  pathBonus=0;int mark=pathTaken<<(level*2);
  if(mark!=0&&(pathBook&mark)==0){pathBonus=75;pathBook|=mark;earned+=pathBonus;}
 }
 Guard Chief=>foes[foes.Length-1];
 static readonly string[] calls={"RAM","SIREN","KILN","RIME"};
 static readonly string[] warns={"L  PARRY    /    CHARGE","S  SLIDE    /    BEAM","SPACE  JUMP    /    SLAM","MOVE    /    ICE SPIKES"};
 Color Sigil=>Palette(0xffad48,0xff68ca,0xff5e34,0x80faff);
 float burstTime,lockX,sourceX;
 int attackDir;
 bool Enraged=>Chief.hp*2<=Chief.maxHP;
 float Tell=>.94f-level*.045f-(Enraged?.11f:0);
 void Duel(Guard g,float dt){
  float distance=Abs(x-g.x);
  bool winding=g.wind>0;
  if(winding){
   Dec(ref g.wind,dt);
   if(level==0&&g.wind<.22f){
    // Stop shoulder to shoulder. A jump over the charge still lets Ram run through.
    float ahead=(x-g.x)*g.dir;
    float advance=ahead>=0&&y-g.y<1.45f?Clamp(ahead-1.04f,0,dt*11):dt*11;
    g.x=Clamp(g.x+g.dir*advance,Fork+31,End-.6f);
    distance=Abs(x-g.x);
   }
   if(g.wind==0){
    burstTime=.29f;g.wait=Enraged?1.04f:1.39f;shake=.13f;
    Play(level==1?Cue.Coil:level==3?Cue.Phase:Cue.Kick,.64f);
    bool inArc=(x-g.x)*attackDir>=-.38f;
    bool connects=level==0?Abs(x-g.x)<1.98f&&y-g.y<1.45f:
     level==1?inArc&&distance<7&&slide<=0&&y-g.y<1.47f:
     level==2?distance<4.9f&&y-g.y<.77f:Abs(x-lockX)<1.22f&&y-g.y<2.46f;
    if(connects&&parry>0&&Abs(x-g.x)<2.35f&&Abs(y-g.y)<1.7f){
     g.pressure=0;counters++;Mission(true);Strike(g,4,-g.dir);g.stun=.62f;g.wait=1.42f;Play(Cue.Parry);Note("BOSS COUNTER");
    }else if(connects)TakeHit(x<g.x?-1:1,arena?2:1);
   }
  }else if(g.stun<=0&&distance<9){
   g.dir=x>=g.x?1:-1;
   if(g.wait<=0&&distance<(level==0?3.9f:5.9f)){
    g.wind=Tell;lockX=x;sourceX=g.x;attackDir=g.dir;Play(Cue.Warning,.53f);
   }else if(distance>1.32f&&burstTime<=0){
    float old=g.x;g.x=Clamp(g.x+g.dir*dt*(Enraged?3.5f:2.6f),Fork+31,End-.6f);
    g.step+=Abs(g.x-old)*3.2f;
   }
  }
  g.walk=MoveTowards(g.walk,!winding&&g.stun==0&&distance>1.32f&&distance<9&&burstTime==0?1:0,dt*7);
 }
 void ForkPaint(float L,float R){
  if(R<Fork)return;
  float a=Fork,h=BaseY;
  if(L<a+26){
   for(int i=0;i<16;i++){
    float p=a+2+i*.5f,z=h+i*.288f;
    Rect(p,h,.48f,z-h+2.55f,Hex(0x132032,.65f));
    if(i%5==0){
     Line(new(p,z+1.28f),new(p+.28f,z+1.48f),.054f,Accent);
     Line(new(p+.28f,z+1.48f),new(p,z+1.68f),.054f,Accent);
    }
   }
   for(int id=3;id<=5;id++){
    float lipX=StepStart(id),top=DeckTop(id);
    Rect(lipX,top-.24f,StepWidth,.24f,deep);
    Rect(lipX,top-.065f,StepWidth,.065f,ice);
    for(int k=0;k<3;k++){
     float p=lipX+.08f+k*.19f;
     Line(new(p,top-.21f),new(p+.105f,top-.106f),.035f,Accent);
    }
    Rect(lipX+StepWidth-.35f,top-.17f,.24f,.038f,Accent);
   }
   Rect(StepStart(3)-.5f,h,3.5f,.09f,Accent);
   for(int j=0;j<2;j++){
    float center=j==0?RailX:a+22.5f,z=j==0?RailY:h+4.48f,w=j==0?3:2.5f;
    if(j==0){
     Line(new(center-2,z),new(a+14, h+8.2f),.044f,deep);
     Line(new(center+2,z),new(a+14,h+8.2f),.044f,deep);
     Rect(a+12,h+8.15f,4,.12f,deep);
    }
    Rect(center-w,z-.33f,w*2,.33f,deep);Rect(center-w,z-.08f,w*2,.08f,j==0?ice:gold);
    for(int i=0;i<10;i++)Line(new(center-w+i*.48f,z-.26f),new(center-w+i*.48f+.15f,z-.11f),.05f,Accent);
    float p=a+8+j*10;
    Spikes(p,h,1.28f,.84f,6);
    if(pathTaken==0){
     V c=new(a+22.5f,h+1+j*4.48f+.09f*Sin(4*clock));
     for(int k=0;k<4;k++){
      float t=k*PI*.5f;
      Line(c+new V(Cos(t),Sin(t))*.34f,c+new V(-Sin(t),Cos(t))*.34f,.052f,gold);
     }
     Oval(c,.12f,.12f,Accent);
    }
   }
  }
  if(!BossWave||R<a+28||Chief.hp<=0)return;
  var g=Chief;float b=g.x;
  for(int j=0;j<3;j++)Rect(b-.24f+j*.18f,h+2.68f,.12f,j==1?.21f:.14f,Sigil);
  if(g.wind<=0&&burstTime<=0)return;
  float left=level==0?sourceX:level==1?sourceX:level==2?b-4.9f:lockX-1.22f;
  float width=level==0?4.4f:level==1?7:level==2?9.8f:2.44f;
  if(level<2&&attackDir<0)left-=width;
  float z0=h+(level==1?1.18f:0);
  float f=g.wind>0?1-Clamp01(g.wind/Tell):1;
  Rect(left,z0,width,.055f,Sigil);Rect(left,z0,width,.26f,Hex(0xff584c,.21f));
  Rect(left,z0+.07f,width*f,.055f,gold);
  if(burstTime>0){
   Color tint=Sigil;tint.a=burstTime/.29f;
   if(level==0){
    for(int k=0;k<5;k++){
     float z=h+.41f+k*.21f;
     Line(new(b-attackDir*.26f,z),new(b-attackDir*(1.04f+.16f*k),z-.05f),.055f,tint,0);
    }
    return;
   }
   for(int k=0;k<16;k++){
    float p=left+width*k/16;
    Line(new(p,z0),new(p+.09f,z0+(level==3?2.45f:level==1?.28f:.77f)),width/16,tint,level==1?width/16:0);
   }
  }
 }
}
}
