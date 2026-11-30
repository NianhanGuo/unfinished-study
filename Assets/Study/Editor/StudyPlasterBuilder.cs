#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
public static class StudyPlasterBuilder {
 [Serializable]class Document{public Part[] parts;}
 [Serializable]class Part{public string name;public float[] positions,normals,uv;public int[] triangles;}
 const string Art="Assets/Study/ArtPlasterBust/",Root="Assets/Study/Resources/PlasterBust/";
 static T Save<T>(T asset,string path)where T:UnityEngine.Object{var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old){EditorUtility.CopySerialized(asset,old);UnityEngine.Object.DestroyImmediate(asset);return old;}AssetDatabase.CreateAsset(asset,path);return asset;}
 [MenuItem("Study/Build Plaster Cast")]
 public static void Build(){
  Directory.CreateDirectory(Root);AssetDatabase.Refresh();
  foreach(string name in new[]{"Plaster_normal.jpg","Plaster_occlusion.jpg"})AssetDatabase.ImportAsset(Art+name,ImportAssetOptions.ForceUpdate);
  var material=new Material(Shader.Find("Study/ChalkPlaster")){name="Chalk plaster / dry mineral cast",color=new Color(.63f,.62f,.57f)};
  material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Plaster_normal.jpg"));material.SetFloat("_BumpScale",.62f);
  material.SetTexture("_OcclusionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Plaster_occlusion.jpg"));material=Save(material,Root+"Chalk.mat");
  var doc=JsonUtility.FromJson<Document>(File.ReadAllText(Art+"Bust.meshdata.json"));var root=new GameObject("Classical plaster study");int triangles=0;
  foreach(var part in doc.parts){
   int count=part.positions.Length/3;var vertices=new Vector3[count];var normals=new Vector3[count];var uv=new Vector2[count];
   for(int i=0;i<count;i++){vertices[i]=new Vector3(part.positions[i*3],part.positions[i*3+1],part.positions[i*3+2]);normals[i]=new Vector3(part.normals[i*3],part.normals[i*3+1],part.normals[i*3+2]);uv[i]=new Vector2(part.uv[i*2],part.uv[i*2+1]);}
   var mesh=new Mesh{name=part.name,indexFormat=IndexFormat.UInt32};mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;mesh.triangles=part.triangles;mesh.RecalculateTangents();mesh.RecalculateBounds();mesh=Save(mesh,Root+part.name+".asset");triangles+=part.triangles.Length/3;
   var o=new GameObject(part.name);o.transform.SetParent(root.transform,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=material;
  }
  PrefabUtility.SaveAsPrefabAsset(root,Root+"Portrait.prefab");UnityEngine.Object.DestroyImmediate(root);AssetDatabase.SaveAssets();Debug.Log("PLASTER_CAST_IMPORTED "+triangles+" triangles");
 }
}
public sealed class StudyPlasterImport:AssetPostprocessor {
 void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Study/ArtPlasterBust/"))return;var t=(TextureImporter)assetImporter;t.textureType=assetPath.Contains("normal")?TextureImporterType.NormalMap:TextureImporterType.Default;t.sRGBTexture=false;t.mipmapEnabled=true;t.anisoLevel=4;t.maxTextureSize=2048;}
}
#endif
