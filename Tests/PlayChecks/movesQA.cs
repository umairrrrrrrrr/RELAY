var go=new UnityEngine.GameObject("RELAY technique checks");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
void Check(bool b,string msg){if(!b)throw new System.Exception(msg);}
int count=0;
void Step(bool attack=false,bool block=false)=>Call("Tick",1f/120,0,false,attack,block,false);
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");S("page",System.Enum.ToObject(G("page").GetType(),2));
 Step(false,true);Check((float)G("parry")>0&& (float)G("hit")==0,"defend");
 foreach(bool kicks in new[]{false,true}){
  Call("ResetRun");S("ground",false);S("kickRequested",kicks);Call("BeginAttack");
  Check((bool)G("airKick")==kicks&&(bool)G("kicking")==kicks,"air action");
  for(int w=4;w<=7;w++){
   Call("ResetRun");S("weapon",w);S("started",true);
   var g=((System.Array)G("foes")).GetValue(0);var gt=g.GetType();
   object Read(string k)=>gt.GetField(k).GetValue(g);void Set(string k,object v)=>gt.GetField(k).SetValue(g,v);
   float home=(float)Read("x");Set("hp",8);Set("wait",3f);Set("braced",kicks);
   S("x",home-1.2f);S("y",(float)Read("y"));S("v",0f);
   int hits=kicks?2:3;
   for(int i=1;i<=hits;i++){
    Set("x",home);Set("recoil",0f);
    S("kickRequested",kicks);Step(true);
    Check((bool)G("kicking")==kicks&&(int)G("technique")== (i<hits?0:kicks?2:1),"sequence");
    for(int f=1;f<24;f++)Step();
    Check((int)Read("hp")==8-(kicks?2*i:i==3?4:i),"damage "+i+" "+kicks+" "+w+" "+l);
    if(i==hits)break;
    for(int f=24;f<40;f++)Step();
   }
   Check((int)G("nextDrop")>0&&!(bool)Read("braced"),"impact");
   Set("hp",1);Call("Strike",g,2,1);Check((int)Read("fallSide")==1,"direction");Call("FallStep",g,.65f);
   Check((float)Read("fall")>.6f&&(float)Read("fall")<1,"settle");Call("FallStep",g,.65f);Check((float)Read("fall")==1,"finish");
   count++;
  }
 }
 Call("ResetRun");Call("BeginAttack");S("kickRequested",true);Call("BeginAttack");
 Check((int)G("technique")==0&&(bool)G("kicking"),"J to K");
 Call("BeginAttack");Check(!(bool)G("kicking")&&(int)G("combo")==1,"K to J");
}
return count+" attack chains, 8 air attacks, 8 key changes and 4 defense checks passed";
}finally{UnityEngine.Object.DestroyImmediate(go);}
