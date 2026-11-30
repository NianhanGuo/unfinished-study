using UnityEngine;
[ExecuteAlways,RequireComponent(typeof(Camera))]
public class StudyImageEffect:MonoBehaviour {
 [Range(0,1)] public float style=1;Material mat;Camera eye;
 void OnEnable(){eye=GetComponent<Camera>();eye.depthTextureMode|=DepthTextureMode.Depth|DepthTextureMode.DepthNormals;}
 void OnRenderImage(RenderTexture src,RenderTexture dst){
  if(!mat){var shader=Shader.Find("Study/Atmosphere");if(shader&&shader.isSupported)mat=new Material(shader);}
  if(mat){
   bool menu=StudyGame.Instance&&StudyGame.Instance.phase==StudyGame.Phase.Title;
   mat.SetFloat("_Style",style);mat.SetFloat("_GrainStrength",0);
   mat.SetFloat("_Title",menu?1:0);
   // The moving cover uses actual light/shadow depth, without screen-space speckling.
   mat.SetFloat("_OcclusionStrength",menu?0:1);
   mat.SetMatrix("_InvProjection",eye.projectionMatrix.inverse);Graphics.Blit(src,dst,mat);
  }else Graphics.Blit(src,dst);
 }
 void OnDisable(){if(mat)DestroyImmediate(mat);}
}
