using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
[InitializeOnLoad] public static class StudyBridge {
 static double next;
 static StudyBridge(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(EditorApplication.timeSinceStartup<next || EditorApplication.isCompiling || EditorApplication.isUpdating)return;next=EditorApplication.timeSinceStartup+1;
  if(!File.Exists("StudyCommand.txt"))return;
  string cmd=File.ReadAllText("StudyCommand.txt").Trim();File.Delete("StudyCommand.txt");
  try{
   if(cmd=="refresh"){AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);}
   if(cmd=="rebuild")StudioBuilder.Create();
   if(cmd=="build")StudioBuilder.BuildMac();
   if(cmd=="capture")Capture();
   if(cmd=="qa"){EditorSceneManager.OpenScene("Assets/Study/Studio.unity");File.WriteAllText("StudyQA.request","run");EditorApplication.isPlaying=true;}
   File.WriteAllText("StudyCommand.result","OK "+cmd);
  }catch(System.Exception e){File.WriteAllText("StudyCommand.result",e.ToString());Debug.LogException(e);}
 }
 static void Capture(){
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Study/Studio.unity")EditorSceneManager.OpenScene("Assets/Study/Studio.unity");
  var game=Object.FindFirstObjectByType<StudyGame>();var cam=game.eye;var old=cam.targetTexture;
  var rt=new RenderTexture(1440,900,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1440,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1440,900),0,0);tex.Apply();File.WriteAllBytes("../Studio-preview.png",tex.EncodeToPNG());
  cam.targetTexture=old;RenderTexture.active=null;Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);
 }
}
