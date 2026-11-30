using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonRelay : MonoBehaviour
    {
        private DungeonRun run;
        private DungeonSeal target;
        private DungeonRelay prerequisite;
        private Rune element;
        private float floorY; private SpriteRenderer view;
        public bool Lit {get;private set;}
        public void Setup(DungeonRun owner,DungeonSeal seal,float y){target=seal;SetupView(owner,seal.Element,y);}
        internal void SetupSideRelay(DungeonRun owner,DungeonRelay source,float y){prerequisite=source;SetupView(owner,Rune.Wood,y);}
        private void SetupView(DungeonRun owner,Rune rune,float y)
        {run=owner;run.RelaysRC4.Add(this);element=rune;floorY=y;view=GetComponent<SpriteRenderer>();view.sprite=DemoArt.GetSprite("RC2Lever"+element+"Off");view.size=new Vector2(.56f,.68f);view.color=Color.white;}
        public bool Nearby=>!Lit&&run&&run.Active&&run.Hero&&run.Hero.Grounded&&Mathf.Abs(run.Hero.transform.position.x-transform.position.x)<=.85f&&Mathf.Abs(run.Hero.transform.position.y-(floorY+.55f))<=.42f;
        public bool TryActivate(){
            if(!Nearby||!run.CanTarget(transform.position,.65f))return false;
            if(prerequisite&&!prerequisite.Lit){run.Notice("Gạt cần chính giữa hầm trước để dẫn điện tới cần phụ.");return true;}
            Lit=true;view.sprite=DemoArt.GetSprite("RC2Lever"+element+"On");
            run.Burst(transform.position,DungeonDesign.RuneColor(element));DemoAudio.Play("Rune");
            run.Notice(target?"Đã bật cần gạt "+DungeonDesign.RuneName(element)+" • "+target.RelaysLit+"/"+target.RelayCount+". Đủ điều kiện rồi mới neo Box.":"Cần phụ đã mở kho rêu.");return true;
        }
    }
}
