using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace BoxPusher
{
    public sealed partial class DungeonRun : MonoBehaviour
    {
        private const string Save="BPA.Dungeon.v012.";
        public int Level {get;private set;}
        public Player Hero {get;private set;}
        public readonly List<DungeonRoom> Rooms=new();
        public readonly List<Vector2> IceLanes20=new();
        public readonly List<Vector2> WaterLanes20=new();
        public bool OnWater20(Vector2 pos){if(pos.y>-.25f||pos.y<-1.4f)return false;foreach(var lane in WaterLanes20)if(pos.x>=lane.x&&pos.x<=lane.y)return true;return false;}
        public bool OnIce20(Vector2 pos){if(pos.y<.3f||pos.y>.85f)return false;foreach(var lane in IceLanes20)if(pos.x>=lane.x&&pos.x<=lane.y)return true;return false;}
        public readonly List<DungeonRuneBox> Crates=new();
        public readonly List<DungeonBonusChest> BonusChests=new();
        internal DungeonEarlyGuidance EarlyGuidance {get;set;}
        public bool Active=>Level>=0&&!paused&&!shop&&!dead&&!won;
        public bool Has(Talent talent)=>(skills&(1<<(int)talent))!=0;
        public int Gold {get;private set;}
        public int Health {get;private set;}
        public int MaxHealth=>6+(Has(Talent.Vitality)?2:0)+(Master(4)?2:0)+(relic1==1?1:0);
        public bool Invulnerable=>invulnerable>0;
        public bool Attacking=>AttackPose>0; public bool DefeatedPose=>dead; public bool VictoryPose=>won;
        public bool Casting=>CastPose>0;
        public int SelectedElement=>element;
        private int earnedGold,combo,damageTaken,resets;
        private float comboWindow;
        public int Combo=>combo;
        private bool strikePending,spellPending;
        private int pendingElement;
        private Font vietnameseFont;
        public float AttackPose {get;private set;}
        public float CastPose {get;private set;}
        public float HurtPose {get;private set;}
        public float DashCooldown {get;set;}
        private int skills,element,stars,score,falls;
        private bool checkpoint;
        private float elapsed,attackCooldown,invulnerable,noticeTime;
        private bool paused,shop,dead,won,loading,confirmReset;
        private bool restartConfirm;
        private Vector2 strikeAim=Vector2.right, spellAim=Vector2.right;
        public bool LegacyControls=>PlayerPrefs.GetInt("BPA.InputLegacy",0)!=0;
        public Vector2 Aim {get { if(!Hero)return Vector2.right; if(LegacyControls||!Camera.main)return Vector2.right*Hero.Facing; Vector2 d=(Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)-(Vector2)Hero.transform.position;return d.sqrMagnitude>.01f?d.normalized:Vector2.right*Hero.Facing; }}
        public bool MouseWorld=>!LegacyControls&&Active;
        private bool WorldClick {get {float k=Mathf.Min(Screen.width/1280f,Screen.height/720f);if(k<=0)return false;Vector2 m=new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)/k;float w=Screen.width/k,h=Screen.height/k;return !(new Rect(12,12,490,112).Contains(m)||new Rect(w-330,12,318,hintTierRC4>0?276:209).Contains(m)||new Rect((w-240)*.5f,12,240,40).Contains(m));}}
        private string message="";
        private float exitX,exitY;
        private GUIStyle title,sub,body,small,button,center;
        public static int Unlocked=>Mathf.Clamp(PlayerPrefs.GetInt(Save+"unlocked",0),0,DungeonDesign.Count-1);
        public void Setup(int level,Player hero,float endX,float endY)
        {
            Level=level;Hero=hero;exitX=endX;exitY=endY;challengeMode=level>=0?challengeChoice:0;
            if(Application.isPlaying)DungeonDifficulty.Begin(challengeMode>0);
            relic1=level>=0&&challengeMode==0?SelectedRelic1:0;
            Gold=Mathf.Max(0,PlayerPrefs.GetInt(Save+"gold",0));skills=PlayerPrefs.GetInt(Save+"skills",0)|DungeonDesign.FreeTalentMask(level);Health=MaxHealth;
            element=Has(Talent.Flame)?1:Has(Talent.Frost)?2:Has(Talent.Storm)?3:0;
            LoadWeapons();Health=MaxHealth;Mana=MaxMana;if(Hero) Hero.SetDungeon(this);
            if(Application.isPlaying)Time.timeScale=1;
        }
        public void Gain(int gold){Gold+=gold;earnedGold+=gold;}
        public void Heal(int amount){Health=Mathf.Min(MaxHealth,Health+amount);}
        public void Notice(string text){message=text;noticeTime=3.5f;}
        public void ReleaseHeld(){if(Hero)Hero.DropHeld();DropCarry();}
        public void Damage(int amount,float sourceX)
        {
            if(!Active||invulnerable>0||Hero.Dashing)return;
            int loss=Mathf.Max(1,amount-(Has(Talent.Armor)?1:0));
            Health=Mathf.Max(0,Health-loss);damageTaken+=loss;
            invulnerable=Level<3?1.35f:1.05f;HurtPose=.26f;ReleaseHeld();
            CancelCharge();attackQueued=false;strikePending=false;spellPending=false;AttackPose=0;CastPose=0;Hero.Knockback(sourceX);
            Burst(Hero.transform.position,new Color32(255,76,98,255));DemoAudio.Play("Hurt");
            if(Health<=0)Die();
        }
        private void Die(bool count=true){if(dead||won)return;CancelCharge();dead=true;if(count)falls++;CancelWeaponAction();spellPending=false;CastPose=0;Hero.Interactive=false;ReleaseHeld();DemoAudio.Play("Defeat");Time.timeScale=0;}
        private void Update()
        {
            if(Level<0||rebindInGame||phase5Settings)return;
            if(shop&&shopConfirmKind!=0){if(DungeonKeys.Down(14)||DungeonKeys.Down(10))shopConfirmKind=0;return;}
            if(!won&&!dead && DungeonKeys.Down(14)) {if(characterInfo)OpenCharacter(false);else if(shop)SetOverlay(false,false);else SetOverlay(!paused,false);}
            if(!won&&!dead&&!shop&&DungeonKeys.Down(11)&&(characterInfo||!paused))OpenCharacter(!characterInfo);
            if(!won&&!dead && !paused && DungeonKeys.Down(10))SetOverlay(false,!shop);
            if(DungeonKeys.Down(13)&&!won&&!dead&&!shop&&!characterInfo){restartConfirm=!restartConfirm;SetOverlay(restartConfirm,false);return;}
            if(!Active)return;
            float dt=Time.deltaTime;elapsed+=dt;
            var musicRoom=CurrentRoom();string cue="P15Explore"+Level;if(musicRoom&&!musicRoom.Cleared){foreach(var e in musicRoom.Enemies)if(e&&e.Alive&&(!e.IsBoss||musicRoom.BossReady)&&Vector2.Distance(e.transform.position,Hero.transform.position)<6f){cue=e.IsBoss?"P15Boss"+Level:"P15Combat"+Level;if(e.IsBoss)break;}}DemoAudio.RequestMusic(cue);
            attackCooldown=Mathf.Max(0,attackCooldown-dt);TickCooldownV12(dt);invulnerable=Mathf.Max(0,invulnerable-dt);noticeTime=Mathf.Max(0,noticeTime-dt);
            DashCooldown=Mathf.Max(0,DashCooldown-dt);AttackPose=Mathf.Max(0,AttackPose-dt);CastPose=Mathf.Max(0,CastPose-dt);HurtPose=Mathf.Max(0,HurtPose-dt);
            if(!checkpoint&&Rooms.Count>1&&Rooms[0].Open&&Hero.transform.position.x>Rooms[1].StartX+.8f&&Hero.transform.position.y>.25f){checkpoint=true;Heal(2);RestoreMana(30);Notice("Đã tới điểm hồi sức • +2 sinh lực, +30 mana.");}
            if(!arenaCheckpointRC4&&Rooms.Count>1&&Rooms[1].BossPuzzle&&Rooms[1].BossReady&&Hero.transform.position.x>Rooms[1].EndX-17.8f){arenaCheckpointRC4=true;checkpoint=true;Notice("Điểm hồi sinh đấu trường • giữ tiến trình câu đố.");}
            if(Hero.transform.position.y< -1.9f){RecoverFall();return;}
            comboWindow=Mathf.Max(0,comboWindow-dt);if(comboWindow<=0)combo=0;
            TickWeaponImpacts();
            if(spellPending&&CastPose<=.19f){spellPending=false;SpellImpact(pendingElement);}
            TickArsenal(dt);TickMana(dt);TickElementZones(dt);
            if(DungeonKeys.Down(8)||(!LegacyControls&&WorldClick&&(Mathf.Abs(Input.mouseScrollDelta.y)>.1f)))SwapWeapon();
            if(DungeonKeys.Down(9))DropWeapon();
            if(WorldClick&&Input.GetMouseButtonDown(0)&&(!LegacyControls||SelectedPickup()))InteractOrAttack(true);else if(DungeonKeys.Down(18)){if(LegacyControls)InteractOrAttack(false);else if(!SelectedPickup())InteractOrAttack(false);}
            TickCharge(dt);
            if(DungeonKeys.Down(19)||(!LegacyControls&&WorldClick&&Input.GetMouseButtonDown(1)))BeginWeaponAttack(true);
            if(DungeonKeys.Down(6))ToggleCarry();
            if(DungeonKeys.Down(12)) {ReleaseHeld();bool all=true;foreach(var crate in Crates)if(crate)all &= crate.Restore();resets++;Notice(all?"Đã đặt lại hộp chưa khóa; ấn đã giải được giữ nguyên.":"Người hoặc Box đang chắn vị trí xuất phát. Hãy dời ra rồi nhấn "+DungeonKeys.Text(12)+".");}
            if(!LegacyControls&&WorldClick&&Input.GetMouseButtonDown(2)&&!Casting){for(int k=1;k<=4;k++){int next=(element+k)%4;if(next==0||Has((Talent)(next+1))){element=next;break;}}Notice(element==0?"Vũ khí trung tính":element==1?"Lửa":element==2?"Băng":"Sét");}
            if(DungeonKeys.Down(20)&&!Casting){element=0;Notice("Vũ khí trung tính");}
            if(DungeonKeys.Down(15)&&!Casting&&Has(Talent.Flame))element=1;
            if(DungeonKeys.Down(16)&&!Casting&&Has(Talent.Frost))element=2;
            if(DungeonKeys.Down(17)&&!Casting&&Has(Talent.Storm))element=3;
            if(DungeonKeys.Down(7))Cast();
            if(Mathf.Abs(Hero.transform.position.x-exitX)<.85f && Mathf.Abs(Hero.transform.position.y-(exitY+.55f))<1.1f)
            {
                bool all=true;foreach(var r in Rooms)all &=r.Open;
                if(all)Win();else if(noticeTime<=0)Notice("Hoàn thành các nhiệm vụ của cả hai phòng trước.");
            }
        }
        private DungeonRoom CurrentRoom()
        {if(!Hero)return null;float x=Hero.transform.position.x;foreach(var r in Rooms)if(x>=r.StartX-.3f&&x<=r.EndX+.3f)return r;return null;}
        private string ContextAction()
        {
            var pickup=SelectedPickup();if(pickup)return pickup.Prompt;
            foreach(var room in Rooms)if(room.ChestNearby)return room.ExplorationCleared?"Chuột trái • Mở rương":"Chuột trái • Đánh (rương còn khóa)";
            foreach(var cache in BonusChests)if(cache&&cache.Nearby)return "Chuột trái • Mở rương bí mật";
            var here=CurrentRoom();if(here&&here.ExplorationCleared){
            foreach(var cage in Cages)if(cage&&cage.Nearby)return "Chuột trái • Mở lồng sắt";
            foreach(var mirror in Mirrors)if(mirror&&mirror.Nearby)return "Chuột trái • Xoay gương";
            foreach(var relay in RelaysRC4)if(relay&&relay.Nearby)
                return EarlyGuidance?.At(Hero.transform.position) ?? "Chuột trái • Gạt cần";
            }
            string lesson=EarlyGuidance?.At(Hero.transform.position);
            if(lesson!=null)return lesson;
            var dropped=NearWeapon();if(dropped&&SafeToPickWeapon(here))return "Chuột trái • Nhặt "+DungeonWeapons.Names[dropped.Index];
            return (Carrying?DungeonKeys.Text(6)+" • Đặt hộp   ":"")+"Chuột trái • "+DungeonWeapons.Names[(int)Equipped]+"   Chuột phải • "+DungeonWeapons.Specials[(int)Equipped];
        }
        private string PuzzleHint(DungeonRoom room)
        {
            if(!room)return "Đi tới cổng và khám phá đường tiếp theo.";
            if(room.BossReady&&!room.Cleared&&room.BossPuzzle)return room.BossPuzzle.Hint;
            if(!room.ExplorationCleared)return "Hạ quái; chuột trái đánh, chuột phải tuyệt chiêu. Rương là phần thưởng tùy chọn.";
            
            
            int req=DungeonDesign.Required(Level);
            if(req>=0&&!Has((Talent)req))return DungeonKeys.Text(10)+": học "+DungeonDesign.TalentNames[req]+" để tiếp tục.";
            foreach(var seal in room.Seals)if(!seal.Lit)
            {
                string rune=DungeonDesign.RuneName(seal.Element);
                if(seal.ArrowPending)return "Cơ quan: dùng "+DungeonWeapons.Names[(int)seal.ArrowTarget.RequiredWeapon]+" từ giá đồ miễn phí. Ngắm đúng biểu tượng rồi đánh.";
                if(seal.LockedByPuzzle)return "Lồng vàng: chìa khóa. Khóa ánh sáng: xoay từng gương nối tia tới đích.";
                if(seal.KongPending)return seal.KongHint;if(seal.RelayPending)return Level>=8?seal.RelayHintRC4():"Cần gạt "+rune+" • "+seal.RelaysLit+"/"+seal.RelayCount+". Click cần gạt ở tầng cao hoặc hầm.";
                if(seal.ReactionPending)return seal.Reaction.Hint;
                if(Level==2&&seal.Elevated)return "Thang Sét: lên sảnh cao, click cần gạt và đưa Box Gỗ tới ấn.";
                if(Level==2&&seal.PuzzleCrate&&!seal.PuzzleCrate.Charged)return "Đưa Box đến trạm cùng hệ, chọn "+DungeonKeys.Text(20)+" rồi nhấn "+DungeonKeys.Text(7)+" (miễn phí).";
                if(seal.Elevated)return (seal.PuzzleCrate&&!seal.PuzzleCrate.Charged?DungeonKeys.Text(7)+" nạp hộp trước. ":"")+DungeonKeys.Text(6)+": nhấc hộp, nhảy lên bậc, "+DungeonKeys.Text(6)+" đặt hộp lên ấn cao.";
                return "Ấn "+rune+": "+(seal.PuzzleCrate&&seal.PuzzleCrate.Charged?"giữ "+DungeonKeys.Text(5)+" để đưa hộp đúng loại":"đến gần hộp, "+DungeonKeys.Text(7)+" nạp nguyên tố, giữ "+DungeonKeys.Text(5)+" di chuyển")+"; thả "+DungeonKeys.Text(5)+" và đứng yên 0,3s.";
            }
            if(room.Index==0)
            {
                if(Level==2)return "Cửa đã mở. Đi sang kho chìa vàng ở phòng 2.";
                if(Level==4)return "Cầu băng đã được kích hoạt. Đi qua vực đến phòng 2.";
                if(Level==5)return "Bè sét đã chạy. Chờ bè ở sát bờ rồi bước lên, xuống ở bờ bên kia.";
                if(Level==1||Level>=6)return "Cửa đã mở. Nhảy về phía vực rồi nhấn "+DungeonKeys.Text(4)+" để lướt sang phòng 2.";
                return "Cửa đã mở. Nhảy qua khe vực để đến phòng 2.";
            }
            return Level==2?"Đã giải đủ ấn. Dùng thang tắt xuống cổng cuối.":"Đã giải đủ ấn. Leo các bậc đá và đến cổng cuối.";
        }
        private bool targetClick;
        public bool CanTarget(Vector2 world,float radius=1.2f)=>!targetClick||!Camera.main||Vector2.Distance((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition),world)<radius;
        private void InteractOrAttack(bool mouse)
        {
            targetClick=mouse;if(mouse&&TryPickupV12())return;
            foreach(var room in Rooms)if(room.ExplorationCleared&&room.TryChest()){attackQueued=false;return;}
            foreach(var cache in BonusChests)if(cache&&cache.TryOpen()){attackQueued=false;return;}
            // Never let a locked cage or mirror steal the attack key during combat.
            var roomNow=CurrentRoom();
            if(roomNow&&roomNow.BossReady&&roomNow.BossPuzzle&&!Attacking&&!Casting&&!Carrying&&!Hero.HeldBox&&roomNow.BossPuzzle.TryActivateRC4()){attackQueued=false;return;}
            if(roomNow&&roomNow.ExplorationCleared&& !Attacking&&!Casting&&!Carrying&&!Hero.HeldBox && PuzzleInteract()){attackQueued=false;return;}
            if(!Carrying&&!Hero.HeldBox&&!Attacking&&!Casting&&!Hero.Dashing&&TrySupplyBow()){attackQueued=false;return;}
            
            targetClick=false;if(mouse)StartCharge();else BeginWeaponAttack(false);
        }
        private void RecoverFall()
        {
            if(!Active)return;Health=Mathf.Max(0,Health-1);damageTaken++;falls++;
            if(Health==0){Die(false);return;}
            ReleaseHeld();CancelCharge();attackQueued=false;strikePending=false;spellPending=false;AttackPose=0;CastPose=0;foreach(var bolt in GetComponentsInChildren<DungeonHeroBolt>())ReturnBolt(bolt);elementZones.Clear();foreach(var enemyBolt in GetComponentsInChildren<DungeonProjectile>())Destroy(enemyBolt.gameObject);
            var room=checkpoint?Rooms[1]:Rooms[0];Hero.Teleport(new Vector2(room.StartX+.7f,.66f));
            invulnerable=2f;HurtPose=0;DemoAudio.Play("Hurt");Notice("Rơi vực: mất 1 máu, trở về điểm an toàn.");
        }
        private void HitEnemies(Vector2 at,float range,int damage,bool frost,bool directional)
        {
            var room=CurrentRoom();if(!room)return;
            bool elementFrost=frost||(ElementInfusedV12&&ElementIsFrostV12);
            Color tint=InfusedWeaponTintV12((int)Equipped);
            string motif=ElementImpactArtV12(Equipped==Weapon.Axe?"DV06EarthHit":"DV06Flash");
            foreach(var enemy in room.Enemies)
            {
                if(!enemy||!enemy.Alive)continue;Vector2 diff=(Vector2)enemy.transform.position-at;
                if(diff.magnitude>range|| (directional&&diff.magnitude>.20f&&Vector2.Dot(diff.normalized,strikeAim)<(chargedStrike>.35f?-.38f:-.05f)))continue;
                bool blocked=!ClearAttackLine(at,enemy.transform.position);
                if(!blocked){int before=enemy.HP;enemy.Hit(damage,elementFrost,Equipped==Weapon.Axe&&(specialStrike||chargedStrike>.35f));if(enemy.HP>=before)continue;enemy.CombatKnockback(at,specialStrike&&Equipped==Weapon.Saber?-2.5f:specialStrike||chargedStrike>.35f?3.5f:1.5f);ElementAfterHit(enemy,strikeElement,damage,room,true,-1,specialStrike);ElementAreaAfterHit(room,enemy.transform.position,strikeElement,ElementRank(strikeElement),specialStrike,chargedStrike>.35f);DemoAudio.Play("V07Hit"+DungeonWeapons.Arts[(int)Equipped]);if(!specialStrike)RestoreMana(3);ImpactBurst(enemy.transform.position,tint,(specialStrike||chargedStrike>.35f)&&Attacking,motif);}
            }
        }
        private void Cast()
        {
            CancelCharge();
            if(HurtPose>0||AttackPose>0||CastPose>0||Hero.Dashing||Carrying)return;
            if(TryCrystalCharge())return;
            DungeonRuneBox nearest=null;float best=2.1f;Vector2 at=Hero.transform.position;
            foreach(var crate in Crates)
            {
                if(!crate||crate.Caged||crate.Charged||crate.Sealed||crate.NeedsSealEnergy)continue;float d=Vector2.Distance(crate.transform.position,at);if(d>=best)continue;
                bool blocked=false;foreach(var hit in Physics2D.LinecastAll(at,crate.transform.position))if(hit.collider&&!hit.collider.isTrigger&&!hit.collider.GetComponent<Player>()&&hit.collider.GetComponent<DungeonRuneBox>()!=crate){blocked=true;break;}
                if(!blocked){best=d;nearest=crate;}
            }
            if(nearest)
            {
                if(nearest.Charge(element)){CastPose=.40f;spellAim=Aim;Notice("Đã nạp hộp "+DungeonDesign.RuneName(nearest.Element)+"!");Burst(nearest.transform.position,DungeonDesign.RuneColor(nearest.Element));}
                else if(!DungeonRuneBox.MatchesCast(nearest.Element,element))Notice("Sai nguyên tố! Chọn "+DungeonDesign.RuneName(nearest.Element)+" trước khi nạp (hoặc dùng trạm đúng hệ ở chế độ trung tính).");
                else Notice("Hộp cần trạm nạp, nguồn liên kết hoặc nguyên tố chưa mở.");
                return;
            }
            if(element==0){Notice("Phép nguyên tố sẽ mở miễn phí khi tiến sâu hơn.");return;}
            if(castCooldown>0||HurtPose>0||AttackPose>0||Hero.HeldBox)return;
            if(!SpendMana(SpellMana[element-1]))return;Hero.FaceForAction();StartSpellCooldownV12();CastPose=.40f;
            pendingElement=element;spellAim=Aim;spellPending=true;
        }
        private void SpellImpact(int chosen)
        {
            Vector2 at=Hero.transform.position;
            Rune rune=chosen==1?Rune.Flame:chosen==2?Rune.Frost:Rune.Storm;
            Color tint=DungeonDesign.RuneColor(rune);
            if(chosen==2){var room=CurrentRoom();if(room)foreach(var enemy in room.Enemies)if(enemy&&enemy.Alive&&Vector2.Distance(at,enemy.transform.position)<=3f&&ClearAttackLine(at,enemy.transform.position)){int before=enemy.HP;enemy.Hit(2+(Master(1)?1:0),true);if(enemy.HP<before){enemy.ApplyElement(2,ElementRank(2));ImpactBurst(enemy.transform.position,tint,true,"DV06FrostHit");}}CreateElementZone(room,at,2,ElementRank(2));}
            else {var room=CurrentRoom();if(room)LaunchBolt(room,at,spellAim,"Orb",chosen,chosen==1?3+(Master(0)?2:0):2+(Master(2)?2:0),chosen==3?15:9,chosen==3?8:6,chosen==3,true,chosen==1?1.05f:0f,null,true,false);}
            // New layered spell sheet replaces overlapping legacy rings.
            SpellFxV12(chosen,chosen==2?at:at+spellAim*.80f,spellAim);Burst(at,tint,18);DemoAudio.Play(chosen==1?"CastFlame":chosen==2?"CastFrost":"CastStorm");
        }
        private void Effect(string art,Vector2 at,Vector2 size,Color color,bool flip,float life)
        {
            FxPool.Spawn(art,at,size,10,color,life,Vector2.zero,0,flip);
        }
        public void Fire(Vector2 at,Vector2 dir,int damage,DungeonRoom room,bool archer=false)
        {
            if(!room||!room.CanFire20)return;
            var item=new GameObject("Enemy bolt");item.transform.SetParent(transform,false);item.transform.position=at;
            Color tint=room.BossReady&&room.BossPuzzle?BossTint():new Color32(255,105,148,255);DemoArt.Paint(item,archer?"DArrow":"V10EnemyBolt",archer?new Vector2(.52f,.17f):new Vector2(.42f,.32f),9,tint);item.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);item.AddComponent<DungeonProjectile>().Setup(this,room,dir,DungeonDifficulty.ProjectileDamage(Level,damage,room.BossReady&&room.BossPuzzle),(archer?7.5f:4.8f)*DungeonDifficulty.ProjectileSpeed(Level),room.BossReady&&room.BossPuzzle?0f:DungeonWeapons.EnemyRange(archer?Foe.Archer:Foe.Mage));
        }
        public void Burst(Vector2 at,Color color,int count=10)
        {
            for(int i=0;i<Mathf.Min(PlayerPrefs.GetInt("BPA.ReduceVFX",0)!=0?Mathf.Max(1,count/3):count,16);i++)
            {
                FxPool.Spawn("Solid",at,Vector2.one*Random.Range(.045f,.11f),12,color,.35f+Random.value*.2f,Random.insideUnitCircle*2.8f+Vector2.up);
            }
        }
        private void Win()
        {
            if(won)return;CancelWeaponAction();spellPending=false;CastPose=0;won=true;Hero.Interactive=false;ReleaseHeld();
            if(challengeMode>0){FinishChallenge();DemoAudio.Play(challengePassed?"Victory":"Defeat");Time.timeScale=0;return;}
            stars=1+(elapsed<=DungeonDesign.TargetTime(Level)?1:0)+(Hero.Moves<=DungeonDesign.TargetMoves(Level)&&resets==0&&falls==0?1:0);
            score=Mathf.Max(100,2000+earnedGold*3+Health*100-(int)(elapsed*3)-Hero.Moves*10-falls*150-damageTaken*25-resets*80);
            BackupProgress();SaveWeapons();PlayerPrefs.SetInt(Save+"gold",Gold);PlayerPrefs.SetInt(Save+"skills",skills);PlayerPrefs.SetInt(Save+"unlocked",Mathf.Max(Unlocked,Mathf.Min(Level+1,9)));
            string key=Save+"L"+Level;PlayerPrefs.SetInt(key+"stars",Mathf.Max(stars,PlayerPrefs.GetInt(key+"stars",0)));
            RecordWin1();PlayerPrefs.Save();DemoAudio.Play("Victory");Time.timeScale=0;
        }
        private void RespawnCheckpoint()
        {
            if(!dead||!checkpoint||Rooms.Count<2)return;
            dead=false;CancelWeaponAction();elementZones.Clear();foreach(var enemyBolt in GetComponentsInChildren<DungeonProjectile>())Destroy(enemyBolt.gameObject);foreach(var bolt in GetComponentsInChildren<DungeonHeroBolt>())ReturnBolt(bolt);Time.timeScale=1;Health=MaxHealth;Mana=MaxMana;invulnerable=2f;HurtPose=0;ReleaseHeld();Hero.Interactive=true;
            foreach(var e in Rooms[1].Enemies)if(e&&e.Alive)e.OnHeroRespawnRC4();
            Hero.Teleport(new Vector2(arenaCheckpointRC4?Rooms[1].EndX-17.4f:Rooms[1].StartX+.6f,.65f));
            Notice(arenaCheckpointRC4?"Đã hồi sinh tại đấu trường. Tiến trình giải đố được giữ.":"Đã hồi sinh tại phòng 2. Tiến độ được giữ, điểm bị trừ.");
        }
        private void SetOverlay(bool pause,bool store){paused=pause;shop=store;shopConfirmKind=0;phase5Settings=false;if(!pause)restartConfirm=false;CancelWeaponAction();spellPending=false;CastPose=0;Hero.Interactive=!(paused||shop);Hero.DropHeld();Time.timeScale=paused||shop?0:1;}
        private void Load(string scene){if(loading)return;loading=true;Time.timeScale=1;SceneManager.LoadScene(scene);}
        private void Buy(int i)
        {
            if(Has((Talent)i))return;
            if(i<6){Notice("Kỹ năng này mở miễn phí từ ải "+(i+2));return;}
            int required=DungeonDesign.Required(Level);
            if(required>=0&&!Has((Talent)required)&&i!=required){Notice("Học kỹ năng bắt buộc của ải trước.");return;}
            
            if(Gold<DungeonDesign.Costs[i]){Notice("Thiếu vàng cho nâng cấp tùy chọn.");return;}
            Gold-=DungeonDesign.Costs[i];skills|=1<<i;if(i==(int)Talent.Vitality)Heal(2);
            if(i>=2&&i<=4&&!Casting)element=i-1;
            Notice("Đã học: "+DungeonDesign.TalentNames[i]);DemoAudio.Play("Chest");
        }
        private void OnGUI()
        {
            if(title==null)Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);if(scale<=0)return;
            var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));float w=Screen.width/scale,h=Screen.height/scale;
            if(Level<0)Menu(w,h);else if(rebindInGame)BindingMenu(w,h);else if(phase5Settings)Phase5Settings(w,h,true);else HUD(w,h);
            GUI.matrix=old;
        }
        private int menuPage;
        private void Menu(float w,float h)
        {
            if(menuPage==0){MenuHome(w,h);return;}
            if(menuPage==2){Phase5Settings(w,h,false);return;}
            if(menuPage==3){BindingMenu(w,h);return;}
            if(menuPage==4){Wardrobe1(w,h);return;}
            float x=(w-1000)/2,y=(h-600)/2;Panel(new Rect(x,y,1000,600));
            Label(x+36,y+25,925,55,"BOX PUSHER ADVENTURE",title);
            Label(x+38,y+81,920,38,"ASCENSION • THỨC TỈNH",sub);
            Label(x+38,y+124,920,38,"Giải đố bằng hộp • Thu thập vàng • Học kỹ năng • Chinh phục 10 ải",body);
            if(Btn(x+38,y+165,260,42,"TIẾP TỤC  /  "+(Unlocked+1).ToString("00"))){SelectChallenge(0);Load(DungeonDesign.Scene(Unlocked));}
            ChallengeMenu(x,y);
            Label(x+324,y+165,400,42,"VÀNG  "+Gold+"     KỸ NĂNG  "+CountSkills()+" / 9",sub);
            if(Btn(x+740,y+165,220,42,PlayerPrefs.GetInt(Save+"daily"+today,0)>0?"HÔM NAY: ĐÃ ĐẠT":"THỬ THÁCH NGÀY",ChallengeAvailable(0)))DailyChallenge();
            for(int i=0;i<10;i++)
            {
                float bx=x+38+(i%5)*187,by=y+258+(i/5)*78;bool locked=i>Unlocked||(challengeChoice>0&&!ChallengeAvailable(i));
                if(Btn(bx,by,176,69,(i+1).ToString("00")+"  "+(locked?"KHÓA":challengeChoice>0?ChallengeRecord(i):PlayerPrefs.GetInt(Save+"L"+i+"stars",0)+" / 3")+"\n"+DungeonDesign.Names[i],!locked)&&!locked){dailyKey=null;Load(DungeonDesign.Scene(i));}
            }
            Label(x+38,y+428,910,58,DungeonKeys.Text(0)+"/"+DungeonKeys.Text(1)+": đi • "+DungeonKeys.Text(2)+": nhảy • "+DungeonKeys.Text(21)+"/"+DungeonKeys.Text(3)+": leo • "+DungeonKeys.Text(4)+": lướt\n"+DungeonKeys.Text(5)+": kéo/đẩy • "+DungeonKeys.Text(6)+": nhấc • Chuột trái/phải: đánh • "+DungeonKeys.Text(7)+": phép • "+DungeonKeys.Text(10)+": shop",body);
            Label(x+38,y+501,560,30,"ÂM THANH",small);AudioListener.volume=GUI.HorizontalSlider(new Rect(x+126,y+510,185,22),AudioListener.volume,0,1);
            if(Btn(x+340,y+500,180,38,"LƯU ÂM LƯỢNG")){PlayerPrefs.SetFloat("BPA.LostCore.Volume",AudioListener.volume);PlayerPrefs.Save();}
            if(Btn(x+535,y+500,200,38,confirmReset?"XÁC NHẬN XÓA":"XÓA TIẾN ĐỘ")) {if(confirmReset){ResetSave();Load("MainMenu");}else confirmReset=true;}
            if(Btn(x+750,y+500,176,38,"QUAY LẠI"))menuPage=0;
            if(Btn(x+38,y+550,235,32,LegacyControls?"PHÍM CŨ: BẬT":"CHUỘT + PHÍM: BẬT")){PlayerPrefs.SetInt("BPA.InputLegacy",LegacyControls?0:1);PlayerPrefs.Save();}
            Label(x+290,y+551,670,24,challengeChoice==0?"v1.0 RC6 • "+DungeonKeys.Text(8)+" đổi • "+DungeonKeys.Text(9)+" thả • "+DungeonKeys.Text(11)+" hồ sơ":"Chọn ải đã qua để luyện tập; phần thưởng không chuyển về cốt truyện.",small);
        }
        private int CountSkills(){int c=0;for(int i=0;i<9;i++)if(Has((Talent)i))c++;return c;}
        private void ResetSave(){BackupProgress();PlayerPrefs.DeleteKey(Save+Records20);PlayerPrefs.DeleteKey(Save+Records1);PlayerPrefs.DeleteKey(Save+RecordsRC2);PlayerPrefs.DeleteKey(Save+ChallengesRC2);PlayerPrefs.DeleteKey(Save+RecordsRC4);PlayerPrefs.DeleteKey(Save+ChallengesRC4);PlayerPrefs.DeleteKey(Save+"daily"+today);PlayerPrefs.DeleteKey(Save+"masteries");PlayerPrefs.DeleteKey(Save+"weapons");PlayerPrefs.DeleteKey(Save+"equipped");PlayerPrefs.DeleteKey(Save+"reserve");PlayerPrefs.DeleteKey(Save+"forgeRanks");PlayerPrefs.DeleteKey(Save+"phase2ElementRanks");PlayerPrefs.DeleteKey(Save+"gold");PlayerPrefs.DeleteKey(Save+"skills");PlayerPrefs.DeleteKey(Save+"unlocked");for(int i=0;i<10;i++){PlayerPrefs.DeleteKey(Save+"L"+i+"stars");PlayerPrefs.DeleteKey(Save+"L"+i+"time");PlayerPrefs.DeleteKey(Save+"L"+i+"score");for(int m=1;m<=3;m++)PlayerPrefs.DeleteKey(Save+"challenge"+m+"L"+i);}PlayerPrefs.Save();}
        private void HUD(float w,float h)
        {
            var r=CurrentRoom();if(!r&&Rooms.Count>1)r=Hero.transform.position.x<Rooms[1].StartX?Rooms[0]:Rooms[1];
            Panel(new Rect(12,12,490,112));DrawIcon("R1Portrait"+Outfit1.Index,new Rect(24,21,80,80));
            Label(111,16,160,22,"SINH LỰC  "+Health+" / "+MaxHealth,small);Meter(new Rect(111,40,237,15),(float)Health/MaxHealth,new Color32(213,59,82,255));
            Label(111,57,220,21,"MANA  "+(int)Mana+" / "+MaxMana,small);Meter(new Rect(111,80,237,13),Mana/MaxMana,new Color32(47,151,242,255));
            DrawIcon("DCoin",new Rect(364,23,23,23));Label(391,18,100,30,Gold.ToString(),sub);DrawIcon("DKey",new Rect(364,62,23,23));Label(391,57,100,30,r?r.KeyCount.ToString():"0",sub);
            Label(112,96,360,22,DungeonKeys.Get(7)+"  "+(element==0?"Trung tính":element==1?"Lửa":element==2?"Băng":"Sét"),small);
            Panel(new Rect(w-330,12,318,147));Label(w-318,17,294,28,"ẢI "+(Level+1).ToString("00")+"  •  "+DungeonDesign.Names[Level],sub);
            if(r){Label(w-318,48,294,25,"P"+(r.Index+1)+"/2 • Quái "+r.Defeated+"/"+r.Enemies.Count+" • Ấn "+r.LitCount+"/"+r.Seals.Count,small);Meter(new Rect(w-318,76,294,8),r.Seals.Count==0?0:(float)r.LitCount/r.Seals.Count,new Color32(215,178,100,255));}
            DrawIcon("DShop"+DungeonWeapons.Arts[(int)Equipped],new Rect(w-318,90,45,45));Label(w-266,86,180,30,DungeonWeapons.Names[(int)Equipped],small);Label(w-266,116,180,24,"MP "+SpecialMana((int)Equipped)+" • "+RankNames[Rank((int)Equipped)],small);
            if(OtherWeapon>=0){DrawIcon("DShop"+DungeonWeapons.Arts[OtherWeapon],new Rect(w-71,92,40,40));Label(w-85,132,60,21,weaponRemaining[OtherWeapon]>0?weaponRemaining[OtherWeapon].ToString("0.0")+"s":"II • R"+(Rank(OtherWeapon)+1),small);}
            BossHud(w,r);if(Active){DrawProgressMap(w,h);DrawChapter1(w,h);DrawHintRC4(w,h,r);}
            // Hints fade after the introduction; no persistent walkthrough for late chapters.
            if(Level<=2&&Active){var previousColor=GUI.color;GUI.color=new Color(1,1,1,Level==0?.78f:Level==1?.60f:.42f);Label(25,h-51,w-50,34,PuzzleHint(r),body);GUI.color=previousColor;}
            else if(Active&&r&&r.BossReady&&!r.Cleared&&r.BossPuzzle)Label(25,h-51,w-50,34,r.BossPuzzle.Hint,small);
            if(Active){Label(24,127,490,25,Charging?"TỤ LỰC • THẢ CHUỘT TRÁI ĐỂ ĐÁNH":ContextAction(),small);if(Charging)Meter(new Rect(24,153,220,10),ChargeFraction,DungeonWeapons.Colors[(int)Equipped]);if(!LegacyControls&&WorldClick){Vector2 m=new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)/Mathf.Min(Screen.width/1280f,Screen.height/720f);Fill(new Rect(m.x-9,m.y-1,18,2),new Color(.6f,.88f,1,.8f));Fill(new Rect(m.x-1,m.y-9,2,18),new Color(.6f,.88f,1,.8f));}}
            if(Active){DrawCooldownV12(w,h);DrawPickupV12(Mathf.Min(Screen.width/1280f,Screen.height/720f),w,h);}
            if(noticeTime>0&&!shop){Panel(new Rect((w-650)/2,h-103,650,39));Label((w-630)/2,h-102,630,37,message,center);}
            if(characterInfo)CharacterPanel(w,h);else if(shop){if(shopConfirmKind!=0)DrawShopConfirm(w,h);else Shop(w,h);}else if(paused||dead||won)Overlay(w,h);
        }
        private bool arenaCheckpointRC4;
        private int hintTierRC4;
        private DungeonRoom hintRoomRC4;
        private void DrawHintRC4(float w,float h,DungeonRoom room){
            if(hintRoomRC4!=room){hintRoomRC4=room;hintTierRC4=0;}
            if(Btn(w-325,190,310,26,hintTierRC4==0?"GỢI Ý • mở":hintTierRC4==3?"GỢI Ý • đóng":"GỢI Ý • cấp "+(hintTierRC4+1)))hintTierRC4=(hintTierRC4+1)%4;
            if(hintTierRC4==0||!room)return;
            string text=hintTierRC4==1?(!room.ExplorationCleared?"Dọn quái trong phòng.":"Ấn còn thiếu: "+(room.Seals.Count-room.LitCount)+" • kiểm tra cơ quan."):hintTierRC4==2?PuzzleHint(room):DetailedHintRC4(room);
            Panel(new Rect(w-330,220,318,68));Label(w-320,224,298,60,text,small);
        }
        private string DetailedHintRC4(DungeonRoom room){
            foreach(var seal in room.Seals)if(!seal.Lit){if(seal.KongPending)return seal.KongHint;if(seal.RelayPending)return seal.RelayHintRC4();if(seal.LockedByPuzzle)return "Tìm lồng vàng hoặc mạch gương xanh; tia phải tới tinh thể đích, không tới vật hấp thụ đỏ.";if(seal.ReactionPending)return seal.Reaction.Hint;return PuzzleHint(room);}
            return PuzzleHint(room);
        }
        private void DrawProgressMap(float w,float h){if(Rooms.Count!=2)return;float x=w-325,y=166,ww=310;float end=Rooms[1].EndX;if(end<=0)return;Fill(new Rect(x,y,ww,22),new Color(.025f,.045f,.075f,.80f));foreach(var room in Rooms){float rx=x+room.StartX/end*ww;float rw=(room.EndX-room.StartX)/end*ww;Fill(new Rect(rx+2,y+9,Mathf.Max(1,rw-4),5),room.Open?new Color(.30f,.73f,.56f):new Color(.23f,.33f,.47f));}float hx=x+Mathf.Clamp01(Hero.transform.position.x/end)*ww;Fill(new Rect(hx-2,y+5,4,13),new Color(1,.85f,.45f));}
        private void Shop(float w,float h)
        {
            Fill(new Rect(0,0,w,h),new Color(0,0,0,.70f));float x=(w-980)/2,y=(h-570)/2;Panel(new Rect(x,y,980,570));
            Label(x+25,y+12,690,47,"CỬA HÀNG CỔ NGỮ",title);
            DrawIcon("DCoin",new Rect(x+760,y+20,34,34));Label(x+800,y+16,155,40,Gold+" vàng",sub);
            if(Btn(x+25,y+66,225,35,"KỸ NĂNG HỌC",shopPage!=0))shopPage=0;
            if(Btn(x+260,y+66,225,35,"VŨ KHÍ",shopPage!=1))shopPage=1;
            if(Btn(x+495,y+66,225,35,"NÂNG CẤP CAO",shopPage!=2))shopPage=2;
            if(Btn(x+730,y+66,225,35,"CÂY NGUYÊN TỐ",shopPage!=3))shopPage=3;
            if(shopPage==3){Phase2ElementShop(x,y);return;}
            if(shopPage==1){WeaponShop(x,y);return;}if(shopPage==2){MasterShop(x,y);return;}
            int required=DungeonDesign.Required(Level);
            for(int i=0;i<9;i++)
            {
                float bx=x+25+i%3*310,by=y+108+i/3*116;Panel(new Rect(bx,by,300,110));
                bool own=Has((Talent)i),available=i>=6;
                DrawIcon(SkillIcons[i],new Rect(bx+10,by+8,54,54));
                Label(bx+73,by+5,218,29,DungeonDesign.TalentNames[i]+(i==required?" *":""),sub);
                Label(bx+73,by+34,218,34,DungeonDesign.TalentText[i],small);
                if(PriceButton(bx+10,by+72,280,32,own?(i<6?"ĐÃ MỞ MIỄN PHÍ":"ĐÃ HỌC"):!available?"MIỄN PHÍ ẢI "+(i+2):"MUA",DungeonDesign.Costs[i],!own&&available,!own&&available,i==required))BeginShopConfirm(3,i);
            }
            Label(x+25,y+472,725,65,noticeTime>0?message:"Kỹ năng di chuyển và nguyên tố mở miễn phí. Vàng dành cho nâng cấp tự chọn.",body);
            if(Btn(x+760,y+484,190,48,"ĐÓNG / "+DungeonKeys.Text(10)))SetOverlay(false,false);
        }
        private void Overlay(float w,float h)
        {
            if(won&&Level==9&&challengeMode==0){DrawKongEnding(w,h);return;}
            Fill(new Rect(0,0,w,h),new Color(0,0,0,.72f));float x=(w-620)/2,y=(h-390)/2;Panel(new Rect(x,y,620,390));
            Label(x+35,y+25,550,65,won?(Level==9?"HÀNH TRÌNH HOÀN TẤT":"HOÀN THÀNH ẢI"):dead?"THẤT BẠI":"TẠM DỪNG",title);
            Label(x+35,y+95,550,50,won?(challengeMode>0?"KẾT QUẢ THỬ THÁCH":(Level==9?"Cổ ngữ đã thức tỉnh • ":"")+"SAO "+stars+"/3    ĐIỂM "+score+"    VÀNG "+Gold):dead?(checkpoint?"Có điểm hồi sinh. Tiếp tục hoặc chơi lại ải.":"Chơi lại từ đầu. Phần thưởng chưa lưu sẽ mất."):"Tiếp tục hành trình khi bạn sẵn sàng.",body);
            if(won&&challengeMode>0){Label(x+35,y+142,550,48,ChallengeSummary(),small);if(Btn(x+35,y+195,550,40,"VỀ MENU THỬ THÁCH"))Load("MainMenu");}
            else if(won) {Label(x+35,y+142,550,27,"KỶ LỤC TG  "+BestTime1().ToString("0.0")+" giây  /  ĐIỂM CAO  "+BestScore1(),small);if(Btn(x+35,y+170,550,55,Level==9?"VỀ MENU":"ẢI TIẾP THEO"))Load(Level==9?"MainMenu":DungeonDesign.Scene(Level+1));}
            else if(!dead){if(Btn(x+35,y+170,550,55,restartConfirm?"XÁC NHẬN CHƠI LẠI":"TIẾP TỤC")){if(restartConfirm)Load(DungeonDesign.Scene(Level));else SetOverlay(false,false);}}
            else if(checkpoint){if(Btn(x+35,y+170,550,55,"HỒI SINH"))RespawnCheckpoint();}
            if(Btn(x+35,y+240,265,50,"CHƠI LẠI"))Load(DungeonDesign.Scene(Level));
            if(Btn(x+320,y+240,265,50,"MENU CHÍNH"))Load("MainMenu");
            if(!dead&&!won&&Btn(x+35,y+294,550,27,"CÀI ĐẶT • PHÍM / HÌNH / ÂM THANH")){phase5Settings=true;}
            Label(x+35,y+326,100,30,"ÂM LƯỢNG",small);float v=GUI.HorizontalSlider(new Rect(x+135,y+333,450,20),AudioListener.volume,0,1);if(Mathf.Abs(v-AudioListener.volume)>.001f){AudioListener.volume=v;PlayerPrefs.SetFloat("BPA.LostCore.Volume",v);PlayerPrefs.Save();}
        }
        private void OnDestroy(){if(hitStopActive&&Mathf.Abs(Time.timeScale-.12f)<.001f)Time.timeScale=1;if(vietnameseFont)Destroy(vietnameseFont);}
        private void Styles(){vietnameseFont=Font.CreateDynamicFontFromOSFont(new[]{"Arial","Segoe UI","Tahoma"},18);title=Style(42,new Color32(224,233,248,255),true);sub=Style(23,new Color32(255,211,130,255),true);body=Style(18,new Color32(232,233,246,255),false);small=Style(15,new Color32(190,207,227,255),false);center=Style(18,Color.white,true);center.alignment=TextAnchor.MiddleCenter;button=Style(17,new Color32(255,240,209,255),true);button.alignment=TextAnchor.MiddleCenter;}
        private GUIStyle Style(int size,Color c,bool bold){var s=new GUIStyle(GUI.skin.label){font=vietnameseFont?vietnameseFont:GUI.skin.font,fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,wordWrap=true,alignment=TextAnchor.MiddleLeft};s.normal.textColor=c;return s;}
        private static void Label(float x,float y,float w,float h,string text,GUIStyle s)=>GUI.Label(new Rect(x,y,w,h),text,s);
        private static void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
        private static void Panel(Rect r){Fill(r,new Color(.023f,.035f,.09f,.95f));Color gold=new Color32(199,154,86,255),blue=new Color32(45,105,170,255);Fill(new Rect(r.x,r.y,r.width,2),gold);Fill(new Rect(r.x,r.yMax-2,r.width,2),gold);Fill(new Rect(r.x,r.y,2,r.height),gold);Fill(new Rect(r.xMax-2,r.y,2,r.height),gold);Fill(new Rect(r.x+4,r.y+4,r.width-8,1),blue);Fill(new Rect(r.x+4,r.yMax-5,r.width-8,1),blue);for(int i=0;i<2;i++){float x=i==0?r.x:r.xMax-8;Fill(new Rect(x,r.y,8,8),gold);Fill(new Rect(x,r.yMax-8,8,8),gold);}}
        private bool Btn(float x,float y,float w,float h,string text,bool enabled=true){var r=new Rect(x,y,w,h);bool hover=enabled&&r.Contains(Event.current.mousePosition);Fill(r,!enabled?new Color32(40,37,53,255):hover?new Color32(35,79,137,255):new Color32(18,35,65,255));var trim=enabled?new Color32(185,142,77,255):new Color32(77,72,75,255);Fill(new Rect(x,y,w,1),trim);Fill(new Rect(x,y+h-1,w,1),trim);Fill(new Rect(x,y,2,h),trim);Fill(new Rect(x+w-2,y,2,h),trim);GUI.Label(r,text,button);bool click=enabled&&GUI.Button(r,GUIContent.none,GUIStyle.none);if(click)DemoAudio.PlayUI("Coin");return click;}
    }
}
