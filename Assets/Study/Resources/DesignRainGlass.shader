Shader "Study/DesignRainGlass" {
 Properties { _Color("Cold glass",Color)=(.045,.075,.085,1) }
 SubShader { Tags { "RenderType"="Opaque" } LOD 100
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 struct appdata{float4 vertex:POSITION;};
 struct v2f{float4 pos:SV_POSITION;float3 world:TEXCOORD0;UNITY_FOG_COORDS(1)};
 float4 _Color;
 v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;UNITY_TRANSFER_FOG(o,o.pos);return o;}
 float hash(float x){return frac(sin(x*127.1)*43758.5453);}
 fixed4 frag(v2f i):SV_Target{
  float2 uv=i.world.zy;float column=floor(uv.x*53);float shift=hash(column);
  float x=frac(uv.x*53)-.5;
  float y=frac(uv.y*.81+_Time.y*(.04+shift*.035)+shift*3.7);
  float streak=exp(-abs(x)*35)*pow(saturate(1-y),8)*step(.42,shift);
  float fogged=.78+.14*sin(uv.x*4+sin(uv.y*7))+.07*sin(uv.x*21+uv.y*3);
  float glow=exp(-pow((uv.y-3.5)*.65,2))*.018;
  fixed4 c=fixed4(_Color.rgb*fogged+float3(.19,.25,.28)*streak+glow,1);
  UNITY_APPLY_FOG(i.fogCoord,c);return c;
 }
 ENDCG
 } } FallBack "Unlit/Color"
}
