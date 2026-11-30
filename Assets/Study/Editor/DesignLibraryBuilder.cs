#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
public static class DesignLibraryBuilder {
 [Serializable] class Document{public Group[] groups;}
 [Serializable] class Group{public string name;public Part[] parts;public Mat[] materials;}
 [Serializable] class Part{public string name,material;public float[] positions,normals,uv;public int[] triangles;}
 [Serializable] class Mat{public string name,@base,normal,packed,occlusion,emission,alpha;public float[] color,emissionColor;public float metallic,roughness;}
 const string Root="Assets/Study/Resources/DesignLibrary/";
 static T Save<T>(T item,string path)where T:UnityEngine.Object{var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old){EditorUtility.CopySerialized(item,old);UnityEngine.Object.DestroyImmediate(item);return old;}AssetDatabase.CreateAsset(item,path);return item;}
 static Texture2D Tex(string path)=>string.IsNullOrEmpty(path)?null:AssetDatabase.LoadAssetAtPath<Texture2D>(path);
 [MenuItem("Study/Build Design Library")]
 public static void Build(){
  Directory.CreateDirectory(Root);AssetDatabase.Refresh();
  foreach(var file in Directory.GetFiles("Assets/Study/ArtDesignLibrary/","*",SearchOption.AllDirectories))if(file.EndsWith(".png")||file.EndsWith(".jpg"))AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceUpdate);
  var data=JsonUtility.FromJson<Document>(File.ReadAllText("Assets/Study/ArtDesignLibrary/Library.meshdata.json"));
  foreach(var group in data.groups){
   string folder=Root+group.name+"/";Directory.CreateDirectory(folder);AssetDatabase.Refresh();var root=new GameObject(group.name);
   foreach(var part in group.parts){
    var source=Array.Find(group.materials,m=>m.name==part.material);var mat=new Material(Shader.Find("Standard")){name=source.name,enableInstancing=true};
    mat.color=new Color(source.color[0],source.color[1],source.color[2],source.color[3]);mat.mainTexture=Tex(source.@base);
    mat.SetTexture("_BumpMap",Tex(source.normal));mat.EnableKeyword("_NORMALMAP");mat.SetFloat("_BumpScale",.75f);
    mat.SetTexture("_MetallicGlossMap",Tex(source.packed));mat.EnableKeyword("_METALLICGLOSSMAP");mat.SetFloat("_GlossMapScale",1);mat.SetFloat("_Metallic",source.metallic);
    mat.SetTexture("_OcclusionMap",Tex(source.occlusion));mat.SetFloat("_OcclusionStrength",.65f);
    if(!string.IsNullOrEmpty(source.emission)||source.emissionColor[0]+source.emissionColor[1]+source.emissionColor[2]>.01f){mat.SetTexture("_EmissionMap",Tex(source.emission));mat.SetColor("_EmissionColor",new Color(source.emissionColor[0],source.emissionColor[1],source.emissionColor[2])*.6f);mat.EnableKeyword("_EMISSION");}
    if(source.alpha=="BLEND"){mat.color=new Color(.4f,.36f,.25f,1);mat.SetColor("_EmissionColor",new Color(.4f,.27f,.12f));mat.EnableKeyword("_EMISSION");}
    mat=Save(mat,folder+source.name+".mat");
    var mesh=new Mesh{name=part.name,indexFormat=IndexFormat.UInt32};int n=part.positions.Length/3;var v=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];
    for(int i=0;i<n;i++){v[i]=new Vector3(part.positions[3*i],part.positions[3*i+1],part.positions[3*i+2]);normals[i]=new Vector3(part.normals[3*i],part.normals[3*i+1],part.normals[3*i+2]);uv[i]=new Vector2(part.uv[2*i],part.uv[2*i+1]);}
    mesh.vertices=v;mesh.normals=normals;mesh.uv=uv;mesh.triangles=part.triangles;mesh.RecalculateTangents();mesh.RecalculateBounds();mesh=Save(mesh,folder+part.name+".asset");
    var o=new GameObject(part.name);o.transform.SetParent(root.transform,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;
   }
   PrefabUtility.SaveAsPrefabAsset(root,Root+group.name+".prefab");UnityEngine.Object.DestroyImmediate(root);
  }
  foreach(var name in new[]{"worn_plaster_wall","rusty_painted_metal"}){
   string path="Assets/Study/ArtDesignLibrary/"+name+"/";var m=new Material(name=="worn_plaster_wall"?Resources.Load<Shader>("DesignPlaster"):Shader.Find("Standard")){name=name,enableInstancing=true};m.mainTexture=Tex(path+"base.jpg");m.SetTexture("_BumpMap",Tex(path+"normal.jpg"));m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",.8f);m.SetTexture("_MetallicGlossMap",Tex(path+"surface.png"));m.EnableKeyword("_METALLICGLOSSMAP");m.SetFloat("_GlossMapScale",1);Save(m,Root+name+".mat");
  }
  AssetDatabase.SaveAssets();Debug.Log("DESIGN_LIBRARY_BUILT");
 }
}
public sealed class DesignLibraryTextureImport:AssetPostprocessor{
 void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Study/ArtDesignLibrary/"))return;var t=(TextureImporter)assetImporter;t.textureType=assetPath.Contains("normal")?TextureImporterType.NormalMap:TextureImporterType.Default;t.sRGBTexture=assetPath.Contains("base")||assetPath.Contains("emission");t.alphaIsTransparency=false;t.mipmapEnabled=true;t.anisoLevel=4;t.maxTextureSize=1024;}
}
#endif
