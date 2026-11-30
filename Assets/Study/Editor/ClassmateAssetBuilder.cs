#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.IO;
using System.Collections.Generic;
public static class ClassmateAssetBuilder {
 [Serializable] class Doc {public Bone[] bones;public Part[] parts;}
 [Serializable] class Bone {public string name,parent;public float[] position;}
 [Serializable] class Part {public string name,material;public float[] positions,normals,uv,colors,weights;public int[] indices,triangles;}
 const string Source="Assets/Study/ArtClassmates/",Dest="Assets/Study/Resources/Classmates/";
 [MenuItem("Study/Import Classmate Artwork")]
 public static void Build(){
  Directory.CreateDirectory(Dest);AssetDatabase.Refresh();
  foreach(var n in new[]{"Canvas_Normal","Skin_Normal","Rubber_Normal"}){var imp=(TextureImporter)AssetImporter.GetAtPath(Source+n+".png");imp.textureType=TextureImporterType.NormalMap;imp.sRGBTexture=false;imp.maxTextureSize=1024;imp.wrapMode=TextureWrapMode.Repeat;imp.SaveAndReimport();}
  for(int student=0;student<3;student++){
   var data=JsonUtility.FromJson<Doc>(File.ReadAllText(Source+"Student"+student+".meshdata.json"));var root=new GameObject("Classmate / tailored portrait "+(student+1));var bones=new Transform[data.bones.Length];var lookup=new Dictionary<string,Transform>();
   for(int i=0;i<bones.Length;i++){var b=data.bones[i];var t=new GameObject(b.name).transform;t.SetParent(string.IsNullOrEmpty(b.parent)?root.transform:lookup[b.parent],true);t.position=new Vector3(b.position[0],b.position[1],b.position[2]);bones[i]=t;lookup.Add(b.name,t);}
   for(int pi=0;pi<data.parts.Length;pi++){
    var p=data.parts[pi];int count=p.positions.Length/3;var mesh=new Mesh{name=p.name,indexFormat=IndexFormat.UInt32};var v=new Vector3[count];var n=new Vector3[count];var uv=new Vector2[count];var colors=new Color[count];var weights=new BoneWeight[count];
    for(int i=0;i<count;i++){int a=i*3,b=i*4;v[i]=new Vector3(p.positions[a],p.positions[a+1],p.positions[a+2]);n[i]=new Vector3(p.normals[a],p.normals[a+1],p.normals[a+2]);uv[i]=new Vector2(p.uv[i*2],p.uv[i*2+1]);colors[i]=new Color(p.colors[b],p.colors[b+1],p.colors[b+2],p.colors[b+3]);weights[i]=new BoneWeight{boneIndex0=p.indices[b],boneIndex1=p.indices[b+1],boneIndex2=p.indices[b+2],boneIndex3=p.indices[b+3],weight0=p.weights[b],weight1=p.weights[b+1],weight2=p.weights[b+2],weight3=p.weights[b+3]};}
    mesh.vertices=v;mesh.normals=n;mesh.uv=uv;mesh.colors=colors;mesh.triangles=p.triangles;mesh.boneWeights=weights;var binds=new Matrix4x4[bones.Length];for(int i=0;i<bones.Length;i++)binds[i]=bones[i].worldToLocalMatrix*root.transform.localToWorldMatrix;mesh.bindposes=binds;mesh.RecalculateBounds();mesh.RecalculateTangents();
    if(p.material=="Skin"){
     var delta=new Vector3[count];for(int i=0;i<count;i++){
      // Eyelid closure deforms the skin itself. The eye globe remains intact underneath.
      float dx=Mathf.Abs(v[i].x)-.031724f,dz=v[i].y-1.591556f;float front=Mathf.InverseLerp(.104f,.133f,v[i].z);
      float mask=Mathf.Exp(-Mathf.Pow(dx/.020f,4))*front;
      if(dz>-.012f&&dz<.025f){float amount=Mathf.Sin(Mathf.InverseLerp(-.012f,.025f,dz)*Mathf.PI)*mask;delta[i]=new Vector3(0,-.015f*amount,.004f*amount);}
     }mesh.AddBlendShapeFrame("Blink",100,delta,new Vector3[count],new Vector3[count]);
     var pain=new Vector3[count];var tension=new Vector3[count];
     for(int i=0;i<count;i++){
      float x=v[i].x,y=v[i].y;float front=Mathf.InverseLerp(.075f,.13f,v[i].z);
      float jaw=Mathf.Exp(-Mathf.Pow(x/.052f,4)-Mathf.Pow((y-1.492f)/.035f,2))*front;
      float brow=Mathf.Exp(-Mathf.Pow((Mathf.Abs(x)-.026f)/.019f,2)-Mathf.Pow((y-1.616f)/.014f,2))*front;
      float mouth=Mathf.Exp(-Mathf.Pow(x/.035f,4)-Mathf.Pow((y-1.511f)/.011f,2))*front;
      pain[i]=new Vector3(Mathf.Sign(x)*mouth*.002f,-jaw*.008f-brow*.003f,jaw*.002f);
      tension[i]=new Vector3(-Mathf.Sign(x)*brow*.002f,brow*.0035f,-mouth*.002f);
     }
     mesh.AddBlendShapeFrame("Pain",100,pain,new Vector3[count],new Vector3[count]);mesh.AddBlendShapeFrame("Tension",100,tension,new Vector3[count],new Vector3[count]);
    }
    string path=Dest+"Student"+student+"_"+pi+".asset";if(AssetDatabase.LoadAssetAtPath<Mesh>(path))AssetDatabase.DeleteAsset(path);AssetDatabase.CreateAsset(mesh,path);
    var o=new GameObject(p.material);o.transform.SetParent(root.transform,false);var r=o.AddComponent<SkinnedMeshRenderer>();r.sharedMesh=mesh;r.bones=bones;r.rootBone=lookup["Root"];r.sharedMaterial=Material(p.material,student);r.localBounds=new Bounds(new Vector3(0,1,0),new Vector3(2,2.5f,2));r.quality=SkinQuality.Bone4;r.shadowCastingMode=p.material=="Hair"||p.material=="Frame"?ShadowCastingMode.Off:ShadowCastingMode.On;r.receiveShadows=p.material!="Hair"&&p.material!="Frame";r.updateWhenOffscreen=false;
   }
   PrefabUtility.SaveAsPrefabAsset(root,Dest+"Student"+student+".prefab");UnityEngine.Object.DestroyImmediate(root);
  }AssetDatabase.SaveAssets();Debug.Log("CLASSMATES_ASSETS_IMPORTED");
 }
 static Material Material(string name,int index){
  string key=name=="Skin"?"Skin"+index:name;string path=Dest+key+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Study/ClassmateSurface")){name=key};AssetDatabase.CreateAsset(m,path);}m.shader=Shader.Find("Study/ClassmateSurface");
  Color c=Color.white;float smooth=.14f,detail=12,bump=.28f;string normal="Canvas_Normal";
  switch(name){
   case "Skin":c=new[]{new Color(.57f,.49f,.40f),new Color(.46f,.35f,.28f),new Color(.61f,.49f,.43f)}[index];normal="Skin_Normal";detail=7;bump=.38f;smooth=.24f;break;
   case "Cloth0":c=new Color(.26f,.31f,.255f);break;
   case "Cloth1":c=new Color(.34f,.27f,.205f);break;
   case "Cloth2":c=new Color(.23f,.27f,.30f);break;
   case "Hair":c=new Color(.065f,.052f,.039f);normal="Rubber_Normal";detail=18;bump=.6f;smooth=.23f;break;
   case "Trouser":c=new Color(.11f,.12f,.12f);detail=16;break;
   case "Sclera":c=new Color(.66f,.64f,.56f);smooth=.4f;bump=.05f;break;
   case "Iris":c=new Color(.15f,.13f,.075f);smooth=.5f;bump=.08f;break;
   case "Pupil":c=new Color(.008f,.01f,.008f);smooth=.55f;bump=0;break;
   case "Sole":c=new Color(.27f,.25f,.20f);normal="Rubber_Normal";break;
   case "Button":c=new Color(.09f,.08f,.05f);bump=.08f;smooth=.38f;break;
   case "Stitch":c=new Color(.32f,.30f,.24f);break;
   case "Frame":c=new Color(.17f,.15f,.12f);smooth=.48f;bump=.05f;break;
   case "Pencil":c=new Color(.48f,.33f,.10f);break;
   case "Apron":c=new Color(.34f,.33f,.265f);break;
  }
  m.SetFloat("_FabricTint",name.StartsWith("Cloth")||name=="Apron"||name=="Trouser"?1:0);m.color=c;m.SetFloat("_UseTint",name=="Skin"?1:0);m.SetFloat("_Wound",0);m.SetFloat("_Glossiness",smooth);m.SetFloat("_DetailScale",detail);m.SetFloat("_BumpScale",bump);m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Source+normal+".png"));m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Source+"Canvas_Albedo.png");EditorUtility.SetDirty(m);return m;
 }
}
#endif
