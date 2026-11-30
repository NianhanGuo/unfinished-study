Shader "Study/DesignDust" {
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #include "UnityCG.cginc"
   struct appdata {float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
   struct varyings {float4 pos:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;UNITY_FOG_COORDS(1)};
   varyings vert(appdata v){varyings o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;UNITY_TRANSFER_FOG(o,o.pos);return o;}
   fixed4 frag(varyings i):SV_Target {float d=length((i.uv-.5)*2);fixed4 c=i.color;c.a*=pow(saturate(1-d*d),2);c.rgb*=.6;UNITY_APPLY_FOG(i.fogCoord,c);return c;}
   ENDCG
  }
 } Fallback Off
}
