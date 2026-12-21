var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){if(!b)throw new System.Exception(k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");var boss=Prop("Chief");
 var bt=boss.GetType();
 float bx=(float)bt.GetField("x").GetValue(boss),h=(float)bt.GetField("y").GetValue(boss);
 void Cast(bool defend){
 S("x",bx-1);S("y",h);S("safe",0f);S("life",5);S("stun",0f);S("attackDir",-1);S("lockX",bx-1);S("slide",0f);S("parry",0f);
 if(defend){if(l==0)S("parry",.15f);if(l==1)S("slide",.3f);if(l==2)S("y",h+1.8f);if(l==3)S("x",bx-3);}
 bt.GetField("wind").SetValue(boss,.001f);Call("Duel",boss,.01f);
 Check((int)G("life")==(defend?5:4),"boss "+l+" defend "+defend);
 }
 Cast(false);Cast(true);
}
for(int i=0;i<3;i++){
 S("runner",i);Call("ResetRun");S("chargeMeter",100f);S("x",(float)Prop("Fork")+36);S("y",(float)Prop("BaseY"));Call("Signature");Check((float)G("chargeMeter")==0,"power "+i);
 Check(i==2?(float)G("wave")>0:(float)G("boostTimer")>0,"fx");
}
S("level",0);S("practice",true);int original=(int)G("credits");
for(int i=0;i<9;i++){
 Call("ResetRun");S("x",(float)Prop("End"));S("y",(float)Prop("BaseY"));Call("Tick",.008f,1,false,false,false,false);
 Check((int)G("level")==((i+1)%4)&&!(bool)G("won"),"practice");
}
Check(original==(int)G("credits"),"practice payment");
S("practice",false);S("dailyKills",0);S("dailyParries",0);
for(int i=0;i<15;i++){Call("Mission",true);Call("Mission",false);}
Check((int)G("credits")==original+100,"dailies");
return "Boss hit and defense x4, powers x3, practice x9, two daily payouts OK";
}finally{UnityEngine.Object.DestroyImmediate(go);}
