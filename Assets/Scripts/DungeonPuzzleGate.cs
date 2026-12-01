using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonPuzzleGate : MonoBehaviour
    {
        private DungeonSeal seal;
        private BoxCollider2D blocker;
        private SpriteRenderer view;
        private float phase;
        public void Setup(DungeonSeal target){seal=target;blocker=GetComponent<BoxCollider2D>();view=GetComponent<SpriteRenderer>();}
        private void Update(){if(!seal||!seal.Lit)return;if(blocker.enabled){blocker.enabled=false;DemoAudio.Play("Door");}phase=Mathf.MoveTowards(phase,1,Time.deltaTime*2);float h=Mathf.Lerp(7.6f,.05f,phase);view.size=new Vector2(.55f,h);transform.position=new Vector3(transform.position.x,7.6f-h*.5f,0);if(phase>=1)view.enabled=false;}
    }
}
