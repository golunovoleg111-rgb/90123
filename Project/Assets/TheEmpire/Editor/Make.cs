using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System;
namespace TheEmpire {
public static class Make {
 const string Folder="Assets/TheEmpire/";
 const string SceneFile=Folder+"Road.unity";
 [MenuItem("The Empire/Prepare scene")]
 public static void Prepare(){
  SurfaceImport.Ensure();
  var voices=Resources.Load<TextAsset>("Voices");
  var tex=Resources.Load<TextAsset>("Surfaces");
  if(!voices||!tex||tex.bytes.Length!=2048*2048*4)throw new Exception("Missing material or dialogue data");
  var distinct=new System.Collections.Generic.HashSet<string>();
  foreach(string line in voices.text.Split('\n'))if(line.Contains("|"))distinct.Add(line.Trim());
  if(distinct.Count!=300)throw new Exception("Expected 300 dialogue pairs");
  foreach(string clip in new[]{"Dawn","Rain","Crickets","Step","Build","Relay"})
   if(!Resources.Load<AudioClip>(clip))throw new Exception("Missing audio "+clip);
  var data=Catalog.Load();
  if(data.people.Length!=20 || data.graphics.Length!=3) throw new Exception("Invalid EmpirePresets");
  var rp=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Folder+"RoadURP.asset");
  if(!rp){
   var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Folder+"RoadRenderer.asset");
   if(!renderer){
    renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
    AssetDatabase.CreateAsset(renderer,Folder+"RoadRenderer.asset");
   }
   rp=UniversalRenderPipelineAsset.Create(renderer);
   rp.msaaSampleCount=1;
   rp.renderScale=0.85f;

   rp.supportsHDR=false;
   AssetDatabase.CreateAsset(rp,Folder+"RoadURP.asset");
  }
  GraphicsSettings.defaultRenderPipeline=rp;
  QualitySettings.renderPipeline=rp;
  var district=Resources.Load<Shader>("District");
  if(!district || ShaderUtil.ShaderHasError(district))throw new Exception("District shader import failed. See log.");
  var shader=Shader.Find("Universal Render Pipeline/Lit");
  if(!shader)throw new Exception("URP Lit shader missing");
  if(!AssetDatabase.LoadAssetAtPath<Material>(Folder+"Resources/RoadBase.mat"))
   AssetDatabase.CreateAsset(new Material(shader),Folder+"Resources/RoadBase.mat");
  if(!File.Exists(SceneFile)){
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   new GameObject("The Empire").AddComponent<Road>();
   if(!EditorSceneManager.SaveScene(scene,SceneFile))throw new IOException(SceneFile);
  } else EditorSceneManager.OpenScene(SceneFile);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(SceneFile,true)};
  PlayerSettings.companyName="Empire Project";
  PlayerSettings.productName="The Empire - First Weeks";
  PlayerSettings.bundleVersion="1.0.1";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1280;
  PlayerSettings.defaultScreenHeight=720;

  AssetDatabase.SaveAssets();
 }
 [MenuItem("The Empire/Build Windows")]
 public static void Windows(){
  Prepare();
  var path=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Builds","Windows");
  Directory.CreateDirectory(path);
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
   scenes=new[]{SceneFile}, locationPathName=Path.Combine(path,"TheEmpire.exe"),
   target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
  });
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
  Debug.Log("EMPIRE BUILD SUCCESS "+path);
 }
}
}
