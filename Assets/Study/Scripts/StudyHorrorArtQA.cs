#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StudyHorrorArtQA:MonoBehaviour {
 const string Output="HorrorArtQA-output";readonly List<string> results=new List<string>();
 void Check(bool ok,string label){results.Add((ok?"PASS ":"FAIL ")+label);File.WriteAllLines(Output+"/results.txt",results);}
 IEnumerator Shot(string name){yield return new WaitForEndOfFrame();float until=Time.realtimeSinceStartup+20;while(UnityEditor.ShaderUtil.anythingCompiling&&Time.realtimeSinceStartup<until)yield return null;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());Destroy(t);}
 void Portrait(Transform source,string name,float yaw=0){
  var lights=FindObjectsByType<Light>(FindObjectsSortMode.None);var masks=new int[lights.Length];for(int i=0;i<lights.Length;i++){masks[i]=lights[i].cullingMask;lights[i].cullingMask&=~(1<<30);}
  var clone=Instantiate(source.gameObject);clone.transform.position=new Vector3(30,0,0);clone.transform.rotation=Quaternion.Euler(0,yaw,0);clone.transform.localScale=Vector3.one;
  foreach(var tr in clone.GetComponentsInChildren<Transform>())tr.gameObject.layer=30;
  var renderers=clone.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
  var cam=new GameObject("Art QA portrait").AddComponent<Camera>();cam.transform.position=bounds.center+Vector3.forward*2;cam.transform.LookAt(bounds.center);cam.orthographic=true;cam.orthographicSize=bounds.size.y*.60f;cam.nearClipPlane=.01f;cam.cullingMask=1<<30;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.055f,.066f,.069f);
  var key=new GameObject("Art QA key").AddComponent<Light>();key.type=LightType.Directional;key.transform.rotation=Quaternion.Euler(22,210,0);key.intensity=1.1f;key.cullingMask=1<<30;key.shadows=LightShadows.Soft;key.shadowBias=.01f;key.shadowNormalBias=.005f;key.shadowNearPlane=.01f;
  var fill=new GameObject("Art QA fill").AddComponent<Light>();fill.type=LightType.Directional;fill.transform.rotation=Quaternion.Euler(-8,145,0);fill.intensity=.22f;fill.color=new Color(.65f,.78f,1);fill.cullingMask=1<<30;
  bool fog=RenderSettings.fog;RenderSettings.fog=false;var old=RenderTexture.active;var rt=new RenderTexture(1000,1000,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var t=new Texture2D(1000,1000,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1000,1000),0,0);t.Apply();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());
  RenderTexture.active=old;RenderSettings.fog=fog;cam.targetTexture=null;rt.Release();Destroy(rt);Destroy(t);Destroy(cam.gameObject);Destroy(clone);Destroy(key.gameObject);Destroy(fill.gameObject);
  for(int i=0;i<lights.Length;i++)if(lights[i])lights[i].cullingMask=masks[i];
 }
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);yield return null;
  var g=FindFirstObjectByType<StudyGame>();g.automation=true;g.StartStudy();foreach(var s in g.skeletons)s.enabled=false;
  Check(Resources.Load<GameObject>("Horror/Skull")!=null,"Reference skull prefab available");
  foreach(var shader in new[]{Resources.Load<Shader>("StainedSurface"),Resources.Load<Shader>("BloodDecal"),Resources.Load<Shader>("SurfaceRelief"),Resources.Load<Shader>("WovenLinen"),Resources.Load<Shader>("Atmosphere")})Check(shader&&shader.isSupported&&!UnityEditor.ShaderUtil.ShaderHasError(shader),"Surface/post shader compiles and is supported: "+(shader?shader.name:"missing"));
  foreach(var s in g.skeletons)Check(s.skull.GetComponentsInChildren<MeshRenderer>().Length>=4,"Skeleton has replacement cranium, mandible and both tooth rows");
  var dressing=g.GetComponent<StudyHorrorDressing>();Check(dressing.BloodMarks>=6,"Drawing contains environmental blood traces");Check(dressing.BloodCollisionFree,"Drawing blood adds no colliders");
  yield return Shot("00-Warmup");
  Check(g.GetComponent<StudySurfaceRelief>().SurfaceCount>100,"Drawing contains individual raised floorboards and recessed worktops");
  Check(g.GetComponent<StudyFabricRelief>().ClothCount==3,"Both covered easels and still-life linen use thickened woven cloth");
  Check(g.GetComponent<StudySurfaceRelief>().GetComponentsInChildren<Collider>().Length==0,"Drawing relief manager adds no physics colliders");
  Portrait(g.skeletons[0].skull,"01-Skull-front");yield return null;Portrait(g.skeletons[0].skull,"02-Skull-three-quarter",-25);yield return null;
  g.AimAt(g.skeletons[0].skull.position);yield return null;yield return Shot("03-Drawing-skeleton");
  g.eye.transform.position=new Vector3(-.8f,1.5f,-2.8f);g.eye.transform.LookAt(new Vector3(0,.02f,-.6f));g.enabled=false;yield return null;yield return Shot("04-Drawing-floor");
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(r.name=="Heavy draped linen"&&r.transform.parent.name=="Covered canvas"){
   var frame=r.transform.parent;g.eye.transform.position=frame.TransformPoint(new Vector3(.6f,1.9f,-2.1f));g.eye.transform.LookAt(frame.TransformPoint(new Vector3(0,1.65f,-.05f)));yield return null;yield return Shot("08-Drawing-folded-linen");break;
  }
  g.eye.transform.position=new Vector3(1.7f,1.65f,1.55f);g.eye.transform.LookAt(new Vector3(.3f,1.12f,3.0f));yield return null;yield return Shot("09-Still-life-cloth-and-wood");
  var d=DesignPrototype.Launch();d.automation=true;yield return null;d.Begin();d.teacher.enabled=false;d.enabled=false;
  Check(d.GetComponent<StudySurfaceRelief>().SurfaceCount>100,"Design contains individual raised floorboards and recessed worktops");
  int stains=0;foreach(var r in d.teacher.head.GetComponentsInChildren<MeshRenderer>())if(r.sharedMaterial.shader.name=="Study/StainedSurface")stains++;
  Check(stains>=3,"Professor skin, ears and lips carry fitted blood shading");
  dressing=d.GetComponent<StudyHorrorDressing>();Check(dressing.BloodMarks>=9,"Design contains desk, doorway and floor blood traces");Check(dressing.BloodCollisionFree,"Design blood adds no colliders");
  Portrait(d.teacher.head,"05-Professor-front");yield return null;
  d.eye.transform.position=new Vector3(-4.3f,1.55f,.7f);d.eye.transform.LookAt(new Vector3(-5.7f,.15f,3.2f));yield return null;yield return Shot("06-Design-doorway");
  d.eye.transform.position=new Vector3(1.5f,2.05f,6.55f);d.eye.transform.LookAt(new Vector3(.7f,1.2f,8.1f));yield return null;yield return Shot("07-Design-office-desk");
  d.eye.transform.position=new Vector3(.7f,1.47f,7.15f);d.eye.transform.LookAt(new Vector3(.85f,1.19f,8.1f));yield return null;yield return Shot("10-Design-worn-worktop");
  d.eye.transform.position=new Vector3(-3.5f,.6f,1.2f);d.eye.transform.LookAt(new Vector3(-5.35f,.015f,2.35f));yield return null;yield return Shot("11-Design-floor-relief");
  results.Add("DONE");File.WriteAllLines(Output+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
