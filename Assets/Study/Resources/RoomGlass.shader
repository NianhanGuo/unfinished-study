Shader "Study/RoomGlass" {
 Properties {
  [HideInInspector] _MainTex("Pane coordinates",2D)="white"{} _Color("Glass tint",Color)=(.075,.12,.135,1)
  _Seed("Pane identity",Float)=1 _Damage("Fractures",Range(0,1))=.5 _Grime("Mineral residue",Range(0,1))=.5
 }
 SubShader {Tags {"RenderType"="Opaque"} Cull Off
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 sampler2D _MainTex;float4 _Color;float _Seed,_Damage,_Grime;
 struct Input {float2 uv_MainTex;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 uv=IN.uv_MainTex,p=uv-float2(.38,.59);float n=noise(uv*12+_Seed),fine=noise(uv*180+_Seed);
  float border=min(min(uv.x,1-uv.x),min(uv.y,1-uv.y));
  float dirt=(1-smoothstep(.03,.22+_Grime*.16,border+n*.07))*.88;
  float column=floor(uv.x*57+_Seed);float variation=hash(float2(column,_Seed));
  float rain=exp(-abs(frac(uv.x*57+_Seed)-.5)*28)*pow(1-frac(uv.y*.83+_Time.y*(.035+variation*.03)+variation*3),9)*step(.42,variation);
  float crack=0;
  for(int j=0;j<7;j++){
   float angle=j*6.283185/7+hash(float2(_Seed,j))*.30;float2 dir=float2(cos(angle),sin(angle));float along=dot(p,dir);
   float distance=abs(dot(p,float2(-dir.y,dir.x))+(noise(float2(along*32,_Seed+j))-.5)*.023);
   float rayMask=1-smoothstep(.0015,.0045,distance);crack=max(crack,rayMask*step(.01,along)*step(along,.26+_Damage*.65));
  }
  float web=(1-smoothstep(.001,.004,abs(length(p)+noise(uv*31)*.012-.19)))*.55;
  crack=max(crack,web)*smoothstep(.35,.65,_Damage);
  o.Albedo=lerp(_Color.rgb*(.6+n*.55),float3(.19,.16,.095)*( .7+fine*.4),dirt);
  o.Albedo=lerp(o.Albedo,float3(.40,.48,.45),crack*.85);
  o.Emission=_Color.rgb*(.36+n*.16)*(1-dirt)+rain*float3(.07,.09,.10)+crack*float3(.035,.042,.04);
  o.Smoothness=lerp(.72,.06,dirt);o.Smoothness=lerp(o.Smoothness,.14,crack);o.Metallic=.08*(1-dirt);o.Occlusion=1-dirt*.33;
 }
 ENDCG
 } Fallback "Standard"
}
