using UnityEditor;
using UnityEngine;

// Small mono Foley clips remain resident to avoid first-use warning/probe latency.
public class DesignAudioImport:AssetPostprocessor {
 void OnPreprocessAudio(){
  if(!assetPath.StartsWith("Assets/Study/Resources/DesignAudio/")&&assetPath!="Assets/Study/Resources/WheelsRefined.wav")return;
  var importer=(AudioImporter)assetImporter;
  // Source WAVs are already mono; skip downmix normalisation to preserve headroom.
  importer.forceToMono=false;importer.loadInBackground=false;
  var settings=importer.defaultSampleSettings;
  settings.preloadAudioData=true;
  settings.loadType=AudioClipLoadType.DecompressOnLoad;
  settings.compressionFormat=AudioCompressionFormat.PCM;
  settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
  importer.defaultSampleSettings=settings;
 }
}
