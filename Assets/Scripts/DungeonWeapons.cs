using UnityEngine;
namespace BoxPusher
{
    public enum Weapon { Sword, Staff, Bow, Spear, Saber, Axe }
    public static class DungeonWeapons
    {
        public static readonly string[] Names={"Lam Kiếm","Trượng Hư Không","Lục Ảnh Cung","Hàn Băng Thương","Nguyệt Ảnh Liềm","Huyết Nham Phủ"};
        public static readonly string[] Arts={"Sword","Staff","Bow","Spear","Saber","Axe"};
        public static readonly string[] Specials={"Tam trảm","Bão ma pháp","Liên tiễn","Xuyên kích","Trăng khuyết","Địa chấn"};
        public static readonly string[] Text={"Combo nhanh • 3 nhát","Cầu phép tầm xa","Tên nhanh, tầm xa","Đâm xa, xuyên nhiều quái","Quét rộng, hai phía","Chậm, sát thương cao"};
        public static readonly int[] Costs={0,55,50,65,75,90};
        public static readonly int[] ManaCost={24,36,30,28,32,40};
        public static readonly int[] Damage={1,2,1,2,2,3};
        public static readonly float[] Range={1.5f,7.5f,9f,2.65f,2.1f,1.85f};
        public static readonly float[] Recovery={.31f,.55f,.38f,.47f,.51f,.72f};
        public static readonly Color[] Colors={new Color32(77,193,255,255),new Color32(183,123,255,255),new Color32(127,228,152,255),new Color32(163,225,246,255),new Color32(240,105,255,255),new Color32(255,157,62,255)};
        public static float EnemyRange(Foe foe)=>foe==Foe.Archer?Range[(int)Weapon.Bow]:Range[(int)Weapon.Staff];
        public static bool Ranged(Weapon w)=>w==Weapon.Staff||w==Weapon.Bow;
    }
}
