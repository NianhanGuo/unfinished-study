using UnityEditor;
public sealed class StudyTitleImport:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(assetPath!="Assets/Study/Resources/TitleHandwritten.png")return;
  var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Default;
  t.alphaIsTransparency=true;t.mipmapEnabled=false;t.maxTextureSize=2048;
  t.textureCompression=TextureImporterCompression.Uncompressed;t.wrapMode=UnityEngine.TextureWrapMode.Clamp;
 }
}
