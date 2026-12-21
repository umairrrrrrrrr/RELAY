var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){if(!b)throw new System.Exception(k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);

S("arena",true);S("page",System.Enum.ToObject(fields["page"].FieldType,2));S("weapon",4);
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");S("started",true);
 for(int n=0;n<17000&&!(bool)G("won");n++){
  S("elapsed",n/120f);float x=(float)G("x"),dist=100f;int mv=0;bool parry=false;
  foreach(var g in (System.Array)G("foes")){
   var gt=g.GetType();if((int)gt.GetField("hp").GetValue(g)<=0)continue;
   float d=(float)gt.GetField("x").GetValue(g)-x;float wind=(float)gt.GetField("wind").GetValue(g);
   if(wind>0&&wind<.13f)parry=true;
   if(System.Math.Abs(d)<dist){dist=System.Math.Abs(d);mv=dist>1.2f?System.Math.Sign(d):0;}
  }
  Call("Tick",1f/120,mv,false,n%33==0&&dist<1.72f,parry,false);
 }
 trace.AppendLine(l+" win="+G("won")+" KO="+G("knockout")+" wave="+G("round")+" life="+G("life")+" cr="+G("earned")+" time="+G("elapsed"));
}
return trace.ToString();}finally{UnityEngine.Object.DestroyImmediate(go);}
