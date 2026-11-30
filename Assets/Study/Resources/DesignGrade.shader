Shader "Study/DesignGrade" {
 Properties { _MainTex("Image",2D)="white"{} _GrainStrength("Grain strength",Range(0,1))=1 }
 SubShader {
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Bloom,_CameraDepthTexture,_CameraDepthNormalsTexture;
 float4 _MainTex_TexelSize,_Blur;float4x4 _InvProjection;float _Style,_GrainStrength;
 float3 viewPosition(float2 uv,float depth){float4 r=mul(_InvProjection,float4(uv*2-1,1,1));return r.xyz*(depth/max(.001,-r.z));}
 float4 threshold(v2f_img i):SV_Target {float3 c=tex2D(_MainTex,i.uv).rgb;float l=max(c.r,max(c.g,c.b));return float4(c*saturate((l-.82)/max(l,.001)),1);}
 float4 blur(v2f_img i):SV_Target {
  float3 c=tex2D(_MainTex,i.uv).rgb*.227027;
  c+=(tex2D(_MainTex,i.uv+_Blur.xy*1.384615).rgb+tex2D(_MainTex,i.uv-_Blur.xy*1.384615).rgb)*.316216;
  c+=(tex2D(_MainTex,i.uv+_Blur.xy*3.230769).rgb+tex2D(_MainTex,i.uv-_Blur.xy*3.230769).rgb)*.070270;
  return float4(c,1);
 }
 float4 grade(v2f_img i):SV_Target {
  float2 uv=i.uv;float3 c=tex2D(_MainTex,uv).rgb;
  float2 duv=uv;
  #if UNITY_UV_STARTS_AT_TOP
   if(_MainTex_TexelSize.y<0)duv.y=1-duv.y;
  #endif
  float d=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,duv));float dn;float3 normal;
  DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv),dn,normal);
  float3 p=viewPosition(duv,d);
  normal=normalize(cross(ddx(p),ddy(p)));normal*=dot(normal,-p)<0?-1:1;
  float ao=0;
  [unroll] for(int j=0;j<8;j++) {
   float a=j*2.399963;float radius=lerp(4,24,(j+1)/8.0)*saturate(3/max(d,.1));
   float2 q=duv+float2(cos(a),sin(a))*radius*abs(_MainTex_TexelSize.xy);
   float qd=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,q));float3 v=viewPosition(q,qd)-p;float len=length(v);
   ao+=max(0,dot(normal,v/max(len,.0001))-.15)*saturate(1-len/.32)*step(.008,len);
  }
  c*=1-saturate(ao/8*2)*.48;
  c+=tex2D(_Bloom,uv).rgb*.13;
  float l=dot(c,float3(.2126,.7152,.0722));c=lerp(l.xxx,c,.91);
  c*=lerp(float3(.96,1,1.035),float3(1.025,1,.975),saturate(l*1.5));
  // Soft shoulder only above mid-grey, retaining legible charcoal blacks.
  c=c/(1+max(c-.65,0)*.32);
  // Aged fluorescent / amber photographic stock; warm task lamps retain their identity.
  float grey=dot(c,float3(.2126,.7152,.0722));float red=saturate((c.r-max(c.g,c.b))*4);
  float3 styled=lerp(grey.xxx,c,lerp(.80,.97,red));
  styled*=lerp(float3(.88,1.07,.96),float3(1.075,1.025,.87),smoothstep(.055,.62,grey));
  styled=pow(max(styled,0),.94)*1.07;
  c=lerp(c,styled,_Style);
  float vig=smoothstep(.25,.73,length((uv-.5)*float2(1,.8)));c*=1-vig*.18;
  float2 pixel=floor(uv*abs(1/_MainTex_TexelSize.xy));
  float grain=frac(sin(dot(pixel+floor(_Time.y*24),float2(12.9898,78.233)))*43758.5453)-.5;
  c+=grain*.004*_Style*_GrainStrength;
  return float4(c,1);
 }
 ENDCG
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment threshold
 #pragma target 3.0
 ENDCG }
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment blur
 #pragma target 3.0
 ENDCG }
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment grade
 #pragma target 3.0
 ENDCG }
 }
 Fallback Off
}
