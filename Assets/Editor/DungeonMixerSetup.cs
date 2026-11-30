#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.Audio;
namespace BoxPusher.Editor {
 public static class DungeonMixerSetup {
  [MenuItem("Tools/Box Pusher Dungeon/Create V09 Audio Mixer")]
  public static void Create(){
   const string path="Assets/Resources/Audio/DungeonMixer.mixer";
   if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("Stop Play mode before creating the mixer.");return;}
   if(AssetDatabase.LoadAssetAtPath<AudioMixer>(path)){Debug.Log("DungeonMixer already exists; existing settings preserved.");return;}
   try{
    var t=CurrentAssemblies.GetLoadedAssemblies().Select(a=>a.GetType("UnityEditor.Audio.AudioMixerController",false)).FirstOrDefault(a=>a!=null);
    if(t==null)throw new InvalidOperationException("AudioMixerController unavailable in this editor version.");
    const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
    var make=t.GetMethod("CreateMixerControllerAtPath",flags);var create=t.GetMethod("CreateNewGroup",flags);var add=t.GetMethod("AddChildToParent",flags);
    if(make==null||create==null||add==null)throw new MissingMethodException("Unity editor mixer API differs.");
    var obj=make.Invoke(null,new object[]{path});var master=t.GetProperty("masterGroup",flags)?.GetValue(obj);if(master==null)throw new InvalidOperationException("Master group missing.");
    foreach(var n in new[]{"Music","SFX","Ambient","UI"}){var group=create.Invoke(obj,new object[]{n,false});add.Invoke(obj,new[]{group,master});EditorUtility.SetDirty((UnityEngine.Object)group);}
    EditorUtility.SetDirty((UnityEngine.Object)master);EditorUtility.SetDirty((UnityEngine.Object)obj);AssetDatabase.SaveAssets();AssetDatabase.Refresh();Debug.Log("Dungeon Mixer created. Check groups in Window > Audio > Audio Mixer.");
   }catch(Exception e){Debug.LogWarning("Mixer setup failed: "+e.Message+". Create DungeonMixer manually under Assets/Resources/Audio with Music, SFX, Ambient and UI groups. Runtime AudioSource fallback remains usable.");}
  }
 }
}
#endif
