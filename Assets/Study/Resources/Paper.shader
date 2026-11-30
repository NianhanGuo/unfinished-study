Shader "Study/Paper" {
Properties { _MainTex("Sketch",2D)="white"{} _Progress("Progress",Range(0,1))=0 }
SubShader { Tags {"RenderType"="Opaque"} Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float _Progress;
struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
fixed4 frag(v2f i):SV_Target {
float2 uv=float2(1-i.uv.x,1-i.uv.y);float4 s=tex2D(_MainTex,uv);
float reveal=smoothstep(s.a-.025,s.a+.025,_Progress);
float edge=1-.2*length(uv-.5);float grain=.012*sin(uv.x*710)*sin(uv.y*623);
return float4(float3(.63,.57,.43)*edge*lerp(1,s.r,reveal)+grain,1);
}
ENDCG
} } }
