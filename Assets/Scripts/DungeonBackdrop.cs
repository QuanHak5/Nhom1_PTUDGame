using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonBackdrop : MonoBehaviour
    {
        private Camera cam;
        private SpriteRenderer view;private bool mist;
        public void Setup(Camera camera,bool isMist=false){cam=camera;view=GetComponent<SpriteRenderer>();mist=isMist;}
        private void LateUpdate()
        {
            if(!cam||!view)return;
            float width=cam.orthographicSize*cam.aspect*2f,height=cam.orthographicSize*2f;
            bool fog=view.sprite&&view.sprite.name=="V08Mist";
            float driftX=Mathf.Sin(cam.transform.position.x*(mist?.082f:.041f))*(mist?1.35f:.55f);
            float driftY=Mathf.Clamp((cam.transform.position.y-1f)*(mist?.18f:.09f),-.7f,.7f);
            transform.position=new Vector3(cam.transform.position.x+driftX,cam.transform.position.y+(fog?-1.05f:driftY),0);
            if(fog){view.size=new Vector2(width+4.5f,height+.2f);return;}
            float aspect=view.sprite?view.sprite.rect.width/view.sprite.rect.height:16f/9f;
            float fit=Mathf.Max((width+2.9f)/aspect,height+1.5f);view.size=new Vector2(fit*aspect,fit);
        }
    }
}
