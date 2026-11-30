Shader "Study/Atmosphere" {
Properties { _MainTex ("Image",2D)="white"{} }
SubShader { Cull Off ZWrite Off ZTest Always Pass {
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float _TimeValue;
fixed4 frag(v2f_img i):SV_Target {
float2 uv=i.uv; float2 d=uv-.5;
float3 c=tex2D(_MainTex,uv).rgb;
float vignette=smoothstep(.76,.19,length(d*float2(1,.87)));
c*=lerp(.38,1,vignette);
float grain=frac(sin(dot(uv*float2(1440,900)+frac(_TimeValue),float2(12.9898,78.233)))*43758.5453)-.5;
c+=grain*.0018;c=lerp(dot(c,float3(.299,.587,.114)).xxx,c,.8);
return float4(c,1);
}
ENDCG
} } }
