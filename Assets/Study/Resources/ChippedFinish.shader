Shader "Study/ChippedFinish" {
 Properties {_Color("Old enamel",Color)=(.25,.32,.28,1) _Seed("Wear identity",Float)=0}
 SubShader {Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 fixed4 _Color;float _Seed;
 struct Input {float3 worldPos;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 p=IN.worldPos.xy+IN.worldPos.zy*.71+_Seed;float fine=noise(p*160),n=noise(p*14)+noise(p*81)*.24;
  float chip=smoothstep(.50,.55,n),rim=smoothstep(.44,.49,n)*(1-chip);
  o.Albedo=lerp(_Color.rgb*(.76+fine*.3),float3(.18,.067,.019)*(.65+fine*.6),chip);
  o.Albedo=lerp(o.Albedo,float3(.50,.43,.28),rim*.55);
  o.Metallic=chip*.35;o.Smoothness=lerp(.24,.055,chip);o.Occlusion=1-chip*.22;
 }
 ENDCG
 } Fallback "Standard"
}
