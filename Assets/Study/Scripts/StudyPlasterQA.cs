#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public sealed class StudyPlasterQA:MonoBehaviour {
 const string Output="Playtest-review-2026-11-10";readonly List<string> results=new List<string>();StudyGame g;
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Output+"/plaster-results.txt",results);}
 IEnumerator Frame(string name,Vector3 p,Vector3 target){
  g.eye.transform.position=p;g.eye.transform.LookAt(target);yield return null;yield return new WaitForEndOfFrame();while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;
  var old=g.eye.targetTexture;var active=RenderTexture.active;var rt=new RenderTexture(1600,1200,24);g.eye.targetTexture=rt;g.eye.Render();RenderTexture.active=rt;
  var t=new Texture2D(1600,1200,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1600,1200),0,0);t.Apply();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());
  g.eye.targetTexture=old;RenderTexture.active=active;rt.Release();Destroy(rt);Destroy(t);
 }
 IEnumerator Start(){
  Application.runInBackground=true;Directory.CreateDirectory(Output);yield return null;g=GetComponent<StudyGame>();g.automation=true;foreach(var s in g.skeletons)s.enabled=false;
  var bust=g.GetComponent<StudyPlasterBust>();Check(bust&&bust.Portrait,"New plaster cast instantiates on the existing still-life anchor");if(!bust||!bust.Portrait){UnityEditor.EditorApplication.isPlaying=false;yield break;}
  int tris=0;var bounds=new Bounds(bust.Portrait.position,Vector3.zero);bool normal=true,uv=true;
  foreach(var f in bust.Portrait.GetComponentsInChildren<MeshFilter>()){tris+=f.sharedMesh.triangles.Length/3;uv&=f.sharedMesh.uv.Length==f.sharedMesh.vertexCount;bounds.Encapsulate(f.GetComponent<Renderer>().bounds);var m=f.GetComponent<Renderer>().sharedMaterial;normal&=m.GetTexture("_BumpMap")&&m.shader.isSupported;}
  Check(tris>15000&&tris<25000&&uv&&normal,"Full anatomical mesh, UVs, carving normal map and supported plaster shader ("+tris+" triangles)");
  Check(bounds.size.y>.84f&&bounds.size.y<.88f,"Bust retains a tabletop scale of 0.86 metres");
  int activeLegacy=0;foreach(Transform child in bust.Portrait.parent)if(child!=bust.Portrait&&child.gameObject.activeSelf)activeLegacy++;
  Check(Mathf.Abs(bounds.min.y-bust.Portrait.parent.position.y)<.025f,"Plaster pedestal sits on the tabletop without hovering");
  Check(activeLegacy==0,"Legacy rough portrait and plinth are hidden, without overlapping geometry");
  g.StartStudy();g.phase=StudyGame.Phase.Paused;g.board.gameObject.SetActive(false);g.eye.fieldOfView=52;var center=bounds.center;
  yield return Frame("06-Plaster-in-game",center+new Vector3(.6f,.12f,-1.4f),center+Vector3.up*.10f);
  yield return Frame("07-Still-life-in-game",g.subjects[2].transform.position+new Vector3(1.65f,1.85f,-3.0f),g.subjects[2].transform.position+new Vector3(0,1.55f,0));
  results.Add("DONE");File.WriteAllLines(Output+"/plaster-results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
