using UnityEngine;
namespace TheEmpire {
public sealed partial class Road {
 bool eyes;
 Unit hidden;
 float azimuth,pitch,stepAt;
 AudioClip buildClip,footfall,relay;
 AudioSource nature;
 AudioClip[] loops;
 string[] voices=new string[0];
 void LoadExtras(){
  voices=System.Array.FindAll(Resources.Load<TextAsset>("Voices").text.Replace("\r","").Split('\n'),l=>l.Contains("|"));
  buildClip=Resources.Load<AudioClip>("Build");footfall=Resources.Load<AudioClip>("Step");relay=Resources.Load<AudioClip>("Relay");
  loops=new[]{Resources.Load<AudioClip>("Dawn"),Resources.Load<AudioClip>("Crickets"),Resources.Load<AudioClip>("Rain")};
  nature=cam.gameObject.AddComponent<AudioSource>();nature.loop=true;nature.playOnAwake=false;
 }
 void Soundscape(){
  var clip=loops[(Current==1||Current==6)?2:daylight<.3f?1:0];
  if(nature.clip!=clip){nature.clip=clip;nature.Play();}
  nature.volume=sound.volume*((Current==1||Current==6)?.59f:.82f);
  if(active.Moving&&clock>=stepAt&&(eyes||Vector3.Distance(cam.transform.position,active.pos)<23)){
   stepAt=clock+(active.quiet?.48f:.33f);Cue(footfall,eyes?.48f:.21f);
  }
 }
 void ExitEyes(){
  if(hidden!=null&&hidden.root&&!hidden.dead)hidden.root.gameObject.SetActive(true);
  hidden=null;eyes=false;Shader.SetGlobalFloat("_Eye",0);
 }
 void EnterEyes(){
  ExitEyes();eyes=true;azimuth=active.root.eulerAngles.y;pitch=4;follow=true;drag=false;wheel=false;
 }
 bool ExtraInput(){
  if(page==12){if(Input.GetKeyDown(KeyCode.Escape))page=11;return true;}
  if(page==10||page==11){
   if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(page==10?KeyCode.F6:KeyCode.F7))page=2;
   return true;
  }
  if(page!=2||wheel||big)return false;
  if(Input.GetKeyDown(KeyCode.F6)){OpenExtra(10);return true;}
  if(Input.GetKeyDown(KeyCode.F7)){OpenExtra(11);return true;}
  if(Input.GetKeyDown(KeyCode.F8)||eyes&&Input.GetKeyDown(KeyCode.Escape)){
   if(eyes)ExitEyes();else EnterEyes();View();return true;
  }
  if(eyes&&Input.GetMouseButton(1)){
   azimuth+=Input.GetAxisRaw("Mouse X")*2.7f;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.7f,-74,75);
  }
  return false;
 }
 void EyeView(){
  if(!eyes||active==null)return;
  if(hidden!=active){if(hidden!=null)EnterEyes();hidden=active;hidden.root.gameObject.SetActive(false);}
  Shader.SetGlobalFloat("_Eye",1);
  var a=active;var eye=a.pos+Vector3.up*(1.64f*a.root.localScale.y-.75f*a.mind.seat+(a.Moving?.024f*Mathf.Sin(2*a.phase):0));
  cam.transform.SetPositionAndRotation(eye,Quaternion.Euler(pitch,azimuth,0));
 }
 int Current=>settlement.end>clock?settlement.weather:0;
 string WeatherName=>Current==0?(daylight<.3f?"Ночь":"Ясно"):new[]{"","Ливень","Дым","Эфир","Жара","Холод","Ураган","Засуха"}[Current];
 void SunPath(){
  float arc=(dusk-360)/780;
  float elevation=Mathf.Max(6,Mathf.Sin(Mathf.PI*Mathf.Clamp01(arc))*57);
  sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(24,elevation,daylight),-110+arc*172,0);
  sun.intensity=(.43f+daylight*.84f)*((Current==1||Current==6)?.64f:1);
  sun.color=Color.Lerp(C(0x86a5d6),Color.Lerp(C(0xff9a5c),C(0xffe6bf),Mathf.Clamp01(elevation/31)),daylight);
  Shader.SetGlobalFloat("_Wet",(Current==1||Current==6)?1:0);Shader.SetGlobalFloat("_Smoke",Current==2?1:0);
 }
}
}
