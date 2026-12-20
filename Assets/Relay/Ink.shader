Shader "Relay/Ink" {
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent"}
  Pass {
   Cull Off ZWrite On ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
   struct V {float4 pos:SV_POSITION; half4 color:COLOR; float3 n:TEXCOORD0;};
   float4 _Edge;
   V vert(float3 p:POSITION,half4 c:COLOR,float3 normal:NORMAL){
     V v; v.pos=TransformObjectToHClip(p); v.color=c;v.n=normal;return v;
   }
   half4 frag(V i):SV_Target{
    half4 col=i.color;
    if(dot(i.n,i.n)>.05){
     float3 n=normalize(i.n);
     float edge=pow(1-saturate(-n.z),2.8);
     float key=saturate(dot(n,float3(.56,.72,-.4)));
     float back=saturate(dot(n,float3(-.67,.63,.39)));
     float shine=pow(saturate(dot(n,float3(.39,.54,-.745))),24);
     float metal=step(.31,col.a);
     float3 lit=col.rgb*(.44+.78*key+.28*max(0,n.y))+
        float3(.63,.75,1)*(shine*(.07+.16*metal)+.19*back)+
        _Edge.rgb*(.65*back*back+.43*edge)*(.5+.5*n.y);
     col.rgb=lerp(lit,col.rgb*1.12+.045,step(.8,col.a));
     col.a=1;
    }
    #ifndef UNITY_COLORSPACE_GAMMA
     col.rgb=SRGBToLinear(col.rgb);
    #endif
    return col;
   }
   ENDHLSL
  }
 }
}
