using System;
using UnityEngine;
namespace BoxPusher {
 public sealed class PickupV12:MonoBehaviour {
  private DungeonRun run;private Func<bool> available;private Action collect;
  public string Prompt{get;private set;}
  public bool Available=>available!=null&&available();
  public void Setup(DungeonRun owner,string prompt,Func<bool> valid,Action action){run=owner;Prompt=prompt;available=valid;collect=action;run.RegisterPickup(this);}
  public void Collect(){if(Available)collect?.Invoke();}
  private void OnDestroy(){if(run)run.UnregisterPickup(this);}
 }
}
