Shader "Relay/RunnerSkin" {
 Properties {
  _MainTex("Albedo",2D)="white"{}
  _Detail("Normal XY and gloss",2D)="gray"{}
  _HasDetail("Surface",Float)=0
  _Face("Skin",Float)=0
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
   TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
   CBUFFER_START(UnityPerMaterial)
   float4 _Sky,_Signal;float _HasDetail,_Face,_Cut,_Flash,_Cloth;
   CBUFFER_END
   struct Data {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float2 uv:TEXCOORD1;float4 tangent:TEXCOORD2;};
   Data vert(float3 p:POSITION,float3 n:NORMAL,float4 t:TANGENT,float2 uv:TEXCOORD0){
    Data o;o.pos=TransformObjectToHClip(p);o.normal=TransformObjectToWorldNormal(n);o.uv=uv;o.tangent=float4(TransformObjectToWorldDir(t.xyz,false),t.w*GetOddNegativeScale());return o;
   }
   half4 frag(Data v):SV_Target{
    float4 a=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,v.uv);
    clip(a.a-_Cut);
    float3 n=normalize(v.normal);
    // Original Rocketbox normal XY and specular intensity packed in RGB.
    float3 surface=SAMPLE_TEXTURE2D(_Detail,sampler_Detail,v.uv).rgb;
    float3 t=v.tangent.xyz-n*dot(v.tangent.xyz,n);
    t*=rsqrt(max(dot(t,t),.00001));
    float2 slope=(surface.rg*2-1)*float2(.84,-.84)*_HasDetail;
    n=normalize(n*sqrt(max(.06,1-dot(slope,slope)))+t*slope.x+cross(n,t)*v.tangent.w*slope.y);
    float3 L=normalize(float3(.54,.74,-.58));
    float facing=dot(n,L);
    float key=saturate((facing+.17*_Face)/(1+.17*_Face));
    float gloss=surface.b*_HasDetail;
    float shine=pow(saturate(dot(n,normalize(L+float3(0,0,-1)))),lerp(16,82,gloss));
    float scatter=saturate(.52-facing)*saturate(.7+facing)*_Face;
    float back=saturate(dot(n,normalize(float3(-.78,.51,.35))));
    float rim=pow(saturate(1-abs(n.z)),3);
    float grey=1-saturate((max(a.r,max(a.g,a.b))-min(a.r,min(a.g,a.b)))*6);
    a.rgb=lerp(a.rgb,a.rgb*(.19+.42*_Signal.rgb),_Cloth*grey*smoothstep(.14,.47,a.g));
    float3 lit=a.rgb*(float3(.30,.34,.425)+float3(1.28,1.19,1.12)*key+.24*saturate(n.y)+.12*_Sky.rgb+scatter*float3(.54,.18,.125));
    lit+=_Sky.rgb*(rim*.185+back*back*.20)+shine*(.017+.46*gloss)+.075*rim*gloss;
    lit=lerp(lit,float3(1,.29,.17),_Flash);
    return half4(lit,1);
   }
   ENDHLSL
  }
 }
}
