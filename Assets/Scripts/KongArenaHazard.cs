using UnityEngine;
namespace BoxPusher
{
    // Level 09 only: optional environmental danger, inactive during both shield puzzles.
    public sealed class KongArenaHazard:MonoBehaviour
    {
        private DungeonRoom room;
        private SpriteRenderer view;
        private float timer;
        private bool hit, warned;
        public void Setup(DungeonRoom owner){room=owner;view=GetComponent<SpriteRenderer>();view.enabled=false;}
        private void Update()
        {
            if(!room||!room.Run||!room.Run.Active)return;
            var run=room.Run;var boss=room.BossPuzzle;
            if(!boss||!room.BossReady||room.Cleared||boss.Stage!=1||!boss.Unshielded){timer=0;hit=false;warned=false;view.enabled=false;return;}
            timer+=Time.deltaTime;
            if(timer>=7f){timer=0;hit=false;warned=false;}
            // 5 seconds safe, 1.35 seconds warning, .65 seconds live.
            view.enabled=timer>=5f;
            if(!view.enabled)return;
            bool active=timer>=6.35f;
            view.sprite=DemoArt.GetSprite(active?"P4StormStrike":"P4StormWarning");
            view.color=active?Color.white:new Color(1,.66f,.30f,.85f);
            if(!warned){warned=true;DemoAudio.Play("Warn");}
            Vector2 d=(Vector2)run.Hero.transform.position-(Vector2)transform.position;
            if(active&&!hit&&Mathf.Abs(d.x)<=.72f&&Mathf.Abs(d.y)<=1.9f){hit=true;run.Damage(1,transform.position.x);}
        }
    }
}
