var r=UnityEngine.Object.FindAnyObjectByType<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
var paint=(System.Action)System.Delegate.CreateDelegate(typeof(System.Action),r,ty.GetMethod("Paint",flags));
var mat=(UnityEngine.Material)G("mat");
if(!mat.shader.isSupported||UnityEditor.ShaderUtil.ShaderHasError(mat.shader))throw new System.Exception("Ink shader error");
foreach(string key in new[]{"_Haze","_Wall","_Door","_Steel","_Rust"})if(!mat.GetTexture(key))throw new System.Exception(key);
int shots=0,peak=0;
try{
 S("page",System.Enum.ToObject(ty.GetField("page",flags).FieldType,2));S("arena",false);S("practice",false);
 for(int l=0;l<4;l++){
  S("level",l);Call("ResetRun");float end=(float)ty.GetProperty("End",flags).GetValue(r);
  for(float p=0;p<=end+1;p+=2){
   float h=(float)ty.GetMethod("Floor",flags).Invoke(r,new object[]{p});
   S("x",p);S("y",System.Math.Max(0,h));S("clock",p*.23f);S("cam",p+2.8f);S("camY",System.Math.Max(0,h)+1.65f);S("closeUp",p%6==0?1f:0f);
   paint();
   var verts=(System.Collections.Generic.List<UnityEngine.Vector3>)G("verts");
   if(verts.Count!=((System.Collections.IList)G("colors")).Count||verts.Count!=((System.Collections.IList)G("normals")).Count)throw new System.Exception("attribute count");
   foreach(var v in verts)if(!float.IsFinite(v.x+v.y+v.z))throw new System.Exception("invalid geometry");
   peak=System.Math.Max(peak,verts.Count);shots++;
  }
 }
 return $"{shots} camera samples, peak {peak} vertices; shader and five textures OK";
}finally{S("page",System.Enum.ToObject(ty.GetField("page",flags).FieldType,0));Call("LoadProfile");Call("ResetRun");paint();}
