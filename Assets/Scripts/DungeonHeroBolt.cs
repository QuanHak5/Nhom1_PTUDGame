using UnityEngine;
namespace BoxPusher
{
    // Swept projectile; wall is resolved before targets beyond the wall, even on a long frame.
    public sealed class DungeonHeroBolt:MonoBehaviour
    {
        private DungeonRun run;private DungeonRoom room;private Vector2 velocity;private float remaining,trailClock;private int damage;private bool pierce,frost,power;private Weapon? receiverWeapon;private Color tint;private float splash;private string impactArt;
        private int infusion,elementRank;private bool specialAction,heavyAction;private float hitRadius=.55f,age;private string artPrefix;private SpriteRenderer visual;private bool pooled;
        public void ConfigureAscension(int e,string prefix,float radius,int rank=1,bool special=false,bool heavy=false){infusion=e;elementRank=rank;specialAction=special;heavyAction=heavy;artPrefix=prefix;hitRadius=radius;age=0;pooled=true;visual=GetComponent<SpriteRenderer>();}
        private void Finish(){if(pooled&&run)run.ReturnBolt(this);else Destroy(gameObject);}
        private readonly System.Collections.Generic.HashSet<DungeonEnemy> hit=new();
        private readonly System.Collections.Generic.List<(DungeonEnemy enemy,float t)> candidates=new();
        public void Setup(DungeonRun owner,DungeonRoom r,Vector2 dir,float speed,float range,int attack,bool piercing,bool ice,Color color,bool charged,float blastRadius=0,string motif="DV06Flash",Weapon? sourceWeapon=null)
        {run=owner;room=r;velocity=dir.normalized*speed;remaining=range;damage=attack;pierce=piercing;frost=ice;tint=color;power=charged;splash=blastRadius;impactArt=motif;receiverWeapon=sourceWeapon;hit.Clear();candidates.Clear();trailClock=0;infusion=0;elementRank=0;specialAction=heavyAction=false;pooled=false;artPrefix=null;hitRadius=.55f;}
        private void Update()
        {
            if(!run||!room){Finish();return;}if(!run.Active)return;
            float dt=Time.deltaTime;if(dt<=0)return;
            Vector2 a=transform.position;float travel=Mathf.Min(remaining,velocity.magnitude*dt);Vector2 d=velocity.normalized*travel,b=a+d;remaining-=travel;
            float wall=run.WallFraction(a,b);
            candidates.Clear();
            foreach(var enemy in room.Enemies)
            {
                if(!enemy||!enemy.Alive||hit.Contains(enemy))continue;
                Vector2 p=enemy.transform.position;if(Vector2.Dot(p-a,d)<0)continue;float t=d.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude):0;
                if(t>=wall||Vector2.Distance(p,a+d*t)>hitRadius||!run.ClearAttackLine(a,p))continue;
                candidates.Add((enemy,t));
            }
            candidates.Sort((x,y)=>x.t.CompareTo(y.t));
            if(receiverWeapon.HasValue&&run.TryArrowReceiver(room,a,b,!pierce&&candidates.Count>0?Mathf.Min(wall,candidates[0].t):wall,receiverWeapon.Value)){Finish();return;}
            foreach(var candidate in candidates)
            {
                var enemy=candidate.enemy;if(!enemy||!enemy.Alive||!hit.Add(enemy))continue;
                Vector2 p=enemy.transform.position;int before=enemy.HP;enemy.Hit(damage,frost);if(enemy.HP<before){enemy.CombatKnockback(a,power?2.7f:1.1f);run.ElementAfterHit(enemy,infusion,damage,room,!pierce||infusion==3,elementRank,specialAction);run.ElementAreaAfterHit(room,p,infusion,elementRank,specialAction,heavyAction);}if(impactArt=="DV06ArrowHit")DemoAudio.Play("V07HitBow");else if(impactArt=="DV06ArcaneHit")DemoAudio.Play("V07HitStaff");if(enemy.HP<before){if(!power)run.RestoreMana(3);run.ImpactBurst(p,tint,power,impactArt);}
                if(splash>0){foreach(var other in room.Enemies)if(other&&other.Alive&&!hit.Contains(other)&&Vector2.Distance(p,other.transform.position)<=splash&&run.ClearAttackLine(p,other.transform.position)){hit.Add(other);other.Hit(Mathf.Max(1,damage/2),frost);other.ApplyElement(infusion,elementRank);}}
                if(!pierce){Finish();return;}
            }
            if(wall<=1f){run.ImpactBurst(a+d*wall,tint,false,impactArt);Finish();return;}
            transform.position=b;age+=dt;if(visual&&artPrefix!=null)visual.sprite=DemoArt.GetSprite(artPrefix+((int)(age*18)%4));trailClock-=dt;
            if(trailClock<=0){trailClock=(power?.035f:.065f)*(PlayerPrefs.GetInt("BPA.ReduceVFX",0)!=0?3f:1f);run.FxPool.Spawn(infusion==1?"P16CFImpactFlame2":infusion==2?"P16CFImpactFrost2":infusion==3?"P16CFImpactStorm2":"P16CFImpactArcane2",a,Vector2.one*(power?.29f:.16f),9,tint,.15f,Vector2.zero);}
            if(remaining<=0||b.x<room.StartX||b.x>room.EndX)Finish();
        }
    }
}
