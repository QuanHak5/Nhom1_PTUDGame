using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class Player : MonoBehaviour
    {
        public const float JumpSpeed = 8.5f;
        public const float GravityScale = 3f;
        private const float MoveSpeed = 5f;
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[12];
        private readonly Collider2D[] nearby = new Collider2D[16];
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private SpriteRenderer sprite;
        private Box held;
        private float move;
        private bool grab;
        private float jumpBuffer;
        private float coyoteTime;
        private bool counted;
        public int Moves { get; private set; }
        public void CountLift(){Moves++;}
        private Vector2 lastHeldPosition;
        private float heldDistance;
        private DungeonRun dungeon;
        private bool climbingV12;private float dashTimer,carrySpeed,knockTimer,knockX,landingTimer;
        private bool wasGrounded;
        private float phase5StepClock;
        private string lastState="";
        private float animClock,finishClock;
        public bool Dashing=>dashTimer>0;
        public void Knockback(float sourceX){knockTimer=.17f;knockX=transform.position.x>=sourceX?4.2f:-4.2f;body.linearVelocityY=3.2f;}
        public void Teleport(Vector2 point){if(climbingV12){climbingV12=false;body.gravityScale=GravityScale;if(jumpBuffer>0)coyoteTime=.10f;}if(ignoredPlatform){Physics2D.IgnoreCollision(shape,ignoredPlatform,false);ignoredPlatform=null;}DropHeld();knockTimer=0;landingTimer=0;airJumpUsed=false;coyoteTime=0;body.position=point;transform.position=point;body.linearVelocity=Vector2.zero;}
        private bool airJumpUsed, dashQueued;private Collider2D oneWayGround,ignoredPlatform;private float dropTimer;
        private SpriteRenderer heldWeapon,backWeapon,handView,armView,offHandView,forearmView,offArmView,bowStringA,bowStringB,bowArrow,weaponAura;
        private float actionClock,airDoubleClock; private string boxAction="";
        private SpriteRenderer capeView,supportForearm,regaliaBack,regaliaFront; private LivingAura16 liveWeaponAura; private string phase2PoseKey="Idle0";
        public void BoxAction(string action){boxAction=action;actionClock=.28f;}
        private static readonly float[] gripReach={.37f,.38f,.46f,.43f,.36f,.35f};
        // Sprite canvas is 192px / 2.42m; each tip offset matches its authored grip bitmap.
        private static readonly float[] muzzleReach={1.10f,.96f,.14f,.98f,1.08f,1.0f};
        private Vector2 ShoulderLocal=>Phase2PoseLibrary.Shoulder(phase2PoseKey,facing,false);
        private Vector2 SupportShoulder=>Phase2PoseLibrary.Shoulder(phase2PoseKey,facing,true);
        private Vector2 GripLocal(Vector2 dir,string pose=null,float? extension=null){int i=(int)dungeon.Equipped;return Phase2PoseLibrary.Shoulder(pose??phase2PoseKey,facing,false)+dir*(gripReach[i]+(extension??dungeon.SpearExtension));}
        public Vector2 WeaponMuzzle(Vector2 dir,bool impact=false){
            if(dir.sqrMagnitude<.001f)dir=Vector2.right*facing;dir.Normalize();
            string pose=impact?dungeon.Phase2AttackKey(4):dungeon.Charging?"Charge"+Mathf.Min(7,(int)(dungeon.ChargeFraction*8)):phase2PoseKey;
            int w=(int)dungeon.Equipped;float extension=impact&&dungeon.Equipped==Weapon.Spear?.22f:dungeon.SpearExtension;
            Vector2 grip=GripLocal(dir,pose,extension);
            return (Vector2)transform.position+grip+dir*muzzleReach[w];
        }
        private Vector2 Elbow(Vector2 shoulder,Vector2 grip){Vector2 delta=grip-shoulder;float distance=delta.magnitude;Vector2 n=distance>.001f?delta/distance:Vector2.right*facing;float bend=Mathf.Sqrt(Mathf.Max(0,.27f*.27f-distance*distance*.25f));return (shoulder+grip)*.5f+new Vector2(-n.y,n.x)*(-facing*bend);}
        private SpriteRenderer RigPart(string name,string art,Vector2 size,int order){var go=new GameObject(name);go.transform.SetParent(transform,false);return DemoArt.Paint(go,art,size,order);}
        private static void Segment(SpriteRenderer part,Vector2 a,Vector2 b,float width){Vector2 d=b-a;part.transform.localPosition=(a+b)*.5f;part.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);part.size=new Vector2(d.magnitude+.025f,width);}
        private float dashDirection=1f;
        private float facing = 1f;
        public float Facing => facing;
        public void FaceForAction()
        {
            if(held)return;
            if(dungeon&&!dungeon.LegacyControls){if(Mathf.Abs(dungeon.Aim.x)>.05f)facing=Mathf.Sign(dungeon.Aim.x);return;}
            bool left=DungeonKeys.Held(0)||(DungeonKeys.Alias(KeyCode.LeftArrow)&&Input.GetKey(KeyCode.LeftArrow));
            bool right=DungeonKeys.Held(1)||(DungeonKeys.Alias(KeyCode.RightArrow)&&Input.GetKey(KeyCode.RightArrow));
            if(left!=right)facing=right?1f:-1f;
        }
        public void SetDungeon(DungeonRun run)
        {
            dungeon = run;
            if (sprite)
                PaintDungeonIdle(sprite);
        }

        public static void PaintDungeonIdle(SpriteRenderer view)
        {
            view.sprite = DemoArt.GetSprite(Outfit1.Art("P16HeroIdle0"));
            view.size = new Vector2(1.62f, 1.56f);
        }
        public void DropHeld() { ReleaseBox(); grab=false; move=0; jumpBuffer=0; dashTimer=0; dashQueued=false; }

        public bool Interactive { get; set; } = true;
        public bool ExternalInput { get; set; }
        public bool Grounded { get; private set; }
        public Box HeldBox => held;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<BoxCollider2D>();
            sprite = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (ExternalInput || !Interactive)
                return;

            bool left = DungeonKeys.Held(0) || (DungeonKeys.Alias(KeyCode.LeftArrow)&&Input.GetKey(KeyCode.LeftArrow));
            bool right = DungeonKeys.Held(1) || (DungeonKeys.Alias(KeyCode.RightArrow)&&Input.GetKey(KeyCode.RightArrow));
            SetInput((right ? 1 : 0) - (left ? 1 : 0),
                DungeonKeys.Down(2) || (!dungeon&&DungeonKeys.Alias(KeyCode.UpArrow)&&Input.GetKeyDown(KeyCode.UpArrow)),
                DungeonKeys.Held(5));
            if(dungeon)
            {
                if(DungeonKeys.Down(3)&&oneWayGround&&!held&&!dungeon.Carrying){ignoredPlatform=oneWayGround;Physics2D.IgnoreCollision(shape,ignoredPlatform,true);dropTimer=.40f;body.linearVelocityY=-2f;}
                if(!held&&!dungeon.Carrying&&!Dashing&&!dungeon.Attacking&&!dungeon.Casting&&!dungeon.LegacyControls&&Mathf.Abs(dungeon.Aim.x)>.05f)facing=Mathf.Sign(dungeon.Aim.x);
                if(DungeonKeys.Down(4))
                {dashQueued=true;dashDirection=left!=right?(right?1f:-1f):facing;}
                if(DungeonKeys.Up(2)&&body.linearVelocityY>3.5f && !Dashing)body.linearVelocityY=3.5f;
            }
        }

        public void SetInput(float direction, bool jump, bool hold)
        {
            move = Mathf.Clamp(direction, -1f, 1f);
            grab = hold;
            if (jump)
                jumpBuffer = 0.13f;
        }

        private void FixedUpdate()
        {
            if(ignoredPlatform){dropTimer-=Time.fixedDeltaTime;if(dropTimer<=0){Physics2D.IgnoreCollision(shape,ignoredPlatform,false);ignoredPlatform=null;}}
            CheckGround();
            if(dungeon){bool up=DungeonKeys.Held(21);bool down=DungeonKeys.Held(3);bool can=Interactive&&!held&&!dungeon.Carrying&&!Dashing&&!dungeon.Attacking&&!dungeon.Casting&&knockTimer<=0;
                if(can&&dungeon.LadderAtV12(body.position,out var ladder,up,down)&&(up||down||climbingV12)&&Mathf.Abs(move)<.1f&&!dashQueued&&jumpBuffer<=0){climbingV12=true;body.gravityScale=0;if(down&&oneWayGround&&!ignoredPlatform){ignoredPlatform=oneWayGround;Physics2D.IgnoreCollision(shape,ignoredPlatform,true);dropTimer=.55f;}float v=up?2.5f:down?-2.5f:0;float next=Mathf.Clamp(body.position.y+v*Time.fixedDeltaTime,ladder.y,ladder.z);body.linearVelocity=new Vector2(Mathf.Clamp((ladder.x-body.position.x)*12,-2f,2f),(next-body.position.y)/Time.fixedDeltaTime);jumpBuffer=0;return;}
                if(climbingV12){climbingV12=false;body.gravityScale=GravityScale;if(jumpBuffer>0)coyoteTime=.10f;}
            }
            if (Grounded && body.linearVelocityY<=.05f) airJumpUsed=false;
            if(dungeon&&Grounded&&!wasGrounded&&body.linearVelocityY<.1f){landingTimer=.12f; dungeon.Burst((Vector2)transform.position+Vector2.down*.5f,new Color32(154,146,130,255),4);}
            wasGrounded=Grounded;landingTimer=Mathf.Max(0,landingTimer-Time.fixedDeltaTime);
            coyoteTime = Grounded ? 0.10f : Mathf.Max(0f, coyoteTime - Time.fixedDeltaTime);

            if (!Interactive || !grab || !Grounded || (held && !held.IsAvailable(this)))
                ReleaseBox();

            if (Interactive && grab && Grounded && !held && (!dungeon||(!dungeon.Attacking&&!dungeon.Casting&&!dungeon.Carrying&&knockTimer<=0)))
                TryGrab();

            float speed = Interactive ? move * MoveSpeed : 0f;
            if(dungeon&&dungeon.OnWater20(body.position)&&!held&&!dungeon.Carrying)speed*=.76f;
            if (Interactive && Mathf.Abs(move)>.01f && !held && !Dashing && (!dungeon||((dungeon.LegacyControls||dungeon.Carrying)&&!dungeon.Attacking&&!dungeon.Casting))) facing=Mathf.Sign(move);
            if(dungeon&&(dungeon.Attacking||dungeon.Casting))speed*=.72f;
            if(dungeon&&dungeon.Carrying)speed*=.78f;
            if (dashQueued && dungeon && dungeon.Has(Talent.Dash) && dungeon.DashCooldown<=0 && Interactive && !held && knockTimer<=0 && !dungeon.Attacking && !dungeon.Casting && !dungeon.Carrying)
            {facing=dashDirection;dashTimer=.23f;dungeon.DashCooldown=1.15f;body.linearVelocityY=0;DemoAudio.Play("Dash");dungeon.Burst(transform.position,new Color32(120,205,255,255));}
            dashQueued=false;
            bool dashNow=dashTimer>0 && Interactive && !held;
            if(dashNow){speed=dashDirection*14f;dashTimer-=Time.fixedDeltaTime;if(dungeon&&((int)(dashTimer*50)%3==0))dungeon.DashTrail(transform.position,facing<0);}
            if (held)
            {
                speed = move * held.HandlingSpeed;
                held.Drive(this, speed, body.position.x);
                Vector2 now = held.transform.position;
                heldDistance += Mathf.Abs(now.x-lastHeldPosition.x);
                lastHeldPosition = now;
                if (!counted && heldDistance >= .12f) { Moves++; counted = true; }
            }

            Vector2 velocity = body.linearVelocity;
            if(dungeon&&knockTimer>0){knockTimer-=Time.fixedDeltaTime;velocity.x=knockX;}
            else if(dungeon&&!held&&!dashNow)velocity.x=Mathf.MoveTowards(velocity.x,speed+carrySpeed,(dungeon.OnIce20(body.position)&&Grounded&&!dungeon.Carrying?(Mathf.Abs(move)>.01f?28f:16f):(Mathf.Abs(move)>.01f?55f:80f))*Time.fixedDeltaTime);
            else velocity.x = speed+carrySpeed;
            if(dashNow)velocity.y=0;
            if (Interactive && !dashNow && !held && knockTimer<=0 && jumpBuffer > 0f && (coyoteTime > 0f || (dungeon && dungeon.Has(Talent.DoubleJump) && !airJumpUsed)))
            {
                if(coyoteTime<=0){airJumpUsed=true;airDoubleClock=.27f;}
                velocity.y = JumpSpeed;
                Grounded=false;wasGrounded=false;
                jumpBuffer = 0f;
                coyoteTime = 0f;
                DemoAudio.Play("Jump");
            }

            jumpBuffer = Mathf.Max(0f, jumpBuffer - Time.fixedDeltaTime);
            body.linearVelocity = velocity;
            if(dungeon&&dungeon.Active&&Interactive&&Grounded&&!Dashing&&Mathf.Abs(velocity.x)>.65f){phase5StepClock-=Time.fixedDeltaTime;if(phase5StepClock<=0){DemoAudio.Play(dungeon.OnWater20(body.position)?"R1StepWater":dungeon.OnIce20(body.position)?"R1StepIce":held||dungeon.Carrying?"R1StepHeavy":"R1StepStone");phase5StepClock=held||dungeon.Carrying?.38f:.28f;}}else phase5StepClock=0;

            if (sprite && Mathf.Abs(speed) > 0.01f && !held)
                sprite.flipX = speed < 0f;
        }

        private void LateUpdate()
        {
            if (!sprite) return;
            if(dungeon)
            {
                actionClock=Mathf.Max(0,actionClock-Time.deltaTime);airDoubleClock=Mathf.Max(0,airDoubleClock-Time.deltaTime);
                string state=dungeon.HurtPose>0?"Hurt":dungeon.Casting?"Cast":dungeon.Attacking?"Attack":Dashing?"Dash":climbingV12?"Climb":actionClock>0?boxAction:dungeon.Charging?"Charge":dungeon.Carrying?"Carry":held?(Mathf.Abs(move)>.05f?(move*facing>0?"Push":"Pull"):"Hold"):!Grounded?(airDoubleClock>0?"Double":Mathf.Abs(body.linearVelocityY)<.45f?"Apex":body.linearVelocityY>.05f?"Jump":"Fall"):landingTimer>0?"Land":Mathf.Abs(body.linearVelocityX)>.15f?"Run":"Idle";
                if(state!=lastState){animClock=0;lastState=state;}else animClock+=Time.deltaTime;
                string weapon=DungeonWeapons.Arts[(int)dungeon.Equipped];
                string key=state switch {
                  "Attack"=>weapon+(dungeon.WeaponSpecialPose?"Special":"Attack")+dungeon.WeaponFrame,
                  "Charge"=>"Charge"+Mathf.Clamp(Mathf.FloorToInt(dungeon.ChargeFraction*6),0,5),
                  "Cast"=>"Cast"+Mathf.Clamp(Mathf.FloorToInt((.40f-dungeon.CastPose)*15),0,5),
                  "Idle"=>"Idle"+((int)(animClock*7)%8),
                  "Run"=>"Run"+((int)(animClock*15)%12),
                  "Climb"=>"Climb"+(Mathf.Abs(body.linearVelocityY)>.05f?(int)(animClock*10)%8:0),
                  "Hold"=>"Push0",
                  "Lift" or "Place"=>state+Mathf.Clamp((int)((.28f-actionClock)*22),0,5),
                  "Double"=>"Double"+Mathf.Clamp((int)((.27f-airDoubleClock)*22),0,5),
                  "Jump" or "Fall" or "Land" or "Hurt"=>state+Mathf.Clamp((int)(animClock*16),0,5),
                  _=>state+((int)(animClock*12)%8)};
                if(dungeon.DefeatedPose||dungeon.VictoryPose){finishClock+=Time.unscaledDeltaTime;key=(dungeon.DefeatedPose?"Death":"Victory")+Mathf.Min(9,Mathf.FloorToInt(finishClock*12));}else finishClock=0;
                phase2PoseKey=key;
                if(state=="Attack"&&!dungeon.DefeatedPose&&!dungeon.VictoryPose)phase2PoseKey=dungeon.Phase2AttackKey(dungeon.Phase2AttackFrame);
                else if(!dungeon.DefeatedPose&&!dungeon.VictoryPose){
                    if(state=="Apex")phase2PoseKey="Apex"+Mathf.Min(2,(int)(animClock*14));
                    else if(state=="Charge")phase2PoseKey="Charge"+Mathf.Min(7,(int)(dungeon.ChargeFraction*8));
                    else if(state=="Cast")phase2PoseKey="Cast"+Mathf.Clamp((int)((.40f-dungeon.CastPose)*20),0,7);
                }
                var nextHero=DemoArt.GetSprite(Outfit1.Art("P16Hero"+phase2PoseKey));if(!nextHero)nextHero=DemoArt.GetSprite("P16Hero"+phase2PoseKey);if(nextHero)sprite.sprite=nextHero;
                if(!capeView)capeView=RigPart("Independent animated cape","P16CapeIdle0",new Vector2(1.62f,1.56f),5);
                bool idle=state=="Idle"&&!dungeon.DefeatedPose&&!dungeon.VictoryPose;
                string capeKey=idle?"Idle"+((int)(Time.time*5.5f)%8):phase2PoseKey;
                capeView.sprite=DemoArt.GetSprite(Outfit1.Art("P16Cape"+capeKey));if(!capeView.sprite)capeView.sprite=DemoArt.GetSprite("P16Cape"+capeKey);
                capeView.flipX=facing<0;capeView.enabled=capeView.sprite!=null;
                capeView.transform.localPosition=idle?(Vector3)(ShoulderLocal-Phase2PoseLibrary.Shoulder(capeKey,facing,false)):Vector3.zero;
                // RC6: rigid reference-derived head art. Outfit effects are independent of weapon element.
                if(!regaliaBack)regaliaBack=RigPart("Regalia back aura","RC5Regalia0Back0",new Vector2(1.62f,1.56f),4);
                if(!regaliaFront)regaliaFront=RigPart("Regalia front accents","RC5Regalia0Front0",new Vector2(1.62f,1.56f),13);
                bool cosmetic=!dungeon.DefeatedPose&&!dungeon.VictoryPose&&PlayerPrefs.GetInt("BPA.ReduceVFX",0)==0;
                regaliaBack.enabled=regaliaFront.enabled=cosmetic;
                if(cosmetic){
                    int frameRC5=(int)(Time.time*12f)%16;
                    string prefixRC5="RC5Regalia"+Outfit1.Index;
                    regaliaBack.sprite=DemoArt.GetSprite(prefixRC5+"Back"+frameRC5);
                    regaliaFront.sprite=DemoArt.GetSprite(prefixRC5+"Front"+frameRC5);
                    regaliaBack.flipX=regaliaFront.flipX=facing<0;
                    Vector3 offsetRC5=(Vector3)(ShoulderLocal-Phase2PoseLibrary.Shoulder("Idle0",facing,false));
                    regaliaBack.transform.localPosition=regaliaFront.transform.localPosition=offsetRC5;
                    float alphaRC5=PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.48f:dungeon.Charging?.90f:dungeon.Attacking?.77f:.72f;
                    regaliaBack.color=regaliaFront.color=new Color(1,1,1,alphaRC5);
                }
                UpdateWeaponVisual(state);
                sprite.flipX=facing<0;
                sprite.color=dungeon.Invulnerable&&PlayerPrefs.GetInt("BPA.ReduceFlash",0)==0&&((int)(Time.time*15)%2==0)?new Color(1,1,1,.48f):Color.white;
                capeView.color=sprite.color;
                return;
            }
            string frame = !Grounded ? "WorkerJump" : held ? "WorkerPush" :
                Mathf.Abs(body.linearVelocityX) > .15f ? "WorkerRun" + ((int)(Time.time * 10f) % 4) : "Worker";
            Sprite next = DemoArt.GetSprite(frame);
            if (next && sprite.sprite != next) sprite.sprite = next;
        }

        private void UpdateWeaponVisual(string state)
        {
            if(!heldWeapon)heldWeapon=RigPart("Weapon grip","V09GripSword",Vector2.one*2.42f,9);
            if(!weaponAura)weaponAura=RigPart("Element weapon aura","P16AuraSwordFlame0",Vector2.one*2.42f,10);
            if(!backWeapon)backWeapon=RigPart("Reserve weapon","V07HeldSword",new Vector2(.48f,.68f),6);
            if(!handView)handView=RigPart("Front hand","P2RigHand",Vector2.one*.19f,11);
            if(!armView)armView=RigPart("Upper arm","P2RigUpper",new Vector2(.28f,.16f),8);
            if(!forearmView)forearmView=RigPart("Forearm","P2RigFore",new Vector2(.28f,.15f),10);
            if(!offHandView)offHandView=RigPart("Support hand","P2RigHand",Vector2.one*.18f,12);
            if(!offArmView)offArmView=RigPart("Support upper arm","P2RigUpper",new Vector2(.28f,.14f),6);
            if(!supportForearm)supportForearm=RigPart("Support forearm","P2RigFore",new Vector2(.28f,.14f),8);
            if(!bowStringA)bowStringA=RigPart("Bow string upper","Solid",Vector2.one,10);
            if(!bowStringB)bowStringB=RigPart("Bow string lower","Solid",Vector2.one,10);
            if(!bowArrow)bowArrow=RigPart("Nocked arrow","DArrow",new Vector2(.65f,.15f),11);
            bool free=state!="Cast"&&state!="Carry"&&state!="Push"&&state!="Pull"&&state!="Hold"&&state!="Lift"&&state!="Place"&&state!="Climb"&&!dungeon.DefeatedPose&&!dungeon.VictoryPose;
            heldWeapon.enabled=handView.enabled=armView.enabled=forearmView.enabled=free;
            weaponAura.enabled=free&&dungeon.WeaponElement>0;
            if(!liveWeaponAura)liveWeaponAura=LivingAura16.Attach(heldWeapon.transform,9,3);
            int liveElement=dungeon.WeaponElement;
            liveWeaponAura.transform.localPosition=new Vector3(dungeon.Equipped==Weapon.Bow?-.35f:.53f,0,0);
            liveWeaponAura.Show(Mathf.Max(0,liveElement-1),DungeonRun.CombatColor(liveElement),new Vector2(1.1f,.52f),weaponAura.enabled&&state!="Idle");
            bool bow=dungeon.Equipped==Weapon.Bow;
            bool twoHanded=bow||dungeon.Equipped==Weapon.Staff||dungeon.Equipped==Weapon.Spear||dungeon.Equipped==Weapon.Axe;
            offHandView.enabled=offArmView.enabled=supportForearm.enabled=free;bowStringA.enabled=bowStringB.enabled=free&&bow;bowArrow.enabled=free&&bow&&(dungeon.Charging||dungeon.Attacking&&dungeon.AttackProgress<.5f);
            if(free){
                armView.sprite=offArmView.sprite=DemoArt.GetSprite(Outfit1.Rig("Upper"));
                forearmView.sprite=supportForearm.sprite=DemoArt.GetSprite(Outfit1.Rig("Fore"));
                handView.sprite=offHandView.sprite=DemoArt.GetSprite(Outfit1.Rig("Hand"));
                Vector2 aim=dungeon.WeaponAim;if(aim.sqrMagnitude<.001f)aim=Vector2.right*facing;aim.Normalize();float swing=dungeon.SwingAngle*(facing<0?-1:1);
                Vector2 swung=Quaternion.Euler(0,0,swing)*aim;float angle=Mathf.Atan2(swung.y,swung.x)*Mathf.Rad2Deg;
                Vector2 shoulder=ShoulderLocal,grip=GripLocal(swung),elbow=Elbow(shoulder,grip);
                string weaponArt=DungeonWeapons.Arts[(int)dungeon.Equipped];int selected=dungeon.WeaponElement;
                string material="P16Material"+weaponArt+(selected==0?"Arcane":selected==1?"Flame":selected==2?"Frost":"Storm");
                heldWeapon.sprite=DemoArt.GetSprite(material);heldWeapon.flipX=false;heldWeapon.flipY=facing<0;
                heldWeapon.transform.localPosition=grip;heldWeapon.transform.localRotation=Quaternion.Euler(0,0,angle);
                if(weaponAura.enabled){int e=dungeon.WeaponElement;string key=e==1?"Flame":e==2?"Frost":"Storm";weaponAura.sprite=DemoArt.GetSprite("P16Aura"+DungeonWeapons.Arts[(int)dungeon.Equipped]+key+((int)(Time.time*(dungeon.Charging?22:12))%12));weaponAura.transform.localPosition=grip;weaponAura.transform.localRotation=heldWeapon.transform.localRotation;weaponAura.flipY=heldWeapon.flipY;weaponAura.color=new Color(1,1,1,dungeon.Charging?.86f:dungeon.Attacking?.68f:.46f);}

                Segment(armView,shoulder,elbow,.17f);Segment(forearmView,elbow,grip,.15f);
                handView.transform.localPosition=grip;handView.transform.localRotation=heldWeapon.transform.localRotation;handView.flipY=facing<0;
                Vector2 normal=new Vector2(-swung.y,swung.x);float draw=bow?(dungeon.Charging?.14f+.27f*dungeon.ChargeFraction:dungeon.Attacking&&dungeon.AttackProgress<.5f?.34f:.14f):.25f;
                Vector2 off=grip-swung*draw;offHandView.transform.localPosition=off;offHandView.transform.localRotation=handView.transform.localRotation;Vector2 supportElbow=Elbow(SupportShoulder,off);Segment(offArmView,SupportShoulder,supportElbow,.14f);Segment(supportForearm,supportElbow,off,.13f);
                if(!twoHanded){Vector2 rest=SupportShoulder+new Vector2(-facing*.04f,-.37f);Vector2 relaxedElbow=SupportShoulder+new Vector2(-facing*.06f,-.18f);Segment(offArmView,SupportShoulder,relaxedElbow,.14f);Segment(supportForearm,relaxedElbow,rest,.13f);offHandView.transform.localPosition=rest;offHandView.transform.localRotation=Quaternion.Euler(0,0,-90f);}
                if(bow){Vector2 a=grip-swung*.50f+normal*.70f,b=grip-swung*.50f-normal*.70f;Vector2 nock=grip-swung*(.50f+(dungeon.Charging?.23f*dungeon.ChargeFraction:dungeon.Attacking&&dungeon.AttackProgress<.5f?.20f:0));Segment(bowStringA,a,nock,.013f);Segment(bowStringB,nock,b,.013f);bowStringA.color=bowStringB.color=new Color(.82f,.96f,.85f);offHandView.transform.localPosition=nock;supportElbow=Elbow(SupportShoulder,nock);Segment(offArmView,SupportShoulder,supportElbow,.14f);Segment(supportForearm,supportElbow,nock,.13f);bowArrow.transform.localPosition=nock+swung*.32f;bowArrow.transform.localRotation=heldWeapon.transform.localRotation;bowArrow.color=dungeon.WeaponElement==0?Color.white:DungeonRun.CombatColor(dungeon.WeaponElement);}
            }
            int other=dungeon.OtherWeapon;backWeapon.enabled=other>=0&&!dungeon.DefeatedPose;
            if(other>=0){backWeapon.sprite=DemoArt.GetSprite("V07Held"+DungeonWeapons.Arts[other]);backWeapon.flipX=facing<0;backWeapon.transform.localPosition=new Vector3(-facing*.28f,.06f,0);backWeapon.transform.localRotation=Quaternion.Euler(0,0,-facing*28);}
        }
        private void CheckGround()
        {
            Grounded = false;oneWayGround=null;
            carrySpeed=0;
            if (body.linearVelocityY > 0.25f)
                return;

            Bounds bounds = shape.bounds;
            Vector2 origin = new(bounds.center.x, bounds.min.y + 0.045f);
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.BoxCast(origin, new Vector2(bounds.size.x * 0.74f, 0.045f),
                0f, Vector2.down, filter, groundHits, 0.10f);

            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].collider != shape && groundHits[i].collider!=ignoredPlatform && groundHits[i].normal.y > 0.55f)
                {
                    Grounded = true;
                    if(groundHits[i].collider.GetComponent<PlatformEffector2D>())oneWayGround=groundHits[i].collider;
                    var ferry=groundHits[i].collider.GetComponent<DungeonFerry>();if(ferry)carrySpeed=ferry.CarrySpeed;
                    break;
                }
            }
        }

        private void TryGrab()
        {
            Bounds bounds = shape.bounds;
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.OverlapBox(bounds.center, new Vector2(2.18f, 0.58f),
                0f, filter, nearby);

            Box closest = null;
            float distance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                Box candidate = nearby[i].GetComponent<Box>();
                if (!candidate || !candidate.IsAvailable(this))
                    continue;

                float offset = Mathf.Abs(candidate.transform.position.x - transform.position.x);
                if (offset < distance)
                {
                    closest = candidate;
                    distance = offset;
                }
            }

            if (closest && closest.TryGrab(this, body.position.x))
            {
                held = closest;
                counted = false;
                heldDistance = 0f;
                lastHeldPosition = closest.transform.position;
                facing=closest.transform.position.x < transform.position.x?-1:1;
                if (sprite) sprite.flipX=facing<0;
                DemoAudio.Play("Grab");
            }
        }

        private void ReleaseBox()
        {
            if (held)
                held.Release(this);
            held = null;
        }

        private void OnDisable() => ReleaseBox();
    }
}
