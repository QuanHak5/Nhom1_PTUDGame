using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
namespace BoxPusher.Editor {
 public static class RC3AssetAudit {
  static string ReportDir => Path.GetFullPath(Path.Combine(Application.dataPath,"..","QA"));
  static string Csv(string s)=>"\""+(s??"").Replace("\"","\"\"")+"\"";
  static void Need(string name){if(!Resources.Load<Sprite>("Art/"+name))throw new Exception("RC3 sprite missing: "+name);}
  static void Audio(string name){if(!Resources.Load<AudioClip>("Audio/"+name))throw new Exception("RC3 audio missing: "+name);}
  [MenuItem("Tools/Box Pusher/RC3/Validate Active Assets")]
  public static void ValidateActive(){
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play mode.");
   string[] states={"Idle","Run","Dash","Jump","Apex","Fall","Land","Double","Climb","Push","Pull","Lift","Carry","Place","Hurt","Death","Victory","Charge","Cast"};
   int[] counts={8,12,8,6,3,6,6,6,8,8,8,6,8,6,6,10,10,8,8};
   var keys=new List<string>();for(int i=0;i<states.Length;i++)for(int j=0;j<counts[i];j++)keys.Add(states[i]+j);
   foreach(string w in DungeonWeapons.Arts)foreach(string mode in new[]{"Attack","Charged","Special"})for(int j=0;j<8;j++)keys.Add(w+mode+j);
   if(keys.Count!=285||Phase2PoseLibrary.Count!=285)throw new Exception("RC3 pose count mismatch");
   foreach(string key in keys){if(!Phase2PoseLibrary.Has(key))throw new Exception("RC3 anchor missing "+key);for(int o=0;o<4;o++){string pre=o==0?"P16":"R1O"+o;Need(pre+"Hero"+key);Need(pre+"Cape"+key);}}
   for(int o=0;o<4;o++){string pre=o==0?"P16":"R1O"+o;for(int i=0;i<8;i++)Need(pre+"MenuBodyIdle"+i);foreach(string n in new[]{"Upper","Fore","Hand"})Need(o==0?"P2Rig"+n:"RC3Rig"+o+n);}
   for(int i=0;i<8;i++)Need("RC3Vine"+i);
   for(int o=0;o<4;o++)for(int j=0;j<16;j++){Need("RC5Regalia"+o+"Back"+j);Need("RC5Regalia"+o+"Front"+j);}
   foreach(string w in DungeonWeapons.Arts)foreach(string el in new[]{"Arcane","Flame","Frost","Storm"}){Need("P16Material"+w+el);if(el!="Arcane")for(int f=0;f<12;f++)Need("P16Aura"+w+el+f);for(int m=0;m<3;m++)for(int f=0;f<8;f++)Need("P16CFX"+w+el+m+"_"+f);}
   foreach(string b in DungeonDesign.Biomes){Need("P16Tile"+b);Need("RC3Tile"+b+"B");Need("P16Edge"+b);Need("R1Far"+b);Need("R1Atmos"+b);}
   foreach(Rune r in Enum.GetValues(typeof(Rune))){Need("RC2Lever"+r+"On");Need("RC2Lever"+r+"Off");Need("P20DBox"+r);}
   Audio("R1P15MenuMusic");for(int i=0;i<10;i++){Audio("R1P15Explore"+i);Audio("R1P15Combat"+i);Audio("R1V10Ambient"+i);}foreach(int i in new[]{4,6,7,8,9})Audio("R1P15Boss"+i);
   var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();if(scenes.Length!=11||scenes.Any(x=>!AssetDatabase.LoadAssetAtPath<SceneAsset>(x)))throw new Exception("RC3 scene list invalid");
   Directory.CreateDirectory(ReportDir);File.WriteAllText(Path.Combine(ReportDir,"RC3_ActiveAssets.txt"),"PASS: Unity imported active hero/outfits, combat VFX, biome tiles, Box, audio and 11 scenes. This is an import check, not gameplay.\n");
   Debug.Log("RC3 Active Asset check PASS (not Play Mode)");
  }
  [MenuItem("Tools/Box Pusher/RC3/Export Asset Dependency Report")]
  public static void Export(){
   Directory.CreateDirectory(ReportDir);
   var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();
   var deps=new HashSet<string>(AssetDatabase.GetDependencies(scenes,true));
   var assets=AssetDatabase.GetAllAssetPaths().Where(x=>x.StartsWith("Assets/",StringComparison.Ordinal)&&File.Exists(x)).OrderBy(x=>x).ToArray();
   using var writer=new StreamWriter(Path.Combine(ReportDir,"RC3_UnityAssetDependencies.csv"));
   writer.WriteLine("path,guid,bytes,sha256,scene_dependency,classification");
   using var sha=SHA256.Create();
   foreach(string a in assets){using var file=File.OpenRead(a);string hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();bool dynamic=a.Contains("/Resources/");writer.WriteLine(Csv(a)+","+Csv(AssetDatabase.AssetPathToGUID(a))+","+file.Length+","+hash+","+deps.Contains(a)+","+Csv(deps.Contains(a)?"scene dependency":dynamic?"dynamic / verify runtime":"review (not proof of unused)"));}
   Debug.Log("RC3 report: "+ReportDir+". No files removed. Compare hashes to find duplicates; dynamic references need runtime audit.");
  }
  [MenuItem("Tools/Box Pusher/RC3/Toggle Runtime Asset Trace")]
  public static void ToggleTrace(){int value=1-PlayerPrefs.GetInt("BPA.RC3.AssetTrace",0);PlayerPrefs.SetInt("BPA.RC3.AssetTrace",value);Debug.Log("RC3 runtime asset tracing: "+(value!=0?"ON":"OFF")+" (next Play session for cached assets)");}
  public static void Batch(){ValidateActive();Export();}
 }
}
