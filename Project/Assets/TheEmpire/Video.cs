using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace TheEmpire {
public sealed partial class Road {
 UniversalAdditionalCameraData cameraData;
 void RenderOptions(){
  if(!cameraData){
   cameraData=cam.GetUniversalAdditionalCameraData();
   var vol=gameObject.AddComponent<Volume>();vol.isGlobal=true;
   vol.sharedProfile=ScriptableObject.CreateInstance<VolumeProfile>();
   var grade=vol.sharedProfile.Add<ColorAdjustments>(true);
   grade.contrast.Override(13);grade.saturation.Override(-18);
   var edge=vol.sharedProfile.Add<Vignette>(true);edge.intensity.Override(.24f);
  }
  cameraData.renderPostProcessing=options[6]!=0;
  cameraData.antialiasing=options[4]==3?AntialiasingMode.FastApproximateAntialiasing:AntialiasingMode.None;
  if(options[4]==3)cameraData.renderPostProcessing=true;
  var rp=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
  if(rp&&!Application.isEditor){
   rp.renderScale=.7f+.1f*options[2];
   rp.msaaSampleCount=options[4]==1?2:options[4]==2?4:1;
  }
 }
}
}
