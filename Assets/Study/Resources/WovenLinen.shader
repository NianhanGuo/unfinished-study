Shader "Study/WovenLinen" {
 Properties { [HideInInspector] _MainTex("Metre UV carrier",2D)="white"{} _Color("Unbleached linen",Color)=(.56,.51,.41,1) _SheetSize("Dimensions in metres",Vector)=(1.22,1.89,0,0) }
 SubShader {Tags{"RenderType"="Opaque"} LOD 300
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 sampler2D _MainTex;float4 _Color,_SheetSize;
 struct Input{float2 uv_MainTex;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 uv=IN.uv_MainTex;float2 threadPhase=uv*2700;
  float aa=1-saturate(max(fwidth(threadPhase.x),fwidth(threadPhase.y))*.25);
  float weave=sin(threadPhase.x)*sin(threadPhase.y);
  float dirt=noise(uv*7)+.35*noise(uv*31);float fibres=noise(uv*float2(600,35));
  float edge=min(min(uv.x,_SheetSize.x-uv.x),min(uv.y,_SheetSize.y-uv.y));
  float hem=1-smoothstep(.014,.019,edge);float seam=exp(-pow((edge-.011)/.0011,2));
  float stitch=seam*(.4+.6*smoothstep(-.2,.2,sin((uv.x+uv.y)*1100)))*aa;
  o.Albedo=_Color.rgb*(.81+.13*dirt+.025*fibres+.035*weave*aa)*(1-hem*.08-stitch*.13);
  float2 n=float2(cos(threadPhase.x)*sin(threadPhase.y),sin(threadPhase.x)*cos(threadPhase.y))*.16*aa;
  o.Normal=normalize(float3(n,1));o.Metallic=0;o.Smoothness=.025+.035*fibres;o.Occlusion=.94+.06*weave*aa;
 }
 ENDCG
 } Fallback "Standard"
}
