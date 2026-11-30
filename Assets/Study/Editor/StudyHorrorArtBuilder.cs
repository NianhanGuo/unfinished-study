using UnityEngine;
using UnityEditor;
using System.IO;

public static class StudyHorrorArtBuilder {
 [MenuItem("Study/Build Reference Skull")]
 public static void Build(){
  const string source="Assets/Study/ArtHorror/",output="Assets/Study/Resources/Horror/";
  Directory.CreateDirectory(output);AssetDatabase.Refresh();
  var bone=AssetDatabase.LoadAssetAtPath<Material>(output+"Bone.mat");
  if(!bone){bone=new Material(Resources.Load<Shader>("StainedSurface"));AssetDatabase.CreateAsset(bone,output+"Bone.mat");}
  bone.name="Aged ivory";bone.color=new Color(.72f,.70f,.61f);bone.SetFloat("_Glossiness",.10f);bone.SetFloat("_Pattern",0);
  var root=new GameObject("Reference / teaching skull");
  foreach(string name in new[]{"ReferenceSkull","ReferenceJaw","UpperTeeth","LowerTeeth"}){
   string path=source+name+".obj";var importer=(ModelImporter)AssetImporter.GetAtPath(path);
   importer.globalScale=1;importer.useFileScale=false;importer.importNormals=ModelImporterNormals.Import;importer.isReadable=true;importer.SaveAndReimport();
   var part=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path),root.transform);part.name=name;part.transform.localPosition=Vector3.zero;part.transform.localRotation=Quaternion.identity;part.transform.localScale=Vector3.one;
   foreach(var r in part.GetComponentsInChildren<Renderer>())r.sharedMaterial=bone;
  }
  PrefabUtility.SaveAsPrefabAsset(root,output+"Skull.prefab");Object.DestroyImmediate(root);AssetDatabase.SaveAssets();Debug.Log("HORROR_SKULL_BUILT");
 }
}
