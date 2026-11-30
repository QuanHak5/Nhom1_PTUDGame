using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonCage:MonoBehaviour
    {
        private DungeonRoom room;private DungeonRuneBox crate;private SpriteRenderer view;private bool opened;private int keyId;private SpriteRenderer marker;
        public int KeyId=>keyId;
        public bool Nearby=>!opened&&Vector2.Distance(room.Run.Hero.transform.position,transform.position)<1.8f;
        public void Setup(DungeonRoom owner,DungeonRuneBox box){room=owner;keyId=room.RegisterCage(this);crate=box;crate.LockPuzzle();view=GetComponent<SpriteRenderer>();var o=new GameObject("Ký hiệu lồng chìa vàng");o.transform.SetParent(transform,false);o.transform.localPosition=Vector2.up*.92f;marker=DemoArt.Paint(o,"DKey",Vector2.one*.38f,9); }
        public bool TryOpen()
        {
            if(!Nearby||!room.Run.CanTarget(transform.position))return false;
            if(!room.HasCageKey(keyId)){room.Run.Notice(room.IsSealKey(keyId)?"Lồng vàng: tìm chìa khóa từ ấn cổ ngữ liên kết.":"Lồng vàng: hạ quái giữ chìa, tìm chìa vàng ở kho tầng cao.");return true;}
            opened=true;if(marker)marker.enabled=false;crate.UnlockPuzzle();view.enabled=false;var blocker=GetComponent<BoxCollider2D>();if(blocker)blocker.enabled=false;DemoAudio.Play("CageOpen");room.Run.Notice(crate.Caged?"Đã mở lồng sắt. Còn khóa ánh sáng.":"Đã mở lồng sắt. Đưa hộp đến ấn!");return true;
        }
    }
}
