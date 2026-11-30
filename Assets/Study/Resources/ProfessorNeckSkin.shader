Shader "Study/ProfessorNeckSkin" {
 Properties {
  _MainTex("Cervical skin",2D)="white"{} _BumpMap("Pores and folds",2D)="bump"{}
  _Color("Skin tone",Color)=(1,1,1,1) _BumpScale("Relief",Range(0,2))=.55
  _Glossiness("Smoothness",Range(0,1))=.21
  _HeadMap("Shared head pigmentation",2D)="white"{} _HeadColor("Head tone",Color)=(.8,.8,.8,1)
 }
 SubShader {
  Tags {"RenderType"="Opaque"}
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
  #pragma target 3.0
  #include "UnityStandardUtils.cginc"
  sampler2D _MainTex,_BumpMap,_HeadMap;fixed4 _Color,_HeadColor;half _BumpScale,_Glossiness;float4x4 _HeadWorldToLocal;
  struct Input {float2 uv_MainTex;float3 worldPos;float neckT;};
  void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.neckT=v.color.a;}
  void surf(Input IN,inout SurfaceOutputStandard o){
   float3 p=mul(_HeadWorldToLocal,float4(IN.worldPos,1)).xyz;
   // The stretched throat extends below the head UV domain. Clamp to the
   // jaw pigment so repeating head UVs cannot project scalp/hair onto it.
   float2 headUV=float2(frac(atan2(p.x,p.z+.028)/6.2831853),clamp((p.y/.88+.345)/.8,.008,.34));
   fixed3 skin=tex2D(_MainTex,IN.uv_MainTex).rgb*_Color.rgb;
   fixed3 face=tex2D(_HeadMap,headUV).rgb*_HeadColor.rgb;
   // Share the jaw's pigment over the whole throat; photographic micro-detail
   // is kept as subtle variation rather than a different skin material.
   float shade=dot(skin,float3(.2126,.7152,.0722));
   skin=face*clamp(.80+shade*.55,.84,1.12)+ (skin-shade)*.14;
   float blend=smoothstep(.58,.94,IN.neckT);
   o.Albedo=lerp(skin,face,blend);o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_MainTex*3),_BumpScale*lerp(.65,.45,blend));
   o.Smoothness=lerp(_Glossiness,.20,blend);o.Metallic=0;o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Standard"
}
