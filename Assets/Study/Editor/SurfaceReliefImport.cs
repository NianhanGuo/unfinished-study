#if UNITY_EDITOR
using UnityEditor;
public sealed class SurfaceReliefImport:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Study/Resources/SurfaceRelief/"))return;
  var t=(TextureImporter)assetImporter;t.sRGBTexture=assetPath.EndsWith("_Color.png");
  t.textureType=TextureImporterType.Default;t.alphaSource=TextureImporterAlphaSource.FromInput;
  t.alphaIsTransparency=false;t.mipmapEnabled=true;t.anisoLevel=8;t.maxTextureSize=1024;
  t.textureCompression=TextureImporterCompression.Uncompressed;
 }
}
#endif
