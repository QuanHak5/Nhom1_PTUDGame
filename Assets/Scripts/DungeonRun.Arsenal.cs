using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        public readonly List<DungeonCage> Cages=new();
        public readonly List<DungeonMirror> Mirrors=new();
        public readonly List<DungeonRelay> RelaysRC4=new();
        public Weapon Equipped {get;private set;}
        private int weapons=1,masteries,shopPage;private bool specialStrike,attackQueued;private float impactAt,attackDuration;private int strikeIndex;
        private static readonly string[] MasterNames={"Lửa bùng cháy","Băng vĩnh cửu","Sét xuyên phá","Vũ khí tinh thông","Thể lực chiến binh","Tập trung"};
        private static readonly string[] MasterText={"+2 sát thương phép lửa","+1 sát thương phép băng","+2 sát thương phép sét","Tuyệt chiêu +1 sát thương","+2 máu tối đa, hồi 2 máu","Giảm hồi phép và tuyệt chiêu"};
        private static readonly int[] MasterCosts={70,75,80,90,85,95};
        private bool Master(int n)=>(masteries&(1<<n))!=0;
        public bool WeaponSpecialPose=>specialStrike&&AttackPose>0;
        public float AttackProgress=>attackDuration>0?Mathf.Clamp01(1-AttackPose/attackDuration):0;
        private DungeonRuneBox carried; public bool Carrying=>carried;
        private void LoadWeapons(){elementRanks=PlayerPrefs.GetInt(Save+"phase2ElementRanks",0);forgeRanks=PlayerPrefs.GetInt(Save+"forgeRanks",0);masteries=PlayerPrefs.GetInt(Save+"masteries",0);weapons=PlayerPrefs.GetInt(Save+"weapons",1)&63;if(weapons==0)weapons=1;Equipped=(Weapon)Mathf.Clamp(PlayerPrefs.GetInt(Save+"equipped",0),0,5);if((weapons&(1<<(int)Equipped))==0){for(int i=0;i<6;i++)if((weapons&(1<<i))!=0){Equipped=(Weapon)i;break;}}OtherWeapon=PlayerPrefs.GetInt(Save+"reserve",-1);if(OtherWeapon<0||OtherWeapon>5||OtherWeapon==(int)Equipped||(weapons&(1<<OtherWeapon))==0)OtherWeapon=-1;}
        private void SaveWeapons(){PlayerPrefs.SetInt(Save+"phase2ElementRanks",elementRanks);PlayerPrefs.SetInt(Save+"masteries",masteries);PlayerPrefs.SetInt(Save+"weapons",weapons);PlayerPrefs.SetInt(Save+"equipped",(int)Equipped);PlayerPrefs.SetInt(Save+"reserve",OtherWeapon);PlayerPrefs.SetInt(Save+"forgeRanks",forgeRanks);}
        private int ReservedGold()=>0;
        private void MasterShop(float x,float y)
        {
            for(int i=0;i<6;i++)
            {
                float bx=x+25+i%3*310,by=y+112+i/3*168;Panel(new Rect(bx,by,300,155));
                bool own=Master(i),ready=i<3?Has((Talent)(i+2)):Level>=3;
                DrawIcon(MasteryIcons[i],new Rect(bx+10,by+12,66,66));Label(bx+84,by+5,207,40,MasterNames[i],sub);Label(bx+84,by+47,207,52,MasterText[i],body);
                if(PriceButton(bx+10,by+108,280,34,own?"ĐÃ NÂNG CẤP":!ready?"CHƯA ĐỦ ĐIỀU KIỆN":"MUA",MasterCosts[i],!own&&ready,!own))
                {BeginShopConfirm(4,i);}
            }
            Label(x+25,y+480,720,55,noticeTime>0?message:"Nâng cấp tùy chọn. Tiến độ lưu khi qua ải.",body);
            if(Btn(x+760,y+484,190,48,"ĐÓNG / "+DungeonKeys.Text(10)))SetOverlay(false,false);
        }
        private void WeaponShop(float x,float y)
        {
            for(int i=0;i<6;i++)
            {
                float bx=x+25+i%3*310,by=y+112+i/3*168;Panel(new Rect(bx,by,300,155));
                bool own=OwnWeapon(i);bool dropped=WeaponOnGround(i);DrawIcon("DShop"+DungeonWeapons.Arts[i],new Rect(bx+9,by+9,68,68));Label(bx+83,by+5,207,32,DungeonWeapons.Names[i]+(own?" / "+RankNames[Rank(i)]:""),small);
                Label(bx+83,by+37,207,43,RankPerk(i,Rank(i)),small);Label(bx+10,by+80,280,24,"ST "+(DungeonWeapons.Damage[i]+RankBonus(i)+(Has(Talent.Blade)?1:0))+" • "+SpecialMana(i)+" MP • "+SpecialDuration(i).ToString("0.0")+"s",small);
                if(PriceButton(bx+10,by+108,own?135:280,34,dropped?"ĐÃ THẢ":Equipped==(Weapon)i?"ĐANG CẦM":OtherWeapon==i?"ĐỔI SANG":own?"TRANG BỊ":"MUA",DungeonWeapons.Costs[i],!dropped&&Equipped!=(Weapon)i,!own))
                {
                    if(!own)BeginShopConfirm(1,i);else EquipFromVault(i);
                }
                if(own&&Rank(i)<4&&PriceButton(bx+150,by+108,140,34,"RÈN",UpgradeCost(i),!dropped,true))BeginShopConfirm(2,i);
            }
            Label(x+25,y+480,720,55,noticeTime>0?message:"Chuột trái: đánh thường • Chuột phải: tuyệt chiêu • "+DungeonKeys.Text(7)+": phép. Lưu khi qua ải.",body);
            if(Btn(x+760,y+484,190,48,"ĐÓNG / "+DungeonKeys.Text(10)))SetOverlay(false,false);
        }
        private void BeginWeaponAttack(bool special,float charge=0)
        {
            if(!Active||HurtPose>0||CastPose>0||Hero.HeldBox||Carrying||Hero.Dashing)return;
            CancelCharge();
            if(attackCooldown>0){if(!special&&attackCooldown<=.22f){attackQueued=true;queuedCharge=Mathf.Clamp01(charge);}return;}
            attackQueued=false;
            if(special&&specialCooldown>0){Notice("Tuyệt chiêu đang hồi.");return;}
            
            if(special&&!SpendMana(SpecialMana((int)Equipped)))return;
            Hero.FaceForAction();strikeAim=Aim;strikeAim=Phase2ResolveLegacyAim(strikeAim);strikeElement=element;chargedStrike=special?0:Mathf.Clamp01(charge);int w=(int)Equipped;combo=comboWindow>0?combo%3+1:1;comboWindow=1.05f;
            specialStrike=special;attackDuration=special?(Equipped==Weapon.Sword||Equipped==Weapon.Spear?.84f:.68f):RecoveryFor(w)*(.90f+chargedStrike*.30f);AttackPose=attackDuration;strikeIndex=0;impactAt=attackDuration*(MultiStrike?.70f:.50f);
            attackCooldown=special?attackDuration+.15f:Mathf.Max(attackDuration+.04f,RecoveryFor(w));strikePending=true;
            if(chargedStrike>.35f&&strikeElement>0)CastAura(Hero.transform.position,CombatColor(strikeElement));
            if(special){StartWeaponCooldownV12();if(strikeElement>0)CastAura(Hero.transform.position,CombatColor(strikeElement));}DemoAudio.Play((special?"P":"W")+DungeonWeapons.Arts[w]);
        }
        private void WeaponImpact()
        {
            int w=(int)Equipped;Vector2 at=Hero.transform.position;float face=Hero.Facing;bool ranged=DungeonWeapons.Ranged(Equipped);
            var tint=InfusedWeaponTintV12(w);
            int damage=DungeonWeapons.Damage[w]+RankBonus(w)+(Has(Talent.Blade)?1:0)+(Equipped==Weapon.Sword&&combo==3?1:0);
            bool power=specialStrike;bool heavy=chargedStrike>.35f;
            damage+=heavy?1+Mathf.RoundToInt(chargedStrike*2):0;if(power&&Master(3))damage++;if(power&&Rank(w)>=4)damage++;
            damage+=ElementBonusDamageV12(w,ranged,power,heavy);
            
            if(ranged)
            {
                var room=CurrentRoom();if(!room)return;
                WeaponFxV12(w,power?2:heavy?1:0,at,strikeAim,Vector2.one*.90f,.20f);
                int count=power?(Equipped==Weapon.Bow?3:5):heavy?3:1;Vector2 aim=strikeAim;
                // Legacy targeting is now snapshotted at attack start, matching the pose.
                for(int i=0;i<count;i++)
                {
                    float angle=(i-(count-1)*.5f)*(Equipped==Weapon.Bow?11:16);Vector2 dir=(Quaternion.Euler(0,0,angle)*aim).normalized;
                    Vector2 muzzle=Hero.WeaponMuzzle(aim,true);Vector2 origin=ClearAttackLine(at,muzzle)?muzzle:at;
                    int e=strikeElement; // Neutral staff remains arcane; only learned elements are selectable.
                    bool pierce=(power||heavy||Rank(w)>=4)&&Equipped==Weapon.Bow||e==3&&Equipped==Weapon.Staff;
                    LaunchBolt(room,origin,dir,Equipped==Weapon.Bow?"Arrow":"Orb",e,damage+(power?1:0),Equipped==Weapon.Bow?14f:9f,DungeonWeapons.Range[w]*(1+chargedStrike*.30f)+(Equipped==Weapon.Bow&&Rank(w)>=3&&heavy?.8f:0),pierce,power||heavy,Equipped==Weapon.Staff&&e==1?(power||heavy?1.2f:.65f):0,Equipped,power,heavy);
                }
            }
            else
            {
                float range=DungeonWeapons.Range[w]+(power?.85f:chargedStrike*1.15f)+((Equipped==Weapon.Spear&&Rank(w)>=3)?.25f:0);
                if(Equipped==Weapon.Spear)range=ClipCombatRange(at,strikeAim,range);
                TryMeleeReceiver(at,range);bool directional=true;bool frost=ElementInfusedV12&&ElementIsFrostV12;
                if(Equipped==Weapon.Sword&&(strikeElement>0||heavy)){SwordWave(CurrentRoom(),at,damage+(power?1:0),power,heavy);}
                else if(power&&Equipped==Weapon.Sword){HitEnemies(at,range,damage+1,frost,true);}
                else if(Equipped==Weapon.Spear){int total=damage+(power?3:0);int part=power?Mathf.Max(1,strikeIndex==2?total-2*(total/3):total/3):total;Thrust(at,range,part,power);}
                else if(power&&Equipped==Weapon.Axe&&Hero.Grounded&&strikeAim.y<-.35f){Phase2GroundSlam(at,range,damage+3);}
                else if(power&&Equipped==Weapon.Axe){HitEnemies(at,range,damage+3,frost,true);}
                else HitEnemies(at,range,damage+(power?3:0),frost,directional);
                if(range>.05f&&!(power&&Equipped==Weapon.Axe&&Hero.Grounded&&strikeAim.y<-.35f))WeaponFxV12(w,power?2:heavy?1:0,at,strikeAim,new Vector2(range,Equipped==Weapon.Spear?(power?1.70f:1.10f):range*1.9f),power?.23f:heavy?.28f:.22f);
                if(power)Shake(.14f);
                
            }
            if(!ranged&&Equipped!=Weapon.Spear)Burst(at+strikeAim*ClipCombatRange(at,strikeAim,.65f),tint,power||heavy?9:4);
        }
        private float queuedCharge;
        private bool MultiStrike=>specialStrike&&(Equipped==Weapon.Sword||Equipped==Weapon.Spear);
        private void TickWeaponImpacts()
        {
            // Three deterministic active events; cancellation clears strikePending before any later tick.
            while(strikePending&&AttackPose<=impactAt)
            {
                WeaponImpact();strikeIndex++;
                if(!Active){strikePending=false;break;}
                if(MultiStrike&&strikeIndex<3)impactAt=attackDuration*(strikeIndex==1?.52f:.34f);
                else strikePending=false;
            }
        }
        public float SpearExtension
        {
            get
            {
                if(Equipped!=Weapon.Spear)return 0;
                if(Charging)return -.16f*ChargeFraction;
                if(!Attacking)return 0;
                float progress=AttackProgress;
                if(MultiStrike){float peak=progress<.39f?.30f:progress<.57f?.48f:.66f;return Mathf.Lerp(-.12f,.22f,Mathf.Clamp01(1-Mathf.Abs(progress-peak)/.10f));}
                return Mathf.Lerp(-.13f,.22f,Mathf.Clamp01(1-Mathf.Abs(progress-.50f)/.26f));
            }
        }
        public float ClipCombatRange(Vector2 origin,Vector2 direction,float range)
        {
            if(range<=0||direction.sqrMagnitude<.001f)return 0;
            float fraction=WallFraction(origin,origin+direction.normalized*range);
            return fraction>1?range:Mathf.Max(0,range*fraction-.025f);
        }
        public void EnemySwing(Vector2 at,float direction){Effect("DSlash",at+Vector2.right*direction*.4f,new Vector2(1.2f,1.1f),new Color32(255,107,110,255),direction<0,.17f);DemoAudio.Play("FoeSwing");}
        public void BossWarning(Vector2 at,int pattern){Effect("DWarning",at+Vector2.down*.55f,new Vector2(pattern==1?5f:2.5f,.40f),new Color32(255,78,90,255),false,.75f);Notice(pattern==1&&(Level==4||Level==9)?"Boss: nhảy né địa chấn!":"Boss đang vận nguyên tố • chuẩn bị né!");}
        public void BossShockwave(Vector2 at,DungeonRoom room){Effect("DWFXAxe",at,new Vector2(5f,1.25f),new Color32(255,93,75,255),false,.35f);Vector2 hero=Hero.transform.position;if(Mathf.Abs(hero.x-at.x)<2.5f&&hero.y<at.y+.45f&&Mathf.Abs(hero.y-at.y)<1.1f&&ClearAttackLine(at,hero))Damage(DungeonDifficulty.BossStrikeDamage(Level),at.x);Fire(at+Vector2.down*.25f,Vector2.left,1,room);Fire(at+Vector2.down*.25f,Vector2.right,1,room);}
        private bool PuzzleInteract()
        {
            foreach(var c in Cages)if(c&&c.TryOpen())return true;
            foreach(var m in Mirrors)if(m&&m.TryRotate())return true;
            foreach(var relay in RelaysRC4)if(relay&&relay.TryActivate())return true;
            return false;
        }
        private void ToggleCarry()
        {
            if(carried){Vector2 side=(Vector2)Hero.transform.position+new Vector2(Hero.Facing*1.0f,.18f);
                // Sweep sideways first, then lower the box next to the hero. Do not force it into a wall.
                Vector2 top=(Vector2)carried.transform.position+Vector2.right*Hero.Facing*1.0f;
                if(carried.MoveCarry(top)&&carried.MoveCarry(side)){DropCarry();Hero.BoxAction("Place");Notice("Đã đặt hộp.");}else{carried.MoveCarry((Vector2)Hero.transform.position+Vector2.up*1.08f);Notice("Chỗ đặt bị chắn. Quay hướng hoặc bước sang chỗ trống.");}return;}
            if(Attacking||Casting||Hero.Dashing||HurtPose>0||!Hero.Grounded)return;
            Hero.DropHeld();Vector2 p=Hero.transform.position;float best=1.55f;DungeonRuneBox nearest=null;
            foreach(var c in Crates)if(c&&c.CanMove){float d=Vector2.Distance(p,c.transform.position);if(d<best){best=d;nearest=c;}}
            if(!nearest){Notice("Đến sát hộp có thể di chuyển rồi nhấn F.");return;}
            // Require clear route to the overhead carrying point, including walls.
            if(nearest.BeginCarry()){
                Vector2 top=p+Vector2.up*1.08f;
                if(!nearest.MoveCarry(top)){nearest.EndCarry();Notice("Không đủ khoảng trống để nhấc hộp.");return;}
                carried=nearest;Hero.BoxAction("Lift");Hero.CountLift();DemoAudio.Play("Grab");Notice("Đang nhấc hộp. Nhảy lên bậc hoặc "+DungeonKeys.Text(6)+" để đặt xuống.");
            }
        }
        private void DropCarry(){if(carried){carried.EndCarry();carried=null;}}
        private void FixedUpdate(){if(Active&&carried&&!carried.MoveCarry((Vector2)Hero.transform.position+Vector2.up*1.08f)){DropCarry();Notice("Hộp bị cản bởi địa hình; đã thả xuống an toàn.");}}
        private void TickArsenal(float dt)
        {
            
            if(attackQueued&&!Charging&&attackCooldown<=0){float charge=queuedCharge;attackQueued=false;queuedCharge=0;BeginWeaponAttack(false,charge);}
            
        }
    }
}
