Shader "Study/DesignPlaster" {
 Properties { _MainTex("Photographed plaster",2D)="white"{} _Color("Paint",Color)=(1,1,1,1) _BumpMap("Relief",2D)="bump"{} _BumpScale("Relief depth",Range(0,2))=1 _MetallicGlossMap("Surface",2D)="black"{} }
 SubShader { Tags {"RenderType"="Opaque"} LOD 200
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 #include "UnityStandardUtils.cginc"
 sampler2D _MainTex,_BumpMap,_MetallicGlossMap;fixed4 _Color;half _BumpScale;
 struct Input{float2 uv_MainTex;};
 void surf(Input IN,inout SurfaceOutputStandard o){
  fixed3 colour=tex2D(_MainTex,IN.uv_MainTex).rgb;
  o.Albedo=lerp(fixed3(.48,.46,.41),colour,.40)*_Color.rgb;
  o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_MainTex),_BumpScale);
  o.Metallic=0;o.Smoothness=tex2D(_MetallicGlossMap,IN.uv_MainTex).a*.4;o.Alpha=1;
 }
 ENDCG
 } FallBack "Standard"
}
