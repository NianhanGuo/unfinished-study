Shader "Study/BloodDecal" {
 Properties {[HideInInspector] _MainTex("UV carrier",2D)="white"{} _Cutoff("Alpha threshold",Range(0,1))=.15 _Seed("Variation",Float)=0 _Stretch("Drag mark",Float)=0}
 SubShader {Tags {"Queue"="AlphaTest+20" "RenderType"="TransparentCutout"} Offset -1,-1 Cull Off
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows alphatest:_Cutoff
 #pragma target 3.0
 float _Seed,_Stretch;
 struct Input {float2 uv_MainTex;};sampler2D _MainTex;
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 p=(IN.uv_MainTex-.5)*2;float n=noise(p*12+_Seed),fine=noise(p*71+_Seed);
  float radius=length(p*float2(1,lerp(1,1.8,_Stretch)));
  float a=.58-radius+(n-.5)*.26;
  float2 cell=floor((p+1)*9);float2 q=frac((p+1)*9)-.5;
  float drop=(.07+hash(cell+_Seed)*.18-length(q))*.5;
  a=max(a,drop*step(.82,hash(cell+_Seed*3))*step(radius,.96));
  float mask=smoothstep(.01,.055,a);clip(mask-.15);
  float wet=smoothstep(.10,.45,a)*(fine*.3+.7);
  o.Albedo=lerp(float3(.024,.004,.002),float3(.095,.005,.003),saturate(a*3))*(.7+fine*.5);
  o.Smoothness=.12+wet*.4;o.Metallic=0;o.Alpha=mask;
 }
 ENDCG
 } Fallback "Transparent/Cutout/Diffuse"
}
