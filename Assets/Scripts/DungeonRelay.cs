using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonRelay : MonoBehaviour
    {
        private DungeonRun run;
        private DungeonSeal target;
        private float floorY; private SpriteRenderer view;
        private Level04CircuitPrerequisite level04Circuit;
        public void RequireLevel04Circuit(Level04CircuitPrerequisite prerequisite){level04Circuit=prerequisite;}
        public string CircuitHint=>level04Circuit&&!level04Circuit.Ready?level04Circuit.Hint:null;
        public bool Lit {get;private set;}
        public void Setup(DungeonRun owner,DungeonSeal seal,float y){run=owner;run.RelaysRC4.Add(this);target=seal;floorY=y;view=GetComponent<SpriteRenderer>();view.sprite=DemoArt.GetSprite("RC2Lever"+target.Element+"Off");view.size=new Vector2(.56f,.68f);view.color=Color.white;}
        public bool Nearby=>!Lit&&run&&run.Active&&run.Hero&&run.Hero.Grounded&&Mathf.Abs(run.Hero.transform.position.x-transform.position.x)<=.85f&&Mathf.Abs(run.Hero.transform.position.y-(floorY+.55f))<=.42f;
        public bool TryActivate(){
            if(!Nearby||!run.CanTarget(transform.position,.65f))return false;
            if(level04Circuit&&!level04Circuit.Ready){run.Notice(level04Circuit.Hint);DemoAudio.Play("Warn");return true;}
            Lit=true;view.sprite=DemoArt.GetSprite("RC2Lever"+target.Element+"On");
            run.Burst(transform.position,DungeonDesign.RuneColor(target.Element));DemoAudio.Play("Rune");
            run.Notice("Đã bật cần gạt "+DungeonDesign.RuneName(target.Element)+" • "+target.RelaysLit+"/"+target.RelayCount+". Đủ điều kiện rồi mới neo Box.");return true;
        }
    }
}
