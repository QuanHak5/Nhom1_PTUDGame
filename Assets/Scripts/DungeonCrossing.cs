using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonCrossing:MonoBehaviour
    {
        private DungeonRoom room;
        private SpriteRenderer view;
        private BoxCollider2D col;
        public void Setup(DungeonRoom source){room=source;view=GetComponent<SpriteRenderer>();col=GetComponent<BoxCollider2D>();view.enabled=false;col.enabled=false;}
        private void Update(){if(room&&room.Open&&!col.enabled){col.enabled=true;view.enabled=true;DemoAudio.Play("Rune");}}
    }
}
