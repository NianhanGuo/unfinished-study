using UnityEditor;
using UnityEngine;
public sealed class StudyInterfaceImport:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Study/Resources/UI/"))return;
  var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Default;t.sRGBTexture=true;t.mipmapEnabled=false;t.wrapMode=TextureWrapMode.Clamp;t.maxTextureSize=2048;t.textureCompression=TextureImporterCompression.Uncompressed;
  if(assetPath.EndsWith("BloodiedNotebook.png")){t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=true;t.npotScale=TextureImporterNPOTScale.None;}
  if(assetPath.EndsWith("BloodLettering.png")){t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=true;t.npotScale=TextureImporterNPOTScale.None;}
  if((assetPath.Contains("HandPainted")||assetPath.Contains("NoteHandwriting"))){t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=true;t.npotScale=TextureImporterNPOTScale.None;t.filterMode=FilterMode.Bilinear;}
 }
}
