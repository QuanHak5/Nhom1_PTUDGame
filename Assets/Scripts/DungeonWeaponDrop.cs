using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonWeaponDrop:MonoBehaviour
    {
        public int Index{get;private set;} private Vector2 origin;private float age;private DungeonRun run;
        public void Setup(DungeonRun owner,int index,Vector2 pos){run=owner;Index=index;origin=pos+Vector2.down*.20f;transform.position=origin;gameObject.AddComponent<PickupV12>().Setup(run,"[Chuột trái] Nhặt "+DungeonWeapons.Names[index],()=>!claimed,()=>run.CollectWeaponV12(this));}
        internal bool claimed;
        private void Update(){if(!run||!run.Active)return;age+=Time.deltaTime;transform.position=origin+Vector2.up*(.08f*Mathf.Sin(age*4));}
    }
}
