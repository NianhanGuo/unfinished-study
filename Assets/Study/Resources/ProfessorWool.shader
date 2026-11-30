Shader "Study/ProfessorWool" {
 Properties {
  _Color("Tailored charcoal wool",Color)=(.24,.225,.205,1)
  _MainTex("Woven fibres",2D)="white"{}
  _BumpMap("Fine nap",2D)="bump"{}
  _BumpScale("Nap relief",Range(0,1))=.25
 }
 SubShader {Tags {"RenderType"="Opaque"} LOD 250
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
 #pragma target 3.0
 #include "UnityStandardUtils.cginc"
 sampler2D _MainTex,_BumpMap;fixed4 _Color;half _BumpScale;
 struct Input {float2 uv_MainTex;float3 restPosition;};
 void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.restPosition=v.vertex.xyz;}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float3 p=IN.restPosition;
  float3 n=normalize(cross(ddx(p),ddy(p)));float3 w=pow(abs(n),4);w/=max(.001,w.x+w.y+w.z);
  float weave=tex2D(_MainTex,p.zy*2.6).r*w.x+tex2D(_MainTex,p.xz*2.6).r*w.y+tex2D(_MainTex,p.xy*2.6).r*w.z;
  float broad=.5+.25*sin(p.x*9+p.z*5)+.25*sin(p.z*13-p.y*8);
  float seamWear=exp(-pow(p.x/.045,2))*.10;
  float mottling=sin(p.x*27+sin(p.z*13))*sin(p.z*31-p.y*17);
  float abrasion=pow(saturate(.5+.5*sin(p.x*61+p.z*19)*sin(p.z*43)),5);
  float dust=pow(saturate(.5+.5*sin(p.x*11-p.z*6)),3)*.07;
  o.Albedo=_Color.rgb*(.80+weave*.38)*(.78+broad*.18+seamWear+mottling*.12)+dust*_Color.rgb+abrasion*_Color.rgb*.10;
  o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_MainTex*float2(8,10)),_BumpScale*1.5);
  o.Smoothness=.075+weave*.055+broad*.018;o.Occlusion=1;o.Metallic=0;o.Alpha=1;
 }
 ENDCG
 } Fallback "Standard"
}
