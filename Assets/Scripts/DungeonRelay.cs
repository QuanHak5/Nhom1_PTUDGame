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
        private Level04CircuitPrerequisite level04Circuit;
        public void RequireLevel04Circuit(Level04CircuitPrerequisite circuit) => level04Circuit = circuit;
        public string CircuitHint => level04Circuit && !level04Circuit.Ready ? level04Circuit.Hint : null;
        public bool Lit {get;private set;}
        private DungeonSeal[] kongRequired;
        private string kongName, kongInstruction;
        public string KongHint => string.IsNullOrEmpty(kongName) ? null : kongName + " • " + kongInstruction;

        public void ConfigureKong(string name, string instruction, DungeonRelay previous, params DungeonSeal[] required)
        {
            kongName = name;
            kongInstruction = instruction;
            prerequisite = previous;
            kongRequired = required;
        }

        public void Setup(DungeonRun owner,DungeonSeal seal,float y){target=seal;SetupView(owner,seal.Element,y);}
        internal void SetupSideRelay(DungeonRun owner,DungeonRelay source,float y){prerequisite=source;SetupView(owner,Rune.Wood,y);}
        private void SetupView(DungeonRun owner,Rune rune,float y)
        {run=owner;run.RelaysRC4.Add(this);element=rune;floorY=y;view=GetComponent<SpriteRenderer>();view.sprite=DemoArt.GetSprite("RC2Lever"+element+"Off");view.size=new Vector2(.56f,.68f);view.color=Color.white;}

        private bool PrerequisitesMet()
        {
            if (prerequisite && !prerequisite.Lit) return false;
            if (kongRequired != null)
                foreach (var seal in kongRequired)
                    if (!seal || !seal.Lit) return false;
            return true;
        }

        public bool Nearby=>!Lit&&run&&run.Active&&run.Hero&&run.Hero.Grounded&&Mathf.Abs(run.Hero.transform.position.x-transform.position.x)<=.85f&&Mathf.Abs(run.Hero.transform.position.y-(floorY+.55f))<=.42f;
        public bool TryActivate()
        {
            if (!Nearby || !run.CanTarget(transform.position, .65f)) return false;
            if (CircuitHint is string circuitHint)
            {
                run.Notice(circuitHint);
                DemoAudio.Play("Warn");
                return true;
            }
            if (!PrerequisitesMet())
            {
                var hint = KongHint;
                run.Notice(hint != null ? hint + " • Chưa đủ điều kiện." : "Gạt cần chính giữa hầm trước để dẫn điện tới cần phụ.");
                return true;
            }

            Lit = true;
            view.sprite = DemoArt.GetSprite("RC2Lever" + element + "On");
            run.Burst(transform.position, DungeonDesign.RuneColor(element));
            DemoAudio.Play("Rune");
            if (!target) run.Notice("Cần phụ đã mở kho rêu.");
            else if (kongName != null) run.Notice(kongName + " đã sáng • " + target.RelaysLit + "/" + target.RelayCount);
            else run.Notice("Đã bật cần gạt " + DungeonDesign.RuneName(element) + " • " + target.RelaysLit + "/" + target.RelayCount + ". Đủ điều kiện rồi mới neo Box.");
            return true;
        }
    }
}
