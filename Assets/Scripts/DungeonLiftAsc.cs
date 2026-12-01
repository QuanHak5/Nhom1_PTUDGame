using UnityEngine;
namespace BoxPusher {
 [DefaultExecutionOrder(-20)] public sealed class DungeonLiftAsc:MonoBehaviour {
  DungeonRun run; Rigidbody2D body; float bottom,top,wait; bool rising;
  public void Setup(DungeonRun owner,float low,float high){run=owner;body=GetComponent<Rigidbody2D>();bottom=low;top=high;wait=.4f;rising=false;}
  void FixedUpdate(){if(!run||!run.Active||!run.Hero)return;Vector2 p=body.position;bool near=Mathf.Abs(run.Hero.transform.position.x-p.x)<2f&&Mathf.Abs(run.Hero.transform.position.y-p.y)<2.5f;
   if(!near)return;if(wait>0){wait-=Time.fixedDeltaTime;return;}float next=Mathf.MoveTowards(p.y,rising?top:bottom,1.25f*Time.fixedDeltaTime);body.MovePosition(new Vector2(p.x,next));if(Mathf.Abs(next-(rising?top:bottom))<.001f){rising=!rising;wait=1.35f;}}
 }
}
