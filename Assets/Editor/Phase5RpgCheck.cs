#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace BoxPusher.Editor {
 public static class Phase5RpgCheck {
  [MenuItem("Box Pusher/QA/Phase 5 - RPG and Save")]
  public static void Run(){
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
   const BindingFlags priv=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
   var t=typeof(DungeonRun);var host=new GameObject("Phase5 isolated QA");var prefix="BPA.QA.Phase5."+Guid.NewGuid().ToString("N")+".";
   string[] keys=(string[])t.GetMethod("ProgressKeys",priv).Invoke(null,null);
   string TimeKey(int i)=>(string)t.GetMethod("TimeKey",priv).Invoke(null,new object[]{i});
   void Need(bool value,string text){if(!value)throw new Exception(text);}
   try{
    var run=host.AddComponent<DungeonRun>();var ranks=t.GetField("forgeRanks",priv);var masteries=t.GetField("masteries",priv);var own=t.GetField("weapons",priv);
    object Invoke(string name,int i)=>t.GetMethod(name,priv).Invoke(run,new object[]{i});
    for(int i=0;i<6;i++){
     Need(Resources.Load<Sprite>("Art/P5Special"+DungeonWeapons.Arts[i])!=null,"Missing special icon "+i);
     for(int r=0;r<=4;r++){
      ranks.SetValue(run,r<<(i*3));own.SetValue(run,1<<i);Need((int)Invoke("Rank",i)==r,"Rank decode mismatch");Need((bool)Invoke("OwnWeapon",i),"Ownership mismatch");
      int mana=DungeonWeapons.ManaCost[i]-(r>=3?(i==(int)Weapon.Staff?6:i==(int)Weapon.Axe?5:0):0);Need((int)Invoke("SpecialMana",i)==mana,"Mana mismatch");
      foreach(int m in new[]{0,32}){masteries.SetValue(run,m);Need(Mathf.Abs((float)Invoke("SpecialDuration",i)-((m==32?4f:5.5f)-(r==4?.45f:0)))<.001f,"Cooldown mismatch");}
      Need(Mathf.Abs((float)Invoke("RecoveryFor",i)-DungeonWeapons.Recovery[i]*(i==(int)Weapon.Saber&&r>=3?.85f:1f))<.001f,"Recovery mismatch");
     }
    }
    Need(Resources.Load<AudioClip>("Audio/P5Step")!=null,"Missing footstep");
    PlayerPrefs.SetInt(prefix+"gold",123);PlayerPrefs.SetInt(prefix+"forgeRanks",56);PlayerPrefs.SetFloat(prefix+"challenge2L4",12.375f);
    string json=(string)t.GetMethod("CaptureProgress",priv).Invoke(null,new object[]{prefix});
    PlayerPrefs.SetInt(prefix+"gold",999);PlayerPrefs.SetInt(prefix+"skills",88);PlayerPrefs.SetFloat(prefix+"challenge2L4",7f);
    Need((bool)t.GetMethod("RestoreSnapshot",priv).Invoke(null,new object[]{prefix,json}),"Restore failed");
    Need(PlayerPrefs.GetInt(prefix+"gold")==123&&PlayerPrefs.GetInt(prefix+"forgeRanks")==56&&!PlayerPrefs.HasKey(prefix+"skills")&&Mathf.Abs(PlayerPrefs.GetFloat(prefix+"challenge2L4")-12.375f)<.001f,"Save roundtrip failed");
    Need(!(bool)t.GetMethod("RestoreSnapshot",priv).Invoke(null,new object[]{prefix,"{}"}),"Invalid save accepted");
    Debug.Log("Phase 5 isolated QA: 6 sprites, footstep, 30 rank states, 60 cooldown cases and temporary save roundtrip passed. Actual gameplay still requires Play Mode.");
   }finally{foreach(string k in keys)PlayerPrefs.DeleteKey(prefix+k);for(int i=0;i<40;i++)PlayerPrefs.DeleteKey(prefix+TimeKey(i));PlayerPrefs.Save();UnityEngine.Object.DestroyImmediate(host);}
  }
 }
}
#endif
