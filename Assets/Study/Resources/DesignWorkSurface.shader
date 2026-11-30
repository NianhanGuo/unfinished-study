Shader "Study/DesignWorkSurface" {
 Properties { _Color("Material tint",Color)=(.085,.18,.16,1) _Grid("Cutting grid",Range(0,1))=1 _BumpMap("Fine grain",2D)="bump"{} }
 SubShader { Tags {"RenderType"="Opaque"} LOD 200
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 #include "UnityStandardUtils.cginc"
 fixed4 _Color;half _Grid;sampler2D _BumpMap;
 struct Input {float2 uv_BumpMap;};
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 p=IN.uv_BumpMap;
  float2 dist=abs(frac(p/.025+.5)-.5)*.025;
  float aa=max(.00001,max(fwidth(p.x),fwidth(p.y)));
  float grid=1-smoothstep(.00035,.00035+aa,min(dist.x,dist.y));
  grid*=saturate(1-aa/.012);
  float cut=0;
  [unroll] for(int j=0;j<7;j++){
   float x=.12+j*.135;float along=p.y-.12-j*.038;
   float cutDistance=abs(p.x-x-along*(.37-j*.10));
   cut=max(cut,(1-smoothstep(.00045,.00045+aa,cutDistance))*smoothstep(0,.035,along)*(1-smoothstep(.26,.31,along)));
  }
  float grain=tex2D(_BumpMap,p*7).g;
  o.Albedo=_Color.rgb*(.88+grain*.24);
  o.Albedo=lerp(o.Albedo,float3(.34,.40,.31),grid*.18*_Grid);
  o.Albedo*=1-cut*lerp(.12,.40,_Grid);
  o.Normal=UnpackScaleNormal(tex2D(_BumpMap,p*7),lerp(.38,.18,_Grid));
  o.Metallic=0;o.Smoothness=lerp(.23,.10,_Grid)*(1-cut*.65);o.Occlusion=1-cut*.12;
 }
 ENDCG
 } FallBack "Standard"
}
