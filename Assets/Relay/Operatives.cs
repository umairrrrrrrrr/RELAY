using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 static readonly int EdgeID=Shader.PropertyToID("_Edge");
 readonly List<P> normals=new(65000);
 // Cross sections sweep along each animated bone. Curves specify distance,
 // fore-aft radius, lateral radius and fore-aft offset within that bone.
 readonly struct Slice {
  public readonly float t,r,w,d;
  public Slice(float t,float r,float w,float d=0){this.t=t;this.r=r;this.w=w;this.d=d;}
 }
 static readonly Slice[] shell={new(0,.001f,.001f),new(.04f,.83f,.83f),new(.15f,1,1),new(.85f,1,1),new(.96f,.86f,.86f),new(1,.001f,.001f)};
 static readonly Slice[] orb={new(0,0,0),new(.07f,.5f,.5f),new(.25f,.87f,.87f),new(.5f,1,1),new(.75f,.87f,.87f),new(.93f,.5f,.5f),new(1,0,0)};
 static readonly Slice[] trunk={
  new(-.19f,0,0),new(-.12f,.122f,.133f,-.014f),new(.018f,.148f,.166f,-.014f),new(.15f,.108f,.139f),
  new(.34f,.109f,.13f),new(.53f,.128f,.16f),new(.68f,.153f,.188f,.01f),
  new(.79f,.142f,.205f,.008f),new(.88f,.116f,.182f),new(.98f,.076f,.087f),new(1,0,0)};
 static readonly Slice[] thigh={new(-.14f,0,0),new(-.045f,.09f,.074f),new(.14f,.109f,.094f),new(.36f,.105f,.082f,.009f),new(.63f,.082f,.074f,.012f),new(.83f,.069f,.057f),new(.99f,.061f,.063f),new(1.09f,0,0)};
 static readonly Slice[] shin={new(-.12f,0,0),new(0,.065f,.063f),new(.24f,.08f,.063f,.013f),new(.39f,.079f,.063f,.012f),new(.68f,.053f,.042f),new(.85f,.045f,.039f),new(1,.042f,.042f),new(1.07f,0,0)};
 static readonly Slice[] arm={new(-.21f,0,0),new(-.115f,.065f,.064f),new(.04f,.088f,.085f),new(.27f,.081f,.069f),new(.46f,.065f,.059f),new(.62f,.066f,.055f),new(.89f,.047f,.047f),new(1,.051f,.044f),new(1.13f,0,0)};
 static readonly Slice[] fore={new(-.14f,0,0),new(0,.049f,.044f),new(.21f,.063f,.055f),new(.38f,.059f,.053f),new(.7f,.043f,.04f),new(1,.034f,.034f),new(1.08f,0,0)};
 static readonly Slice[] face={new(0,.012f,.018f,.059f),new(.07f,.062f,.061f,.046f),new(.26f,.096f,.085f,.018f),new(.43f,.118f,.092f,.004f),new(.64f,.122f,.099f),new(.82f,.107f,.09f,-.006f),new(.95f,.067f,.062f,-.013f),new(1,0,0,-.013f)};
 static readonly Slice[] boot={new(0,0,0),new(.06f,.04f,.045f),new(.24f,.073f,.054f,-.019f),new(.46f,.054f,.052f,-.01f),new(.72f,.034f,.06f,.006f),new(.92f,.03f,.05f,.007f),new(1,0,0)};
 static readonly P[] ring=MakeRing();
 static P[] MakeRing(){
  var result=new P[24];
  for(int i=0;i<24;i++)result[i]=new P(Cos(i*PI/12),Sin(i*PI/12),0);
  return result;
 }
 P origin; float facing,modelScale,bodyCos,bodySin;
 C cloth,armor,trim,light,sole;
 bool bulky;
 P WorldVector(P p)=>new(facing*(p.x*bodyCos-p.y*bodySin),p.x*bodySin+p.y*bodyCos,p.z);
 void Sculpt(P a,P b,Slice[] sections,C color,float width=1,float depth=1,float twist=0,int sides=12){
  P bone=b-a;float length=bone.magnitude;if(length<.0001f)return;
  P axis=bone/length;
  P right=new P(axis.y,-axis.x,0);
  if(right.sqrMagnitude<.0001f)right=P.right;
  right.Normalize();
  P side=P.Cross(right,axis);
  P radial=right*Cos(twist)+side*Sin(twist),lateral=side*Cos(twist)-right*Sin(twist);
  if(!Front)sides=Min(8,sides);
  int step=24/sides;
  for(int i=0;i<sections.Length;i++){
   Slice s=sections[i],lo=sections[Max(i-1,0)],hi=sections[Min(sections.Length-1,i+1)];
   P center=a+bone*s.t+radial*s.d;
   float along=(hi.t-lo.t)*length;
   for(int j=0;j<sides;j++){
    var uv=ring[j*step];
    P point=center+radial*(s.r*width*uv.x)+lateral*(s.w*depth*uv.y);
    P n=radial*(s.w*depth*uv.x)+lateral*(s.r*width*uv.y);
    P tangent=axis*along+radial*((hi.r-lo.r)*width*uv.x+hi.d-lo.d)+lateral*((hi.w-lo.w)*depth*uv.y);
    n=n*along-axis*P.Dot(n,tangent);
    n=n.sqrMagnitude<1e-15f?(i==0?-axis:axis):n.normalized;
    int k=verts.Count;
    verts.Add(origin+WorldVector(point)*modelScale);normals.Add(WorldVector(n));colors.Add(color);
    if(i==0)continue;
    int next=k+(j+1==sides?1-sides:1);
    inds.Add(k-sides);inds.Add(k);inds.Add(next);
    inds.Add(k-sides);inds.Add(next);inds.Add(next-sides);
   }
  }
 }
 void Band(P a,P b,float radius,C c,float depth=0)=>Sculpt(a,b,shell,c,radius,depth==0?radius:depth,0,8);
 void Ball(P p,float x,float y,float z,C c)=>Sculpt(p-P.up*y,p+P.up*y,orb,c,x,z);
 static C Dye(int n,float material=.15f)=>Hex(n,material);
 void Jacket(P root,P neck,float yaw,bool hero){
  float f=bulky?1.22f:hero?1:1.11f;
  P axis=neck-root;
  P forward=new P(axis.y,-axis.x,0).normalized*Cos(yaw)+P.forward*Sin(yaw);
  P outwards=P.Cross(forward,axis.normalized);
  P Torso(float t,float x,float z)=>root+axis*t+forward*x*f+outwards*z*f;
  Sculpt(root,neck,trunk,cloth,f,f,yaw,24);
  Sculpt(Torso(.10f,0,0),Torso(.19f,0,0),shell,sole,.135f*f,.158f*f,yaw);
  Band(Torso(.115f,.128f,0),Torso(.185f,.128f,0),.018f,trim,.049f);
  for(int i=-1;i<=1;i+=2){
   Band(Torso(.08f,-.055f,.151f*i),Torso(.236f,-.055f,.151f*i),.056f,armor,.035f);
   Band(Torso(.172f,-.055f,.152f*i),Torso(.197f,-.055f,.152f*i),.058f,trim,.037f);
   Band(Torso(.55f,.062f,.154f*i),Torso(.84f,.076f,.168f*i),.031f,sole,.016f);
  }
  for(int j=0;j<3;j++){
   float q=.235f+j*.109f;
   Sculpt(Torso(q,.036f,0),Torso(q+.103f,.036f,0),shell,j==1?cloth:armor,.086f*f,.14f*f,yaw);
  }
  Sculpt(Torso(.54f,.048f,0),Torso(.856f,.024f,0),shell,armor,.128f*f,.188f*f,yaw,12);
  for(int i=-1;i<=1;i+=2){
   Band(Torso(.64f,.158f,.035f*i),Torso(.757f,.128f,.138f*i),.022f,trim);
   Band(Torso(.687f,.168f,.035f*i),Torso(.77f,.135f,.12f*i),.009f,light);
   Band(Torso(.68f,-.139f,.117f*i),Torso(.925f,.006f,.127f*i),.034f,sole);
  }
  Band(Torso(.47f,-.134f,0),Torso(.87f,-.137f,0),hero?.057f:.084f,armor,.129f);
  Band(Torso(.59f,-.178f,0),Torso(.77f,-.185f,0),.019f,trim,.107f);
  Band(Torso(.62f,-.193f,0),Torso(.74f,-.198f,0),.009f,light,.038f);
 }
 void Helmet(P neck,P head,bool hero,float yaw){
  Band(neck-P.up*.06f,head,.068f,sole);
  P f=new(Cos(yaw),0,Sin(yaw)),s=new(-Sin(yaw),0,Cos(yaw));
  P H(float x,float y,float z=0)=>head+f*x+P.up*y+s*z;
  float scale=hero?1:1.11f;
  Sculpt(H(0,-.135f),H(0,.136f),face,cloth,scale,scale,yaw,24);
  Sculpt(H(-.008f,.013f),H(-.018f,hero?.151f:.172f),face,armor,scale*1.065f,scale*1.075f,yaw,24);
  Sculpt(H(.01f,-.039f),H(.009f,.049f),shell,sole,.127f*scale,.109f*scale,yaw,24);
  Sculpt(H(.031f,-.005f),H(.028f,.022f),shell,light,.116f*scale,.10f*scale,yaw,24);
  Band(H(.107f,-.116f),H(.126f,-.032f),.031f,armor,.068f);
  for(int j=-1;j<=1;j+=2){
   Band(H(-.027f,0,.087f*j),H(-.027f,0,.125f*j),.046f,trim);
   Band(H(-.027f,0,.123f*j),H(-.027f,0,.128f*j),.032f,sole);
   Band(H(-.027f,0,.126f*j),H(-.027f,0,.131f*j),.014f,light);
   Band(H(-.02f,-.039f,.108f*j),H(.098f,-.111f,.056f*j),.015f,trim);
   for(int i=0;i<3;i++)Band(H(.069f+i*.018f,-.082f,.076f*j),H(.078f+i*.018f,-.051f,.082f*j),.005f,sole);
   Band(H(-.073f,.052f,.081f*j),H(.068f,.066f,.094f*j),.01f,trim);
  }
  if(!hero){
   Band(H(.04f,.058f),H(.165f,.038f),.023f,trim,.115f);
   Band(H(-.096f,.08f),H(-.117f,.2f),.008f,sole);
   Band(H(-.049f,.139f),H(.058f,.128f),.034f,trim,.051f);
  }else{
   Ball(H(-.132f,.083f),.059f,.061f,.056f,sole);
   Band(H(-.096f,.081f),H(-.127f,.093f),.049f,trim);
   for(int j=0;j<3;j++){
    P a=neck+new P(0,j*.024f,0);
    Band(a-P.up*.026f,a+P.up*.022f,.113f-j*.005f,j==1?light*.83f:light,.125f);
   }
  }
 }
 void Leg(P hip,P knee,P ankle,float angle,int side){
  float f=bulky?1.16f:1;
  Sculpt(hip,knee,thigh,cloth,f,f);
  P at=P.Lerp(hip,knee,.48f);
  Band(P.Lerp(hip,knee,.405f),at,.113f*f,sole,.086f*f);
  P offset=new(0,0,-side*.078f*f);
  Band(at+offset,P.Lerp(hip,knee,.205f)+offset,.062f,armor,.036f);
  Band(P.Lerp(hip,knee,.33f)+offset,P.Lerp(hip,knee,.28f)+offset,.067f,trim,.037f);
  Sculpt(knee,ankle,shin,armor,f,f);
  P cap=knee+((knee-hip).normalized+(knee-ankle).normalized).normalized*.038f;
  Ball(knee,.067f*f,.071f,.061f*f,cloth);
  Ball(cap,.07f*f,.081f,.067f*f,trim);
  Band(P.Lerp(knee,ankle,.49f),P.Lerp(knee,ankle,.59f),.077f*f,sole,.063f*f);
  Band(P.Lerp(knee,ankle,.752f),ankle,.06f,sole,.055f);
  Band(P.Lerp(knee,ankle,.78f),P.Lerp(knee,ankle,.81f),.061f,trim,.057f);
  P forward=new(Cos(angle),Sin(angle),0),down=new(Sin(angle),-Cos(angle),0);
  P A(float x,float y)=>ankle+forward*x+down*y;
  Sculpt(A(-.074f,.041f),A(.202f,.041f),boot,sole);
  Band(A(-.057f,.072f),A(.20f,.072f),.024f,trim,.061f);
  Band(A(-.05f,.074f),A(.074f,.074f),.012f,light,.062f);
  for(int i=0;i<3;i++)Band(A(.047f+i*.021f,-.023f+i*.01f),A(.059f+i*.021f,-.02f+i*.01f),.011f,armor,.051f);
 }
 void Arm(P basePoint,P elbow,P wrist,bool hero,int side,float extension,float close){
  float f=hero?1:bulky?1.33f:1.15f;
  Sculpt(basePoint,elbow,arm,cloth,f,f);
  Ball(basePoint,.094f*f,.1f*f,.093f*f,armor);
  P U(float t)=>P.Lerp(basePoint,elbow,t);
  Band(U(.038f),U(.29f),.097f*f,armor,.092f*f);
  Band(U(.23f),U(.275f),.099f*f,trim,.094f*f);
  Band(U(.317f),U(.389f),.081f*f,light,.076f*f);
  Ball(elbow,.057f,.06f,.051f,sole);
  Sculpt(elbow,wrist,fore,cloth,f,f);
  P A(float t)=>P.Lerp(elbow,wrist,t);
  Band(A(.27f),A(.72f),.068f*f,armor,.061f*f);
  Band(A(.71f),A(.85f),.056f*f,sole);
  Band(A(.76f),A(.808f),.058f*f,light);
  P hand=wrist+(wrist-elbow).normalized*.039f;
  Ball(hand,.063f,.065f,.046f,sole);
  for(int i=-1;i<=1;i++){
   P off=new(.008f,i*.025f,-side*.035f);
   Band(hand+off-P.right*.014f,hand+off+P.right*.035f,.015f,hero&&Weapon==7?light:armor);
  }
  if(!hero)return;
  if(Weapon==5&&side==1){
   float carry=Front?-1.23f:Lerp(-1.23f,-2.92f,Max(lean,Max(air,stride*.62f)));
   if(mantle>0)carry=Lerp(carry,-3.52f,Sin(PI*mantle/duration));
   float strikeAngle=Lerp(.14f,1.61f,close);
   float a=carry+DeltaAngle(carry*Rad2Deg,strikeAngle*Rad2Deg)*Deg2Rad*extension+.12f*Sin(clock*3)*stride;
   P axis=new(Cos(a),Sin(a),-.15f);
   Band(hand-axis*.105f,hand+axis*.635f,.036f,trim);
   Band(hand+axis*.122f,hand+axis*.595f,.038f,light);
   Band(hand+axis*.605f,hand+axis*.65f,.045f,sole);
  }
  if(Weapon==6){
   P end=hand+new P(.03f,0,-side*.081f);
   P axis=(elbow-wrist).normalized;
   Band(hand,end,.026f,trim);Band(end-axis*.16f,end+axis*.53f,.044f,armor);
   Band(end+axis*.36f,end+axis*.483f,.046f,light);
  }
 }
}
}
