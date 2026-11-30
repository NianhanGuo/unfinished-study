Shader "Study/SurfaceRelief" {
 Properties {
  _MainTex("Wood and wear",2D)="white"{} _NormalTex("Linear RGB normal",2D)="gray"{}
  _Surface("Height RGB / smoothness A",2D)="gray"{} _Color("Tint",Color)=(1,1,1,1)
  _Relief("Parallax",Range(0,.04))=.014 _NormalStrength("Normal strength",Range(0,2))=1
  _VertexTint("Individual plank tint",Range(0,1))=0
  _WearSeed("Individual wear",Float)=0 _Patina("Handled worktop",Float)=0
  _PaintTint("Old paint",Color)=(.18,.25,.22,1)
  _HeroWear("Localized workbench wear",Float)=0
  _WorkSize("Physical tabletop dimensions",Vector)=(3.8,2.4,0,0)
 }
 SubShader { Tags {"RenderType"="Opaque"} LOD 300
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 sampler2D _MainTex,_NormalTex,_Surface;fixed4 _Color,_PaintTint;half _Relief,_NormalStrength,_VertexTint;float _WearSeed,_Patina,_HeroWear;float4 _WorkSize;
 struct Input {float2 uv_MainTex;float3 viewDir;float4 color:COLOR;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 uv=IN.uv_MainTex+float2(_WearSeed*.173,_WearSeed*.291);float h=tex2D(_Surface,uv).r;
  uv+=ParallaxOffset(h,_Relief,IN.viewDir);
  float4 surface=tex2D(_Surface,uv);float3 n=tex2D(_NormalTex,uv).rgb*2-1;
  o.Albedo=tex2D(_MainTex,uv).rgb*_Color.rgb*lerp(float3(1,1,1),IN.color.rgb,_VertexTint);
  o.Normal=normalize(float3(n.xy*_NormalStrength,max(.1,n.z)));
  o.Metallic=0;o.Smoothness=surface.a;o.Occlusion=lerp(.52,1,saturate(surface.r*2));
  if(_Patina>.5){
   float broad=noise(uv*3.1),edge=noise(uv*29)*.14+noise(uv*170)*.07;
   float paint=smoothstep(.47,.50,broad+edge);
   float flake=smoothstep(.43,.47,broad+edge)*(1-paint);
   if(_HeroWear>.5){
    float2 p=IN.uv_MainTex*float2(2,1.2);
    float border=min(_WorkSize.x*.5-abs(p.x),_WorkSize.y*.5-abs(p.y));
    float handled=exp(-pow((p.x+.22)/.78,4)-pow((p.y+_WorkSize.y*.29)/.27,2));
    float edgeWear=(1-smoothstep(.018,.12,border))*(.55+noise(p*float2(16,5))* .45);
    float nick=exp(-pow((p.x-.90)/.18,2)-pow((p.y+_WorkSize.y*.48)/.14,2));
    float wear=max(edgeWear,max(handled*.8,nick));
    float chipped=wear-noise(p*35+_WearSeed)*.20-noise(p*150)*.08;
    paint=1-smoothstep(.38,.47,chipped);flake=smoothstep(.32,.39,chipped)*paint;
   }
   o.Albedo=lerp(o.Albedo,_PaintTint.rgb*(.7+noise(uv*61)*.4),paint*.88);
   o.Albedo=lerp(o.Albedo,float3(.43,.29,.15),flake*.62);
   float2 rings=frac(uv*.87+_WearSeed)-float2(.46,.57);
   float ring=(1-smoothstep(.009,.018,abs(length(rings*float2(1,1.45))-.13)))*.43;
   float blot=smoothstep(.65,.89,noise(uv*7.1+17))* .48;
   o.Albedo*=1-max(ring,blot)*lerp(1,.30,_HeroWear);
   o.Smoothness=lerp(o.Smoothness,.10,paint*.8);o.Occlusion*=1-flake*.12;
  }
 }
 ENDCG
 } Fallback "Standard"
}
