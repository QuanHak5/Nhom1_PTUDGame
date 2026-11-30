using UnityEngine;
namespace BoxPusher {
    public static class DungeonDifficulty {
        private static readonly float[] Hp={1.25f,1.25f,1.40f,1.50f,1.60f,1.65f,1.70f,1.80f,1.90f,2.00f};
        private static readonly float[] Pace={1f,1.03f,1.06f,1.09f,1.12f,1.15f,1.18f,1.21f,1.24f,1.27f};
        private static readonly float[] Interval={1f,.98f,.96f,.94f,.92f,.89f,.86f,.84f,.81f,.78f};
        public static readonly string[] Names={"Khám phá","Tiêu chuẩn","Thử thách","Huyền thoại"};
        public static int Selected=>Mathf.Clamp(PlayerPrefs.GetInt("BPA.Difficulty20",1),0,3);
        public static int Current{get;private set;}=1;
        public static void Begin(bool challenge){Current=challenge?1:Selected;}
        public static void Cycle(){PlayerPrefs.SetInt("BPA.Difficulty20",(Selected+1)%4);PlayerPrefs.Save();}
        public static int AttackSlots(int level)=>Current==0?1:level<2?1:Current>=2&&level>=6?3:2;
        public static float Windup(float baseline)=>Mathf.Max(.32f,baseline*(Current==0?1.25f:Current==3?.85f:1f));
        public static bool Coordinated(int level)=>level>=5&&Current>=1;
        private static int Index(int level)=>Mathf.Clamp(level,0,9);
        public static int Health(int level,int baseline,bool boss)=>Mathf.CeilToInt(baseline*(boss?Mathf.Min(1.8f,Hp[Index(level)]):Hp[Index(level)])*(Current==0?.8f:Current==3?1.12f:1f));
        public static float MoveSpeed(int level,bool boss)=> (boss?Mathf.Min(1.18f,Pace[Index(level)]):Pace[Index(level)])*(Current==0?.9f:Current>=2?1.05f:1f);
        public static float AttackInterval(int level,bool boss)=> (boss?Mathf.Max(.84f,Interval[Index(level)]):Interval[Index(level)])*(Current==0?1.25f:Current==3?.90f:1f);
        public static float ProjectileSpeed(int level)=>Mathf.Min(1.2f,Pace[Index(level)]);
        public static int MeleeDamage(int level,Foe foe)=>Current==0?1:level>=6&&(foe==Foe.Skeleton||foe==Foe.Shield)?2:1;
        public static int ProjectileDamage(int level,int baseline,bool boss)=>Current==0?1:boss&&level>=7?Mathf.Min(3,baseline+1):!boss&&level>=8?Mathf.Max(2,baseline):baseline;
        public static int BossStrikeDamage(int level)=>Current==0?1:level>=7?3:2;
    }
}
