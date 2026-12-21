var r=UnityEngine.Object.FindAnyObjectByType<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);

var render=(System.Action)System.Delegate.CreateDelegate(typeof(System.Action),r,ty.GetMethod("Paint",flags));var output=new System.Text.StringBuilder();
try{for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");S("page",System.Enum.ToObject(ty.GetField("page",flags).FieldType,2));float a=new float[]{111,137,161,186}[l];S("x",a-1);S("cam",a);S("y",1f);S("camY",2.65f);S("fight",1f);
 for(int i=0;i<15;i++)render();
 var t=new System.Diagnostics.Stopwatch();long mem=System.GC.GetAllocatedBytesForCurrentThread();t.Start();for(int i=0;i<120;i++)render();t.Stop();long bytes=System.GC.GetAllocatedBytesForCurrentThread()-mem;
 output.AppendLine(l+" "+(t.Elapsed.TotalMilliseconds/120).ToString("F3")+" ms "+bytes/120+" B "+((System.Collections.IList)G("verts")).Count+" vertices");
}return output.ToString();}
finally{S("page",System.Enum.ToObject(ty.GetField("page",flags).FieldType,0));Call("LoadProfile");Call("ResetRun");render();}
