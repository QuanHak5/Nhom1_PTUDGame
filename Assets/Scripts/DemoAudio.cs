using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
namespace BoxPusher {
 [RequireComponent(typeof(AudioSource))]
 public sealed class DemoAudio:MonoBehaviour {
  private static DemoAudio current; private AudioSource music,next,sfx,ambient,ui; private AudioSource[] voices;private int voiceIndex;private AudioMixer mixer; private string playing;private string requested;private float requestedAt;private string ambientName="V09Ambient";
  private float fade=1f,outgoingStart,duck=1f,duckUntil;private readonly float[] voiceGain=new float[8];private readonly int[] priority=new int[8];
  public void SetBiome(int level){if(level>=0)ambientName="V10Ambient"+Mathf.Clamp(level,0,9);}
  private readonly Dictionary<string,AudioClip> clips=new();private readonly Dictionary<string,float> last=new();
  // Use the mastered audio catalog. Originals are stored in the separate RC3 archive.
  private AudioClip Clip(string n){if(!clips.TryGetValue(n,out var c)){string key=(n.StartsWith("P15")||n.StartsWith("V10Ambient"))?"R1"+n:n;c=Resources.Load<AudioClip>("Audio/"+key);clips[n]=c;if(!c)Debug.LogWarning("[RC3] Missing audio Audio/"+n);}return c;}
  private void Awake(){current=this;AudioListener.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.LostCore.Volume",.8f));music=GetComponent<AudioSource>();next=gameObject.AddComponent<AudioSource>();sfx=gameObject.AddComponent<AudioSource>();ui=gameObject.AddComponent<AudioSource>();ui.playOnAwake=false;ui.spatialBlend=0;foreach(var a in new[]{music,next}){a.loop=true;a.playOnAwake=false;a.spatialBlend=0;}sfx.playOnAwake=false;sfx.spatialBlend=0;ambient=gameObject.AddComponent<AudioSource>();ambient.loop=true;ambient.playOnAwake=false;ambient.spatialBlend=0;voices=new AudioSource[8];for(int i=0;i<voices.Length;i++){voices[i]=gameObject.AddComponent<AudioSource>();voices[i].playOnAwake=false;voices[i].spatialBlend=0;}mixer=Resources.Load<AudioMixer>("Audio/DungeonMixer");if(mixer){Route(music,"Music");Route(next,"Music");Route(ambient,"Ambient");Route(ui,"UI");foreach(var voice in voices)Route(voice,"SFX");}music.volume=0;next.volume=0;}
  private void Route(AudioSource a,string group){var g=mixer.FindMatchingGroups(group);if(g.Length>0)a.outputAudioMixerGroup=g[0];}
  private float MusicVolume()=>Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.Music",.7f))*.58f*duck;
  public void SetMusic(string name){
   if(!music||playing==name)return;
   var clip=Clip(name);if(!clip)return;
   if(ambient){bool menu=name=="P15MenuMusic"||name=="V08Menu";if(menu)ambient.Stop();else if(!ambient.isPlaying){ambient.clip=Clip(ambientName);if(ambient.clip)ambient.Play();}}
   if(!music.isPlaying&&!next.isPlaying){music.clip=clip;music.volume=MusicVolume();music.Play();playing=name;fade=1;return;}
   // Interrupted transition: keep the louder source, then crossfade into the requested track.
   if(fade<1&&next.volume>music.volume){var tmp=music;music=next;next=tmp;}
   next.Stop();next.clip=clip;next.volume=0;next.Play();outgoingStart=music.volume;fade=0;playing=name;
  }
  public static void RequestMusic(string name){if(!current)return;if(current.requested!=name){current.requested=name;current.requestedAt=Time.unscaledTime;return;}float delay=name.Contains("Boss")?.30f:name.Contains("Explore")?3.2f:.65f;if(Time.unscaledTime-current.requestedAt>=delay)current.SetMusic(name);}
  private void Update(){float dt=Time.unscaledDeltaTime;duck=Mathf.MoveTowards(duck,Time.unscaledTime<duckUntil?.70f:1f,dt*(Time.unscaledTime<duckUntil?7f:1.9f));float v=MusicVolume();sfx.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.SFX",.8f))*.78f;ui.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.UI",.75f))*.64f;ambient.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.Ambient",.55f))*.65f;for(int i=0;i<voices.Length;i++)voices[i].volume=sfx.volume*voiceGain[i];if(fade<1){fade=Mathf.Min(1,fade+dt/1.25f);music.volume=Mathf.Min(v,outgoingStart)*Mathf.Cos(fade*Mathf.PI*.5f);next.volume=v*Mathf.Sin(fade*Mathf.PI*.5f);if(fade>=1){music.Stop();var tmp=music;music=next;next=tmp;}}else music.volume=v;}
  private void OnDestroy(){if(current==this)current=null;}
  public static void PlayUI(string name){if(!current)return;var clip=current.Clip(name);if(!clip)return;current.ui.Stop();current.ui.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("BPA.UI",.75f))*.64f;current.ui.clip=clip;current.ui.Play();}
  private static int Importance(string name){if(name=="Victory"||name=="Defeat"||name=="Warn"||name=="BossStrike"||name=="Hurt"||name=="V11Charged")return 3;if(name=="MirrorTurn"||name=="CageOpen"||name=="KeyPickup"||name=="Rune"||name=="Door")return 2;if(name.StartsWith("R1Step")||name=="P5Step"||name=="Coin")return 0;return 1;}
  public static void Play(string name){if(!current)return;var clip=current.Clip(name);if(!clip)return;float now=Time.unscaledTime;if(current.last.TryGetValue(name,out float t)&&now-t<.05f)return;int pri=Importance(name);int chosen=-1;for(int j=0;j<current.voices.Length;j++){int i=(current.voiceIndex+j)%current.voices.Length;if(!current.voices[i].isPlaying){chosen=i;break;}}if(chosen<0){for(int j=0;j<current.voices.Length;j++){int i=(current.voiceIndex+j)%current.voices.Length;if(current.priority[i]<=pri&&(chosen<0||current.priority[i]<current.priority[chosen]))chosen=i;}}if(chosen<0)return;current.last[name]=now;current.voiceIndex=(chosen+1)%current.voices.Length;current.priority[chosen]=pri;current.voiceGain[chosen]=pri==0?.52f:pri==3?.95f:.72f;var voice=current.voices[chosen];voice.Stop();voice.pitch=pri==3?1f:Random.Range(.94f,1.06f);voice.volume=current.sfx.volume*current.voiceGain[chosen];voice.clip=clip;voice.Play();if(pri==3)current.duckUntil=Mathf.Max(current.duckUntil,now+.42f);}
 }
}
