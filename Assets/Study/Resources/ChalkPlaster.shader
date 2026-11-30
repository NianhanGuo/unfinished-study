Shader "Study/ChalkPlaster" {
 Properties {
  _Color("Warm plaster",Color)=(.78,.76,.70,1)
  _BumpMap("Carving and pores",2D)="bump"{}
  _BumpScale("Normal strength",Range(0,2))=.62
  _OcclusionMap("Recess occlusion",2D)="white"{}
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 250
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows
  #pragma target 3.0
  #include "UnityStandardUtils.cginc"
  sampler2D _BumpMap,_OcclusionMap;fixed4 _Color;half _BumpScale;
  struct Input {float2 uv_BumpMap;float3 worldPos;};
  float hash(float3 p){p=frac(p*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
  float grain(float3 p){float3 i=floor(p),f=frac(p);f=f*f*(3-2*f);
   return lerp(lerp(lerp(hash(i),hash(i+float3(1,0,0)),f.x),lerp(hash(i+float3(0,1,0)),hash(i+float3(1,1,0)),f.x),f.y),lerp(lerp(hash(i+float3(0,0,1)),hash(i+float3(1,0,1)),f.x),lerp(hash(i+float3(0,1,1)),hash(i+1),f.x),f.y),f.z);
  }
  void surf(Input IN,inout SurfaceOutputStandard o){
   float g=grain(IN.worldPos*280),cloud=grain(IN.worldPos*9);
   o.Albedo=_Color.rgb*(.96+.035*cloud+.025*g)*lerp(.78,1,tex2D(_OcclusionMap,IN.uv_BumpMap).r);
   o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_BumpMap),_BumpScale);
   o.Normal.xy+=(float2(g,grain(IN.worldPos*280+16.7))-.5)*.08;o.Normal=normalize(o.Normal);
   o.Metallic=0;o.Smoothness=.025+.035*g;
   o.Occlusion=lerp(1,tex2D(_OcclusionMap,IN.uv_BumpMap).r,.65);o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Standard"
}
