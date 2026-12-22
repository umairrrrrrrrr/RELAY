var go=new UnityEngine.GameObject("RELAY technique checks");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
void Check(bool b,string msg){if(!b)throw new System.Exception(msg);}
int count=0;
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");S("page",System.Enum.ToObject(G("page").GetType(),2));
 float a=((float[])Prop("crates"))[0];float h=(float)ty.GetMethod("Floor",flags).Invoke(r,new object[]{a});
 S("springInput",true);S("x",a);S("y",h+.91f);S("buffer",.16f);Call("Tick",.008f,1,false,false,false,false);
 Check(!(bool)G("ground")&&(float)G("vy")>11&& (float)G("springTime")>0,"spring "+l);
 Call("ResetRun");S("springInput",true);S("x",a-1.37f);S("y",h);S("v",7.6f);
 for(int j=0;j<33;j++)Call("Tick",1f/120,1,false,false,false,false);
 Check((float)G("springTime")>0&&(float)G("vy")>7,"rebound "+l);
 Call("ResetRun");S("pending",3);S("flow",5f);Call("BeginAttack");Check((float)G("hit")==0&& (float)G("flow")==5f,"cost");
 Call("ResetRun");Call("Tick",.008f,1,false,false,false,true);Check((float)G("wake")>0,"wake");
 foreach(int w in new[]{4,5,6,7})for(int move=1;move<=3;move++){
  Call("ResetRun");S("weapon",w);S("flow",50f);S("pending",move);S("started",true);
  var g=((System.Array)G("foes")).GetValue(0);var gt=g.GetType();
  object Read(string k)=>gt.GetField(k).GetValue(g);void Set(string k,object v)=>gt.GetField(k).SetValue(g,v);
  float home=(float)Read("x");Set("hp",8);Set("wait",3f);Set("braced",move==2);
  S("x",home-1.2f);S("y",(float)Read("y"));S("v",0f);
  for(int f=0;f<23;f++)Call("Tick",1f/120,0,false,f==0,false,false);
  Check((int)Read("hp")== (move==3?5:6)&& (int)G("nextDrop")>0,"move "+move+" weapon "+w+" district "+l+" hp="+Read("hp"));
  if(move==2)Check(!(bool)Read("braced"),"push");
  Set("hp",1);Call("Strike",g,2,1);Check((int)Read("fallSide")==1,"direction");Call("FallStep",g,.65f);
  Check((float)Read("fall")>.6f&&(float)Read("fall")<1,"settle");Call("FallStep",g,.65f);Check((float)Read("fall")==1,"finish");
  count++;
 }
}
return count+" technique, impact and fall cases, 8 launches, 4 wake and cost checks passed";
}finally{UnityEngine.Object.DestroyImmediate(go);}
