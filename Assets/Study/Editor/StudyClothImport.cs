using UnityEditor;
using UnityEngine;
public sealed class StudyClothImport:AssetPostprocessor {
 void OnPreprocessTexture(){if(!assetPath.EndsWith("ArtClassmates/Canvas_Albedo.png")&&!assetPath.EndsWith("ArtProfessorCreature/Neck_Albedo.png"))return;
  var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Default;t.sRGBTexture=true;t.mipmapEnabled=true;t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.anisoLevel=4;t.maxTextureSize=2048;t.npotScale=TextureImporterNPOTScale.None;t.textureCompression=TextureImporterCompression.Uncompressed;
 }
}
