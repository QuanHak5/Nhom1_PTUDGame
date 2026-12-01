using UnityEngine;
namespace BoxPusher
{
    [DefaultExecutionOrder(-20)]
    public sealed class DungeonFerry:MonoBehaviour
    {
        private DungeonRoom room;
        private Rigidbody2D body;
        private float left,right,wait=1.1f;
        private bool forward=true;
        public float CarrySpeed{get;private set;}
        public void Setup(DungeonRoom source,float from,float to){room=source;left=from;right=to;body=GetComponent<Rigidbody2D>();}
        private void FixedUpdate()
        {
            CarrySpeed=0;if(!room||!room.Open)return;
            if(wait>0){wait-=Time.fixedDeltaTime;return;}
            Vector2 p=body.position;float dest=forward?right:left;float next=Mathf.MoveTowards(p.x,dest,2.1f*Time.fixedDeltaTime);CarrySpeed=(next-p.x)/Time.fixedDeltaTime;
            body.MovePosition(new Vector2(next,p.y));
            if(Mathf.Abs(next-dest)<.001f){forward=!forward;wait=1.1f;}
        }
    }
}
