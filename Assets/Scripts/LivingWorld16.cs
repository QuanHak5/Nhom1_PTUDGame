using UnityEngine;

namespace BoxPusher
{
    // Scene-local, bounded decorative particles. No physics or gameplay state is written.
    public sealed class LivingWorld16 : MonoBehaviour
    {
        private const int Capacity=32;
        private Camera cam; private int level; private SpriteRenderer[] dots;
        private readonly Sprite[][] frames=new Sprite[2][];
        private readonly string[] primary={"Dust","Leaf","Mote","Ember","Snow","Spark","Fish","Wisp","Rune","Mote"};
        private readonly string[] secondary={"Mote","Mote","Bubble","Dust","Mote","Rune","Bubble","Dust","Wisp","Rune"};
        private float clock,qualityCheck; private bool reduced;
        public void Setup(Camera camera,int index)
        {
            cam=camera;level=index;int i=Mathf.Clamp(index,0,9);
            frames[0]=LoadFrames(primary[i]);frames[1]=LoadFrames(secondary[i]);
            dots=new SpriteRenderer[Capacity];
            for(int n=0;n<Capacity;n++){
                var go=new GameObject("Living atmosphere "+n);go.transform.SetParent(transform,false);
                dots[n]=DemoArt.Paint(go,"P16"+primary[i]+"0",Vector2.one*.18f,-18);
            }
        }
        internal static Sprite[] LoadFrames(string kind){var a=new Sprite[8];for(int i=0;i<8;i++)a[i]=DemoArt.GetSprite("P16"+kind+i);return a;}
        private void LateUpdate(){
            if(!cam||dots==null)return;float dt=level<0?Time.unscaledDeltaTime:Time.deltaTime;clock+=dt;qualityCheck-=Time.unscaledDeltaTime;
            if(qualityCheck<=0){qualityCheck=.3f;reduced=PlayerPrefs.GetInt("BPA.ReduceVFX",0)!=0;}
            float w=cam.orthographicSize*cam.aspect*2,h=cam.orthographicSize*2;int count=reduced?10:Capacity;
            for(int n=0;n<Capacity;n++){
                var s=dots[n];s.enabled=n<count;if(n>=count)continue;
                bool alt=n%3==0;float k=n*.6180339f;float t=clock*(.17f+.025f*(n%5));float x=Mathf.Repeat(k+(level==6&&!alt?t*.38f:Mathf.Sin(clock*.3f+k*9)*.08f),1)-.5f;
                bool fall=level==1||level==4;float y=Mathf.Repeat(k*2.13f+(fall?-t:t)*.43f,1)-.5f;
                if(level==6&&!alt)y=.12f+.14f*Mathf.Sin(n*.66f+clock*.35f)+.04f*Mathf.Sin(clock*1.5f+n);
                float size=level==6&&!alt?.40f:.13f+.035f*(n%4);s.size=Vector2.one*size;
                s.transform.position=new Vector3(cam.transform.position.x+x*(w+1),cam.transform.position.y+y*(h+.7f),0);
                s.sprite=frames[alt?1:0][(int)(clock*7+n)%8];
                s.color=new Color(1,1,1,(level==6&&!alt?.55f:.30f)*(.7f+.3f*Mathf.Sin(clock*1.2f+n)));
            }
        }
    }

}
