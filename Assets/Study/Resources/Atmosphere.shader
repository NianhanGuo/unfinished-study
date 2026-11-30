Shader "Study/Atmosphere" {
Properties { _MainTex("Image",2D)="white"{} _GrainStrength("Grain strength",Range(0,1))=0 _OcclusionStrength("Contact shading",Range(0,1))=1 }
SubShader { Cull Off ZWrite Off ZTest Always Pass {
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
sampler2D _MainTex,_CameraDepthTexture,_CameraDepthNormalsTexture;float4 _MainTex_TexelSize;float _TimeValue,_Title,_Style,_GrainStrength,_OcclusionStrength;float4x4 _InvProjection;
float3 position(float2 uv,float depth){float4 ray=mul(_InvProjection,float4(uv*2-1,1,1));return ray.xyz*(depth/max(.001,-ray.z));}
float random(float2 p){return frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453);}
float4 frag(v2f_img i):SV_Target {
 float2 uv=i.uv;float3 c=tex2D(_MainTex,uv).rgb;
 // Depth and colour render targets can have opposite origins on Metal/MSAA.
 float2 duv=uv;
 #if UNITY_UV_STARTS_AT_TOP
  if(_MainTex_TexelSize.y<0)duv.y=1-duv.y;
 #endif
 if(_OcclusionStrength>.001){
 float depth=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,duv));float dn;float3 normal;DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv),dn,normal);
 float3 pos=position(duv,depth);
 // Derive the occlusion normal from this same depth surface. A replacement
 // depth-normal pass can disagree with runtime meshes and leave rectangular islands.
 float3 surfaceNormal=cross(ddx(pos),ddy(pos));
 normal=surfaceNormal*rsqrt(max(dot(surfaceNormal,surfaceNormal),1e-12));normal*=dot(normal,-pos)<0?-1:1;
 float ao=0;float angle=.73;
 for(int j=0;j<12;j++){
  float a=angle+j*2.399;float r=lerp(3,28,(j+1)/12.0)*saturate(4/max(depth,.1));float2 q=duv+float2(cos(a),sin(a))*r*abs(_MainTex_TexelSize.xy);
  float d=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,q));float3 v=position(q,d)-pos;float len=length(v);
  ao+=max(0,dot(normal,v/max(len,.0001))-.16)*saturate(1-len/.42)*step(.008,len);
 }
 c*=1-saturate(ao/12*1.6)*.72*smoothstep(1.1,1.7,depth)*_OcclusionStrength;
 }
 // Restrained warm highlights, cool shadows and a soft photographic shoulder.
 c*=lerp(1.0,1.12,_Title);
 float l=dot(c,float3(.2126,.7152,.0722));c*=lerp(float3(.90,.98,1.025),float3(1.035,1.0,.945),saturate(l*2));
 c=(c*(1.45*c+.13))/(c*(1.45*c+.52)+.14);c=pow(max(c,0),.96);
 // Silver / graphite print: cool grey shadows, chalk highlights and retained red evidence.
 float grey=dot(c,float3(.2126,.7152,.0722));float red=saturate((c.r-max(c.g,c.b))*4);
 float3 styled=lerp(grey.xxx,c,lerp(.69,.94,red));
 styled*=lerp(float3(.89,.98,1.09),float3(1.055,1.025,.94),smoothstep(.08,.68,grey));
 styled=pow(max(styled,0),.96)*1.04;
 c=lerp(c,styled,_Style);
 float2 delta=uv-.5;float vignette=1-smoothstep(.24,.82,length(delta*float2(1,.86)));c*=lerp(lerp(.63,.77,_Title),1,vignette);
 // No animated film grain: relief and worn surfaces supply the texture.
 return float4(c,1);
}
ENDCG
} } }
