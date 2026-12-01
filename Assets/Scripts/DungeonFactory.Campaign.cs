using UnityEngine;
namespace BoxPusher
{
    // Phase 4, increment A. Each early chapter is authored independently; shared helpers only build primitives.
    public sealed partial class DungeonFactory
    {
        private void BuildForgottenGate(Camera cam)
        {
            const float width=34f,split=15f,next=17.4f;
            var hero=CampaignHero(32f);
            var a=CrystalRoom(0,0,split,14.3f,new Vector2(12.5f,.5f));
            var b=CrystalRoom(1,next,30.5f,30f,new Vector2(28.3f,.5f));
            Floor(0,split,-1,1);Floor(next,width-next,-1,1);
            CampaignWalls(width);
            CampaignDeck("P4 • kho cần gạt",7,5,1.7f);
            CampaignLadder("Thang cần gạt",7.5f,0,1.7f);
            CampaignLadder("Thang xuống kho",11.5f,0,1.7f);
            var s1=CrystalBox(a,"L01-B01",Rune.Wood,new Vector2(4.2f,0),new Vector2(6.7f,0));
            CrystalRelay(s1,"L01-R01 • cần gạt cầu",new Vector2(10.1f,1.7f));
            CampaignBridge("L01-BRIDGE",split,next,s1);
            var s2=CrystalBox(b,"L01-B02",Rune.Wood,new Vector2(20.3f,0),new Vector2(23.1f,0));
            var s3=CrystalBox(b,"L01-B03",Rune.Wood,new Vector2(27.0f,0),new Vector2(25.2f,0));
            CrystalEnemy(a,Foe.Slime,3.1f,.46f,2.7f,4.0f);
            CrystalEnemy(b,Foe.Slime,19.1f,.46f,18.2f,19.8f);
            CrystalBonus(a,s1,new Vector2(11.0f,2.2f),15);
            CampaignLandmark("Sảnh nhập môn",4.8f,0,"P4CryptShrine");
            CampaignLandmark("Điện cổng",25f,0,"P4CryptShrine");
            TutorialMark(new Vector2(2.3f,1.8f),DungeonKeys.Text(0)+"/"+DungeonKeys.Text(1)+" • "+DungeonKeys.Text(2)+" • Chuột trái đánh");
            TutorialMark(new Vector2(6.8f,1.15f),DungeonKeys.Text(5)+" + "+DungeonKeys.Text(0)+"/"+DungeonKeys.Text(1)+" kéo đẩy • "+DungeonKeys.Text(6)+" nhấc/đặt Box");
            TutorialMark(new Vector2(10.1f,2.4f),"Chạm cần gạt trên cao, đặt Box vào ấn để hạ cầu");
            TutorialMark(new Vector2(24,1.65f),"Hai ấn • đặt theo thứ tự từ trái sang phải");
            CampaignFinish(cam,hero,width,32f);
        }
        private void BuildMossRuins(Camera cam)
        {
            const float width=44f,split=18f,next=21.2f,low=-1.35f,high=1.9f;
            var hero=CampaignHero(42f);
            var a=CrystalRoom(0,0,split,17.3f,new Vector2(15.8f,.5f));
            var b=CrystalRoom(1,next,40.5f,40f,new Vector2(38.0f,.5f));
            Floor(0,8,-1,1);Floor(13,split-13,-1,1);Floor(next,width-next,-1,1);
            Floor(8,5,low-.8f,.8f);
            CampaignDeck("L02 • sàn hầm một chiều",8,5,0);
            CampaignLadder("L02 • dây leo hầm trái",8.6f,low,0);
            CampaignLadder("L02 • dây leo hầm phải",12.4f,low,0);
            CampaignDeck("L02 • kho chìa trên cao",28,7,high);
            CampaignLadder("L02 • dây leo kho chìa",28.6f,0,high);
            CampaignLadder("L02 • dây leo trở xuống",34.4f,0,high);
            CampaignWalls(width);
            var s1=CrystalBox(a,"L02-B01",Rune.Wood,new Vector2(4.5f,0),new Vector2(6.6f,0));
            CrystalRelay(s1,"L02-R01 • ấn hầm rêu",new Vector2(10.5f,low));
            var s2=CrystalBox(a,"L02-B02",Rune.Wood,new Vector2(14.3f,0),new Vector2(16.0f,0));
            var s3=CrystalBox(b,"L02-B03",Rune.Wood,new Vector2(25.4f,0),new Vector2(27.7f,0));
            var cage=Draw("L02-CAGE01","DCage",new Vector2(25.4f,.7f),new Vector2(1.38f,1.5f),6,new Color(1,.8f,.44f));
            var locked=cage.gameObject.AddComponent<DungeonCage>();locked.Setup(b,s3.PuzzleCrate);run.Cages.Add(locked);
            b.SetElevatedKey(new Vector2(32.0f,high+.62f));
            var s4=CrystalBox(b,"L02-B04",Rune.Wood,new Vector2(36.1f,0),new Vector2(38.1f,0));
            CrystalEnemy(a,Foe.Slime,3.0f,.46f,2.3f,4.0f);
            CrystalEnemy(b,Foe.Slime,23.1f,.46f,22.0f,24.2f);
            CrystalEnemy(b,Foe.Skeleton,31.4f,.46f,30.0f,33.0f);
            CrystalEnemy(a,Foe.Slime,11.4f,low+.46f,9.7f,12.2f);
            CrystalEnemy(b,Foe.Skeleton,33.1f,high+.46f,29.0f,34.1f);
            CrystalBonus(a,s1,new Vector2(11.8f,low+.52f),20);
            CrystalBonus(b,s3,new Vector2(33.7f,high+.52f),24);
            Draw("Cầu đổ – khoảng trống","DHazard"+biome,new Vector2((split+next)*.5f,-.48f),new Vector2(next-split,.58f),2);
            CampaignLandmark("Rễ cổ thụ",5.3f,0,"P4MossRoot");
            CampaignLandmark("Kho chìa rêu",31.5f,0,"P4MossRoot");
            Draw("Vòm hầm rêu","V12ArchMoss",new Vector2(10.5f,-.62f),new Vector2(5,1.5f),-4);
            TutorialMark(new Vector2(9,1.5f),DungeonKeys.Text(3)+" xuống hầm • "+DungeonKeys.Text(21)+"/"+DungeonKeys.Text(3)+" leo dây • bật ấn dưới hầm");
            TutorialMark(new Vector2(16.8f,1.6f),DungeonKeys.Text(4)+" đã mở miễn phí • nhảy + lướt qua cầu đổ");
            TutorialMark(new Vector2(29.2f,1.5f),"Hạ lính giữ chìa • leo kho • click nhặt chìa vàng");
            TutorialMark(new Vector2(25.4f,1.7f),"Click lồng vàng sau khi nhặt chìa");
            CampaignFinish(cam,hero,width,42f);
        }
        private Player CampaignHero(float exit)
        {
            var actor=SceneFactory.CreateActor(SceneFactory.PlayerPrefab,root);actor.transform.position=new Vector2(1.7f,.64f);actor.GetComponent<Rigidbody2D>().position=actor.transform.position;
            var hero=actor.GetComponent<Player>();run.Setup(level,hero,exit,0);return hero;
        }
        private void CampaignWalls(float width)
        {Solid("Left wall",new Rect(-.5f,-2.2f,.5f,10),"V10Tile"+biome,0);Solid("Right wall",new Rect(width,-2.2f,.5f,10),"V10Tile"+biome,0);}
        private void CampaignFinish(Camera cam,Player hero,float width,float exit)
        {foreach(var room in run.Rooms)room.AssignKeys();Draw("EXIT • cổng cuối","DPortal",new Vector2(exit,1.1f),new Vector2(1.7f,2.25f),3);cam.gameObject.AddComponent<FollowCamera>().Configure(hero.transform,width);}
        private void CampaignDeck(string name,float x,float w,float y)
        {OneWay(x,w,y-.11f);if(y>0)Draw(name,"V12Arch"+biome,new Vector2(x+w*.5f,y*.5f),new Vector2(w,y),-5);}
        private void CampaignLadder(string name,float x,float low,float high)
        {run.LaddersV12.Add(new Vector3(x,low+.55f,high+.6f));Draw(name,"RC2Vine",new Vector2(x,(low+high)*.5f),new Vector2(.4f,high-low),-1,null,true);}
        private void CampaignBridge(string name,float left,float right,DungeonSeal seal)
        {var v=Draw(name,"P4Bridge",new Vector2((left+right)*.5f,-.11f),new Vector2(right-left,.22f),3,null,true);var c=v.gameObject.AddComponent<BoxCollider2D>();c.size=new Vector2(right-left,.22f);c.usedByEffector=true;v.gameObject.AddComponent<PlatformEffector2D>().useOneWay=true;v.gameObject.AddComponent<DungeonSealReward>().Setup(run,seal);}
        private void CampaignLandmark(string name,float x,float y,string art)
        {Draw("Chi tiết biome","P15Prop"+biome,new Vector2(x+2.2f,y+.48f),new Vector2(1.65f,.96f),-4);Draw(name,art,new Vector2(x,y+2.85f),new Vector2(5.5f,5.7f),-10);for(int i=0;i<2;i++){float px=x+(i==0?-2f:2f);Draw("Đuốc", "DTorch",new Vector2(px,y+2.35f),new Vector2(.4f,.8f),-3).gameObject.AddComponent<DungeonTorch>();Draw("Ánh đuốc","V09Light",new Vector2(px,y+2.55f),Vector2.one*3,-2,new Color(1,.55f,.23f,.2f)).gameObject.AddComponent<DungeonGlow>().Setup(.2f);}Draw("Cờ","V11Banner"+biome,new Vector2(x,4.8f),new Vector2(.8f,1.5f),-7);}
    }
}
