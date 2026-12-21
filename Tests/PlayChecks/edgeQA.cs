var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){if(!b)throw new System.Exception(k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);

void Advance(int mv,int times,bool low=false){for(int i=0;i<times;i++)Call("Tick",1f/120,mv,low&&i==0,false,false,false);}
S("level",0);
void Setup(){
 Call("ResetRun");S("x",21.98f);S("v",6f);S("y",-1f);S("ground",false);S("vy",-3f);Advance(1,1);Check((bool)G("hanging"),"grab");
 Advance(0,145);Check((bool)G("hanging")&&System.Math.Abs((float)G("y")+1.18f)<.06f,"held");
}
Setup();Advance(1,73);Check((bool)G("ground")&&(float)G("x")>22,"pull up");
Setup();Advance(0,1,true);Check(!(bool)G("hanging")&&(float)G("vy")<0,"drop");
Setup();S("buffer",.16f);Advance(-1,1);Check(!(bool)G("hanging")&&(float)G("vy")>9&&(float)G("v")<0,"kick");
Call("ResetRun");S("x",18.7f);Advance(0,1,true);Advance(0,70);Check((bool)G("hanging"),"lower");S("buffer",.16f);Advance(0,80);Check((bool)G("ground"),"recover");
return "grab, hold, pull up, drop, wall kick and edge lowering OK";
}finally{UnityEngine.Object.DestroyImmediate(go);}
