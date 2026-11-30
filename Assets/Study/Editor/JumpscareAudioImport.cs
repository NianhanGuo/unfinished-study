using UnityEditor;
using UnityEngine;

public sealed class JumpscareAudioImport:AssetPostprocessor {
 void OnPreprocessAudio(){
  if(!assetPath.StartsWith("Assets/Study/Resources/Jumpscare/"))return;
  var a=(AudioImporter)assetImporter;a.forceToMono=false;a.loadInBackground=false;
  var s=a.defaultSampleSettings;s.preloadAudioData=true;s.loadType=AudioClipLoadType.DecompressOnLoad;s.compressionFormat=AudioCompressionFormat.PCM;s.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;a.defaultSampleSettings=s;
 }
}
