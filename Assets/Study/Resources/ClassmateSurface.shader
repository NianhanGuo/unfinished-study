Shader "Study/ClassmateSurface" {
 Properties {
  _Color("Pigment",Color)=(.5,.5,.5,1)
  _MainTex("Worn textile",2D)="white"{}
  _BumpMap("Surface relief",2D)="bump"{}
  _BumpScale("Relief strength",Range(0,2))=.5
  _DetailScale("Weave scale",Float)=12
  _Glossiness("Smoothness",Range(0,1))=.16
  _UseTint("Anatomical skin tint",Float)=0
  _FabricTint("Fabric wear",Float)=0
  _Wound("Injury",Range(0,1))=0
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 250
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
  #pragma target 3.0
  #include "UnityStandardUtils.cginc"
  sampler2D _MainTex,_BumpMap;fixed4 _Color;half _BumpScale,_DetailScale,_Glossiness,_UseTint,_Wound,_FabricTint;
  struct Input {float2 uv_MainTex;float4 tint;float3 restPosition;};
  void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.tint=v.color;o.restPosition=v.vertex.xyz;}
  float hash21(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
  float noise21(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);}
  void surf(Input IN,inout SurfaceOutputStandard o){
   float2 uv=IN.uv_MainTex;
   float grain=tex2D(_MainTex,uv*3).r;
   o.Albedo=_Color.rgb*lerp(.8+grain*.2,IN.tint.rgb,_UseTint);
   o.Albedo*=lerp(float3(1,1,1),IN.tint.rgb,_FabricTint);
   o.Normal=UnpackScaleNormal(tex2D(_BumpMap,uv*_DetailScale),_BumpScale);
   // Pigment and roughness have different scales. The pre-skinned coordinate
   // keeps stains, lip colour and pores attached to the moving character.
   float3 p=IN.restPosition;float2 face=p.xy;float front=smoothstep(.055,.12,p.z);
   float mottling=noise21(face*98)*.5+noise21(face*241)*.5;
   float nose=exp(-pow(p.x/.017,2)-pow((p.y-1.558)/.025,2))*front;
   float lip=exp(-pow(p.x/.025,4)-pow((p.y-1.515)/.007,2))*front;
   float eye=exp(-pow((abs(p.x)-.033)/.021,2)-pow((p.y-1.579)/.013,2))*front;
   float cheek=exp(-pow((abs(p.x)-.052)/.032,2)-pow((p.y-1.55)/.029,2))*front;
   float freckles=smoothstep(.78,.9,noise21(face*470))*(cheek+nose*.3);
   o.Albedo*=lerp(float3(1,1,1),float3(1.035,.97,.95)*( .94+mottling*.12),_UseTint);
   o.Albedo=lerp(o.Albedo,o.Albedo*float3(1.10,.77,.74),saturate((nose*.28+cheek*.17+lip*.65)*_UseTint));
   o.Albedo*=1-eye*_UseTint*.18-freckles*_UseTint*.18;
   float clothCloud=noise21(p.xy*17+p.z*9)*.65+noise21(p.xy*61)*.35;
   float3 restNormal=normalize(cross(ddx(p),ddy(p)));float3 weights=pow(abs(restNormal),4);weights/=max(.001,weights.x+weights.y+weights.z);
   float woven=tex2D(_MainTex,p.zy*2.8).r*weights.x+tex2D(_MainTex,p.xz*2.8).r*weights.y+tex2D(_MainTex,p.xy*2.8).r*weights.z;
   float cuffs=exp(-pow((abs(p.x)-.36)/.065,2)-pow((p.y-1.04)/.12,2));
   float hem=exp(-pow((p.y-.94)/.045,2));
   float chalk=smoothstep(.68,.85,noise21(p.xy*260))*exp(-pow((p.y-1.02)/.12,2))*smoothstep(.06,.16,p.z);
   o.Albedo*=lerp(1,.80+clothCloud*.33-(cuffs+hem)*.12,_FabricTint);
   o.Albedo*=lerp(1,.54+woven*1.15,_FabricTint);
   o.Albedo=lerp(o.Albedo,float3(.46,.43,.35),chalk*.42*_FabricTint);
   float breakup=.6+.4*noise21(uv*183);
   float trail=exp(-pow((p.x+.025+.007*sin(p.y*41))/.013,2))*smoothstep(1.20,1.38,p.y)*(1-smoothstep(1.41,1.47,p.y))*smoothstep(.06,.14,p.z);
   float injury=saturate(IN.tint.a*_Wound*_UseTint+trail*_Wound*_FabricTint*.7);
   float wet=smoothstep(.18,.59,injury*breakup);
   o.Albedo=lerp(o.Albedo,o.Albedo*float3(.43,.25,.3),injury*.6);
   o.Albedo=lerp(o.Albedo,float3(.12,.009,.006),wet);
   o.Smoothness=saturate(lerp(_Glossiness,_Glossiness+.06*(mottling-.5)+nose*.09+lip*.07,_UseTint));
   o.Smoothness=lerp(o.Smoothness,.10+clothCloud*.065,_FabricTint);o.Smoothness=lerp(o.Smoothness,.42,wet);
   o.Occlusion=1-eye*.12*_UseTint-hem*.07*_FabricTint;o.Metallic=0;o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Standard"
}
