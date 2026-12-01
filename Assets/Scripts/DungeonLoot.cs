using UnityEngine;
namespace BoxPusher
{
    // Pickups cannot fall into pits or be lost to physics. They remain until collected.
    public sealed class DungeonLoot : MonoBehaviour
    {
        private DungeonRoom room; private int gold,keyId; private bool key; private Vector2 origin; private float age; private SpriteRenderer view;
        public void Setup(DungeonRoom owner,int value,bool isKey,Vector2 position,int id=-1)
        {room=owner;keyId=id;gold=value;key=isKey;origin=position;view=GetComponent<SpriteRenderer>();if(key)gameObject.AddComponent<PickupV12>().Setup(room.Run,"[Chuột trái] Nhặt chìa khóa",()=>!collected,Collect);}
        private bool collected;
        private void Collect(){if(collected)return;collected=true;room.CollectKey(keyId);DemoAudio.Play("KeyPickup");Destroy(gameObject);}
        private void Update()
        {
            if(!room || !room.Run.Active)return;
            age+=Time.deltaTime; Vector2 hero=room.Run.Hero.transform.position; Vector2 p=transform.position;
            if(!key&&Vector2.Distance(hero,p)<2.2f)p=Vector2.MoveTowards(p,hero,Time.deltaTime*7f);
            else p=origin+Vector2.up*(.12f*Mathf.Sin(age*5));
            transform.position=p; if(view){if(!key)view.flipX=Mathf.Sin(age*6)<0;else view.color=Color.Lerp(new Color(1,.8f,.35f),Color.white,.5f+.5f*Mathf.Sin(age*5));}
            if(key||Vector2.Distance(hero,p)>.48f)return;
            room.Run.Gain(gold);room.Run.Notice("Nhặt +"+gold+" vàng");
            DemoAudio.Play(key?"KeyPickup":"Coin");Destroy(gameObject);
        }
    }
}
