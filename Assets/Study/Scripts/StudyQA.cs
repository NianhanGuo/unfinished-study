#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public class StudyQA : MonoBehaviour {
 StudyGame g; List<string> results=new List<string>();
 void Check(bool pass,string name){results.Add((pass?"PASS ":"FAIL ")+name);Debug.Log(results[results.Count-1]);}
 IEnumerator Start(){
  g=GetComponent<StudyGame>();g.automation=true;Application.runInBackground=true;
  yield return new WaitForSeconds(1);Capture("Title");
  g.StartStudy();g.AimAt(g.subjects[0].focus.position);
  yield return new WaitForSeconds(1.8f);
  Check(g.selected==0 && g.memory>4.5f,"Observing a lit subject stores drawing memory");
  Vector3 p=g.skeletons[0].transform.position;
  yield return new WaitForSeconds(.5f);Check(Vector3.Distance(p,g.skeletons[0].transform.position)<.01f,"Headlamp freezes a visible skeleton");Capture("Playing");
  var obstacle=GameObject.CreatePrimitive(PrimitiveType.Cube);obstacle.layer=8;obstacle.transform.position=(g.headlamp.transform.position+g.skeletons[0].torso.position+Vector3.up*.25f)/2;obstacle.transform.localScale=new Vector3(2,3,.2f);Physics.SyncTransforms();
  Check(!g.Illuminated(g.skeletons[0].torso.position+Vector3.up*.25f),"Opaque geometry blocks the freezing light");Destroy(obstacle);yield return null;
  g.automatedDraw=true;yield return new WaitForSeconds(2);
  Check(g.subjects[0].progress>0,"Drawing increases the selected sketch progress");Check(Vector3.Distance(p,g.skeletons[0].transform.position)>.1f,"Looking down releases the skeleton");g.subjects[0].progress=.48f;yield return null;Capture("Drawing");
  foreach(var s in g.skeletons)s.enabled=false;
  yield return new WaitForSeconds(4);float progress=g.subjects[0].progress;
  yield return new WaitForSeconds(.5f);Check(g.memory<=0 && Mathf.Abs(progress-g.subjects[0].progress)<.0001f,"Drawing stops when memory is exhausted");
  g.automatedDraw=false;g.AimAt(g.subjects[0].focus.position);yield return new WaitForSeconds(2);
  Check(g.memory>4.5f,"Looking up refreshes memory");
  var path=StudyNavigation.Path(new Vector3(0,0,1.5f),new Vector3(0,0,5));bool clear=path.Count>2;
  foreach(var v in path)if(Physics.CheckBox(v+Vector3.up,new Vector3(.34f,.8f,.34f),Quaternion.identity,1<<8))clear=false;
  Check(clear,"Pursuit finds a walkable route around the still-life table");
  g.subjects[0].progress=1;g.AimAt(g.eye.transform.position+Vector3.back*5);g.skeletons[0].enabled=true;p=g.skeletons[0].transform.position;
  yield return new WaitForSeconds(1);Check(Vector3.Distance(p,g.skeletons[0].transform.position)>.1f,"A completed skeleton continues pursuing");g.skeletons[0].enabled=false;
  g.phase=StudyGame.Phase.Paused;g.body.enabled=false;g.body.transform.position=new Vector3(-1,0,-2);g.body.enabled=true;g.AimAt(g.subjects[0].focus.position);
  g.phase=StudyGame.Phase.Playing;yield return null;
  foreach(var s in g.subjects)s.progress=1;yield return null;
  Check(g.phase==StudyGame.Phase.Won && g.ceilingLights[0].intensity>1,"Completing every drawing triggers lights-on victory");yield return new WaitForSeconds(1.3f);Capture("Victory");
  g.phase=StudyGame.Phase.Playing;g.subjects[2].progress=0;g.skeletons[0].transform.position=g.body.transform.position+Vector3.back*.5f;g.skeletons[0].enabled=true;g.AimAt(g.eye.transform.position+Vector3.forward*5);
  yield return new WaitForSeconds(.15f);Check(g.phase==StudyGame.Phase.Lost,"Skeleton contact triggers failure");yield return new WaitForSeconds(.12f);Capture("Contact");yield return new WaitForSeconds(1.1f);Capture("Failure");
  File.WriteAllLines("../QA-results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
 void Capture(string name){
  // Render the actual camera; UI is separately exercised by normal OnGUI during Play Mode.
  var cam=g.eye;var rt=new RenderTexture(1440,900,24);var old=cam.targetTexture;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1440,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1440,900),0,0);tex.Apply();Directory.CreateDirectory("../Previews");File.WriteAllBytes("../Previews/"+name+".png",tex.EncodeToPNG());cam.targetTexture=old;RenderTexture.active=null;Destroy(rt);Destroy(tex);
 }
}
#endif
