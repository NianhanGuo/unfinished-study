#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.IO;
public static class ProfessorCreatureBuilder {
 [Serializable]class Doc{public Group[] groups;}[Serializable]class Group{public string name;public Part[] parts;}
 [Serializable]class Part{public string name,material;public float[] positions,normals,uv;public int[] triangles;}
 const string Art="Assets/Study/ArtProfessorCreature/",Dest="Assets/Study/Resources/ProfessorRefined/";
 [MenuItem("Study/Import Professor Creature")]
 public static void Build(){
  Directory.CreateDirectory(Dest);AssetDatabase.Refresh();
  foreach(var file in Directory.GetFiles(Art,"*.png")){var t=(TextureImporter)AssetImporter.GetAtPath(file);t.textureType=file.Contains("Normal")?TextureImporterType.NormalMap:TextureImporterType.Default;t.sRGBTexture=!file.Contains("Normal");t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.mipmapEnabled=true;t.anisoLevel=4;t.maxTextureSize=1024;t.SaveAndReimport();}
  var data=JsonUtility.FromJson<Doc>(File.ReadAllText(Art+"Creature.meshdata.json"));
  foreach(var group in data.groups){
   var root=new GameObject("Professor / refined "+group.name);
   foreach(var p in group.parts){
    int count=p.positions.Length/3;var v=new Vector3[count];var n=new Vector3[count];var uv=new Vector2[count];for(int i=0;i<count;i++){int k=i*3;v[i]=new Vector3(p.positions[k],p.positions[k+1],p.positions[k+2]);n[i]=new Vector3(p.normals[k],p.normals[k+1],p.normals[k+2]);uv[i]=new Vector2(p.uv[i*2],p.uv[i*2+1]);}
    var mesh=new Mesh{name=p.name,indexFormat=IndexFormat.UInt32};mesh.vertices=v;mesh.normals=n;mesh.uv=uv;mesh.triangles=p.triangles;mesh.RecalculateTangents();mesh.RecalculateBounds();string path=Dest+p.name+".asset";
    var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing){EditorUtility.CopySerialized(mesh,existing);UnityEngine.Object.DestroyImmediate(mesh);mesh=existing;}else AssetDatabase.CreateAsset(mesh,path);
    var o=new GameObject(p.name);o.transform.SetParent(root.transform,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=Mat(p.material);
   }PrefabUtility.SaveAsPrefabAsset(root,Dest+group.name+".prefab");UnityEngine.Object.DestroyImmediate(root);
  }
  var m=Mat("Appendage");m.shader=Shader.Find("Study/ProfessorAppendage");m.SetTexture("_SkinMap",Texture("Neck_Albedo"));m.SetTexture("_SkinNormal",Texture("Neck_Normal"));EditorUtility.SetDirty(m);AssetDatabase.SaveAssets();Debug.Log("PROFESSOR_CREATURE_IMPORTED");
 }
 static Texture2D Texture(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>(Art+n+".png");
 static Material Mat(string name){
  string path=Dest+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Standard")){name=name};AssetDatabase.CreateAsset(m,path);}m.shader=Shader.Find("Standard");m.SetFloat("_Metallic",0);m.SetFloat("_Glossiness",.14f);m.color=new Color(.20f,.22f,.20f);m.mainTexture=Texture("Wool_BaseColor");m.SetTexture("_BumpMap",Texture("Wool_Normal"));m.SetTextureScale("_BumpMap",new Vector2(8,8));m.SetFloat("_BumpScale",.40f);m.EnableKeyword("_NORMALMAP");
  if(name=="NeckSkin"){m.color=Color.white;m.mainTexture=Texture("Neck_Albedo")?Texture("Neck_Albedo"):Texture("Neck_BaseColor");m.SetTexture("_BumpMap",Texture("Neck_Normal"));m.SetTextureScale("_BumpMap",new Vector2(3,3));m.SetFloat("_Glossiness",.23f);m.SetFloat("_BumpScale",.55f);}
  if(name=="Cotton")m.color=new Color(.58f,.54f,.44f);
  if(name=="Lining")m.color=new Color(.045f,.049f,.043f);
  if(name=="Seam")m.color=new Color(.09f,.10f,.085f);
  if(name=="Horn"||name=="Nail"){m.color=name=="Nail"?new Color(.31f,.26f,.18f):new Color(.12f,.09f,.06f);m.SetFloat("_Glossiness",.33f);m.SetTexture("_BumpMap",Texture("Horn_Normal"));}
  if(name=="Tie"){m.color=new Color(.20f,.055f,.036f);m.SetFloat("_Glossiness",.26f);}
  if(name=="Wool"||name=="Appendage"){
   m.color=new Color(.165f,.153f,.14f);m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Study/ArtClassmates/Canvas_Albedo.png");
   m.SetFloat("_BumpScale",.25f);if(name=="Wool")m.shader=Shader.Find("Study/ProfessorWool");
  }
  EditorUtility.SetDirty(m);return m;
 }
}
#endif
