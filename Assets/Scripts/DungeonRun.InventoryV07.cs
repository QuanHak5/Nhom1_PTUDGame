using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        public int OtherWeapon {get;private set;}=-1;
        private readonly List<DungeonWeaponDrop> weaponDrops=new();
        private bool characterInfo;
        private int forgeRanks;
        private static readonly string[] RankNames={"Thường","Hiếm","Tinh anh","Sử thi","Huyền thoại"};
        private int Rank(int index)=>Mathf.Clamp((forgeRanks>>(index*3))&7,0,4);
        private int RankBonus(int index)=>(Rank(index)+1)/2;
        private int UpgradeCost(int index)=>45+Rank(index)*40+DungeonWeapons.Costs[index]/3;
        private void UpgradeWeapon(int index){int rank=Rank(index),cost=UpgradeCost(index);if(rank>=4||!OwnWeapon(index)||WeaponOnGround(index))return;if(Gold-cost<ReservedGold()){Notice("Chưa đủ vàng để rèn.");return;}Gold-=cost;forgeRanks=(forgeRanks&~(7<<(index*3)))|((rank+1)<<(index*3));DemoAudio.Play("KeyPickup");Notice("Đã rèn "+DungeonWeapons.Names[index]+" lên "+RankNames[rank+1]+".");}

        private void CancelWeaponAction(){CancelCharge();chargedStrike=0;combo=0;strikePending=false;attackQueued=false;queuedCharge=0;AttackPose=0;specialStrike=false;}
        private void EquipFromVault(int index)
        {
            if(index==(int)Equipped||!OwnWeapon(index)||WeaponOnGround(index))return;
            // Two carried slots. All other purchased weapons are stored in the shop vault.
            if(OtherWeapon==index)OtherWeapon=(int)Equipped;
            else if(OtherWeapon<0)OtherWeapon=(int)Equipped;
            else {Notice("Ô chính cũ đã chuyển vào kho. Đổi "+DungeonKeys.Text(8)+" để dùng ô dự phòng.");}
            Equipped=(Weapon)index;CancelWeaponAction();DemoAudio.Play("KeyPickup");
            Notice("Đang cầm "+DungeonWeapons.Names[index]+" • "+DungeonKeys.Text(8)+" đổi ô");
        }
        private void SwapWeapon()
        {
            if(OtherWeapon<0){Notice("Chưa có vũ khí dự phòng. Mua ở "+DungeonKeys.Text(10)+" hoặc nhặt bằng chuột trái.");return;}
            if(Carrying||Hero.HeldBox||Casting||HurtPose>0||Hero.Dashing)return;
            int previous=(int)Equipped;Equipped=(Weapon)OtherWeapon;OtherWeapon=previous;CancelWeaponAction();
            attackCooldown=Mathf.Max(attackCooldown,.16f);DemoAudio.Play("KeyPickup");Notice("Đã đổi: "+DungeonWeapons.Names[(int)Equipped]);
        }
        private void DropWeapon()
        {
            if(OtherWeapon<0){Notice("Giữ ít nhất một vũ khí để không mắc kẹt khi chiến đấu.");return;}
            if(!Hero.Grounded||!CurrentRoom()||Carrying||Hero.HeldBox||Attacking||Casting||Hero.Dashing||HurtPose>0)return;
            int index=(int)Equipped;Vector2 pos=Hero.transform.position;
            var o=new GameObject("Vũ khí rơi: "+DungeonWeapons.Names[index]);o.transform.SetParent(transform,false);o.transform.position=pos;
            DemoArt.Paint(o,"V07Held"+DungeonWeapons.Arts[index],new Vector2(.75f,.75f),8);
            var drop=o.AddComponent<DungeonWeaponDrop>();drop.Setup(this,index,pos);weaponDrops.Add(drop);
            Equipped=(Weapon)OtherWeapon;OtherWeapon=-1;CancelWeaponAction();Notice("Đã thả "+DungeonWeapons.Names[index]+". Nhặt lại hoặc món đồ về kho khi qua ải.");DemoAudio.Play("Grab");
        }
        public void RemoveWeaponDrop(DungeonWeaponDrop drop){weaponDrops.Remove(drop);}
        private DungeonWeaponDrop NearWeapon()
        {DungeonWeaponDrop best=null;float d=1.45f;foreach(var drop in weaponDrops)if(drop){float n=Vector2.Distance(Hero.transform.position,drop.transform.position);if(n<d&&ClearAttackLine(Hero.transform.position,drop.transform.position)){best=drop;d=n;}}return best;}
        private bool SafeToPickWeapon(DungeonRoom room){if(!room||Carrying||Hero.HeldBox||Attacking||Casting||Hero.Dashing||HurtPose>0)return false;foreach(var e in room.Enemies)if(e&&e.Alive&&Vector2.Distance(e.transform.position,Hero.transform.position)<2.1f)return false;return true;}
        private bool TryPickWeapon()
        {
            var d=NearWeapon();if(!d||!CanTarget(d.transform.position))return false;return CollectWeaponV12(d);
        }
        public bool CollectWeaponV12(DungeonWeaponDrop d){
            if(!d||d.claimed)return false;if(!SafeToPickWeapon(CurrentRoom())){Notice("Hãy dọn quái gần bạn trước khi nhặt vũ khí.");return true;}
            if(OtherWeapon>=0){Notice("Hai ô đã đầy. "+DungeonKeys.Text(8)+" chọn, "+DungeonKeys.Text(9)+" thả rồi click nhặt.");return true;}
            if(d.Index==(int)Equipped||d.Index==OtherWeapon||(OwnWeapon(d.Index)&&!weaponDrops.Contains(d))){Notice("Vũ khí này đã có trong kho; không thể nhân bản.");return true;}
            d.claimed=true;OtherWeapon=d.Index;weapons|=1<<d.Index;RemoveWeaponDrop(d);Destroy(d.gameObject);DemoAudio.Play("KeyPickup");Notice("Đã nhặt "+DungeonWeapons.Names[OtherWeapon]+" vào ô dự phòng.");return true;
        }
        private void OpenCharacter(bool open){characterInfo=open;SetOverlay(open,false);}
        private void CharacterPanel(float w,float h)
        {
            Fill(new Rect(0,0,w,h),new Color(0,0,0,.78f));float x=(w-880)/2,y=(h-550)/2;Panel(new Rect(x,y,880,550));
            Label(x+25,y+12,830,48,"HỒ SƠ CHIẾN BINH",title);DrawIcon("R1Portrait"+Outfit1.Index,new Rect(x+28,y+75,160,160));
            Label(x+210,y+65,630,45,"Ải "+(Level+1)+" • "+DungeonDesign.Names[Level]+" • "+RelicNames1[relic1],sub);
            Label(x+210,y+112,630,40,"Máu "+Health+"/"+MaxHealth+"  •  Mana "+(int)Mana+"/"+MaxMana+"  •  Vàng "+Gold,body);
            Label(x+210,y+155,630,65,"Sức mạnh: "+(Has(Talent.Might)?"đã học":"chưa học")+"   |   Lướt: "+(Has(Talent.Dash)?"đã học":"chưa học")+"   |   Nhảy đôi: "+(Has(Talent.DoubleJump)?"đã học":"chưa học")+"\nGiáp: "+(Has(Talent.Armor)?"có":"không")+"   |   Rèn vũ khí: "+(Has(Talent.Blade)?"+1":"0")+"   |   Kỹ năng "+CountSkills()+"/9",body);
            for(int i=0;i<2;i++) {int a=i==0?(int)Equipped:OtherWeapon;float bx=x+25+i*420;Panel(new Rect(bx,y+245,405,140));Label(bx+12,y+251,380,27,i==0?"Ô 1 – ĐANG CẦM":"Ô 2 – DỰ PHÒNG",sub);if(a>=0){DrawIcon("DShop"+DungeonWeapons.Arts[a],new Rect(bx+12,y+287,72,72));Label(bx+94,y+286,300,70,DungeonWeapons.Names[a]+" / "+RankNames[Rank(a)]+" • ST "+(DungeonWeapons.Damage[a]+RankBonus(a)+(Has(Talent.Blade)?1:0))+"\n"+DungeonWeapons.Specials[a]+" / "+SpecialMana(a)+" MP",body);}else Label(bx+12,y+290,370,65,"Chưa có vũ khí",body);}
            Label(x+25,y+393,830,43,"Nguyên tố: Lửa "+ElementRank(1)+"/4   |   Băng "+ElementRank(2)+"/4   |   Sét "+ElementRank(3)+"/4   •   Kho: "+OwnedWeaponCount()+"/6",body);
            Label(x+25,y+478,250,46,DungeonKeys.Text(8)+" đổi • "+DungeonKeys.Text(9)+" thả • Click nhặt",small);
            Label(x+25,y+445,600,30,"Kỷ lục: "+PlayerPrefs.GetInt(Save+"L"+Level+"stars",0)+"/3 sao • "+BestScore1()+" điểm",small);
            Label(x+290,y+478,340,46,DungeonKeys.Text(10)+": xem ưu thế từng bậc rèn",small);
            if(Btn(x+650,y+478,205,46,"ĐÓNG / "+DungeonKeys.Text(11)))OpenCharacter(false);
        }
        public void DashTrail(Vector2 position,bool flip){if(transform.childCount<150)FxPool.Spawn("P16HeroDash2",position,new Vector2(1.62f,1.56f),7,new Color(.28f,.74f,1,.38f),.12f,Vector2.zero,0,flip);}
        public void Shake(float strength){if(Camera.main){var follow=Camera.main.GetComponent<FollowCamera>();if(follow)follow.Impulse(strength);}}
        private void BossHud(float w,DungeonRoom room){if(!room||room.Cleared||!room.BossReady)return;foreach(var e in room.Enemies)if(e&&e.Alive&&e.IsBoss&&Vector2.Distance(e.transform.position,Hero.transform.position)<13f){float x=(w-400)/2;Panel(new Rect(x,180,400,53));Label(x+12,182,376,24,(Level>=8&&room.BossPuzzle?"PHA "+(room.BossPuzzle.Stage+1)+"/"+room.BossPuzzle.Phases+" • "+(room.BossPuzzle.Unshielded?"GIÁP VỠ":"GIẢI ẤN"):(room.BossPuzzle&&!room.BossPuzzle.Unshielded?"GIÁP CỔ NGỮ • GIẢI ẤN":DungeonDesign.BossTitle(Level,room.Index)))+"  "+e.HP+"/"+e.MaxHP,small);Fill(new Rect(x+12,210,376,10),new Color32(69,40,58,255));Fill(new Rect(x+12,210,376f*e.HP/e.MaxHP,10),new Color32(220,74,95,255));break;}}
        private void WeaponHud(float w){for(int i=0;i<2;i++){int a=i==0?(int)Equipped:OtherWeapon;float x=w-350+i*167;Panel(new Rect(x,158,160,51));if(a>=0)DrawIcon("DShop"+DungeonWeapons.Arts[a],new Rect(x+6,164,35,35));Label(x+45,160,112,45,(i==0?"1 • ":"2 • ")+(a>=0?DungeonWeapons.Names[a]:"Trống"),small);}}
    }
}
