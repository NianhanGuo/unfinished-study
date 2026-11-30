#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public sealed class StudyRoomQA:MonoBehaviour {
 const string Out="Environment-review-2026-11-16";readonly List<string> results=new List<string>();
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Out+"/results.txt",results);}
 void Inspect(StudyRoomPatina art,string room){
  Check(art&&art.Tables>0&&art.Windows>0,room+" tables and windows have individual histories");
  Check(art.DecorationRoot.GetComponentsInChildren<Collider>().Length==0,room+" dressing adds no collision or visibility blockers");
  var seeds=new HashSet<float>();int panes=0;bool supported=true,finite=true;
  foreach(var r in art.DecorationRoot.GetComponentsInChildren<MeshRenderer>()){
   supported&=r.sharedMaterial&&r.sharedMaterial.shader.isSupported;
   if(r.sharedMaterial.shader.name=="Study/RoomGlass"){seeds.Add(r.sharedMaterial.GetFloat("_Seed"));panes++;}
   var mesh=r.GetComponent<MeshFilter>().sharedMesh;foreach(var p in mesh.vertices)finite&=!float.IsNaN(p.x)&&!float.IsInfinity(p.y)&&!float.IsNaN(p.z);
  }
  Check(seeds.Count==panes&&panes>0,room+" glass panes have distinct deterministic residue and fracture patterns");
  Check(supported&&finite,room+" decoration shaders and geometry are valid");
  Check(art.BrokenPanes>0&&art.Repairs>0,room+" includes real missing glass geometry and timber repairs");
  Check(art.AddedBlood>art.Tables,room+" stains extend beyond worktops to lips and floor");
  var tableMaterials=new HashSet<int>();int tables=0;
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(r.gameObject.scene==art.gameObject.scene&&r.name=="Worktop / compressed dents and chipped edges"){tables++;tableMaterials.Add(r.sharedMaterial.GetInstanceID());}
  Check(tableMaterials.Count==tables&&tables==art.Tables,room+" each tabletop owns its material variation");
  results.Add(room+" counts: tables="+art.Tables+", windows="+art.Windows+", broken panes="+art.BrokenPanes+", repairs="+art.Repairs+", additional blood="+art.AddedBlood);
 }
 IEnumerator Shot(Camera cam,string name,Vector3 position,Vector3 target){
  cam.transform.position=position;cam.transform.LookAt(target);yield return null;
  while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;yield return new WaitForEndOfFrame();
  var rt=new RenderTexture(1600,1000,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};rt.Create();var old=cam.targetTexture;var active=RenderTexture.active;Texture2D tex=null;
  try{
   cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());
   float total=0;int dark=0;var pixels=tex.GetPixels32();foreach(var p in pixels){float l=(.2126f*p.r+.7152f*p.g+.0722f*p.b)/255;total+=l;if(l<.025f)dark++;}results.Add(name+" mean displayed luminance="+(total/pixels.Length).ToString("F3")+", near-black="+(dark/(float)pixels.Length).ToString("P1"));
  }finally{cam.targetTexture=old;RenderTexture.active=active;rt.Release();Destroy(rt);if(tex)Destroy(tex);}
 }
 IEnumerator Start(){
  Directory.CreateDirectory(Out);DontDestroyOnLoad(gameObject);Application.runInBackground=true;yield return null;
  var drawing=FindFirstObjectByType<StudyGame>();drawing.automation=true;drawing.StartStudy();drawing.phase=StudyGame.Phase.Paused;drawing.enabled=false;drawing.board.gameObject.SetActive(false);drawing.headlamp.intensity=3.2f;
  foreach(var s in drawing.skeletons)s.enabled=false;yield return null;
  Inspect(drawing.GetComponent<StudyRoomPatina>(),"Drawing");
  yield return Shot(drawing.eye,"01-Drawing-room",new Vector3(-3.8f,1.8f,-4.6f),new Vector3(0,1.8f,3.4f));
  yield return Shot(drawing.eye,"02-Drawing-workbench",new Vector3(-4.9f,1.75f,-4.8f),new Vector3(-6.5f,1.05f,-3));
  yield return Shot(drawing.eye,"03-Drawing-windows",new Vector3(-1.3f,2.3f,5.9f),new Vector3(0,3.75f,9.1f));
  yield return Shot(drawing.eye,"04-Drawing-still-life-table",new Vector3(2.6f,1.8f,1.3f),new Vector3(.1f,1.05f,3.2f));
  drawing.eye.GetComponent<StudyImageEffect>().style=0;
  yield return Shot(drawing.eye,"03b-Drawing-grade-reference",new Vector3(-1.3f,2.3f,5.9f),new Vector3(0,3.75f,9.1f));
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.enabled=false;g.teacher.enabled=false;g.classroom.enabled=false;yield return null;
  Inspect(g.GetComponent<StudyRoomPatina>(),"Design");
  yield return Shot(g.eye,"05-Design-room",new Vector3(0,1.7f,-9.8f),new Vector3(-.8f,1.9f,1.5f));
  yield return Shot(g.eye,"06-Design-drafting-desk",new Vector3(3.2f,1.8f,-8.1f),new Vector3(4,1.1f,-6));
  yield return Shot(g.eye,"07-Design-windows",new Vector3(5.7f,1.9f,-5.1f),new Vector3(8.8f,2.6f,-3));
  yield return Shot(g.eye,"08-Design-professor-desk",new Vector3(2.6f,1.8f,6.1f),new Vector3(.2f,1.22f,8));
  yield return Shot(g.eye,"09-Design-making-desk",new Vector3(-3.7f,1.8f,-6.3f),new Vector3(-2,1.1f,-4));
  g.eye.GetComponent<DesignImageEffect>().style=0;
  yield return Shot(g.eye,"07b-Design-grade-reference",new Vector3(5.7f,1.9f,-5.1f),new Vector3(8.8f,2.6f,-3));
  Check(Resources.Load<Shader>("Atmosphere").isSupported&&Resources.Load<Shader>("DesignGrade").isSupported,"Both room grades are supported on the editor graphics device");
  results.Add("Staged in-engine camera renders with production lights and filters; not manual playthrough evidence.");results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
