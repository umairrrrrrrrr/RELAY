using UnityEngine;
using static UnityEngine.Mathf;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 // Bake a small alpha atlas once. All rings share it and only vary by tint and fill.
 Texture2D gauges;
 void Dial(float x0,float y0,float diameter,float amount,C color,bool disk=false){
  if(Event.current.type!=EventType.Repaint||amount<=0)return;
  const int n=96,cols=8;
  if(!gauges){
   gauges=new Texture2D(n*cols,n*cols,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp};
   var px=new Color32[n*n*cols*cols];
   for(int j=0;j<n;j++)for(int i=0;i<n;i++){
    float u=i+.5f-48,v=j+.5f-48,r=Sqrt(u*u+v*v);
    float rim=Clamp01(46.5f-r),edge=rim*Clamp01(r-41.8f);
    int cut=FloorToInt(Repeat(Atan2(u,v)/(2*PI),1)*63);
    for(int s=0;s<64;s++)px[(s/8*n+j)*n*cols+s%8*n+i]=new Color32(255,255,255,(byte)(255*(s==0?rim:s>cut?edge:0)));
   }
   gauges.SetPixels32(px);gauges.Apply(false,true);
  }
  int slot=disk?0:CeilToInt(Clamp01(amount)*63);
  GUI.color=color;
  GUI.DrawTextureWithTexCoords(Area(x0-diameter*.5f,y0-diameter*.5f,diameter,diameter),gauges,new Rect(slot%8*.125f,slot/8*.125f,.125f,.125f));
  GUI.color=C.white;
 }
 void EmblemIcon(float a,float b,float d,string symbol,float fill,C tint,bool locked=false){
  Dial(a,b,d+5,1,Hex(0x080c18,.93f),true);
  Dial(a,b,d,1,Hex(0x435064));
  if(!locked)Dial(a,b,d,fill,tint);
  float size=d*.49f;
  Icon(symbol,a-size*.5f,b-size*.5f,size,locked?mutedText:fill>=.99f?tint:paper);
  if(locked){
   Dial(a+.31f*d,b+.31f*d,d*.35f,1,inkUI,true);
   Icon("lock",a+.19f*d,b+.19f*d,d*.24f,mutedText);
  }
 }
 void AbilityKey(float cx,string key,float w=26){
  Plate(cx-w*.5f-3,689,w+6,23,Hex(0x080c18,.89f));
  Box(cx-w*.5f,690,w,1.6f,Accent);
  Text(cx,701,key,16,paper,1);
 }
 void Abilities(){
  Plate(432,649,416,21,Hex(0x080e1b,.83f));
  Box(449,658,381,2,Accent);
  for(int i=0;i<4;i++){
   bool active=i==1?barrier>0:i==3&&drive>0;
   float total=i==1?12-tiers[i]:recharge[i];
   float f=i==2?(stepped?0:1):1-cds[i]/total;
   if(active)f=i==1?barrier/(1+tiers[1]):drive/(2+tiers[3]);
   EmblemIcon(640+(i<2?i-2:i-1)*71,660,56,symbols[i],f,active?gold:Accent,tiers[i]==0);
  }
  bool ready=chargeMeter>=100;
  if(boostTimer>0)Dial(640,657,83,boostTimer/(2.6f+Master*.47f),gold);
  if(ready)Dial(640,657,83+Sin(clock*5)*3,1,Hex(0xffc261,.34f));
  EmblemIcon(640,657,72,runner==0?"flame":runner==1?"shield":"bolt",chargeMeter*.01f,ready?gold:Accent);
  AbilityKey(498,"Q");AbilityKey(569,"E");AbilityKey(640,"X");
  AbilityKey(711,"2× SPACE",72);AbilityKey(782,"F");
 }
 void HUD(){
  int alive=0;float first=End;
  foreach(var g in foes)if(g.hp>0){alive++;first=Min(first,g.x);}
  C back=Hex(0x090d19,.88f);
  Atmosphere(false);Box(43,27,41,2,Accent);
  Icon("heart",46,39,18,life<=2?red:paper);
  Text(76,47,names[runner].ToUpperInvariant(),21,paper);
  if(kit>8)Icon(kit==9?"bolt":kit==10?"footprints":"shield",176,37,19,kit==11?(savedByKit?mutedText:gold):Accent);
  Icon("zap",248,37,17,ice);Text(291,46,"×"+FloorToInt(flow/30),16,ice,2);
  for(int i=0;i<5;i++)Plate(47+i*50,65,48,12,i<life?(life<=2?red:paper):Hex(0x542e3c));
  Box(47,83,246,5,Hex(0x273245));Box(47,83,2.46f*flow,5,ice);for(int t=1;t<=3;t++)Box(47+t*73.8f,83,2,5,inkUI);

  Text(370,44,"0"+(level+1)+"    /    "+route.name.ToUpperInvariant(),20,paper);
  Text(910,44,arena?"WAVE   "+round+" / 5":practice?"PRACTICE   "+(practiceMeters+(int)x)+" M":CeilToInt(Max(0,End-x))+" M",17,Accent,2);
  if(arena){for(int i=0;i<5;i++)Box(371+i*108,65,104,4,i<round?Accent:mutedText);}else{Box(371,65,538,4,Hex(0x495166));Box(371,65,538*Clamp01(x/End),4,Accent);
  for(int i=1;i<posts.Length;i++)Box(370+538*posts[i]/End,62,3,10,i<=stage?Accent:mutedText);
  float marker=371+538*Clamp01(x/End);
  Dial(marker,67,16+2*Sin(clock*4),1,Accent);Dial(marker,67,8,1,paper,true);}

  Text(979,46,elapsed.ToString("0.00")+" s",23,paper);
  Text(1174,46,score.ToString("D5"),21,gold,2);
  Icon("swords",980,69,17,mutedText);Text(1006,78,alive.ToString(),15,paper);
  if(arena){Text(1173,78,counters+" COUNTERS",15,Accent,2);}else{Icon("diamond",1045,69,17,gold);Text(1070,78,CountTokens()+"/"+collected.Length,15,paper);
  Icon("award",1119,69,17,Accent);Text(1143,78,CleanCount+"/"+Stations.Length,15,paper);}
  Dial(1229,48,52,1,back,true);Icon("pause",1218,37,22,paper);
  if(Tap(1201,19,59,59))PauseRun();
  bool boss=BossWave&&x>Fork+27&&Chief.hp>0;if(!boss)FightReadout();
  if(boss){
   Plate(450,93,380,50,back);
   Text(481,113,calls[level]+(Enraged?"   II":"   I"),19,Sigil);
   if(Chief.wind>0)Box(482,138,316*Clamp01(1-Chief.wind/Tell),2,gold);
   Text(798,113,Chief.hp+" / "+Chief.maxHP,15,paper,2);
   Box(482,128,316,6,panel);Box(482,128,316f*Chief.hp/Chief.maxHP,6,Sigil);Box(639,127,2,8,inkUI);
  }
  bool locked=!arena&&!practice&&alive>0&&x>=End-4;
  bool warning=boss&&Chief.wind>0;
  string alert=warning?(level==0?"CHARGE":level==1?"HIGH BEAM":level==2?"GROUND SLAM":"ICE SPIKES"):
    locked?"LIFT LOCKED   ·   "+alive+(alive==1?" GUARD":" GUARDS"):
    first<x-3&&!arena&&!practice?"GUARD BEHIND":notice>0?message:"";
  if((locked||warning||!hideHints)&&alert!=""&&!alert.Contains("   /   ")&&started){
   float ty=boss?164:148;
   Plate(520,ty-15,240,30,back);Text(640,ty,alert,16,boss?Sigil:Accent,1);
  }
  Abilities();
 }
}
}
