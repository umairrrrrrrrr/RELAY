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
   struct V {float4 pos:SV_POSITION; half4 color:COLOR; float3 n:TEXCOORD0; float2 uv:TEXCOORD1;};
   float4 _Edge;
   TEXTURE2D(_Wall); SAMPLER(sampler_Wall);
   TEXTURE2D(_Door); SAMPLER(sampler_Door);
   TEXTURE2D(_Steel); SAMPLER(sampler_Steel);
   TEXTURE2D(_Rust); SAMPLER(sampler_Rust);
   V vert(float3 p:POSITION,half4 c:COLOR,float3 normal:NORMAL){
     V v; v.pos=TransformObjectToHClip(p); v.color=c;v.n=normal;v.uv=p.xy;return v;
   }
   half4 frag(V i):SV_Target{
    half4 col=i.color;
    if(i.n.z>9){
      float2 uv=i.uv;
      half3 albedo;
      if(i.n.z<10.5)albedo=SAMPLE_TEXTURE2D(_Wall,sampler_Wall,uv*.29).rgb;
      else if(i.n.z<11.5)albedo=SAMPLE_TEXTURE2D(_Door,sampler_Door,uv*.62).rgb;
      else if(i.n.z<12.5)albedo=SAMPLE_TEXTURE2D(_Steel,sampler_Steel,uv*.87).rgb;
      else albedo=SAMPLE_TEXTURE2D(_Rust,sampler_Rust,uv*.42).rgb;
      #ifndef UNITY_COLORSPACE_GAMMA
      albedo=LinearToSRGB(albedo);
      #endif
      col.rgb=saturate(col.rgb*(.23+1.38*albedo));
    }else if(dot(i.n,i.n)>.05){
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
