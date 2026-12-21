var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){if(!b)throw new System.Exception(k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);

S("credits",1000);S("owned",273);S("weapon",5);S("level",0);Call("ResetRun");
foreach(int i in new[]{9,10,11}){
 S("selected",i);Call("Equip");int c=(int)G("credits");Call("Equip");Check((int)G("credits")==c&&(int)G("weapon")==5&&(int)G("kit")==i,"purchase"+i);
 if(i==9){Call("Gain",40,"test");Check((float)G("chargeMeter")==22.5f,"cell");}
 if(i==10){Call("ResetRun");Call("Traverse",8f,0f,false);Check((float)G("flow")>57,"boots");}
 if(i==11){Call("ResetRun");S("life",1);Call("Hurt",1);Check((int)G("life")==1&&(bool)G("savedByKit"),"survive");S("safe",0f);Call("Hurt",1);Check((float)G("death")>0,"once");}
}
Check((int)G("credits")==380,"costs");
S("selected",8);Call("Equip");Check((int)G("kit")==8,"unequip");
return "3 modules: purchase, perks, one-use shield, unequip and weapon continuity passed";
}finally{UnityEngine.Object.DestroyImmediate(go);}
