using UnityEngine;
namespace BoxPusher
{
    // Authored Level03 only. Coordinates are world units; surfaces are specified by their TOP.
    public sealed partial class DungeonFactory
    {
        private void BuildCrystalDungeon(Camera cam)
        {
            const float width=60f, split=24f, pitLeft=36f,pitRight=44f, low=-1.4f,high=2.4f;
            var hero=CampaignHero(58f);
            var a=CrystalRoom(0,0,split,23.4f,new Vector2(20.8f,.5f));
            var b=CrystalRoom(1,split,56f,55.4f,new Vector2(54.4f,.5f));
            Floor(0,pitLeft,-1,1);Floor(pitRight,width-pitRight,-1,1);Floor(pitLeft,pitRight-pitLeft,low-.8f,.8f);
            Solid("Left wall",new Rect(-.5f,-2.2f,.5f,10),"P3Stone",0);
            Solid("Right wall",new Rect(width,-2.2f,.5f,10),"P3Stone",0);
            // Distinct upper galleries, no ceiling over the box interaction lane below.
            CrystalDeck("Kho thiên văn",8,9,high);CrystalLadder("Thang kho thiên văn",8.6f,0,high);CrystalLadder("Thang trở về",16.4f,0,high);
            CrystalDeck("Kho chìa vàng",26,6,high);CrystalLadder("Thang kho chìa",26.6f,0,high);CrystalLadder("Thang xuống kho",31.4f,0,high);
            CrystalDeck("Sảnh cổng cao",47,8,high);
            // Recovery from the lower basin never depends on a solved box or purchased double jump.
            CrystalLadder("Thang thoát hồ ngầm",36.65f,low,0);
            CrystalLadder("Thang bảo trì bên phải",43.35f,low,0);
            for(int i=0;i<5;i++) CrystalScenery(i);
            CrystalSupply(new Vector2(2.9f,.56f));CrystalSupply(new Vector2(12f,.56f));
            CrystalEnemy(a,Foe.Slime,5.6f,.46f,4,7.4f);
            CrystalEnemy(a,Foe.Skeleton,18.8f,.46f,17.7f,21.4f);
            CrystalEnemy(a,Foe.Bat,12.5f,high+1.15f,10,15);
            CrystalEnemy(b,Foe.Skeleton,29.2f,high+.46f,27.8f,30.8f);
            CrystalEnemy(b,Foe.Bat,32.8f,1.9f,32,35.2f);
            CrystalEnemy(a,Foe.Skeleton,14.5f,high+.46f,9.2f,16.1f);
            CrystalEnemy(b,Foe.Slime,34.4f,.46f,32.7f,35.3f);
            var s1=CrystalBox(a,"B01",Rune.Stone,new Vector2(4.1f,0),new Vector2(7.3f,0));
            var s2=CrystalBox(a,"B02",Rune.Wood,new Vector2(14.2f,0),new Vector2(19.6f,0));
            CrystalRelay(s1,"R01 • kho thiên văn",new Vector2(15.5f,high));
            var target=Draw("R02 • bia cung","V08Target",new Vector2(17.6f,1.35f),Vector2.one*.66f,7);
            var ward=Draw("Khóa bia B02","DCage",new Vector2(14.2f,.70f),new Vector2(1.38f,1.48f),6,new Color(.42f,1,.65f,.85f));
            var arrow=target.gameObject.AddComponent<DungeonArrowReceiver>();arrow.Setup(run,a,s2.PuzzleCrate,ward);run.ArrowTargets.Add(arrow);s2.ArrowTarget=arrow;
            // Two independent locks on B03: combat key, then mirror circuit. No purchase required.
            var s3=CrystalBox(b,"B03",Rune.Storm,new Vector2(28.5f,0),new Vector2(34.5f,0));
            var cage=Draw("CAGE01 • lồng chìa vàng","DCage",new Vector2(28.5f,.70f),new Vector2(1.38f,1.5f),6,new Color(1,.8f,.44f,1));
            var lockCage=cage.gameObject.AddComponent<DungeonCage>();lockCage.Setup(b,s3.PuzzleCrate);run.Cages.Add(lockCage);
            b.SetElevatedKey(new Vector2(30.1f,high+.65f));
            // Keep a separate light lock visual, not a solid wall across the carry route.
            var lightLock=Draw("Khóa ánh sáng B03","DCage",new Vector2(28.5f,.7f),new Vector2(1.38f,1.5f),6,new Color(.45f,.82f,1,.74f));
            Vector2 src=new Vector2(31.2f,2.0f);
            var ma=Draw("Gương A","DMirror",new Vector2(31.2f,.92f),Vector2.one*.58f,7);
            var mb=Draw("Gương B","DMirror",new Vector2(32.15f,1.38f),Vector2.one*.58f,7);
            var mc=Draw("Gương C","DMirror",new Vector2(33.1f,.92f),Vector2.one*.58f,7);
            var rec=Draw("Tinh thể nhận sáng","DReceiver",new Vector2(33.1f,2.0f),Vector2.one*.58f,7);
            Draw("Nguồn sáng","DReceiver",src,Vector2.one*.52f,7,Color.yellow);
            var rays=new SpriteRenderer[4];for(int i=0;i<4;i++)rays[i]=Draw("Tia phản chiếu","Solid",src,Vector2.one,6,new Color(1,.83f,.4f,.8f));
            var circuit=Obj("R03 • mạch gương",Vector2.zero).AddComponent<DungeonMirror>();circuit.SetupChain(run,s3.PuzzleCrate,new[]{ma,mb,mc},rec,rays,src,lightLock,4,52);run.Mirrors.Add(circuit);
            BuildCrystalChargeStation("Trạm nạp Sét",new Vector2(30.0f,.56f),s3.PuzzleCrate);
            CrystalCircuitLamp(new Vector2(32.2f,2.28f),circuit);
            for(int j=0;j<3;j++)Draw("Hào quang gương pha lê","V09Light",new[]{new Vector2(31.2f,.92f),new Vector2(32.15f,1.38f),new Vector2(33.1f,.92f)}[j],Vector2.one*1.2f,5).gameObject.AddComponent<LevelPuzzleGlow>().Setup(null,circuit,Color.cyan);
            // Lower basin: safe floor, frost charge and bridge that latches after the frost seal.
            var s4=CrystalBox(b,"B04",Rune.Frost,new Vector2(38.5f,low),new Vector2(42.0f,low));
            BuildCrystalChargeStation("Trạm nạp Băng",new Vector2(39.8f,low+.56f),s4.PuzzleCrate);
            // Optional upper alcove is physically revealed by the Frost seal. Storm is
            // already required by the ordered seals, so both elements feed this branch.
            var alcove=Draw("Sàn hốc pha lê bí mật","P3Stone",new Vector2(34.4f,high-.11f),new Vector2(3.1f,.22f),3,null,true);
            var alcoveCollider = alcove.gameObject.AddComponent<BoxCollider2D>();
            alcoveCollider.size = alcove.size;
            alcoveCollider.usedByEffector = true;
            var alcoveEffector = alcove.gameObject.AddComponent<PlatformEffector2D>();
            alcoveEffector.useOneWay = true;
            alcoveEffector.surfaceArc = 180;
            alcove.gameObject.AddComponent<DungeonSealReward>().Setup(run,s4,false);
            CrystalLadder("Thang lên hốc bí mật",35.25f,0,high);
            CrystalBonus(b,s4,new Vector2(34.6f,high+.52f),48);
            TutorialMark(new Vector2(35.1f,1.75f),"Nhánh bí mật ↑: giải Sét rồi Băng để hiện sàn và rương");
            var bridge=Draw("BRIDGE • cầu Băng","DTileIce",new Vector2(40,-.11f),new Vector2(8,.22f),3,null,true);
            var bc=bridge.gameObject.AddComponent<BoxCollider2D>();bc.size=new Vector2(8,.22f);bc.usedByEffector=true;var eff=bridge.gameObject.AddComponent<PlatformEffector2D>();eff.useOneWay=true;eff.surfaceArc=180;
            bridge.gameObject.AddComponent<DungeonSealReward>().Setup(run,s4);
            // Cargo lift is powered by Sét, not by a combat talent. Wide deck and a flush high landing.
            var lift=Draw("LIFT • thang Sét","P3Lift",new Vector2(45.9f,.10f),new Vector2(2.15f,.20f),4);
            lift.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(2.15f,.20f);
            var rb=lift.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;
            lift.gameObject.AddComponent<CrystalPoweredLift>().Setup(run,s3,.10f,high-.10f);
            Draw("Dây nâng","DChain",new Vector2(45.9f,2),new Vector2(.16f,4),-4,null,true);
            var s5=CrystalBox(b,"B05",Rune.Wood,new Vector2(49.0f,high),new Vector2(53.0f,high));s5.Elevated=true;
            CrystalRelay(s5,"R04 • công tắc sảnh cao",new Vector2(53.8f,high));
            var shortView=Draw("SHORTCUT • thang tắt","RC2Vine",new Vector2(54.1f,high*.5f),new Vector2(.42f,high),-1,null,true);
            shortView.gameObject.AddComponent<CrystalShortcut>().Setup(run,s5,new Vector3(54.1f,.55f,high+.60f));
            CrystalBonus(a,s1,new Vector2(10.2f,high+.52f),24);CrystalBonus(b,s4,new Vector2(40.4f,low+.52f),32);
            a.AssignKeys();b.AssignKeys();
            Draw("EXIT • cổng cuối","DPortal",new Vector2(58,1.1f),new Vector2(1.7f,2.25f),3);
            TutorialMark(new Vector2(3,1.8f),"I • SẢNH ĐÓN — cung miễn phí");
            TutorialMark(new Vector2(9.2f,1.7f),DungeonKeys.Text(21)+"/"+DungeonKeys.Text(3)+" leo kho • bật ấn trên cao");
            TutorialMark(new Vector2(26.2f,1.7f),"II • KHO CHÌA — leo thang, nhặt chìa");
            TutorialMark(new Vector2(32.2f,1.8f),"Dẫn tia A → B → C → tinh thể; đèn xanh là đúng • "+DungeonKeys.Text(7)+" nạp Sét");
            TutorialMark(new Vector2(40.2f,low+.9f),"III • HỒ NGẦM — "+DungeonKeys.Text(7)+" nạp Băng");
            TutorialMark(new Vector2(46,1.1f),"IV • THANG SÉT — chờ bệ nâng");
            cam.gameObject.AddComponent<FollowCamera>().Configure(hero.transform,width);
        }
        private DungeonRoom CrystalRoom(int index,float start,float end,float gateX,Vector2 reward,bool ordered=true)
        {
            var r=Obj("Crystal chamber "+(index+1),Vector2.zero).AddComponent<DungeonRoom>();r.Setup(run,index,start,end,ordered);run.Rooms.Add(r);
            var gate=Draw("GATE"+(index+1),"DGate",new Vector2(gateX,3.8f),new Vector2(.85f,7.6f),6);
            var gc=gate.gameObject.AddComponent<BoxCollider2D>();gc.size=new Vector2(.72f,7.6f);r.SetGate(gc,gate);
            Draw("Khung cổng","V12Arch"+biome,new Vector2(gateX,3.8f),new Vector2(1.5f,7.6f),-1);
            var chest=Draw("Rương chiến đấu","V11ChestRare",reward,new Vector2(.95f,.78f),4);r.SetChest(chest,reward,DungeonDesign.ChestGold(level,index));return r;
        }
        private DungeonRuneBox SpawnCrystalCrate(string id,Rune rune,Vector2 spawn,
            DungeonPositionId placement=DungeonPositionId.None,float minX=0f,float maxX=0f)
        {
            var actor=SceneFactory.CreateActor(rune==Rune.Stone?SceneFactory.HeavyPrefab:rune==Rune.Wood?SceneFactory.BoxPrefab:SceneFactory.EnergyPrefab,root);
            actor.name=id+" • "+rune;
            Vector2 pos=PlaceAnchor(actor.transform,placement,spawn+Vector2.up*.48f,minX,maxX);
            actor.transform.position=pos;actor.GetComponent<Rigidbody2D>().position=pos;
            var box=actor.AddComponent<DungeonRuneBox>();box.Setup(run,rune,pos);run.Crates.Add(box);return box;
        }
        private DungeonSeal CrystalBox(DungeonRoom r,string id,Rune rune,Vector2 spawn,Vector2 at,bool optional=false,
            DungeonPositionId placement=DungeonPositionId.None,float minX=0f,float maxX=0f)
        {
            var box=SpawnCrystalCrate(id,rune,spawn,placement,minX,maxX);
            var o=Obj("Seal "+id,at);var lamp=DemoArt.Paint(o,"DSeal"+rune,new Vector2(1.25f,.32f),3);var s=o.AddComponent<DungeonSeal>();s.Setup(r,rune,r.Seals.Count,lamp,optional);s.PuzzleCrate=box;if(!optional)r.Seals.Add(s);
            Draw("Dấu ấn "+id,"DIcon"+rune,at+Vector2.up*1.55f,Vector2.one*.42f,-2);return s;
        }
        private DungeonRelay CrystalRelay(DungeonSeal seal,string id,Vector2 floor)
        {var v=Draw(id,"RC2Lever"+seal.Element+"Off",floor+Vector2.up*.34f,new Vector2(.56f,.68f),6);var relay=v.gameObject.AddComponent<DungeonRelay>();relay.Setup(run,seal,floor.y);seal.RequireRelay(relay);return relay;}
        private void CrystalSupply(Vector2 p){Draw("Giá cung miễn phí","DShopBow",p,Vector2.one*.65f,5);run.BowSupplies.Add(p);}
        private void CrystalEnemy(DungeonRoom r,Foe kind,float x,float y,float left,float right)
        {var v=Draw(kind.ToString(),"AscFoe"+kind+"0",new Vector2(x,y),kind==Foe.Bat?new Vector2(1.12f,.86f):new Vector2(.95f,1),7);var e=v.gameObject.AddComponent<DungeonEnemy>();e.Setup(r,kind,v.transform.position,left,right);r.Enemies.Add(e);}
        private DungeonBonusChest CrystalBonus(DungeonRoom room,DungeonSeal seal,Vector2 p,int gold,
            DungeonPositionId placement=DungeonPositionId.None,float minX=0f,float maxX=0f)
        {
            var actor=Draw("Rương nhánh tùy chọn","V11ChestRare",p,new Vector2(.86f,.76f),4).gameObject;
            if(placement!=DungeonPositionId.None)
                actor.transform.position=PlaceAnchor(actor.transform,placement,p,minX,maxX);
            var c=actor.AddComponent<DungeonBonusChest>();
            c.Setup(run,gold,room);c.RequiredSeal=seal;run.BonusChests.Add(c);return c;
        }
        private void CrystalDeck(string name,float x,float w,float y)
        {var v=Draw(name,"P3Stone",new Vector2(x+w*.5f,y-.11f),new Vector2(w,.22f),2,null,true);var c=v.gameObject.AddComponent<BoxCollider2D>();c.size=new Vector2(w,.22f);c.usedByEffector=true;v.gameObject.AddComponent<PlatformEffector2D>().useOneWay=true;
         Draw("Viền gạch pha lê","P3Edge",new Vector2(x+w*.5f,y-.025f),new Vector2(w,.13f),3,null,true);
         for(float j=x+1.1f;j<x+w-.5f;j+=2.8f){Draw("Vòm đỡ module","P3Arch",new Vector2(j,y-1.1f),new Vector2(2.65f,2.0f),-6);Draw("Trụ đỡ module","P3Column",new Vector2(j-1.0f,y-1.15f),new Vector2(.55f,2.1f),-7);}}
        private void CrystalLadder(string name,float x,float bottom,float top)
        {run.LaddersV12.Add(new Vector3(x,bottom+.55f,top+.60f));Draw(name,"RC2Vine",new Vector2(x,(bottom+top)*.5f),new Vector2(.42f,top-bottom),-1,null,true);}
        private void BuildCrystalChargeStation(string name,Vector2 p,DungeonRuneBox box)
        {var v=Draw(name,"P3Station",p,new Vector2(.72f,1.12f),4,DungeonDesign.RuneColor(box.Element));var s=v.gameObject.AddComponent<CrystalChargeStation>();s.Setup(run,box);run.CrystalStations.Add(s);
         Draw("Ánh trạm nạp","V09Light",p,Vector2.one*2f,3).gameObject.AddComponent<LevelPuzzleGlow>().Setup(box,null,DungeonDesign.RuneColor(box.Element));}
        private void CrystalCircuitLamp(Vector2 at,DungeonMirror circuit)
        {var v=Draw("Báo mạch pha lê","V09Light",at,Vector2.one*.72f,8);v.gameObject.AddComponent<LevelCircuitIndicator>().Setup(circuit);}
        private void CrystalScenery(int i)
        {float[] xs={4.7f,14.5f,28.8f,40f,51.2f};float x=xs[i];float baseY=i==3?-1.4f:0;
         Draw("Cụm tinh thể mới","P15PropCrystal",new Vector2(x+1.6f,baseY+.6f),new Vector2(1.8f,1.35f),-4);
         Draw("Landmark "+i,"P16CrystalLandmark"+i,new Vector2(x,baseY+3.35f),new Vector2(6.0f,5.6f),-11);
         if(i==0||i==3)Draw("Thác xa (trang trí)","P16FallWater0",new Vector2(x-2.3f,baseY+3.15f),new Vector2(1.5f,5.6f),-13).gameObject.AddComponent<LivingSurface16>().Setup("P16FallWater",12,i*3);
         for(int j=0;j<3;j++){float px=x-2.8f+j*2.8f;Draw("Tinh thể", "P16CrystalCluster"+(j%2),new Vector2(px,baseY+.55f),new Vector2(.95f,1.2f),-4);Draw("Ánh lam","V09Light",new Vector2(px,baseY+.5f),Vector2.one*2.1f,-3,new Color(.25f,.73f,1,.17f));}
         Draw("Đuốc vàng","DTorch",new Vector2(x-1.6f,baseY+2.9f),new Vector2(.4f,.8f),-3).gameObject.AddComponent<DungeonTorch>();Draw("Ánh đuốc","V09Light",new Vector2(x-1.6f,baseY+3.0f),Vector2.one*3,-2,new Color(1,.55f,.23f,.20f)).gameObject.AddComponent<DungeonGlow>().Setup(.20f);
         Draw("Dây xích","DChain",new Vector2(x+2.6f,5.2f),new Vector2(.18f,1.7f),-5);Draw("Rêu mép đá","P3Moss",new Vector2(x+1.2f,baseY-.05f),new Vector2(1.5f,.3f),-1);}
    }
}
