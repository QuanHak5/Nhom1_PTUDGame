using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonFx : MonoBehaviour
    {
        public DungeonFxPool Owner;
        private Vector2 velocity;
        private float life,total,initialAlpha;
        private SpriteRenderer view;private Sprite[] frames;private bool pulse;private Vector2 from,to;
        public void SetupPulse(Vector2 start,Vector2 end,float seconds){Setup(Vector2.zero,seconds);pulse=true;from=start;to=end;}
        public void Setup(Vector2 speed,float seconds){pulse=false;frames=null;velocity=speed;life=total=seconds;view=GetComponent<SpriteRenderer>();initialAlpha=view?view.color.a:1f;}
        public void Animate(Sprite[] sequence){frames=sequence;if(view&&frames!=null&&frames.Length>0)view.sprite=frames[0];}
        private void Update()
        {
            float dt=Time.deltaTime;life-=dt;if(life<=0){if(Owner)Owner.Release(this);else Destroy(gameObject);return;}
            if(!pulse&&frames==null){transform.position+=(Vector3)(velocity*dt);velocity.y-=dt*3;}
            if(view){if(frames!=null&&frames.Length>0)view.sprite=frames[Mathf.Clamp(Mathf.FloorToInt((1-life/total)*frames.Length),0,frames.Length-1)];if(pulse)view.size=Vector2.Lerp(from,to,1-life/total);Color c=view.color;c.a=initialAlpha*Mathf.Clamp01(life/total);view.color=c;}
        }
    }
}
