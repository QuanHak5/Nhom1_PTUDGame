using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonRuneBox : MonoBehaviour
    {
        public Rune Element {get; private set;}
        public bool Charged {get; private set;}
        public bool Sealed {get; private set;}
        public bool BossBox {get;set;}
        private int puzzleLocks;
        private bool stationOnly20;
        public void RequireStation20(){stationOnly20=true;}
        public bool NeedsSealEnergy {get;private set;}
        public void RequireSealEnergy(){NeedsSealEnergy=true;Charged=false;view.color=new Color(.48f,.48f,.62f);}
        public void ReceiveSealEnergy(){NeedsSealEnergy=false;Charged=true;blink=.45f;view.color=Color.white;}
        public bool Caged=>puzzleLocks>0;
        public void LockPuzzle(){puzzleLocks++;RefreshLocks();}
        public void UnlockPuzzle(){puzzleLocks=Mathf.Max(0,puzzleLocks-1);RefreshLocks();}
        private void RefreshLocks(){if(!body)return;body.linearVelocity=Vector2.zero;body.constraints=RigidbodyConstraints2D.FreezeRotation|(Caged?(RigidbodyConstraints2D.FreezePositionX|RigidbodyConstraints2D.FreezePositionY):CanMove?RigidbodyConstraints2D.None:RigidbodyConstraints2D.FreezePositionX);}
        public bool Carried {get;private set;}
        private Vector2 spawn;
        private Rigidbody2D body;
        private SpriteRenderer view;
        private DungeonRun run;
        private float blink; private LivingAura16 lifeAura;
        public void Setup(DungeonRun owner,Rune element,Vector2 origin)
        {
            run=owner; Element=element; spawn=origin; body=GetComponent<Rigidbody2D>(); view=GetComponent<SpriteRenderer>();
            Charged=element==Rune.Wood||element==Rune.Stone||(int)element>=5;
            view.sprite=DemoArt.GetSprite("P20DBox"+element);
            view.color=Charged?Color.white:new Color(.67f,.67f,.78f);
            body.mass=element==Rune.Stone?6f:element==Rune.Wood?1.65f:element==Rune.Storm?1.85f:element==Rune.Frost?2.15f:2.8f;
            body.linearDamping=element==Rune.Frost?.25f:element==Rune.Storm?.65f:1.1f;
            body.constraints=RigidbodyConstraints2D.FreezeRotation|(CanMove?RigidbodyConstraints2D.None:RigidbodyConstraints2D.FreezePositionX);
        }
        public float Speed => Element==Rune.Wind?3.2f:Element==Rune.Magnet?2.1f:Element==Rune.Stone?1.8f:Element==Rune.Frost?3.15f:Element==Rune.Storm?3.0f:Element==Rune.Flame?2.45f:2.65f;
        public bool CanMove => !Sealed && !Caged && !Carried && (Element!=Rune.Stone || (run && run.Has(Talent.Might)));
        public bool BeginCarry()
        {
            if(!CanMove)return false;Carried=true;body.linearVelocity=Vector2.zero;body.bodyType=RigidbodyType2D.Kinematic;Physics2D.IgnoreCollision(GetComponent<Collider2D>(),run.Hero.GetComponent<Collider2D>(),true);
            return true;
        }
        public bool MoveCarry(Vector2 target)
        {
            if(!Carried)return false;
            Vector2 delta=target-body.position;if(delta.sqrMagnitude<.000001f)return true;var bounds=GetComponent<Collider2D>().bounds;
            foreach(var h in Physics2D.BoxCastAll(body.position,(Vector2)bounds.size*.92f,0,delta.normalized,delta.magnitude))
                if(h.collider&&!h.collider.isTrigger&&h.collider.gameObject!=gameObject&&!h.collider.GetComponent<Player>()&&!(delta.y>0&&h.collider.GetComponent<PlatformEffector2D>()))return false;
            body.position=target;transform.position=target;return true;
        }
        public void EndCarry(){if(!Carried)return;Carried=false;Physics2D.IgnoreCollision(GetComponent<Collider2D>(),run.Hero.GetComponent<Collider2D>(),false);body.bodyType=RigidbodyType2D.Dynamic;body.linearVelocity=Vector2.zero;}
        public void Anchor(Vector2 point)
        {
            run.ReleaseHeld(); Sealed=true; body.linearVelocity=Vector2.zero; body.angularVelocity=0;
            body.position=point; transform.position=point; body.bodyType=RigidbodyType2D.Static;
            view.color=DungeonDesign.RuneColor(Element);
        }
        public void PrechargeBoss(){if(!BossBox)return;Charged=true;view.color=Color.white;}
        // Scoped to the authored Level03 station, never grants a combat talent.
        internal bool ChargeFromCrystalStation(){if(!run||(run.Level!=2&&!stationOnly20)||Sealed||Caged||Carried||Charged||NeedsSealEnergy||(Element!=Rune.Storm&&Element!=Rune.Frost))return false;Charged=true;blink=.35f;view.color=Color.white;return true;}
        // Normal casting requires the selected combat element, not merely ownership of a talent.
        public static bool MatchesCast(Rune rune,int selected)=> (rune==Rune.Flame&&selected==1)||(rune==Rune.Frost&&selected==2)||(rune==Rune.Storm&&selected==3);
        public bool Charge(int selected)
        {
            if(!run||Sealed||Caged||Carried||!MatchesCast(Element,selected))return false;
            if(stationOnly20||run.Level==2&&(Element==Rune.Storm||Element==Rune.Frost))return false;
            if(NeedsSealEnergy || Charged || !run.Has(DungeonDesign.RuneTalent(Element))) return false;
            Charged=true; blink=.35f; view.color=Color.white;
            DemoAudio.Play("Rune"); return true;
        }
        public bool Restore()
        {
            if(!body || Sealed) return true;
            EndCarry();
            if(run&&run.Hero&&Mathf.Abs(run.Hero.transform.position.x-spawn.x)<.85f&&Mathf.Abs(run.Hero.transform.position.y-spawn.y)<.95f){return false;}
            var col=GetComponent<Collider2D>();if(col){var hits=Physics2D.OverlapBoxAll(spawn,(Vector2)col.bounds.size*.76f,0);foreach(var h in hits)if(h&&!h.isTrigger&&h.gameObject!=gameObject&&h.GetComponent<DungeonRuneBox>())return false;}
            body.position=spawn; transform.position=spawn; body.linearVelocity=Vector2.zero; body.angularVelocity=0;return true;
        }
        private void LateUpdate(){
            if(!view||(int)Element<2)return;
            if(!lifeAura)lifeAura=LivingAura16.Attach(transform,view.sortingOrder+1,4);
            int mode=Element==Rune.Flame?0:Element==Rune.Frost?1:Element==Rune.Storm?2:Element==Rune.Wind?3:Element==Rune.Light?4:Element==Rune.Shadow?5:6;
            lifeAura.Show(mode,DungeonDesign.RuneColor(Element),Vector2.one*.86f,Charged&&!Caged);
        }
        private void Update()
        {
            if(Sealed||Carried)return;
            var constraints=RigidbodyConstraints2D.FreezeRotation|(CanMove?RigidbodyConstraints2D.None:RigidbodyConstraints2D.FreezePositionX);
            if(Caged)constraints|=RigidbodyConstraints2D.FreezePositionY;
            if(body.constraints!=constraints)body.constraints=constraints;
            if(transform.position.y < -2.6f) {run.ReleaseHeld(); Restore();}
            if(blink>0){blink-=Time.deltaTime;view.color=Color.Lerp(Color.white,DungeonDesign.RuneColor(Element),Mathf.Clamp01(blink*3));}
        }
    }
}
