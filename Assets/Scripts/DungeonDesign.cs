using UnityEngine;

namespace BoxPusher
{
    public enum Rune { Wood, Stone, Flame, Frost, Storm, Wind, Light, Shadow, Magnet }
    public enum Talent { Dash, Might, Flame, Frost, Storm, DoubleJump, Blade, Armor, Vitality }
    public enum Foe { Slime, Skeleton, Bat, Mage, Guardian, Archer, Shield }
    public static class DungeonDesign
    {
        public const int Count = 10;
        public static readonly string[] Names = {"Cổng lãng quên", "Tàn tích rêu phong", "Hang pha lê", "Ngục lửa", "Vực băng giá", "Điện sấm sét", "Đền chìm", "Hầm mộ đỏ", "Vực ma thuật", "Chúa Tể Hư Vô"};
        public static readonly string[] Biomes = {"Crypt", "Moss", "Crystal", "Ember", "Ice", "Storm", "Temple", "Blood", "Void", "Royal"};
        public static readonly string[] Hints = {
            "Hạ slime, leo bật cần gạt, đặt hộp gỗ lên ấn để hạ cầu. Rương tùy chọn.",
            "Xuống hầm bật ấn, nhảy + Shift qua cầu đổ; hạ lính giữ chìa và leo kho.",
            "Hang pha lê: cung miễn phí, kho chìa, gương, trạm Sét/Băng và thang nâng.",
            "Lửa miễn phí; trạm làm nguội nạp Băng, không cần học phép.",
            "Băng đã mở miễn phí. Nạp hộp xanh để tạo cầu.",
            "Sét đã mở miễn phí. Nạp hộp tím để vận hành bè.",
            "Nhảy đôi đã mở miễn phí.",
            "Giải từng ấn theo thứ tự; không thể dùng lại hộp đã gắn ấn.",
            "Kết hợp ba nguyên tố, né đòn báo trước và tìm đường lên cao.",
            "Giải tất cả ấn, hạ Chúa Tể Hư Vô và đến cổng cuối."
        };
        public static readonly int[] Costs = {30,40,45,50,55,60,45,45,40};
        public static readonly string[] TalentNames = {"Lướt nhanh", "Sức mạnh", "Ấn Lửa", "Ấn Băng", "Ấn Sét", "Nhảy đôi", "Rèn vũ khí", "Giáp sắt", "Sinh lực"};
        public static readonly string[] TalentText = {"Shift: lướt qua vực", "Đẩy và kéo hộp đá nặng", "Q: nạp miễn phí / phép 20 MP", "Q: nạp miễn phí / phép 24 MP", "Q: nạp miễn phí / phép 26 MP", "Space lần nữa trên không", "+1 sát thương vũ khí", "Giảm đòn nặng, tối thiểu 1", "+2 máu tối đa và hồi 2 máu"};
        public static string RuneName(Rune r) => r switch {Rune.Stone=>"Đá",Rune.Flame=>"Lửa",Rune.Frost=>"Băng",Rune.Storm=>"Sét",Rune.Wind=>"Gió",Rune.Light=>"Ánh sáng",Rune.Shadow=>"Bóng tối",Rune.Magnet=>"Từ tính",_=>"Gỗ"};
        public static int TargetMoves(int level) => (First[level].Length+Second[level].Length)*3+3+(level>=2?1:0)+(level==9?4:level==4||level==7||level==8?2:0);
        public static int TargetTime(int level) => 230+level*68;
        private static readonly int[][] LayoutA={new[]{0},new[]{0,2},new[]{0,1},new[]{0,2},new[]{0,1},new[]{0,1,2},new[]{2,3,0,1},new[]{0,1,0,2},new[]{0,3,0,2},new[]{0,2,0,1,2}};
        private static readonly int[][] LayoutB={new[]{0,1},new[]{0,1},new[]{1,0,0},new[]{0,0,0},new[]{0,0,2,0},new[]{0,0,0},new[]{0,0,0},new[]{0,2,0,0},new[]{0,3,0,2,0},new[]{0,2,1,2,0}};
        public static int Layout(int level,int room,int cell){var a=(room==0?LayoutA:LayoutB)[level];return cell<a.Length?a[cell]:level<2?1:(cell+room+level)%3;}
        public static int CellWidth(int level) => level<2?10:level<6?12:14;
        public static float CombatWidth(int level,int room)=>level<2?18:level<6?25:30;
        public static bool HasBoss(int level,int room)=>room==1&&(level==4||level==6||level==7||level==8||level==9);
        public static float RoomWidth(int level,int room)=>level>=3?DungeonFactory.Width20(level,room):LegacyRoomWidth(level,room);
        internal static float LegacyRoomWidth(int level,int room)=>level==0?(room==0?15f:13.1f):level==1?(room==0?18f:19.3f):level==2?(room==0?24f:32f):CombatWidth(level,room)+2+(room==0?First[level].Length:Second[level].Length)*CellWidth(level)+(HasBoss(level,room)?18:0);
        // Essential tools are unlocked by reaching a chapter, never by gold or chests.
        public static int Required(int level) => -1;
        public static int FreeTalentMask(int level) => level<1?0:(1<<Mathf.Min(level,6))-1;
        public static bool SealKey(int level,int room,int cell) => level>=7&&room==1&&cell==2;
        public static bool SealUnlock(int level,int room,int cell) => level>=3&&cell==1&&room==0;
        public static bool SealCharge(int level,int room,int cell,Rune rune) => level>=5&&cell>=1&&(rune==Rune.Flame||rune==Rune.Frost||rune==Rune.Storm)&&((cell+room+level)%2==0);
        public static Talent RuneTalent(Rune r) => r==Rune.Flame?Talent.Flame:r==Rune.Frost?Talent.Frost:r==Rune.Storm?Talent.Storm:Talent.Might;
        public static Color RuneColor(Rune r) => r switch {Rune.Stone => new Color32(190,190,205,255), Rune.Flame => new Color32(255,103,63,255), Rune.Frost => new Color32(85,213,255,255), Rune.Storm => new Color32(201,118,255,255), Rune.Wind=>new Color32(102,230,178,255),Rune.Light=>new Color32(255,225,107,255),Rune.Shadow=>new Color32(147,113,192,255),Rune.Magnet=>new Color32(255,113,125,255), _ => new Color32(241,190,100,255)};
        public static readonly Rune[][] First = {new[]{Rune.Wood},new[]{Rune.Wood,Rune.Wood},new[]{Rune.Stone,Rune.Wood},new[]{Rune.Flame,Rune.Wood},new[]{Rune.Frost,Rune.Wood},new[]{Rune.Storm,Rune.Stone,Rune.Wood},new[]{Rune.Wood,Rune.Stone,Rune.Wind,Rune.Frost,Rune.Wood},new[]{Rune.Flame,Rune.Frost,Rune.Light,Rune.Stone,Rune.Wood},new[]{Rune.Storm,Rune.Flame,Rune.Shadow,Rune.Magnet,Rune.Wind},new[]{Rune.Stone,Rune.Frost,Rune.Magnet,Rune.Light,Rune.Wood,Rune.Wind}};
        public static readonly Rune[][] Second = {new[]{Rune.Wood,Rune.Wood},new[]{Rune.Wood,Rune.Wood},new[]{Rune.Storm,Rune.Frost,Rune.Wood},new[]{Rune.Frost,Rune.Stone,Rune.Wood},new[]{Rune.Frost,Rune.Stone,Rune.Flame,Rune.Wood},new[]{Rune.Storm,Rune.Flame,Rune.Wood},new[]{Rune.Frost,Rune.Storm,Rune.Wood},new[]{Rune.Flame,Rune.Frost,Rune.Stone,Rune.Wood},new[]{Rune.Storm,Rune.Flame,Rune.Frost,Rune.Stone,Rune.Wood},new[]{Rune.Flame,Rune.Frost,Rune.Storm,Rune.Stone,Rune.Shadow}};
        public static int ChestGold(int level, int room) => Mathf.Max(35+level*4+room*10,room==0&&Required(level)>=0?Costs[Required(level)]+8:0);
        public static Foe[] Enemies(int level,int room){var a=BaseEnemies(level,room);if(level<2)return a;var l=new System.Collections.Generic.List<Foe>(a);l.RemoveAll(f=>f==Foe.Guardian);if(HasBoss(level,room))l.Add(Foe.Guardian);if(level>=2)l.Add(level>=4&&room==1?Foe.Archer:Foe.Bat);if(level>=6)l.Add(room==0?Foe.Shield:Foe.Mage);return l.ToArray();}
        private static Foe[] BaseEnemies(int level,int room)
        {
            if(level==0)return room==0?new[]{Foe.Slime}:new[]{Foe.Slime};
            if(level==1)return room==0?new[]{Foe.Slime}:new[]{Foe.Slime,Foe.Skeleton};
            if(level==2)return room==0?new[]{Foe.Slime,Foe.Skeleton}:new[]{Foe.Skeleton};
            if(level==3)return room==0?new[]{Foe.Slime,Foe.Skeleton}:new[]{Foe.Skeleton,Foe.Bat};
            if(level==4)return room==0?new[]{Foe.Skeleton,Foe.Bat}:new[]{Foe.Guardian,Foe.Slime};
            if(level==5)return room==0?new[]{Foe.Skeleton,Foe.Bat}:new[]{Foe.Mage,Foe.Slime};
            if(level==7)return room==0?new[]{Foe.Skeleton,Foe.Bat}:new[]{Foe.Guardian,Foe.Mage};
            if(level<=6)return room==0?new[]{Foe.Skeleton,Foe.Bat}:new[]{Foe.Mage,Foe.Skeleton,Foe.Slime};
            if(level==8)return room==0?new[]{Foe.Skeleton,Foe.Bat,Foe.Mage}:new[]{Foe.Guardian,Foe.Mage};
            return room==0?new[]{Foe.Guardian,Foe.Skeleton}:new[]{Foe.Guardian,Foe.Mage,Foe.Skeleton};
        }
        public static Weapon? ExtraWeapon(int level,int room,int i){if(i!=2)return null;return level==3&&room==1?Weapon.Sword:level==4&&room==1?Weapon.Staff:level==5&&room==0?Weapon.Axe:level==6&&room==0?Weapon.Spear:level==7&&room==0?Weapon.Saber:level==8&&room==1?Weapon.Staff:level==9&&room==1?Weapon.Axe:(Weapon?)null;}
        public static Rune BossRune(int level,int room)=>level==4?Rune.Frost:level==7?Rune.Light:level==8?Rune.Storm:level==6?Rune.Flame:Rune.Magnet;
        public static string BossTitle(int level,int room)=>level==4?"Golem Lửa":level==7?"Kỵ sĩ Bóng tối":level==8?"Vệ binh Sấm sét":level==6?"Nữ hoàng Băng":"Chúa Tể Hư Vô";
        public static string BossArt(int level,int room)=>level==4?"V08BossFire":level==7?"V08BossShadow":level==8?"V08BossStorm":level==6?"V08BossIce":"V08BossRoyal";
        public static string Scene(int i) => "Level"+(i+1).ToString("00");
    }
}
