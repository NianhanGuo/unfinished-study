#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

// Reproducible actual in-engine frames, with the same post stack used during play.
// Staged positions and a frozen teacher make these art-review images, not playthrough evidence.
public sealed class DesignRenderPreview:MonoBehaviour {
 const string Output="Art-review-2026-11-10";
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);
  yield return null;
  var drawing=FindFirstObjectByType<StudyGame>();
  if(drawing){
   drawing.automation=true;drawing.phase=StudyGame.Phase.Paused;
   yield return Frame(drawing.eye,"05-Drawing-studio",new Vector3(-3.8f,1.8f,-4.6f),new Vector3(0,1.2f,2.4f));
   yield return Frame(drawing.eye,"06-Drawing-workbench",new Vector3(-5.3f,1.7f,-4.4f),new Vector3(-6.5f,1.1f,-2.7f));
  }
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;
  g.player.enabled=false;g.player.transform.position=new Vector3(0,0,-9);g.player.enabled=true;
  g.teacher.RefreshArtPose();g.eye.fieldOfView=66;yield return new WaitForSeconds(1);
  yield return Frame(g.eye,"01-Workshop",new Vector3(0,1.7f,-9.8f),new Vector3(-.8f,1.9f,1.5f));
  yield return Frame(g.eye,"02-Office-approach",new Vector3(-6,1.65f,3.1f),new Vector3(-.2f,2.1f,8.2f));
  yield return Frame(g.eye,"03-Professor-grading",new Vector3(-3,1.6f,6.4f),new Vector3(0,2.5f,8.6f));
  yield return Frame(g.eye,"04-Assignment-model",new Vector3(-2,1.8f,-6.1f),new Vector3(-2,1.4f,-4));
  yield return Frame(g.eye,"05-Materials-and-return-route",new Vector3(-6.6f,1.7f,5.7f),new Vector3(-5.7f,1.8f,-4));
  yield return Frame(g.eye,"07-Desk-materials",new Vector3(1.7f,1.85f,6.5f),new Vector3(.5f,1.5f,8.3f));
  yield return Frame(g.eye,"08-Window-and-workbench",new Vector3(1.1f,1.7f,-8.8f),new Vector3(5.8f,2,-5));
  yield return Frame(g.eye,"10-Material-cabinet",new Vector3(-7.25f,1.65f,-2.5f),new Vector3(-7.1f,1.15f,-1));
  yield return Frame(g.eye,"11-Borrowed-clamp",new Vector3(-5.7f,1.65f,5.6f),new Vector3(-5,1.2f,7));
  yield return Frame(g.eye,"12-Professor-in-office",new Vector3(0,1.8f,10.3f),new Vector3(0,1.95f,8));
  yield return Frame(g.eye,"14-Curled-paper-and-cutting-mat",new Vector3(3.6f,1.85f,-7.25f),new Vector3(4.0f,1.22f,-6.0f));
  yield return Frame(g.eye,"15-Worn-screen-and-ceiling",new Vector3(4.5f,1.8f,-5.5f),new Vector3(2.7f,3.3f,-.6f));
  yield return Frame(g.eye,"16-Broken-ceiling-plaster",new Vector3(4.8f,3.3f,-7.8f),new Vector3(5.8f,5.55f,-8.4f));
  g.teacher.mode=DesignSpider.Mode.Patrol;g.teacher.transform.position=new Vector3(5,4.7f,-3);g.teacher.RefreshArtPose();
  yield return Frame(g.eye,"06-Rounds",new Vector3(5.4f,1.6f,-8),new Vector3(5,3.5f,-2));
  File.WriteAllText(Output+"/render-report.txt","Office Hours: actual Unity camera renders, 1920 x 1200.\nStaged cameras and frozen teacher for art review, not playthrough footage.\nPost shader supported: "+Resources.Load<Shader>("DesignGrade").isSupported+"\nDONE\n");
  // Return to a fresh interactive Design briefing, with production camera and AI enabled.
  DesignPrototype.Launch();Destroy(gameObject);
 }
 IEnumerator Frame(Camera eye,string name,Vector3 position,Vector3 target){
  eye.transform.position=position;eye.transform.LookAt(target);yield return null;yield return new WaitForEndOfFrame();
  while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;yield return null;
  var old=eye.targetTexture;var active=RenderTexture.active;
  var rt=new RenderTexture(1920,1200,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};rt.Create();
  Texture2D image=null;
  try {
   eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
   image=new Texture2D(1920,1200,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1920,1200),0,0);image.Apply();
   File.WriteAllBytes(Output+"/"+name+".png",image.EncodeToPNG());
  } finally {eye.targetTexture=old;RenderTexture.active=active;rt.Release();Destroy(rt);if(image)Destroy(image);}
 }
}
#endif
