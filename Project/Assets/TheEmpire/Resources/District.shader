Shader "TheEmpire/District" {
 Properties {
  _Surfaces("Materials",2D)="gray"{}
  _BaseMap("Noise",2D)="white"{}
  _BaseColor("Color",Color)=(1,1,1,1)
  _Cutoff("Alpha",Range(0,1))=0.5
  [HideInInspector]_Cull("Cull",Float)=0
  [HideInInspector]_ZWrite("Depth",Float)=1
 }
 SubShader {
 Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 TEXTURE2D(_SightMap); SAMPLER(sampler_SightMap);
 TEXTURE2D(_Surfaces); SAMPLER(sampler_Surfaces);
 float _Eye,_Smoke,_Wet;
 float _Explore;
 float _Twilight;
 float4 _CampLamp;
 float3 _LookAt;
 float4 _SkyTint;
 struct Attr {float3 p:POSITION;float3 n:NORMAL;half4 color:COLOR;};
 struct Vary {float4 pos:SV_POSITION;float3 world:TEXCOORD0;half3 n:TEXCOORD1;half4 color:COLOR;float3 localPos:TEXCOORD2;};
 Vary vert(Attr a){Vary o;o.localPos=a.p;o.world=TransformObjectToWorld(a.p);if(a.color.a>.804 && a.color.a<.835){
   float wind=sin(_Time.y*1.7+o.world.x*.65+o.world.z*.58)+.4*sin(_Time.y*3.2+o.world.z*2.7);
   o.world.x+=wind*(.018+.046*_Wet)*(a.color.a<.82?saturate(a.p.y*.19):.44);
  }
  o.pos=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(a.n);o.color=a.color;return o;}

 void Cutaway(Vary i){
  if(_Eye<.5 && _Explore>.5 && i.world.y>.09 && i.color.a>.32 && abs(i.color.a-.878)>.01 && abs(i.color.a-.76)>.012 && abs(i.color.a-.92)>.012){
   float3 offset=i.world-_WorldSpaceCameraPos;
   float3 axis=_LookAt-_WorldSpaceCameraPos;
   float t=dot(axis,offset)/max(.01,dot(axis,axis));
   float width=length(offset-axis*t);
   float limit=1.6+min(4.0,length(axis)*.094);
   float fade=(1-smoothstep(limit*.66,limit,width))*(1-smoothstep(.78,.99,t));
   fade=max(fade,1-smoothstep(1.7,3.8,length(offset)));
   float dither=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715))));
   clip(1.01-fade*1.04-dither);
  }
 }
 ENDHLSL
 Pass {
 Tags {"LightMode"="UniversalForwardOnly"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 half4 frag(Vary i):SV_Target {
 Cutaway(i);
 float3 p=i.world;
 float2 uv=(p.xz+1)/float2(512,640);
 half visible=lerp(1.0,SAMPLE_TEXTURE2D(_SightMap,sampler_SightMap,uv).r,_Explore);
 half3 n=normalize(i.n);
 Light l=GetMainLight(TransformWorldToShadowCoord(p));
 float2 t=p.xz+float2(.42,.85)*p.y;
 half3 tex=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,t*.18).rgb;
 half3 detail=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,t*1.73).rgb;
 float2 uv2=(abs(n.y)>.65?p.xz:(abs(n.x)>.65?p.zy:p.xy));
 half4 surface=SAMPLE_TEXTURE2D(_Surfaces,sampler_Surfaces,uv2*.128);
 half4 macroTex=SAMPLE_TEXTURE2D(_Surfaces,sampler_Surfaces,p.xz*.023+float2(.35,.29));
 half3 view101=normalize(_WorldSpaceCameraPos-p);
 half2 grit=(detail.rg-.5)*.084;
 if(i.color.a>.2 && abs(i.color.a-.92)>.012)n=normalize(n+half3(grit.x,0,grit.y));
 half grain=.64+.46*surface.b+.24*macroTex.b;
 half sheen=0;
 if(abs(i.color.a-.92)<.012){
  float2 cloth=i.localPos.xy+i.localPos.z*float2(.7,.57);
  half weave=SAMPLE_TEXTURE2D(_Surfaces,sampler_Surfaces,cloth*.62).a;
  half fiber=SAMPLE_TEXTURE2D(_Surfaces,sampler_Surfaces,cloth*.21).b;
  grain=.69+.38*weave+.18*fiber;
  grain*=1-.24*saturate((.54-i.localPos.y)*.7)*smoothstep(.42,.77,fiber);
  sheen=.049*saturate(1-dot(n,view101));
 }else if(abs(i.color.a-.878)<.008){
  i.color.rgb=lerp(half3(.21,.26,.17),half3(.58,.51,.29),saturate(macroTex.g*1.6-.28));
  grain=.46+.91*surface.g+.14*detail.r;
  half loam=smoothstep(.55,.73,macroTex.r*.38+surface.g*.62);
  i.color.rgb=lerp(i.color.rgb,half3(.28,.205,.135),loam);
  grain*=1-.29*_Wet;
 }else if(i.color.a<.2){
  float2 flow=p.xz*float2(.17,.31)+float2(.012,-.025)*_Time.y;
  half wave=SAMPLE_TEXTURE2D(_Surfaces,sampler_Surfaces,flow).g;
  grain=.54+.67*wave+.34*tex.g;
  sheen=.11+.4*smoothstep(.64,.9,wave);
 }else if(i.color.a<.32){
  grain=.37+.87*surface.r+.18*macroTex.r+.16*detail.r;
  half puddle=smoothstep(.59,.72,macroTex.g+.16*surface.g);
  sheen=puddle*(.15+.68*_Wet);
  grain*=1-.29*sheen;
 }else if(i.color.a<.46){
  float row=p.y*5.7;
  float seam=min(frac(row),frac((p.x+p.z)*2.25+.5*floor(row)));
  grain*=.72+.35*smoothstep(.02,.085,seam);
 }else if(i.color.a<.58)grain*=.72+.3*smoothstep(.0,.11,frac(p.y*4.2));
 else if(i.color.a<.72)grain*=.65+.37*smoothstep(.0,.13,frac((p.z+.15*p.y)*3.2));
 else if(i.color.a<.8){
  float2 slab=abs(frac(p.xz*.5+.5)-.5);
  grain*=.58+.52*(1-smoothstep(.482,.5,max(slab.x,slab.y)));
  grain*=.82+.31*surface.r;
 }else if(i.color.a<.86){
  grain*=.73+.54*surface.g+.18*macroTex.r;
  n=normalize(n+half3(0,.57,0));
 }
 half3 col=i.color.rgb*grain*(half3(.46,.51,.58)+n.y*.12+max(0,dot(n,l.direction))*l.color*l.shadowAttenuation);
 if(abs(i.color.a-.92)<.012){half rim=1-saturate(dot(n,normalize(_WorldSpaceCameraPos-p)));col+=half3(.082,.083,.073)*rim*rim+.055*i.color.rgb;}
 float3 viewDir=normalize(_WorldSpaceCameraPos-p);
 half fres=pow(1-saturate(dot(viewDir,n)),3);
 col+=sheen*(.19+.65*fres)*_SkyTint.rgb+sheen*pow(saturate(dot(reflect(-l.direction,n),viewDir)),30)*l.shadowAttenuation*.59;
 col*=lerp(half3(1,1,1),half3(.61,.71,.88),_Twilight);
 float3 lampDelta=_CampLamp.xyz-p;
 float lampR2=dot(lampDelta,lampDelta);
 half lamp=saturate(1-lampR2/46)*_CampLamp.w/(1+lampR2*.3);
 col+=half3(1,.57,.23)*lamp*(i.color.rgb*1.52+.09+1.6*saturate(1-lampR2*24));
 float haze=saturate((distance(p,_WorldSpaceCameraPos)-10)/(108-66*_Smoke-29*_Wet));
 col=lerp(col,_SkyTint.rgb,haze*haze);
 half mist=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,p.xz*.011+_Time.y*.0009).b;
 half3 fogTint=lerp(half3(.084,.12,.143),_SkyTint.rgb,haze*haze)*(.81+.3*mist);
 col=lerp(fogTint,lerp(dot(col,half3(.25,.62,.13))*half3(.75,.91,1),col,visible),visible);
 if(_Wet>.01){
  float2 rain=i.pos.xy/_ScreenParams.y;
  rain.x+=rain.y*.13;
  float x=floor(rain.x*290);
  float seed=frac(sin(x*91.41)*4127.3);
  float slide=frac(rain.y*2.7+_Time.y*(1.9+seed*3)+seed*13);
  float streak=(1-smoothstep(.0,.08,slide))*(1-smoothstep(.0,.2,abs(frac(rain.x*290)-.5)));
  col+=streak*.18*visible;
 }
 half3 film=col*(1.12-.13*col);
 return half4(lerp(col,film,.56),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 Pass {
  Tags {"LightMode"="DepthOnly"}
  ZWrite On
  ColorMask 0
  Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment depthFrag
  half4 depthFrag(Vary i):SV_Target { Cutaway(i);return 0; }
  ENDHLSL
 }
 }
}
