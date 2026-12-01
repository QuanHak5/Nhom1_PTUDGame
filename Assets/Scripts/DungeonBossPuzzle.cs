using UnityEngine;
namespace BoxPusher
{
    // RC4 boss circuit reuses validated arena positions and the free combat box.
    public sealed class DungeonBossPuzzle:MonoBehaviour
    {
        private DungeonRun run;private DungeonRuneBox box;private SpriteRenderer first,second,core;private int stage;private float dwell;private bool primed,secondStep,armed;
        public bool Unshielded{get;private set;}
        public int Stage=>stage;
        private bool Final=>run.Level==9&&run.Rooms.Count>1&&run.Rooms[1].BossPuzzle==this;
        public int Phases=>Final?3:2;
        private bool Dual=>run.Level==8||Final&&stage==2;
        private bool Manual=>run.Level==6||run.Level==7||Final&&stage==2;
        private SpriteRenderer Plate=>((stage%2==0)^secondStep)?first:second;
        private string PlateName=>Plate==first?"I":"II";
        public string Hint=>Unshielded?"Giáp boss đã vỡ! Tấn công và né tín hiệu đỏ.":armed?(run.Level==6?"Tinh thể đã nóng • click lõi để phá kết giới.":run.Level==7?"Nguồn sáng đã nạp • click lăng kính phá bóng tối.":"Mạch Hư Vô đã đủ • click lõi để kết thúc kết giới."):run.Level==4?"Làm nguội lõi: giữ Box Băng trên ấn "+PlateName+".":Dual?((run.Level>=8&&secondStep)?"Nửa mạch đã sáng: chuyển Box "+DungeonDesign.RuneName(box.Element)+" lên ấn "+PlateName+"; giữ yên 0,30 giây.":"Nối mạch: đặt Box "+DungeonDesign.RuneName(box.Element)+" lên ấn "+PlateName+" rồi chuyển sang ấn sáng tiếp theo."):"Đưa Box "+DungeonDesign.RuneName(box.Element)+" lên ấn "+PlateName+".";
        public void Setup(DungeonRun owner,DungeonRuneBox crate,SpriteRenderer a,SpriteRenderer b){run=owner;box=crate;first=a;second=b;
            if(owner.Level==6||owner.Level==7||owner.Level==9){var o=new GameObject("Lõi phá giáp tương tác RC4");o.transform.SetParent(transform,false);o.transform.position=(a.transform.position+b.transform.position)*.5f+Vector3.up*.75f;core=DemoArt.Paint(o,"DReceiver",Vector2.one*.58f,8,new Color(.36f,.45f,.62f));core.enabled=owner.Level!=9;}
            Refresh();}
        public void NextPhase(){if(stage>=Phases-1)return;stage++;Unshielded=false;dwell=0;primed=false;secondStep=false;armed=false;Refresh();if(run.Level==8||run.Level==9){run.Burst((first.transform.position+second.transform.position)*.5f,DungeonDesign.RuneColor(box.Element),16);DemoAudio.Play("Warn");run.Notice("PHA "+(stage+1)+"/"+Phases+" • Giáp tái tạo! "+Hint);}else run.Notice("Boss tái tạo giáp! "+Hint);}
        private void Refresh(){first.color=Plate==first?new Color32(255,209,90,255):new Color32(115,111,127,255);second.color=Plate==second?new Color32(83,230,255,255):new Color32(115,111,127,255);if(core){core.enabled=Manual;core.color=armed?Color.green:new Color(.36f,.45f,.62f);}if((run.Level==8||run.Level==9)&&primed){var completed=Plate==first?second:first;completed.color=new Color(.26f,.82f,.48f); }}
        private void BreakShield(){Unshielded=true;Plate.color=Color.green;if(core)core.color=Color.green;run.Burst(Plate.transform.position,Color.cyan,16);DemoAudio.Play("Rune");run.Notice("Giáp boss bị phá! Tấn công ngay.");}
        public bool TryActivateRC4(){if(!armed||Unshielded||!Manual||!core||!run||!run.Active||!run.Hero||Vector2.Distance(run.Hero.transform.position,core.transform.position)>1.65f||!run.CanTarget(core.transform.position,.65f))return false;BreakShield();return true;}
        private void FixedUpdate(){if(!run||!run.Active||Unshielded||armed||!box)return;
            // Prevent activating before entering the arena; boss preparation remains free of mana or purchased skills.
            if(run.Rooms.Count<2||!run.Rooms[1].BossReady)return;
            Vector2 p=box.transform.position,t=Plate.transform.position;var rb=box.GetComponent<Rigidbody2D>();bool on=!box.Carried&&Mathf.Abs(p.x-t.x)<.48f&&Mathf.Abs(box.GetComponent<Collider2D>().bounds.min.y-t.y)<.18f&&rb.linearVelocity.sqrMagnitude<.45f;
            dwell=on?dwell+Time.fixedDeltaTime:0;if(dwell<(run.Level==4?.65f:.30f))return;
            if(Dual&&!primed){primed=true;secondStep=true;dwell=0;Refresh();DemoAudio.Play("Rune");run.Notice("Đã nối nửa mạch! Chuyển Box sang ấn "+PlateName+".");return;}
            if(Manual){armed=true;Refresh();DemoAudio.Play("Rune");run.Notice(Hint);return;}BreakShield();}
    }
}
