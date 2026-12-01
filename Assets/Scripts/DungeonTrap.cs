using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonTrap:MonoBehaviour
    {
        private DungeonRun run;
        private SpriteRenderer view;
        private float phase;
        public void Setup(DungeonRun owner,float offset){run=owner;phase=offset;view=GetComponent<SpriteRenderer>();}
        private void Update()
        {
            if(!run||!run.Active)return;phase+=Time.deltaTime;
            float t=phase%3.2f;bool active=t>=1.65f&&t<2.65f;
            view.size=new Vector2(.82f,active?.56f:.13f);view.color=active?Color.white:t>1.15f&&t<1.65f?new Color(1,.48f,.45f):new Color(.65f,.65f,.75f);
            if(run.Level>=3){foreach(var box in run.Crates)if(box&&(box.Element==Rune.Stone||box.Element==Rune.Frost&&box.Charged&&(run.Level==3||run.Level==4))&&!box.Carried&&!box.Caged&&Mathf.Abs(box.transform.position.x-transform.position.x)<.85f&&Mathf.Abs(box.transform.position.y-transform.position.y)<.95f){view.color=new Color(.45f,.8f,.65f);view.size=new Vector2(.82f,.13f);return;}}
            Vector2 p=run.Hero.transform.position;
            if(active&&Mathf.Abs(p.x-transform.position.x)<.52f&&p.y<.95f&&p.y>-.2f)run.Damage(1,transform.position.x);
        }
    }
}
