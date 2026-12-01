using UnityEngine;
namespace BoxPusher
{
    // Frames on a decorative renderer; never modifies physics, trigger, or player state.
    public sealed class LivingSurface16 : MonoBehaviour
    {
        private SpriteRenderer view; private Sprite[] frames; private float clock;
        public void Setup(string prefix,int count,float phase){view=GetComponent<SpriteRenderer>();frames=new Sprite[count];for(int i=0;i<count;i++)frames[i]=DemoArt.GetSprite(prefix+i);clock=phase;}
        private void LateUpdate(){if(!view||frames==null)return;clock+=Time.deltaTime*12;var next=frames[Mathf.FloorToInt(Mathf.Repeat(clock,frames.Length))];if(next)view.sprite=next;}
    }
}
