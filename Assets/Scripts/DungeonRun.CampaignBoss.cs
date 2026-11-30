using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        // Pattern 2 is now an authored, snapshot-based strike for each guardian.
        // Existing patterns 0 and 1 retain their projectile / shockwave behavior.
        private bool CampaignPattern(int pattern)=>(pattern==2||pattern==3)&&(Level==4||Level==6||Level==7||Level==8||Level==9);
        private Vector2 PhaseRadii20()=>Level==4?new Vector2(2f,.78f):Level==6?new Vector2(1.25f,1.55f):Level==7?new Vector2(2.2f,.58f):Level==8?new Vector2(.72f,1.95f):new Vector2(1.75f,1.4f);
        private float CampaignRadius()=>Level==4?1.85f:Level==6?1.15f:Level==9?1.45f:.72f;
        private float CampaignLineLength(Vector2 at,Vector2 aim)=>Mathf.Max(0,Mathf.Min(3.8f,3.8f*WallFraction(at,at+aim*3.8f)-.06f));
        private void CampaignTelegraph(SpriteRenderer view,string art,Vector2 at,Vector2 size,Vector2 aim)
        {
            view.sprite=DemoArt.GetSprite(art);view.size=size;view.color=new Color32(255,85,99,220);view.transform.position=at;view.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);view.enabled=true;
        }
        public bool CampaignBossWarning(SpriteRenderer view,Vector2 at,Vector2 aim,Vector2 target,int pattern)
        {
            if(!CampaignPattern(pattern)||!view)return false;
            if(pattern==3){Vector2 radii=PhaseRadii20();CampaignTelegraph(view,"P4WarningRing",target,radii*2,Vector2.right);Notice("Boss chuyển pha • rời vùng đỏ!");return true;}
            if(Level==7){float length=CampaignLineLength(at,aim);CampaignTelegraph(view,"Solid",at+aim*length*.5f,new Vector2(length,.24f),aim);Notice("Kỵ sĩ: né ngang khỏi đường chém!");}
            else if(Level==8){CampaignTelegraph(view,"P4StormWarning",target,new Vector2(1.44f,3.8f),Vector2.right);Notice("Vệ binh: rời khỏi cột sét đỏ!");}
            else {Vector2 center=Level==4?at:target;float radius=CampaignRadius();CampaignTelegraph(view,"P4WarningRing",center,Vector2.one*(radius*2),Vector2.right);Notice(Level==4?"Golem: lùi khỏi vùng lửa!":Level==6?"Nữ hoàng: né tinh thể sắp trồi!":"Hư Vô: tránh vùng nguyền!");}
            return true;
        }
        private void PhaseImpact20(Vector2 at,Vector2 radii,Color tint){string art="P20Phase"+(Level==4?"Fire":Level==6?"Ice":Level==7?"Shadow":Level==8?"Storm":"Royal");var fx=FxPool.Spawn(art+"0",at,radii*2,10,Color.white,.48f,Vector2.zero);if(fx){var frames=new Sprite[8];for(int i=0;i<8;i++)frames[i]=DemoArt.GetSprite(art+i);fx.Animate(frames);}}
        private void CampaignImpact(string art,Vector2 at,Vector2 size,Color tint,Vector2 aim,float duration)
        {var fx=FxPool.Spawn(art,at,size,10,tint,duration,Vector2.zero,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(fx)fx.SetupPulse(size,size,duration);}
        public bool CampaignBossAttack(Vector2 at,Vector2 aim,Vector2 target,DungeonRoom room,int pattern,bool enraged)
        {
            if(!CampaignPattern(pattern))return false;
            Vector2 hero=Hero.transform.position;Color tint=BossTint();bool hit=false;
            if(pattern==3){Vector2 r=PhaseRadii20();Vector2 delta=hero-target;hit=(delta.x/r.x)*(delta.x/r.x)+(delta.y/r.y)*(delta.y/r.y)<=1f;PhaseImpact20(target,r,tint);Burst(target,tint,16);}
            else if(Level==7){float length=CampaignLineLength(at,aim);Vector2 d=hero-at;float along=Vector2.Dot(d,aim);hit=along>=0&&along<=length&&Mathf.Abs(d.x*aim.y-d.y*aim.x)<=.12f;CampaignImpact("P4ShadowCut",at+aim*length*.5f,new Vector2(length,.24f),tint,aim,.28f);}
            else if(Level==8){Vector2 d=hero-target;hit=Mathf.Abs(d.x)<=.72f&&Mathf.Abs(d.y)<=1.9f;CampaignImpact("P4StormStrike",target,new Vector2(1.44f,3.8f),tint,Vector2.right,.30f);}
            else {Vector2 center=Level==4?at:target;float radius=CampaignRadius();hit=Vector2.Distance(hero,center)<=radius;CampaignImpact(Level==4?"P4FireBurst":Level==6?"P4IceBurst":"P4VoidBurst",center,Vector2.one*(radius*2),tint,Vector2.right,.34f);Burst(center,tint,12);}
            if(hit&&hero.x>=room.StartX&&hero.x<=room.EndX&&ClearAttackLine(at,hero))Damage(DungeonDifficulty.BossStrikeDamage(Level),at.x);
            return true;
        }
    }
}
