using UnityEngine;

namespace BoxPusher
{
    // One set of renderer-only emitters per actor. Children have no Rigidbody/Collider.
    public sealed class LivingAura16 : MonoBehaviour
    {
        private SpriteRenderer[] dots; private SpriteRenderer glow;
        private readonly Sprite[][] frames=new Sprite[10][];
        private static readonly string[] Kinds={"Ember","Snow","Spark","Leaf","Mote","Wisp","Rune","Dust","Bubble","Fish"};
        private Camera cameraView;private int mode=-1;private Color tint;private Vector2 extent;private bool on;private float qualityCheck;private bool reduced;
        public static LivingAura16 Attach(Transform parent,int order,int count=5){
            var go=new GameObject("Living aura (visual only)");go.transform.SetParent(parent,false);
            var fx=go.AddComponent<LivingAura16>();fx.Init(order,Mathf.Clamp(count,1,8));return fx;
        }
        private void Init(int order,int count){
            cameraView=Camera.main;dots=new SpriteRenderer[count];for(int i=0;i<count;i++){var o=new GameObject("Aura mote "+i);o.transform.SetParent(transform,false);dots[i]=DemoArt.Paint(o,"P16Mote0",Vector2.one*.20f,order);dots[i].enabled=false;}
            var g=new GameObject("Local aura light");g.transform.SetParent(transform,false);glow=DemoArt.Paint(g,"V09Light",Vector2.one,order-1);glow.enabled=false;
        }
        public void Show(int kind,Color color,Vector2 size,bool enabled){
            on=enabled;mode=Mathf.Clamp(kind,0,Kinds.Length-1);tint=color;extent=size;
            if(on&&frames[mode]==null)frames[mode]=LivingWorld16.LoadFrames(Kinds[mode]);
        }
        private void LateUpdate(){
            if(dots==null)return;qualityCheck-=Time.unscaledDeltaTime;if(qualityCheck<=0){qualityCheck=.25f;reduced=PlayerPrefs.GetInt("BPA.ReduceVFX",0)!=0;}
            bool visible=on;if(cameraView){var pos=transform.position-cameraView.transform.position;visible=on&&Mathf.Abs(pos.x)<cameraView.orthographicSize*cameraView.aspect+2&&Mathf.Abs(pos.y)<cameraView.orthographicSize+2;}
            if(glow){glow.enabled=visible&&!reduced;if(glow.enabled){glow.size=extent*1.8f;glow.color=new Color(tint.r,tint.g,tint.b,.12f+.035f*Mathf.Sin(Time.time*3));}}
            float t=Time.time;int count=reduced?1:dots.Length;
            for(int i=0;i<dots.Length;i++){var s=dots[i];s.enabled=visible&&i<count;if(!s.enabled)continue;
                float p=Mathf.Repeat(t*(mode==0?.85f:.49f)+i/(float)dots.Length,1),a=t*2.1f+i*2.39996f;
                float x=Mathf.Cos(a)*extent.x*.46f,y=mode==0?(p-.30f)*extent.y:Mathf.Sin(a)*extent.y*.46f;
                s.transform.localPosition=new Vector3(x,y,0);s.sprite=frames[mode][(int)(t*12+i)%8];s.size=Vector2.one*((mode==2?.23f:.17f)*(.6f+.4f*Mathf.Sin(p*Mathf.PI)));s.color=new Color(1,1,1,.76f*Mathf.Sin(p*Mathf.PI));
            }
        }
    }

}
