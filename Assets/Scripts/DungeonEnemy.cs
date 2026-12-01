using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonEnemy : MonoBehaviour
    {
        private DungeonRoom room;
        private Foe kind;
        private SpriteRenderer view; private LivingAura16 idleAura; private float livingPhase;
        private Vector2 origin;
        private float minX,maxX,phase,attackWait,flash,slow,windup;
        private int maxHp;
        private int hp;
        private float direction=1;
        private float stagger;
        private SpriteRenderer shieldView;
        public Foe KindRC4=>kind;public bool IsBoss=>kind==Foe.Guardian;public int HP=>Mathf.Max(0,hp);public int MaxHP=>maxHp;
        private bool dead; private float deathTimer; private int attackPattern; private float recovery; private Vector2 lockedAim;
        private Vector2 lockedTarget;
        private SpriteRenderer campaignWarning,normalWarning20;
        private float recoveryTotal20=.33f;
        public bool AttackBusy20=>Alive&&(windup>0||recovery>0);
        public bool Alive=>!dead;
        public bool ElementVulnerable=>Alive&&(kind!=Foe.Guardian||!room.BossPuzzle||room.BossReady&&room.BossPuzzle.Unshielded);
        private float burn,burnTick,electric,freeze,freezeRecovery,knock,flameSplashCooldown,reactionCooldown1;private int iceMarks;
        public void ApplyElement(int e,int rank=1){if(!ElementVulnerable||e==0||rank<=0)return;
            // Cross-element reaction on normal foes only; never bypass a boss phase or puzzle lock.
            if(!IsBoss&&reactionCooldown1<=0){bool melt=e==1&&(freeze>0||iceMarks>0||slow>0),quench=e==2&&burn>0,conduct=e==3&&room.Run.OnWater20(transform.position);
                if(melt||quench||conduct){reactionCooldown1=.85f;if(melt){freeze=0;iceMarks=0;slow=0;}if(quench)burn=0;Hit(1);room.Run.ImpactBurst(transform.position,conduct?DungeonRun.CombatColor(3):new Color32(201,224,237,255),false,conduct?"DV06ThunderHit":"DV06ArcaneHit");if(dead)return;}}
            if(e==1){if(burn<=0)burnTick=.65f;burn=Mathf.Max(burn,rank>=2?3.1f:2.1f);}
            else if(e==2){slow=Mathf.Max(slow,rank>=2?3f:2.1f);if(rank>=3&&!IsBoss&&freezeRecovery<=0&&++iceMarks>=3){freeze=.75f;freezeRecovery=2.2f;iceMarks=0;windup=0;}}
            else if(e==3)electric=rank>=2?.55f:.38f;
        }
        public void CombatKnockback(Vector2 source,float strength){if(!Alive||IsBoss||!ElementVulnerable)return;knock=Mathf.Sign(transform.position.x-source.x)*Mathf.Clamp(strength,-3.2f,4.5f);}
        public void FlameSplash(){if(!ElementVulnerable||flameSplashCooldown>0)return;flameSplashCooldown=.45f;Hit(1);}

        public void OnHeroRespawnRC4(){windup=0;recovery=0;attackWait=1.5f;if(campaignWarning)campaignWarning.enabled=false;if(normalWarning20)normalWarning20.enabled=false;}
        public void MarkKeyCarrier(){if(keyMark)return;var k=new GameObject("Quái giữ chìa khóa");k.transform.SetParent(transform,false);k.transform.localPosition=Vector2.up*(IsBoss?1.25f:.75f);keyMark=DemoArt.Paint(k,"DKey",Vector2.one*.37f,12);}
        private SpriteRenderer keyMark;
        public DungeonRoom Room=>room;
        public void Setup(DungeonRoom owner,Foe type,Vector2 at,float left,float right)
        {
            room=owner;kind=type;origin=at;float leash=type==Foe.Guardian?3.0f:owner.Run.Level>=3?2.65f:1.6f;minX=Mathf.Max(left,at.x-leash);maxX=Mathf.Min(right,at.x+leash);view=GetComponent<SpriteRenderer>();view.sprite=DemoArt.GetSprite("P20"+(type==Foe.Guardian?DungeonDesign.BossArt(owner.Run.Level,owner.Index):"AscFoe"+type)+"0");
            maxHp=type==Foe.Guardian? (owner.Run.Level==9?18:11):type==Foe.Skeleton?4:type==Foe.Mage?5:type==Foe.Archer?4:type==Foe.Shield?6:type==Foe.Bat?3:2;
            if(owner.Run.Level>=7&&type!=Foe.Guardian)maxHp++;
            if(type==Foe.Guardian)maxHp=owner.Run.Level==9?28:owner.Run.Level<7?12:16;
            maxHp=DungeonDifficulty.Health(owner.Run.Level,maxHp,type==Foe.Guardian);hp=maxHp;attackWait=1.6f;phase=at.x*.3f;
            if(type==Foe.Guardian){var marker=new GameObject("Boss strike telegraph");marker.transform.SetParent(transform,false);campaignWarning=DemoArt.Paint(marker,"P4WarningRing",Vector2.one,11);campaignWarning.enabled=false;}
            if(type!=Foe.Guardian){var marker=new GameObject("Báo trước tấn công");marker.transform.SetParent(transform,false);marker.transform.localPosition=Vector2.up*.88f;normalWarning20=DemoArt.Paint(marker,"P20Warning",Vector2.one*.35f,12);normalWarning20.enabled=false;}
            if(type==Foe.Guardian&&owner.BossPuzzle){var o=new GameObject("Lá chắn boss");o.transform.SetParent(transform,false);shieldView=DemoArt.Paint(o,"DV06Ring",new Vector2(2.05f,2.15f),8,new Color(.3f,.8f,1,.75f));}
        }
        public void Hit(int damage,bool frost=false,bool breakGuard=false)
        {
            if(dead)return;
            if(kind==Foe.Shield&&breakGuard){windup=0;stagger=Mathf.Max(stagger,.65f);recovery=Mathf.Max(recovery,.65f);room.Run.Notice("Phá thế thủ!");}
            if(kind==Foe.Shield&&!breakGuard&&windup<=0&&recovery<=0&&stagger<=0&&Mathf.Sign(room.Run.Hero.transform.position.x-transform.position.x)==direction){damage=Mathf.Max(1,damage-(room.Run.Level>=6?2:1));room.Run.ImpactBurst(transform.position,new Color32(168,199,220,255),false);}
            if(kind==Foe.Guardian&&room.BossPuzzle&&(!room.BossReady||!room.BossPuzzle.Unshielded)){if(flash<=0){flash=.16f;room.Run.Notice(room.BossPuzzle.Hint);room.Run.ImpactBurst(transform.position,Color.cyan,false); }return;}
            int before=hp;hp-=damage;if(kind==Foe.Guardian&&room.BossPuzzle){int phase=room.BossPuzzle.Stage,phases=room.BossPuzzle.Phases;int cut=maxHp*(phases-phase-1)/phases;if(phase<phases-1&&before>cut&&hp<=cut){hp=cut;windup=0;if(campaignWarning)campaignWarning.enabled=false;room.BossPuzzle.NextPhase();attackPattern=3;attackWait=room.Run.Level>=8?2.2f:1.4f;}}flash=.18f;stagger=Mathf.Max(stagger,kind==Foe.Guardian?.10f:.25f);if(frost)slow=2.1f;
            room.Run.Burst(transform.position,frost?new Color32(95,215,255,255):new Color32(255,157,95,255));
            DemoAudio.Play("Hit");
            if(hp>0)return;
            dead=true;if(normalWarning20)normalWarning20.enabled=false;if(idleAura)idleAura.Show(0,Color.clear,Vector2.zero,false);if(campaignWarning)campaignWarning.enabled=false;deathTimer=.32f;if(keyMark)keyMark.enabled=false;
            room.OnKill(kind==Foe.Guardian?60:kind==Foe.Mage?25:kind==Foe.Archer?23:kind==Foe.Shield?28:kind==Foe.Skeleton?18:kind==Foe.Bat?15:12,transform.position,this);
            DemoAudio.Play("FoeDeath");
            if(IsBoss&&room.Run.Level==9){room.Run.Burst(transform.position,new Color32(255,220,115,255),16);room.Run.Burst(transform.position+Vector3.up,Color.cyan,12);room.Run.Notice("Vua Cổ ngữ đã gục! Tiến tới cổng cuối để khép lại hành trình.");}
        }
        private void Update()
        {
            if(!room || !room.Run.Active)return;
            if(shieldView){shieldView.enabled=!dead&&!room.BossPuzzle.Unshielded;shieldView.color=DungeonDesign.RuneColor(DungeonDesign.BossRune(room.Run.Level,room.Index));}
            if(dead){if(idleAura)idleAura.Show(0,Color.clear,Vector2.zero,false);deathTimer-=Time.deltaTime;if(deathTimer<=0){Destroy(gameObject);return;}var death=DemoArt.GetSprite("P20"+(kind==Foe.Guardian?DungeonDesign.BossArt(room.Run.Level,room.Index):"DFoe"+kind)+"Death"+Mathf.Clamp(3-Mathf.FloorToInt(deathTimer/.08f),0,3));if(death)view.sprite=death;view.color=new Color(1,1,1,deathTimer/.32f);transform.localScale=Vector3.one*Mathf.Lerp(.7f,1f,deathTimer/.32f);return;}
            var run=room.Run;float dt=Time.deltaTime;Vector2 pos=transform.position;Vector2 hero=run.Hero.transform.position;
            flash=Mathf.Max(0,flash-dt);slow=Mathf.Max(0,slow-dt);electric=Mathf.Max(0,electric-dt);if(burn>0){burn-=dt;burnTick-=dt;if(burnTick<=0&&ElementVulnerable){burnTick=.65f;Hit(1);run.ImpactBurst(pos,DungeonRun.CombatColor(1),false,"DV06FireHit");if(dead)return;}}
            bool rangedNormal=kind==Foe.Bat||kind==Foe.Mage||kind==Foe.Archer;
            float detectRange=IsBoss?6.8f:rangedNormal?DungeonWeapons.EnemyRange(kind):run.Level>=5?5.0f:4f;
            bool nearby=(!IsBoss||room.BossReady)&&hero.x>=room.StartX&&hero.x<=room.EndX&&(rangedNormal||Mathf.Abs(hero.x-origin.x)<(IsBoss?11f:5.7f))&&Vector2.Distance(hero,pos)<=detectRange&&run.ClearAttackLine(pos,hero);
            reactionCooldown1=Mathf.Max(0,reactionCooldown1-dt);flameSplashCooldown=Mathf.Max(0,flameSplashCooldown-dt);freeze=Mathf.Max(0,freeze-dt);freezeRecovery=Mathf.Max(0,freezeRecovery-dt);if(slow<=0)iceMarks=0;if(freeze>0){stagger=Mathf.Max(stagger,freeze);windup=0;}
            float speed=(kind==Foe.Bat?2.4f:kind==Foe.Slime?1.15f:kind==Foe.Guardian?1.2f:1.65f)*(slow>0?.32f:1f)*DungeonDifficulty.MoveSpeed(run.Level,IsBoss);
            stagger=Mathf.Max(0,stagger-dt);if(stagger>0)speed=0;
            attackWait-=dt;
            recovery=Mathf.Max(0,recovery-dt);
            if(kind==Foe.Guardian&&room.BossPuzzle&&!room.BossReady)windup=0;
            if(campaignWarning&&windup<=0)campaignWarning.enabled=false;
            if(windup>0)
            {
                windup-=dt;
                if(windup<=0&&campaignWarning)campaignWarning.enabled=false;
                if(windup<=0 && nearby)
                {
                    Vector2 aim=lockedAim.sqrMagnitude>.01f?lockedAim:Vector2.right*direction;
                    if(kind==Foe.Guardian)
                    {
                        bool enraged=hp<=maxHp/2;
                        if(!run.CampaignBossAttack(pos,aim,lockedTarget,room,attackPattern,enraged))run.ElementalBossAttack(pos,aim,room,attackPattern,enraged);
                        attackPattern=(attackPattern+1)%(room.BossPuzzle&&room.BossPuzzle.Stage>0?4:3);DemoAudio.Play("BossStrike");
                    }
                    else if(kind==Foe.Mage||kind==Foe.Bat||kind==Foe.Archer){run.Fire(pos,aim,1,room,kind==Foe.Archer);
                        if(DungeonDifficulty.Coordinated(run.Level)&&kind==Foe.Mage){run.Fire(pos,Quaternion.Euler(0,0,18)*aim,1,room);if(DungeonDifficulty.Current>=2)run.Fire(pos,Quaternion.Euler(0,0,-18)*aim,1,room);}DemoAudio.Play("FoeCast");}
                    else {if(Vector2.Distance(hero,pos)<(kind==Foe.Slime?1.2f:1.12f)&&Vector2.Dot((hero-pos).normalized,aim)>.10f&&run.ClearAttackLine(pos,hero))run.Damage(DungeonDifficulty.MeleeDamage(run.Level,kind),pos.x);run.EnemySwing(pos,direction);}
                    recoveryTotal20=kind==Foe.Shield?.62f:kind==Foe.Skeleton?.46f:kind==Foe.Guardian?.48f:.36f;recoveryTotal20*=DungeonDifficulty.Current==0?1.25f:DungeonDifficulty.Current>=2?.9f:1f;recovery=recoveryTotal20;
                }
            }
            else if(recovery<=0&&stagger<=0)
            {
                if(nearby)
                {
                    direction=hero.x>=pos.x?1:-1;
                    bool ranged=kind==Foe.Mage||kind==Foe.Guardian||kind==Foe.Bat||kind==Foe.Archer;
                    if(attackWait<=0 && room.CanAttack20(this) && (rangedNormal||Mathf.Abs(hero.x-origin.x)<(kind==Foe.Guardian?11f:5.7f)) && Vector2.Distance(hero,pos)<=(IsBoss?6f:rangedNormal?DungeonWeapons.EnemyRange(kind):1.0f))
                    {windup=DungeonDifficulty.Windup(kind==Foe.Guardian?(hp<=maxHp/2?.60f:.85f):kind==Foe.Shield?.58f:ranged?.62f:.42f);if(IsBoss&&run.Level>=8&&(attackPattern==2||attackPattern==3))windup=Mathf.Max(windup,attackPattern==3?1.15f:1.0f);attackWait=(kind==Foe.Guardian?(hp<=maxHp/2?1.8f:2.6f):ranged?2.7f:1.2f)*DungeonDifficulty.AttackInterval(run.Level,IsBoss);lockedAim=(hero-pos).normalized;lockedTarget=hero;DemoAudio.Play("Warn");if(kind==Foe.Guardian&&!run.CampaignBossWarning(campaignWarning,pos,lockedAim,lockedTarget,attackPattern))run.BossWarning(pos,attackPattern);}
                    else if((kind==Foe.Mage||kind==Foe.Archer)&&run.Level>=3&&Mathf.Abs(hero.x-pos.x)<(DungeonDifficulty.Current>=2?3.0f:2.1f))pos.x-=direction*speed*.8f*dt;
                    else if(kind==Foe.Shield&&run.Level>=4&&room.TryGuardPointRC4(this,hero,out float guardX)&&Mathf.Abs(guardX-pos.x)>.35f)pos.x+=Mathf.Sign(guardX-pos.x)*speed*dt;
                    else if(Mathf.Abs(hero.x-pos.x)>(kind==Foe.Mage||kind==Foe.Bat||kind==Foe.Archer?3.2f:.55f))pos.x+=direction*speed*dt;
                }
                else
                {
                    if(pos.x>=maxX-.05f)direction=-1;else if(pos.x<=minX+.05f)direction=1;
                    pos.x+=direction*speed*.4f*dt;
                }
            }
            if(!IsBoss&&windup<=0&&recovery<=0&&stagger<=0&&kind!=Foe.Bat)pos.x+=room.SeparationRC4(this,pos)*dt;
            if(Mathf.Abs(knock)>.01f){pos.x+=knock*dt;knock=Mathf.MoveTowards(knock,0,dt*17f);}
            pos.x=Mathf.Clamp(pos.x,minX,maxX);
            Vector2 prev=transform.position;
            if(kind!=Foe.Bat&&(!run.ClearAttackLine(prev,new Vector2(pos.x,prev.y))||!HasFloor(pos.x))){pos.x=prev.x;direction=-direction;}
            if(kind==Foe.Bat&&!run.ClearAttackLine(prev,new Vector2(pos.x,prev.y)))pos.x=prev.x;
            phase+=dt*(kind==Foe.Slime?4:6);
            pos.y=origin.y+(kind==Foe.Bat?Mathf.Sin(phase)*.28f:kind==Foe.Slime?Mathf.Abs(Mathf.Sin(phase))*.12f:0f);
            float pulse=windup>0?1f+.06f*Mathf.Sin(phase*4):recovery>0?1.04f:1f;view.size=(kind==Foe.Guardian?new Vector2(1.65f,1.75f):kind==Foe.Bat?new Vector2(1.12f,.86f):new Vector2(.95f,1f))*pulse;
            transform.position=pos;
            view.flipX=direction<0;if(normalWarning20){normalWarning20.enabled=windup>0;normalWarning20.color=PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?Color.white:Color.Lerp(new Color(1,.75f,.3f),Color.red,.5f+.5f*Mathf.Sin(Time.time*18));}
            string key=(kind==Foe.Guardian?DungeonDesign.BossArt(room.Run.Level,room.Index):"AscFoe"+kind)+(windup>0?"Wind":recovery>0?"Attack"+Mathf.Clamp((int)((1f-recovery/recoveryTotal20)*3f),0,2):flash>0?"Hurt":((int)(phase*1.5f)%4).ToString());
            view.sprite=DemoArt.GetSprite("P20"+key);
            view.color=kind==Foe.Guardian&&room.BossPuzzle&&!room.BossPuzzle.Unshielded?new Color(.6f,.85f,1):flash>0&&PlayerPrefs.GetInt("BPA.ReduceFlash",0)==0?new Color(1,.45f,.45f):windup>0?new Color(1,.7f,.25f):slow>0?new Color(.65f,.9f,1):electric>0?new Color(.8f,.65f,1):burn>0?new Color(1,.82f,.60f):Color.white;
            
        }
        private void LateUpdate(){
            if(!view||dead||!room||!room.Run.Active)return;
            livingPhase+=Time.deltaTime;float b=Mathf.Sin(livingPhase*3.4f+origin.x);
            if(windup<=0&&recovery<=0&&flash<=0){
                // The renderer size changes, not the transform or collision shape.
                Vector2 basis=kind==Foe.Guardian?new Vector2(1.65f,1.75f):kind==Foe.Bat?new Vector2(1.12f,.86f):new Vector2(.95f,1f);
                float amount=kind==Foe.Slime?.075f:kind==Foe.Bat?.04f:kind==Foe.Guardian?.025f:.018f;
                // Individual visual cadence, independent of attack / movement and physics.
                float rhythm=kind==Foe.Bat?Mathf.Sin(livingPhase*11f):kind==Foe.Slime?Mathf.Sin(livingPhase*5f+origin.x):b;
                view.size=new Vector2(basis.x*(1-rhythm*amount*.6f),basis.y*(1+rhythm*amount));
            }
            if(kind==Foe.Mage||IsBoss){
                if(!idleAura)idleAura=LivingAura16.Attach(transform,view.sortingOrder+1,3);
                int mode=IsBoss?(room.Run.Level==4?0:room.Run.Level==6?1:room.Run.Level==8?2:5):5;
                idleAura.Show(mode,mode==0?DungeonRun.CombatColor(1):mode==1?DungeonRun.CombatColor(2):DungeonRun.CombatColor(3),Vector2.one*(IsBoss?1.65f:.86f),true);
            }
        }
        private readonly RaycastHit2D[] floorHits=new RaycastHit2D[12];
        private bool HasFloor(float x){int count=Physics2D.Raycast(new Vector2(x,origin.y),Vector2.down,new ContactFilter2D{useTriggers=false},floorHits,Mathf.Max(.78f,origin.y>1f?.85f:origin.y+.25f));for(int i=0;i<count;i++){var h=floorHits[i];if(h.collider&&!h.collider.GetComponent<Player>()&&!h.collider.GetComponent<DungeonRuneBox>())return true;}return false;}
        private void OnGUI()
        {
            if(dead||!room||!room.Run.Active||(hp==maxHp&&kind!=Foe.Guardian)||!Camera.main)return;
            Vector3 p=Camera.main.WorldToScreenPoint(transform.position+Vector3.up*(kind==Foe.Guardian?1.2f:.68f));
            if(p.z<0||p.x<0||p.x>Screen.width)return;
            Color old=GUI.color;GUI.color=new Color(.12f,.08f,.14f);GUI.DrawTexture(new Rect(p.x-23,Screen.height-p.y,46,5),Texture2D.whiteTexture);
            GUI.color=new Color(.92f,.22f,.30f);GUI.DrawTexture(new Rect(p.x-22,Screen.height-p.y+1,44f*hp/maxHp,3),Texture2D.whiteTexture);GUI.color=old;
        }
    }
}
