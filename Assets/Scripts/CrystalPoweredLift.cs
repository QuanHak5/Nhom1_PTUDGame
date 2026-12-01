using UnityEngine;
namespace BoxPusher
{
    [DefaultExecutionOrder(-20)] public sealed class CrystalPoweredLift:MonoBehaviour
    {
        private DungeonRun run;private DungeonSeal source;private Rigidbody2D body;private float bottom,top,wait=1.3f;private bool rising=true;
        public void Setup(DungeonRun owner,DungeonSeal seal,float low,float high){run=owner;source=seal;body=GetComponent<Rigidbody2D>();bottom=low;top=high;}
        private void FixedUpdate(){if(!run||!run.Active||!source||!source.Lit)return;if(wait>0){wait-=Time.fixedDeltaTime;return;}var p=body.position;float dest=rising?top:bottom;float next=Mathf.MoveTowards(p.y,dest,1.1f*Time.fixedDeltaTime);body.MovePosition(new Vector2(p.x,next));if(Mathf.Abs(next-dest)<.001f){rising=!rising;wait=2f;}}
    }
}
