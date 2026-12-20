Shader "Relay/RunnerSkin" {
 Properties {
  _MainTex("Albedo",2D)="white"{}
  _Sky("Ambient",Color)=(1,1,1,1)
  _Signal("Signal",Color)=(1,1,1,1)
  _Cut("Cutout",Float)=0
  _Flash("Impact",Float)=0
  _Cloth("Cloth",Float)=0
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+18" "RenderType"="TransparentCutout"}
  Pass {
   Cull Off ZTest LEqual ZWrite On
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   float4 _Sky,_Signal;float _Cut,_Flash,_Cloth;
   CBUFFER_END
   struct Data {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float2 uv:TEXCOORD1;};
   Data vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
    Data o;o.pos=TransformObjectToHClip(p);o.normal=TransformObjectToWorldNormal(n);o.uv=uv;return o;
   }
   half4 frag(Data v):SV_Target{
    float4 a=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,v.uv);
    clip(a.a-_Cut);
    float3 n=normalize(v.normal);
    float key=saturate(dot(n,normalize(float3(.45,.72,-.65))));
    float back=saturate(dot(n,normalize(float3(-.78,.51,.35))));
    float rim=pow(saturate(1-abs(n.z)),3);
    float grey=1-saturate((max(a.r,max(a.g,a.b))-min(a.r,min(a.g,a.b)))*6);
    a.rgb=lerp(a.rgb,a.rgb*(.19+.42*_Signal.rgb),_Cloth*grey*smoothstep(.14,.47,a.g));
    float3 lit=a.rgb*(float3(.36,.4,.49)+1.09*key+.25*saturate(n.y));
    lit+=_Sky.rgb*(rim*.36+back*back*.29)+float3(.059,.085,.14)*pow(saturate(dot(n,float3(.31,.51,-.80))),22);
    lit=lerp(lit,float3(1,.29,.17),_Flash);
    return half4(lit,1);
   }
   ENDHLSL
  }
 }
}
