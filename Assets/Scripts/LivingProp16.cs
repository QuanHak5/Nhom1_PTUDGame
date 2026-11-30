using UnityEngine;

namespace BoxPusher
{
    // Only attach to explicitly decorative factory sprites. No dynamic or solid platforms.
    public sealed class LivingProp16 : MonoBehaviour
    {
        private SpriteRenderer view;private Vector3 origin;private Quaternion rotation;private Color tint;private bool swing;
        public void Setup(bool moves){view=GetComponent<SpriteRenderer>();origin=transform.localPosition;rotation=transform.localRotation;tint=view.color;swing=moves;}
        private void LateUpdate(){if(!view)return;float t=Time.time+origin.x*.77f;
            if(swing)transform.localRotation=rotation*Quaternion.Euler(0,0,Mathf.Sin(t*1.7f)*3.8f);
            else{float k=.92f+.08f*Mathf.Sin(t*2.7f);view.color=new Color(tint.r*k,tint.g*k,tint.b*k,tint.a);}
        }
    }
}
