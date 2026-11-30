using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonProjectile : MonoBehaviour
    {
        private DungeonRun run;
        private DungeonRoom room;
        private Vector2 velocity;
        private int damage;
        private float life=2.4f, remainingRange; private bool rangeLimited;
        public void Setup(DungeonRun owner,DungeonRoom source,Vector2 direction,int amount,float speed=4.8f,float range=0f){run=owner;room=source;room.RegisterBolt20();velocity=direction.normalized*speed;damage=amount;rangeLimited=range>0;remainingRange=range;if(rangeLimited)life=range/Mathf.Max(.01f,speed)+.1f;}
        private void OnDestroy(){if(room)room.ReleaseBolt20();}
        private void Update()
        {
            if(!run || !run.Active)return;
            float dt=Time.deltaTime;life-=dt;
            Vector2 old=transform.position;Vector2 step=velocity*dt;if(rangeLimited){step=Vector2.ClampMagnitude(step,remainingRange);remainingRange=Mathf.Max(0,remainingRange-step.magnitude);}Vector2 next=old+step;
            // Sweep solid terrain and crates; ignore the hero's collider in this check.
            float wall=run.WallFraction(old,next);
            Vector2 delta=next-old,p=run.Hero.transform.position;float t=delta.sqrMagnitude>.00001f?Mathf.Clamp01(Vector2.Dot(p-old,delta)/delta.sqrMagnitude):0;
            if(t<wall&&Vector2.Distance(old+delta*t,p)<.55f){run.Damage(damage,old.x);Destroy(gameObject);return;}
            if(wall<=1||next.x<room.StartX||next.x>room.EndX||life<=0||(rangeLimited&&remainingRange<=.0001f)){Destroy(gameObject);return;}transform.position=next;
        }
    }
}
