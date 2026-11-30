using UnityEngine;

// Built-in pipeline post stack. Quarter-resolution bloom; restrained contact AO.
// The UI renders afterwards and stays crisp. No blur, depth of field or motion blur.
[RequireComponent(typeof(Camera))]
public sealed class DesignImageEffect : MonoBehaviour {
 [Range(0,1)] public float style=1;Material material;Camera eye;
 void OnEnable(){eye=GetComponent<Camera>();eye.depthTextureMode|=DepthTextureMode.Depth|DepthTextureMode.DepthNormals;}
 void OnRenderImage(RenderTexture source,RenderTexture destination){
  if(!material){var shader=Resources.Load<Shader>("DesignGrade");if(shader&&shader.isSupported)material=new Material(shader);}
  if(!material){Graphics.Blit(source,destination);return;}
  var a=RenderTexture.GetTemporary(Mathf.Max(1,source.width/4),Mathf.Max(1,source.height/4),0,source.format);
  var b=RenderTexture.GetTemporary(a.width,a.height,0,source.format);a.filterMode=b.filterMode=FilterMode.Bilinear;
  try {
   Graphics.Blit(source,a,material,0);
   material.SetVector("_Blur",new Vector4(1f/a.width,0,0,0));Graphics.Blit(a,b,material,1);
   material.SetVector("_Blur",new Vector4(0,1f/a.height,0,0));Graphics.Blit(b,a,material,1);
   material.SetTexture("_Bloom",a);material.SetFloat("_Style",style);material.SetFloat("_GrainStrength",0);material.SetMatrix("_InvProjection",eye.projectionMatrix.inverse);
   Graphics.Blit(source,destination,material,2);
  } finally {RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);}
 }
 void OnDisable(){if(material)Destroy(material);}
}
