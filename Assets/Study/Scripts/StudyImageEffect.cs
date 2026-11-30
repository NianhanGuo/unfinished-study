using UnityEngine;
[ExecuteAlways]
public class StudyImageEffect:MonoBehaviour {
    Material mat;
    void OnRenderImage(RenderTexture src,RenderTexture dst){
        if(!mat){var shader=Shader.Find("Study/Atmosphere");if(shader)mat=new Material(shader);}
        if(mat){mat.SetFloat("_TimeValue",Time.time);Graphics.Blit(src,dst,mat);}else Graphics.Blit(src,dst);
    }
    void OnDisable(){if(mat)DestroyImmediate(mat);}
}
