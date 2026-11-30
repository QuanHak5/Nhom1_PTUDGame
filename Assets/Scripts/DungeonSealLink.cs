using UnityEngine;
namespace BoxPusher {
    // One-way dependency from an earlier seal: no circular lock, no inventory or gold cost.
    public sealed class DungeonSealLink:MonoBehaviour {
        DungeonRun run; DungeonSeal source; DungeonRuneBox target; bool unlock,charge; SpriteRenderer view;
        public void Setup(DungeonRun owner,DungeonSeal before,DungeonRuneBox crate,bool releases,bool energizes){run=owner;source=before;target=crate;unlock=releases;charge=energizes;view=GetComponent<SpriteRenderer>();if(unlock)target.LockPuzzle();if(charge)target.RequireSealEnergy();}
        private void Update(){if(!run||!run.Active||!source||!target)return;if(!source.Lit){transform.position=target.transform.position+Vector3.up*1.18f;return;}if(unlock)target.UnlockPuzzle();if(charge)target.ReceiveSealEnergy();Vector2 a=source.transform.position,b=target.transform.position,d=b-a;run.FxPool.Spawn("Solid",(a+b)*.5f,new Vector2(d.magnitude,.065f),9,DungeonDesign.RuneColor(source.Element),.40f,Vector2.zero,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);run.Burst(target.transform.position,DungeonDesign.RuneColor(target.Element),18);DemoAudio.Play("Rune");run.Notice(charge?"Ấn đã truyền năng lượng cho hộp liên kết!":"Ấn đã giải phóng hộp liên kết!");view.enabled=false;enabled=false;}
    }
}
