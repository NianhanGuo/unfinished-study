Shader "Study/ProfessorAppendage" {
 Properties {
  _Color("Worn wool",Color)=(.18,.2,.18,1)
  _MainTex("Wool variation",2D)="white"{}
  _BumpMap("Wool weave",2D)="bump"{}
  _SkinMap("Exposed tendons",2D)="white"{}
  _SkinNormal("Skin relief",2D)="bump"{}
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 300
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
  #pragma target 3.0
  #include "UnityStandardUtils.cginc"
  sampler2D _MainTex,_BumpMap,_SkinMap,_SkinNormal;fixed4 _Color;
  struct Input{float2 uv_MainTex;float4 tint;};
  void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.tint=v.color;}
  void surf(Input IN,inout SurfaceOutputStandard o){
   half blend=IN.tint.a;float2 uv=IN.uv_MainTex;
   float weave=tex2D(_MainTex,uv*float2(1.4,.48)).r;
   float mottling=sin(uv.x*39+sin(uv.y*7))*sin(uv.y*31+uv.x*13);
   float nap=.74+weave*.36+mottling*.12;float worn=IN.tint.g*.18+IN.tint.b*.10;
   fixed3 wool=_Color.rgb*nap*(1+worn)*(1-IN.tint.g*.25)*(1-IN.tint.b*.24);
   o.Albedo=lerp(wool,tex2D(_SkinMap,uv).rgb*.65,blend)*IN.tint.r;
   o.Normal=normalize(lerp(UnpackScaleNormal(tex2D(_BumpMap,uv*float2(5,2)),.28),UnpackScaleNormal(tex2D(_SkinNormal,uv*3),.38),blend));
   o.Smoothness=lerp(.08+weave*.055+IN.tint.g*.03,.21,blend);o.Metallic=0;o.Occlusion=IN.tint.r;o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Standard"
}
