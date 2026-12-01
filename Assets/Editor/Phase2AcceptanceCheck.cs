using System;
using UnityEditor;
using UnityEngine;
namespace BoxPusher.Editor {
 public static class Phase2AcceptanceCheck {
  [MenuItem("Box Pusher/QA/Phase 2 - Assets Anchors Geometry")]
  public static void Run(){
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
   int count=0,poses=0;
   void Check(string name){var sp=Resources.Load<Sprite>("Art/"+name);if(!sp)throw new Exception("Missing sprite "+name);count++;}
   void Pose(string key){Check("P16Hero"+key);Check("P16Cape"+key);if(!Phase2PoseLibrary.Has(key))throw new Exception("Missing anchors "+key);foreach(bool support in new[]{false,true}){var a=Phase2PoseLibrary.Shoulder(key,1,support);var b=Phase2PoseLibrary.Shoulder(key,-1,support);if(Mathf.Abs(a.x+b.x)>.0001f||Mathf.Abs(a.y-b.y)>.0001f||a.magnitude>(key.StartsWith("Death")?1.1f:.8f))throw new Exception("Invalid anchor "+key);}poses++;}
   string[] states={"Idle","Run","Dash","Jump","Apex","Fall","Land","Double","Climb","Push","Pull","Lift","Carry","Place","Hurt","Death","Victory","Charge","Cast"};
   int[] lengths={8,12,8,6,3,6,6,6,8,8,8,6,8,6,6,10,10,8,8};
   for(int i=0;i<states.Length;i++)for(int j=0;j<lengths[i];j++)Pose(states[i]+j);
   foreach(string w in DungeonWeapons.Arts){foreach(string mode in new[]{"Attack","Charged","Special"})for(int i=0;i<8;i++)Pose(w+mode+i);foreach(string e in new[]{"Flame","Frost","Storm"})Check("P2Material"+w+e);}
   foreach(string n in new[]{"Upper","Fore","Hand"})Check("P2Rig"+n);
   foreach(string e in new[]{"Flame","Frost","Storm"})for(int i=0;i<8;i++)Check("P2Spell"+e+"_"+i);
   for(int i=0;i<4;i++)Check("P2ChainStorm"+i);
   if(count!=619||poses!=285||Phase2PoseLibrary.Count!=poses)throw new Exception("Asset/pose count mismatch");
   foreach(float p in new[]{.30f,.48f,.66f})if(Mathf.Abs(DungeonRun.AttackCycleAt(p,true)-.5f)>.0001f)throw new Exception("Impact timing mismatch");
   if(Mathf.Abs(DungeonRun.AttackCycleAt(.5f,false)-.5f)>.0001f)throw new Exception("Single attack timing mismatch");
   var host=new GameObject("Phase 2 geometry probe");var wall=new GameObject("Temporary wall");
   try {var run=host.AddComponent<DungeonRun>();wall.transform.position=new Vector2(10002,10000);var col=wall.AddComponent<BoxCollider2D>();col.size=new Vector2(.2f,2);Physics2D.SyncTransforms();float clip=run.ClipCombatRange(new Vector2(10000,10000),Vector2.right,4f);if(clip<1.7f||clip>1.95f)throw new Exception("Unexpected wall range "+clip);if(run.ClipCombatRange(new Vector2(10000,10000),Vector2.zero,4f)!=0)throw new Exception("Zero-direction clip mismatch");}
   finally{UnityEngine.Object.DestroyImmediate(wall);UnityEngine.Object.DestroyImmediate(host);}
   Debug.Log("Current hero / Phase 2: 619 sprites, 285 mirrored anchor pairs, impact timing and isolated wall test passed. Playtest still required.");
  }
 }
}
