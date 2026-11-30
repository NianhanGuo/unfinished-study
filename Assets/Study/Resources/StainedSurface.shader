Shader "Study/StainedSurface" {
 Properties {
  _MainTex("Original albedo",2D)="white"{} _Color("Original tint",Color)=(.72,.7,.61,1)
  _BumpMap("Original normal",2D)="bump"{} _BumpScale("Normal strength",Float)=.5
  _MetallicGlossMap("Original surface",2D)="white"{} _Glossiness("Dry smoothness",Range(0,1))=.2 _Metallic("Metallic",Range(0,1))=0
  _UseNormal("Use normal",Float)=0 _UseSurface("Use surface",Float)=0
  _Pattern("Skull / professor / bone",Float)=0 _Seed("Variation",Float)=0
  _CaptureDamage("Capture fissures",Range(0,1))=0
 }
 SubShader { Tags {"RenderType"="Opaque"} LOD 300
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
 #pragma target 3.0
 sampler2D _MainTex,_BumpMap,_MetallicGlossMap;fixed4 _Color;
 float _BumpScale,_Glossiness,_Metallic,_UseNormal,_UseSurface,_Pattern,_Seed,_CaptureDamage;
 struct Input {float2 uv_MainTex;float2 uv_BumpMap;float3 anatomy;};
 void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.anatomy=v.vertex.xyz;}
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 float patch(float3 p,float3 c,float3 s,float rough){return 1-length((p-c)/s)+rough;}
 void surf(Input IN,inout SurfaceOutputStandard o){
  float3 p=IN.anatomy;float grain=noise(p.xy*155+p.z*17+_Seed);
  float rough=(noise(p.xy*62+p.z*13+_Seed)-.5)*.42+(grain-.5)*.24;
  float mask=0;
  if(_Pattern<.5){
   mask=max(patch(p,float3(-.072,.048,.105),float3(.032,.047,.075),rough),patch(p,float3(.067,-.035,.09),float3(.028,.043,.07),rough));
   float drip=1-abs(p.x+.048+sin(p.y*95)*.0028)/.0055;
   mask=max(mask,drip*smoothstep(-.14,-.12,p.y)*(1-smoothstep(-.015,.005,p.y))-.25);
   mask=max(mask,patch(p,float3(.028,-.158,.105),float3(.030,.018,.050),rough));
   mask*=smoothstep(.015,.075,p.z);
  }else if(_Pattern<1.5){
   mask=max(patch(p,float3(-.13,-.071,.17),float3(.057,.078,.12),rough),patch(p,float3(.095,.17,.185),float3(.060,.052,.09),rough));
   mask=max(mask,patch(p,float3(-.046,-.196,.16),float3(.030,.032,.075),rough));
   float drip=1-abs(p.x+.115+sin(p.y*70)*.004)/.008;
   mask=max(mask,drip*smoothstep(-.28,-.25,p.y)*(1-smoothstep(-.12,-.09,p.y))-.25);
   mask*=smoothstep(.015,.11,p.z);
  }else{mask=(noise(p.xy*14+p.z*8+_Seed)-.68)*2.8;}
  float2 cell=floor(p.xy*240);float2 dotUV=frac(p.xy*240)-.5;
  float fleck=(1-smoothstep(.06,.18,length(dotUV)))*step(.91,hash(cell+_Seed));
  float stain=smoothstep(-.015,.19,mask)*(1-smoothstep(.58,.84,noise(p.xy*float2(580,430)+_Seed))*.07);
  stain=max(stain,fleck*smoothstep(-.30,-.05,mask)*smoothstep(.04,.10,p.z));
  float wet=smoothstep(.48,.85,mask)*smoothstep(.35,.68,grain);
  float3 base=tex2D(_MainTex,IN.uv_MainTex).rgb*_Color.rgb;
  // Thin brown residue at the broken edge, wine red pooled centres, sparse wet glints.
  float3 blood=lerp(float3(.024,.005,.0025),float3(.115,.007,.004),saturate(mask*1.2))*(.7+grain*.5);
  // Mineral bone has dry mottling and chalky exposed edges; skin retains its own response.
  if(_Pattern<.5||_Pattern>1.5){
   float mineral=noise(p.xy*260+p.z*97)*noise(p.zy*170-p.x*61);
   base*=.79+mineral*.27+noise(p.xz*48+p.y*23)*.11;
   if(_Pattern<.5){
    float impactEdge=1-smoothstep(.015,.028,abs(length((p-float3(-.073,.185,.050))/float3(.058,.062,.072))-1)*.06);
    impactEdge*=smoothstep(.105,.14,p.y);
    base=lerp(base,base*1.12,impactEdge);
   }
  }
  o.Albedo=lerp(base,blood,stain);o.Metallic=_Metallic*(1-stain);
  o.Smoothness=lerp(_Glossiness,tex2D(_MetallicGlossMap,IN.uv_MainTex).a,_UseSurface);
  if(_Pattern<.5||_Pattern>1.5)o.Smoothness=.045+grain*.095;
  o.Smoothness=lerp(o.Smoothness,.12+wet*.43,stain);
  o.Normal=lerp(float3(0,0,1),UnpackScaleNormal(tex2D(_BumpMap,IN.uv_BumpMap),_BumpScale),_UseNormal);
  o.Occlusion=1-stain*.1;
  if(_Pattern<.5){
   float socket=1-smoothstep(.72,1.05,length(float2((abs(p.x)-.0485)/.040,p.y/.037-.37)));
   socket*=1-smoothstep(.071,.105,p.z);
   float nasal=1-smoothstep(.62,1,length(float2(p.x/.019,(p.y+.044)/.036)));
   nasal*=1-smoothstep(.078,.111,p.z);
   float cavity=max(socket,nasal)*smoothstep(.008,.036,p.z);
   o.Albedo*=1-cavity*lerp(.75,.975,_CaptureDamage);o.Occlusion*=1-cavity*.95;
   o.Albedo*=.96+grain*.04;
  }
  if(_CaptureDamage>.01&&_Pattern<.5){
   // Fine asymmetric fissures follow the existing cranium; the facial silhouette stays familiar.
   float crackX=-.018+(p.y-.045)*.33+(noise(float2(p.y*110,3))-.5)*.013;
   float mainFissure=1-smoothstep(.0003,.00095,abs(p.x-crackX));
   float splitLine=1-smoothstep(.0002,.0007,abs(p.y-(.078+(p.x+.015)*.60+(noise(float2(p.x*160,7))-.5)*.007)));
   splitLine*=smoothstep(-.079,-.062,p.x)*(1-smoothstep(-.018,.001,p.x));
   float crack=max(mainFissure,splitLine)*smoothstep(.035,.052,p.y)*(1-smoothstep(.155,.174,p.y))*smoothstep(.035,.085,p.z)*_CaptureDamage;
   o.Albedo=lerp(o.Albedo,float3(.009,.004,.002),crack);o.Occlusion*=1-crack*.7;
  }
 }
 ENDCG
 } Fallback "Standard"
}
