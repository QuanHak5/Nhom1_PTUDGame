using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        private readonly Transform root;
        private readonly int level;
        private DungeonRun run;
        private string biome;
        public DungeonFactory(Transform parent,int index)
        {
            root=parent;level=index;biome=DungeonDesign.Biomes[Mathf.Max(0,index)];
            levelOverrides=DungeonLevelOverrides.Load(index);
        }
        public void Build()
        {
            var cameraObj=Obj("Main Camera",new Vector2(8,3.3f));cameraObj.transform.position=new Vector3(8,3.3f,-10);cameraObj.tag="MainCamera";
            var cam=cameraObj.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=4.2f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color32(12,15,27,255);cameraObj.AddComponent<AudioListener>();
            var bg=Draw("Painted dungeon background",level<0?"R1FarRoyal":"R1Far"+biome,new Vector2(8,3),new Vector2(15,8),-30);bg.gameObject.AddComponent<DungeonBackdrop>().Setup(cam);
            if(level>=0){var mid=Draw("Parallax đá xa", "P15Mid"+biome,new Vector2(8,3),new Vector2(18,8),-23);mid.gameObject.AddComponent<DungeonBackdrop>().Setup(cam,true);var atmosphere=Draw("Màn sương hầm ngục","V08Mist",new Vector2(8,1),new Vector2(18,5),-15,new Color(DungeonDesign.RuneColor((Rune)Mathf.Clamp(level,0,8)).r,.75f,.9f,.18f));atmosphere.gameObject.AddComponent<DungeonBackdrop>().Setup(cam,true); }
            var atmosphere1=Draw("Subtle biome lighting","R1Atmos"+(level<0?"Royal":biome),new Vector2(8,3),new Vector2(15,8),-19);atmosphere1.gameObject.AddComponent<DungeonBackdrop>().Setup(cam,true);atmosphere1.gameObject.AddComponent<DungeonGlow>().Setup(.65f);
            var live=Obj("Living World ambience",Vector2.zero).AddComponent<LivingWorld16>();live.Setup(cam,level);
            var foreground=Draw("Foreground silhouette", "P16Fore"+(level<0?"Royal":biome),new Vector2(8,3),new Vector2(15,8),-17);foreground.gameObject.AddComponent<DungeonBackdrop>().Setup(cam,true);
            var manager=Obj("Dungeon Campaign",Vector2.zero);run=manager.AddComponent<DungeonRun>();var audio=manager.AddComponent<DemoAudio>();audio.SetBiome(level);audio.SetMusic(level<0?"P15MenuMusic": "P15Explore"+level);
            if(level<0){run.Setup(-1,null,0,0);return;}
            if(level==0){BuildForgottenGate(cam);return;}
            if(level==1){BuildMossRuins(cam);return;}
            if(level==2){BuildCrystalDungeon(cam);return;}
            BuildWorld20(cam);
            if (level == 6 || level == 7) BuildLevel78FX(cam);
        }
        private void BuildLegacyWorld(Camera cam)
        {
            float length1=DungeonDesign.LegacyRoomWidth(level,0);
            float gap=level==0?1.25f:level==1?3.45f:level==4?5.0f:level==5?6.4f:level>=6?3.6f:2.15f;
            float start2=length1+gap;
            float length2=DungeonDesign.LegacyRoomWidth(level,1);
            float end2=start2+length2;
            float finalHeight=level>=6?3.4f:level>=2?1.65f:.8f;
            float width=end2+9.5f;
            var heroObj=SceneFactory.CreateActor(SceneFactory.PlayerPrefab,root);heroObj.transform.position=new Vector2(1.7f,.64f);heroObj.GetComponent<Rigidbody2D>().position=heroObj.transform.position;
            var hero=heroObj.GetComponent<Player>();run.Setup(level,hero,end2+7.5f,finalHeight);
            BuildRoom(0,0,length1,DungeonDesign.First[level]);BuildRoom(1,start2,end2,DungeonDesign.Second[level]);
            if(level<=2){TutorialMark(new Vector2(3,1.8f),level==0?"A / D di chuyển  •  Space nhảy":level==1?"Shift: lướt (đã mở miễn phí)":"F: nhấc và đặt hộp");TutorialMark(new Vector2(length1-2.0f,1.9f),level==1?"Nhảy + Shift qua vực":"Giữ Space để nhảy xa");}
            if(level==4)
            {
                var bridge=Draw("Frost rune bridge","DTileIce",new Vector2(length1+gap/2,-.12f),new Vector2(gap+.08f,.28f),2,null,true);
                bridge.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(gap+.08f,.28f);
                bridge.gameObject.AddComponent<DungeonCrossing>().Setup(run.Rooms[0]);
            }
            if(level==5)
            {
                var ferry=Draw("Storm powered ferry","DTileStorm",new Vector2(length1+1.04f,-.07f),new Vector2(2.25f,.22f),3,null,true);
                ferry.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(2.25f,.22f);
                var rb=ferry.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;
                ferry.gameObject.AddComponent<DungeonFerry>().Setup(run.Rooms[0],length1+1.04f,start2-1.04f);
            }
            Draw("Abyss warning","DHazard"+biome,new Vector2(length1+gap/2,-.48f),new Vector2(gap,.58f),2);
            Floor(end2,width-end2,-1,1);
            Floor(end2+1.8f,2.2f,0,.8f);
            if(level>=2)Floor(end2+4,2.0f,0,1.65f);
            if(level>=6)OneWay(end2+5.5f,.75f,2.45f);
            Floor(end2+6,3.5f,0,finalHeight);
            Draw("Exit altar","DPortal",new Vector2(end2+7.5f,finalHeight+1.1f),new Vector2(1.7f,2.25f),3);
            Solid("Left wall",new Rect(-.5f,-1,.5f,10),"V10Tile"+biome,0);
            Solid("Right wall",new Rect(width,-1,.5f,10),"V10Tile"+biome,0);
            cam.gameObject.AddComponent<FollowCamera>().Configure(hero.transform,width);
        }
        private void BuildRoom(int n,float start,float end,Rune[] runes)
        {
            var room=Obj("Chamber "+(n+1),Vector2.zero).AddComponent<DungeonRoom>();room.Setup(run,n,start,end,false);run.Rooms.Add(room);
            BuildExplorationFloor(n,start,end,room);
            // Combat arena stays open; optional ledges offer shelter and later treasure routes.
            Draw("Phù điêu hầm ngục","V07Mural"+biome,new Vector2(start+8.7f,4.1f),new Vector2(2.4f,2.8f),-8);
            float combat=DungeonDesign.CombatWidth(level,n);
            // authored open routes: high optional paths, no low solid ceiling above the walk lane.
            BuildAuthoredUpperRoute(n,start,room);
            if(level>=3){OneWay(start+combat-9.2f,2.4f,1.1f);OneWay(start+combat-5.8f,2.2f,2.05f);var trap=Draw("Timed spikes", "DHazard"+biome,new Vector2(start+combat-7.8f,.12f),new Vector2(.82f,.15f),4);trap.gameObject.AddComponent<DungeonTrap>().Setup(run,n*.9f);}
            for(float x=start+1.5f;x<end-1;x+=11.5f)
            {
                Draw("Dungeon pillar","V10Column"+biome,new Vector2(x,3.3f),new Vector2(.75f,6.6f),-12);
                Draw("Torch","DTorch",new Vector2(x+.7f,2.6f),new Vector2(.45f,.85f),-3).gameObject.AddComponent<DungeonTorch>();var light=Draw("Ánh đuốc", "V09Light",new Vector2(x+.7f,2.85f),Vector2.one*3.4f,-2,new Color(1,.53f,.18f,.23f));light.gameObject.AddComponent<DungeonGlow>().Setup(.23f);
                if(level%2==0)Draw("Ceiling crystals","DDecor"+biome,new Vector2(x+1.6f,6.5f),new Vector2(2.2f,1.6f),-5).flipY=true;
                Draw("Hanging chains","DChain",new Vector2(x-.7f,5.7f),new Vector2(.30f,2.1f),-6);
                if(((int)((x-start)/11.5f))%2==0)Draw("Cờ hoàng gia", "V11Banner"+biome,new Vector2(x+2.4f,4.3f),new Vector2(1.0f,1.8f),-7);
                if(level%2==0)Draw("Crystal / moss detail","V12Prop"+biome,new Vector2(x+1.25f,.45f),new Vector2(1.25f,.9f),-4);
            }
            BuildAscensionScenery(n,start,end);
            if(level>=2){Vector2 supply=new Vector2(start+.75f,.5f);Draw("Giá cung trước chiến đấu","DShopBow",supply,Vector2.one*.65f,5);run.BowSupplies.Add(supply);}
            var chest=Draw("Treasure chest",level>=7?"V11ChestLegend":level>=3?"V11ChestRare":"DChest",new Vector2(start+combat-2.1f,.5f),new Vector2(1.05f,.9f),4);room.SetChest(chest,chest.transform.position,DungeonDesign.ChestGold(level,n));
            Foe[] foes=DungeonDesign.Enemies(level,n);
            bool guardian=DungeonDesign.HasBoss(level,n);float arena=end-18f;
            if(guardian){var arenaGate=Draw("Đấu trường cuối ải", "DGate",new Vector2(arena,3.8f),new Vector2(.65f,7.6f),6);var gc=arenaGate.gameObject.AddComponent<BoxCollider2D>();gc.size=new Vector2(.56f,7.6f);arenaGate.gameObject.AddComponent<DungeonArenaGate>().Setup(room);Draw("Boss altar", "V07Mural"+biome,new Vector2(end-7f,3.8f),new Vector2(4.5f,4.5f),-6);}
            if(guardian){
                var ob=SceneFactory.CreateActor(SceneFactory.BoxPrefab,root);Vector2 at=new Vector2(arena+2.5f,.48f);ob.transform.position=at;ob.GetComponent<Rigidbody2D>().position=at;
                var box=ob.AddComponent<DungeonRuneBox>();Rune bossRune=DungeonDesign.BossRune(level,n);box.Setup(run,bossRune,at);box.BossBox=true;box.PrechargeBoss();run.Crates.Add(box);
                var a=Draw("Ấn phá giáp I","DSeal"+bossRune,new Vector2(arena+5.0f,0),new Vector2(1.35f,.30f),3);
                var b=Draw("Ấn phá giáp II","DSeal"+bossRune,new Vector2(arena+10.0f,0),new Vector2(1.35f,.30f),3);
                Draw("I","V07PlateI",new Vector2(arena+5.0f,1.08f),new Vector2(.36f,.36f),-2);
                Draw("II","V07PlateII",new Vector2(arena+10.0f,1.08f),new Vector2(.36f,.36f),-2);
                room.BossPuzzle=Obj("Giáp boss: hai ấn vật lý",Vector2.zero).AddComponent<DungeonBossPuzzle>();room.BossPuzzle.Setup(run,box,a,b);
            }
            int normalCount=0;foreach(var f in foes)if(f!=Foe.Guardian)normalCount++;int normalIndex=0;
            for(int i=0;i<foes.Length;i++)
            {
                Foe f=foes[i];float y=f==Foe.Bat?2.65f:f==Foe.Guardian?.84f:.46f;
                float x=f==Foe.Guardian?end-5.2f:start+4.3f+normalIndex++*(combat-8f)/Mathf.Max(1,normalCount-1);
                float patrolLeft=f==Foe.Guardian?arena+2f:start+2f,patrolRight=f==Foe.Guardian?end-2f:start+combat-1.0f;
                if(level>=3&&(f==Foe.Archer||f==Foe.Mage)&&i%2==0){var path=UpperV11[level*2+n];int k=path.Length-3;float left=start+path[k],span=path[k+1];x=left+span*.5f;y=path[k+2]+.57f;patrolLeft=left+.35f;patrolRight=left+span-.35f;}
                var enemy=Draw(f.ToString(),(f==Foe.Guardian?DungeonDesign.BossArt(level,n):"AscFoe"+f)+"0",new Vector2(x,y),f==Foe.Guardian?new Vector2(1.65f,1.75f):f==Foe.Bat?new Vector2(1.12f,.86f):new Vector2(.95f,1f),7);
                var ai=enemy.gameObject.AddComponent<DungeonEnemy>();ai.Setup(room,f,enemy.transform.position,patrolLeft,patrolRight);room.Enemies.Add(ai);
            }
            for(int i=0;i<runes.Length;i++)
            {
                Rune rune=runes[i];float cell=DungeonDesign.CellWidth(level);float baseX=start+combat+i*cell;
                // Each cell is independent and has a clear approach from both sides.
                // 0: flat push; 1: reverse pull; 2: drop from a low ledge; 3: raised terrace.
                int layout=DungeonDesign.Layout(level,n,i);
                bool leverPuzzle=(level==2||level==3||level==7||level==9)&&n==0&&i==0;
                bool cagePuzzle=level>=1&&n==1&&(i==0||(level>=7&&i==2));
                bool arrowPuzzle=level>=2&&i==1;
                Weapon? extraReceiver=DungeonDesign.ExtraWeapon(level,n,i);
                bool mirrorPuzzle=i==0&&(level>=3&&n==0||level>=7&&n==1);
                bool liftPuzzle=level>=2&&i==runes.Length-1&&n==1;
                bool reactionPuzzle=(level>=3&&n==0&&i==0&&(rune==Rune.Flame||rune==Rune.Frost||rune==Rune.Storm))||(int)rune>=5;
                if(leverPuzzle||cagePuzzle||mirrorPuzzle||liftPuzzle||reactionPuzzle||arrowPuzzle||extraReceiver.HasValue)layout=0;
                float boxX=baseX+1.25f, sealX=baseX+4.6f, boxY=0,sealY=0;
                if(layout==1){boxX=baseX+4.5f;sealX=baseX+1.15f;}
                if(layout==2){boxY=level>=6?1.28f:.72f;Floor(baseX,2.65f,0,boxY);if(level>=6)OneWay(baseX-.75f,1.05f,.53f);}
                // A separate high-shelf retrieval in selected later rooms; crate can be pushed off the edge.
                if(level>=5&&(i==runes.Length-2||(level>=6&&i==runes.Length-1&&n==0))&&!leverPuzzle&&!cagePuzzle&&!mirrorPuzzle&&!reactionPuzzle&&!arrowPuzzle&&!extraReceiver.HasValue&&!liftPuzzle&&layout<=1){boxY=1.62f;boxX=baseX+1.7f;sealX=baseX+cell-2.5f;OneWay(baseX+.2f,2.7f,boxY-.11f);OneWay(baseX-1.0f,1.1f,.68f);}
                if(layout==3)
                {
                    float rise=level>=6?1.65f:.86f;
                    Floor(baseX+.05f,1.2f,0,rise*.5f);
                    Floor(baseX+1.25f,cell-3.0f,0,rise);
                    Floor(baseX+cell-1.75f,1.15f,0,rise*.5f);
                    boxX=baseX+2.45f;sealX=baseX+cell-3.25f;boxY=sealY=rise;
                }
                // Authored vertical puzzle galleries: a box and its seal share a wide raised landing.
                bool verticalCell=level>=2&&i==(n==0?runes.Length-1:Mathf.Max(0,runes.Length-2))&&!leverPuzzle&&!cagePuzzle&&!mirrorPuzzle&&!liftPuzzle&&!reactionPuzzle&&!arrowPuzzle&&!extraReceiver.HasValue;
                if(verticalCell&&layout<=1){float rise=level>=6?1.44f:.84f;Floor(baseX+.4f,cell-1.8f,0,rise);Floor(baseX-.65f,1.05f,0,rise*.5f);Floor(baseX+cell-1.4f,.95f,0,rise*.5f);boxY=sealY=rise;Draw("Arcade puzzle gallery","V12Arch"+biome,new Vector2(baseX+cell*.5f,rise+1.5f),new Vector2(cell-2.2f,3f),-6);}
                if(liftPuzzle)
                {
                    // Open-sided dais: lift crate, jump from the left, then place it on the marked shelf.
                    sealX=baseX+cell-2.15f;sealY=level>=6?1.52f:.92f;
                    Floor(sealX-1.35f,2.55f,0,sealY);
                    if(level>=6)Floor(sealX-2.45f,1.08f,0,.73f);
                    boxX=baseX+1.2f;boxY=0;
                    Draw("Lift marker","DLiftMark",new Vector2(sealX,sealY+1.7f),new Vector2(.62f,.62f),-2);
                    float lx=sealX-3.35f;var lift=Draw("Ascension cargo lift", "V10Tile"+biome,new Vector2(lx,-.10f),new Vector2(1.15f,.20f),4,null,true);
                    lift.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(1.15f,.20f);var liftBody=lift.gameObject.AddComponent<Rigidbody2D>();liftBody.bodyType=RigidbodyType2D.Kinematic;liftBody.interpolation=RigidbodyInterpolation2D.Interpolate;lift.gameObject.AddComponent<DungeonLiftAsc>().Setup(run,-.10f,sealY-.10f);Draw("Lift shaft", "DChain",new Vector2(lx,sealY*.5f),new Vector2(.18f,sealY+1f),-2);
                }
                var actor=SceneFactory.CreateActor(rune==Rune.Stone?SceneFactory.HeavyPrefab:rune==Rune.Wood?SceneFactory.BoxPrefab:SceneFactory.EnergyPrefab,root);
                Vector2 pos=new Vector2(boxX,boxY+.48f);actor.transform.position=pos;actor.GetComponent<Rigidbody2D>().position=pos;
                var crate=actor.AddComponent<DungeonRuneBox>();crate.Setup(run,rune,pos);run.Crates.Add(crate);
                var seal=Obj(rune+" seal "+(i+1),new Vector2(sealX,sealY));
                var lamp=DemoArt.Paint(seal,"DSeal"+rune,new Vector2(1.25f,.32f),3);
                var component=seal.AddComponent<DungeonSeal>();component.Setup(room,rune,i,lamp);room.Seals.Add(component);component.PuzzleCrate=crate;component.Elevated=liftPuzzle;
                if(cagePuzzle)
                {
                    
                    var cage=Draw("Iron cage","DCage",pos+Vector2.up*.22f,new Vector2(1.35f,1.55f),6);
                    var cageBarrier=cage.gameObject.AddComponent<BoxCollider2D>();cageBarrier.offset=new Vector2(.60f,0);cageBarrier.size=new Vector2(.12f,1.02f);
                    cage.color=new Color(1,.80f,.44f,1);var lockCage=cage.gameObject.AddComponent<DungeonCage>();lockCage.Setup(room,crate);run.Cages.Add(lockCage);if(DungeonDesign.SealKey(level,n,i)){var prior=room.Seals[i-1];room.LinkKey(lockCage.KeyId,prior);Draw("Ấn sinh chìa khóa","DKey",(Vector2)prior.transform.position+new Vector2(.65f,.24f),Vector2.one*.34f,6);}
                }
                if(arrowPuzzle){
                    Vector2 station=new Vector2(baseX+.55f,.6f);Draw("Giá cung miễn phí","DShopBow",station,new Vector2(.65f,.65f),5);run.BowSupplies.Add(station);
                    var target=Draw("Bia cung – chỉ mũi tên","V08Target",new Vector2(baseX+3.8f,2.55f),Vector2.one*.65f,7);
                    var ward=Draw("Khóa mũi tên","DCage",pos+Vector2.up*.2f,new Vector2(1.40f,1.55f),6,new Color(.38f,1,.55f,.9f));
                    var receiver=target.gameObject.AddComponent<DungeonArrowReceiver>();receiver.Setup(run,room,crate,ward);run.ArrowTargets.Add(receiver);component.ArrowTarget=receiver;
                }
                if(extraReceiver.HasValue){
                    Weapon w=extraReceiver.Value;int wi=(int)w;Vector2 station=new Vector2(baseX+.45f,.6f);
                    Draw("Giá vũ khí miễn phí","DShop"+DungeonWeapons.Arts[wi],station,Vector2.one*.62f,5);run.WeaponSupplies.Add((station,w));
                    var target=Draw("Cơ quan chỉ nhận "+DungeonWeapons.Names[wi],"DShop"+DungeonWeapons.Arts[wi],new Vector2(baseX+3.7f,w==Weapon.Staff?2.5f:.94f),Vector2.one*.65f,7);
                    var ward=Draw("Phong ấn vũ khí","DCage",pos+Vector2.up*.22f,new Vector2(1.38f,1.54f),6,DungeonWeapons.Colors[wi]);
                    var receiver=target.gameObject.AddComponent<DungeonArrowReceiver>();receiver.Setup(run,room,crate,ward,w);run.ArrowTargets.Add(receiver);component.ArrowTarget=receiver;
                }
                if(mirrorPuzzle)
                {
                    // Mirrors are placed at walking height, receiver above the second mirror.
                    var a=Draw("Mirror A","DMirror",new Vector2(baseX+2.1f,.95f),new Vector2(.58f,.58f),7);
                    var b=Draw("Mirror B","DMirror",new Vector2(baseX+4.15f,.95f),new Vector2(.58f,.58f),7);
                    var receiver=Draw("Light receiver","DReceiver",new Vector2(baseX+4.15f,2.45f),new Vector2(.65f,.65f),7);
                    var src=new Vector2(baseX+2.1f,2.45f);Draw("Light source","DReceiver",src,new Vector2(.55f,.55f),7,Color.yellow);
                    var lines=new SpriteRenderer[3];for(int m=0;m<3;m++)lines[m]=Draw("Light ray","Solid",src,Vector2.one,6,new Color(1,.82f,.37f,.8f));
                    var lightDoor=Draw("Light-locked cage","DCage",pos+Vector2.up*.22f,new Vector2(1.32f,1.52f),5,new Color(.55f,.85f,1,.90f));
                    var doorBlock=lightDoor.gameObject.AddComponent<BoxCollider2D>();doorBlock.offset=new Vector2(-.62f,0);doorBlock.size=new Vector2(.12f,1.02f);
                    var circuit=Obj("Mirror circuit",Vector2.zero).AddComponent<DungeonMirror>();circuit.Setup(run,crate,a,b,receiver,lines,src,lightDoor);run.Mirrors.Add(circuit);
                }
                if(reactionPuzzle){
                    var barrier=Draw("Vật cản phản ứng nguyên tố","V07Barrier"+(rune==Rune.Flame&&level>=7?"Melt":rune.ToString()),new Vector2(baseX+3.55f,.66f),new Vector2(.55f,1.32f),5);
                    barrier.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(.42f,1.32f);
                    var reaction=barrier.gameObject.AddComponent<DungeonElementBarrier>();reaction.Setup(run,crate,rune==Rune.Flame&&level>=7);component.Reaction=reaction;
                }
                if(leverPuzzle)
                {
                    float ledge=level>=7?2.15f:1.72f;
                    OneWay(baseX+2.45f,1.65f,ledge-.11f);
                    var lever=Draw("High pressure relay","DIcon"+rune,new Vector2(baseX+3.15f,ledge+.24f),new Vector2(.55f,.48f),4);
                    lever.color=new Color(.58f,.60f,.65f);
                    var relay=lever.gameObject.AddComponent<DungeonRelay>();relay.Setup(run,component,ledge);
                    component.RequireRelay(relay);
                }
                if(i>0){var prior=room.Seals[i-1];bool unlock=DungeonDesign.SealUnlock(level,n,i);bool charge=DungeonDesign.SealCharge(level,n,i,rune);if(unlock||charge){var mark=Draw("Nguồn liên kết với ấn trước","V10Link",pos+Vector2.up*1.18f,Vector2.one*.48f,8,DungeonDesign.RuneColor(prior.Element));mark.gameObject.AddComponent<DungeonSealLink>().Setup(run,prior,crate,unlock,charge);Draw("Ấn nguồn liên kết","V10Link",(Vector2)prior.transform.position+new Vector2(.58f,.38f),Vector2.one*.38f,6,DungeonDesign.RuneColor(prior.Element));}}
                if((i==0||i==runes.Length-2) && !leverPuzzle && !reactionPuzzle && !mirrorPuzzle && !liftPuzzle && !arrowPuzzle && !extraReceiver.HasValue && layout<=1&&!verticalCell){
                    // First seal creates a traversable upper optional reward route. Anchored crate is first step.
                    float stepY=1.62f;float branchX=sealX+1.45f;
                    var bridge=Draw("Cầu cổ ngữ mở bằng hộp", "V10Tile"+biome,new Vector2(branchX,stepY),new Vector2(1.70f,.22f),3,null,true);
                    var bc=bridge.gameObject.AddComponent<BoxCollider2D>();bc.size=new Vector2(1.70f,.22f);bc.usedByEffector=true;var eff=bridge.gameObject.AddComponent<PlatformEffector2D>();eff.useOneWay=true;eff.surfaceArc=180;
                    bridge.gameObject.AddComponent<DungeonSealReward>().Setup(run,component);
                    var cache=Draw("Rương nhánh trên", "DChest",new Vector2(branchX+.2f,stepY+.54f),new Vector2(.8f,.72f),4).gameObject.AddComponent<DungeonBonusChest>();cache.Setup(run,15+level*3,room);cache.RequiredSeal=component;run.BonusChests.Add(cache);
                    if(level>=2){float giftX=branchX+.65f,giftY=stepY+.78f;if(level>=4){float bx=branchX+1.55f,by=stepY+.92f;var extra=Draw("Bậc bí mật thứ hai", "V10Tile"+biome,new Vector2(bx,by),new Vector2(1.35f,.22f),3,null,true);var ec=extra.gameObject.AddComponent<BoxCollider2D>();ec.size=new Vector2(1.35f,.22f);ec.usedByEffector=true;var ee=extra.gameObject.AddComponent<PlatformEffector2D>();ee.useOneWay=true;ee.surfaceArc=180;extra.gameObject.AddComponent<DungeonSealReward>().Setup(run,component,false);giftX=bx;giftY=by+.65f;}var gift=Draw("Tinh thể hồi phục từ ấn","V10Gift",new Vector2(giftX,giftY),Vector2.one*.42f,8);gift.gameObject.AddComponent<DungeonRuneGift>().Setup(run,component,level%2==0); }
                }
                Draw("Khung kiến trúc cơ quan", "V12Arch"+biome,new Vector2(baseX+cell*.50f,2.55f),new Vector2(Mathf.Min(cell-.5f,4.7f),5.1f),-10);
                Draw("Chi tiết kiến trúc cơ quan", "V12Prop"+biome,new Vector2(baseX+cell*.45f,4.3f),new Vector2(.9f,1.25f),-9);
                Draw("Rune marker "+(i+1),"DIcon"+rune,new Vector2(sealX,sealY+1.95f),new Vector2(.55f,.55f),-2);
                // Physical partition opens only when the current puzzle is solved. Tall enough to prevent skipping.
                if(room.Ordered&&i<runes.Length-1)
                {
                    float gx=baseX+cell-.35f;
                    var lockView=Draw("Puzzle partition","DGate",new Vector2(gx,3.8f),new Vector2(.55f,7.6f),6);
                    lockView.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(.48f,7.6f);
                    lockView.gameObject.AddComponent<DungeonPuzzleGate>().Setup(component);
                }
            }
            room.AssignKeys();
            BuildSealBalcony(n,start,room);BuildV12RouteRelay(n,start,room);
            // Upper route rewards are placed by BuildAuthoredUpperRoute.
            float gateX=end-.85f;
            var gate=Draw("Sealed rune gate","DGate",new Vector2(gateX,3.8f),new Vector2(.85f,7.6f),6);var col=gate.gameObject.AddComponent<BoxCollider2D>();col.size=new Vector2(.72f,7.6f);room.SetGate(col,gate);
            Draw("Gate arch","V12Arch"+biome,new Vector2(gateX,3.8f),new Vector2(1.35f,7.6f),-1);
        }
        // Twenty independently authored exploration layouts. No procedural RNG in navigation.
        private static readonly float[][] UpperV11={
          new float[]{3.40f,2.50f,0.75f,6.20f,3.00f,1.52f,9.80f,3.10f,2.26f},
          new float[]{3.20f,2.70f,0.72f,6.30f,2.50f,1.48f,9.20f,3.60f,2.20f},
          new float[]{3.10f,3.00f,0.80f,6.50f,2.80f,1.60f,9.70f,4.00f,2.38f},
          new float[]{3.80f,2.10f,0.75f,6.40f,3.50f,1.55f,10.40f,3.20f,2.34f},
          new float[]{3.60f,3.10f,0.72f,7.20f,3.80f,1.48f,11.50f,3.30f,2.24f,15.40f,4.30f,3.00f},
          new float[]{4.10f,3.40f,0.83f,8.00f,2.90f,1.62f,11.50f,4.00f,2.40f,16.00f,3.80f,3.16f},
          new float[]{3.40f,3.60f,0.78f,7.50f,3.10f,1.54f,11.30f,3.70f,2.34f,15.80f,4.30f,3.13f},
          new float[]{4.30f,2.80f,0.70f,7.60f,3.50f,1.47f,11.60f,3.60f,2.27f,15.90f,4.20f,3.04f},
          new float[]{3.30f,3.40f,0.73f,7.30f,3.40f,1.52f,11.50f,3.70f,2.32f,16.00f,4.00f,3.12f},
          new float[]{3.70f,3.50f,0.78f,7.80f,3.20f,1.57f,11.50f,3.70f,2.36f,15.90f,3.90f,3.15f},
          new float[]{4.00f,3.20f,0.75f,7.80f,3.80f,1.55f,12.20f,3.60f,2.35f,16.50f,3.80f,3.15f},
          new float[]{3.20f,3.70f,0.75f,7.50f,3.50f,1.53f,11.70f,3.80f,2.32f,16.10f,4.00f,3.11f},
          new float[]{3.50f,3.30f,0.80f,7.50f,4.00f,1.60f,12.10f,3.50f,2.40f,16.20f,4.40f,3.20f,21.40f,4.00f,4.00f},
          new float[]{4.20f,3.10f,0.78f,7.80f,3.80f,1.58f,12.30f,3.60f,2.36f,16.50f,4.20f,3.15f,21.40f,4.00f,3.95f},
          new float[]{3.30f,3.70f,0.76f,7.50f,3.70f,1.54f,11.90f,3.80f,2.34f,16.40f,4.10f,3.14f,21.20f,4.30f,3.94f},
          new float[]{3.90f,3.30f,0.80f,7.90f,3.40f,1.60f,12.00f,4.00f,2.40f,16.70f,3.70f,3.20f,21.20f,4.30f,4.00f},
          new float[]{3.20f,4.00f,0.77f,7.80f,3.50f,1.56f,12.00f,3.60f,2.36f,16.30f,4.20f,3.15f,21.20f,4.40f,3.95f},
          new float[]{4.30f,3.00f,0.74f,7.80f,4.10f,1.54f,12.60f,3.60f,2.32f,16.90f,4.00f,3.10f,21.60f,4.10f,3.90f},
          new float[]{3.40f,3.60f,0.80f,7.70f,3.70f,1.60f,12.00f,4.00f,2.40f,16.70f,4.00f,3.20f,21.40f,4.10f,4.00f},
          new float[]{3.80f,3.50f,0.79f,8.00f,3.70f,1.58f,12.40f,3.80f,2.38f,16.90f,3.90f,3.18f,21.50f,4.10f,3.98f}
        };
        // Local underground positions. -1 means no tunnel; top floor remains traversable.
        private static readonly float[] TunnelV11={7.1f,8.2f,7.7f,8.6f,10.2f,11.3f,9.5f,12.0f,11.0f,9.8f,12.1f,10.7f,13.1f,15.2f,14.6f,12.8f,16.0f,13.9f,14.2f,15.5f};
        // Widen underground chambers independently, within the pre-puzzle combat area.
        private static float TunnelWidthV12(int stage,int room){return stage<2?5.0f:stage>=6?(room==0?9.0f:8.4f):room==0?7.5f:7.0f;}
        private void BuildExplorationFloor(int n,float start,float end,DungeonRoom room){
            float local=TunnelV11[level*2+n];if(local<0){Floor(start,end-start,-1,1);return;}
            float x=start+local,w=TunnelWidthV12(level,n);
            Floor(start,x-start,-1,1);Floor(x+w,end-x-w,-1,1);Floor(x,w,-2.25f,.80f);
            OneWay(x,w,-.11f);
            // The pre-double-jump hero needs an intermediate step to climb out (jump apex ≈1.23 m).
            OneWay(x+.08f,1.25f,-.77f);
            OneWay(x+w-1.32f,1.25f,-.77f);
            float shaft=x+.55f;run.LaddersV12.Add(new Vector3(shaft,-.95f,.69f));Draw("Thang hầm dưới", "RC2Vine",new Vector2(shaft,-.55f),new Vector2(.40f,1.9f),-1,null,true);
            float exitShaft=x+w-.55f;run.LaddersV12.Add(new Vector3(exitShaft,-.95f,.69f));Draw("Thang thoát hầm", "RC2Vine",new Vector2(exitShaft,-.55f),new Vector2(.40f,1.9f),-1,null,true);
            Draw("Cột hầm sâu","V12Brace"+biome,new Vector2(x+w*.5f,-.96f),new Vector2(.7f,.85f),-5);
            Draw("Trụ đỡ đường hầm", "V12Brace"+biome,new Vector2(x+w-.68f,-.75f),new Vector2(.75f,.7f),-2);
            Draw("Vòm hầm ngầm","V12Arch"+biome,new Vector2(x+w*.5f,-.65f),new Vector2(w,1.7f),-4);
            Draw("Dấu lối xuống","DIcon"+Rune.Wood,new Vector2(x+w*.5f,.38f),Vector2.one*.34f,-3);
            var c=Draw("Hầm ngầm • kho bí mật", "V11ChestRare",new Vector2(x+w*.5f,-.99f),new Vector2(.76f,.70f),4).gameObject.AddComponent<DungeonBonusChest>();c.Setup(run,15+level*4,room);run.BonusChests.Add(c);
        }
        private void BuildAuthoredUpperRoute(int n,float start,DungeonRoom room){
            float[] plan=UpperV11[level*2+n];
            float ladderX=start+plan[0]-.38f,top=plan[2]+.70f;run.LaddersV12.Add(new Vector3(ladderX,.60f,top));Draw("Thang leo W/S","RC2Vine",new Vector2(ladderX,top*.5f),new Vector2(.38f,top),-1,null,true);
            for(int i=0;i<plan.Length;i+=3){float x=start+plan[i],w=plan[i+1],y=plan[i+2];OneWay(x,w,y);
                Draw("Giá đỡ bệ", "V12Brace"+biome,new Vector2(x+w*.5f,y-.48f),new Vector2(Mathf.Min(w,.95f),.72f),-1);
                if(i>=3){float bottom=plan[i-1]+.48f,topY=y+.58f;float lx=x+.16f;if(topY>bottom+.25f){run.LaddersV12.Add(new Vector3(lx,Mathf.Max(.60f,bottom),topY));Draw("Thang nối tầng", "RC2Vine",new Vector2(lx,(Mathf.Max(.60f,bottom)+topY)*.5f),new Vector2(.32f,topY-Mathf.Max(.60f,bottom)),-1,null,true);}}
                Draw("Vòm đá đỡ tầng cao","V12Arch"+biome,new Vector2(x+w*.5f,y*.5f-.15f),new Vector2(w,Mathf.Max(.6f,y)), -5);
                Draw("Tinh thể / dây leo tầng cao","V12Prop"+biome,new Vector2(x+w*.75f,y+.45f),new Vector2(.75f,.9f),-3);
            }
            int k=plan.Length-3;float cx=start+plan[k]+plan[k+1]*.5f,cy=plan[k+2]+.55f;
            float endLadder=start+plan[k]+plan[k+1]-.26f;run.LaddersV12.Add(new Vector3(endLadder,.60f,cy+.12f));Draw("Thang trở về sảnh","RC2Vine",new Vector2(endLadder,(cy+.72f)*.5f),new Vector2(.38f,cy-.48f),-1,null,true);
            if(level>=1&&n==1)room.SetElevatedKey(new Vector2(cx-.45f,cy+.15f));
            var c=Draw("Kho tầng cao",level>=6?"V11ChestLegend":"V11ChestRare",new Vector2(cx,cy),new Vector2(.85f,.78f),4).gameObject.AddComponent<DungeonBonusChest>();c.Setup(run,20+level*4,room);run.BonusChests.Add(c);
        }
        private void BuildV12RouteRelay(int n,float start,DungeonRoom room){
            if(n!=0||room.Seals.Count==0||level==0)return;
            if(level>=2){float lx=start+TunnelV11[level*2+n]+TunnelWidthV12(level,n)*.5f;var lower=Draw("Công tắc bắt buộc hầm dưới", "DIcon"+room.Seals[0].Element,new Vector2(lx,-1.20f),Vector2.one*.48f,6,new Color(.58f,.60f,.65f));var lowRelay=lower.gameObject.AddComponent<DungeonRelay>();lowRelay.Setup(run,room.Seals[0],-1.45f);room.Seals[0].RequireRelay(lowRelay);}
            if(level==2||level==3||level==7||level==9)return;
            float[] plan=UpperV11[level*2+n];int k=plan.Length-3;float x=start+plan[k]+plan[k+1]*.5f,y=plan[k+2];
            var target=room.Seals[0];var marker=Draw("Công tắc bắt buộc tầng cao", "DIcon"+target.Element,new Vector2(x,y+.25f),Vector2.one*.56f,6,new Color(.58f,.60f,.65f));
            var relay=marker.gameObject.AddComponent<DungeonRelay>();relay.Setup(run,target,y);target.RequireRelay(relay);
        }
        private void BuildSealBalcony(int n,float start,DungeonRoom room){
            if(level<2||room.Seals.Count==0)return;var seal=room.Seals[0];float x=start+DungeonDesign.CombatWidth(level,n)-3.6f;
            // Optional two-step balcony: both parts appear after the first required seal lights.
            for(int i=0;i<2;i++){float px=x+i*1.7f,py=1.05f+i*.83f;var b=Draw("Bậc thức tỉnh từ ấn", "V10Tile"+biome,new Vector2(px,py),new Vector2(1.6f,.22f),3,null,true);var bc=b.gameObject.AddComponent<BoxCollider2D>();bc.size=new Vector2(1.6f,.22f);bc.usedByEffector=true;var eff=b.gameObject.AddComponent<PlatformEffector2D>();eff.useOneWay=true;eff.surfaceArc=180;b.gameObject.AddComponent<DungeonSealReward>().Setup(run,seal,i==0);}
            var gift=Draw("Quà ban công thức tỉnh","V10Gift",new Vector2(x+1.7f,2.48f),Vector2.one*.43f,8);gift.gameObject.AddComponent<DungeonRuneGift>().Setup(run,seal,(level+n)%2==0);
        }
        private void BuildAscensionScenery(int n,float start,float end){
            float combat=DungeonDesign.CombatWidth(level,n);string id=DungeonDesign.Biomes[level];
            // Distinct foreground/midground setpieces in each authored chamber; never add colliders to props.
            Draw("Biome landmark", "AscLandmark"+id,new Vector2(start+combat*.55f,3.8f),new Vector2(5.8f,5.2f),-10);
            Draw("Biome ceiling", "AscCeiling"+id,new Vector2(start+combat*.5f,6.4f),new Vector2(combat,1.5f),-6,null,true);
            for(int j=0;j<3;j++){float x=start+combat*(.22f+.26f*j);Draw("Layered biome decor", "AscDecor"+id,new Vector2(x,1.0f+j*.12f),new Vector2(1.55f,1.65f),-4);}
        }
        private void TutorialMark(Vector2 p,string text){var o=Obj("Hướng dẫn môi trường",p);o.AddComponent<DungeonTutorialMark>().Setup(run,text);}
        private void OneWay(float x,float width,float y){var v=Draw("Bệ một chiều – S để xuống","V10Tile"+biome,new Vector2(x+width*.5f,y),new Vector2(width,.22f),2,null,true);var col=v.gameObject.AddComponent<BoxCollider2D>();col.size=new Vector2(width,.22f);col.usedByEffector=true;var eff=v.gameObject.AddComponent<PlatformEffector2D>();eff.useOneWay=true;eff.surfaceArc=180;Draw("Viền bệ","V10Edge"+biome,new Vector2(x+width*.5f,y+.08f),new Vector2(width,.13f),3,null,true);}
        private void Floor(float x,float width,float y,float height)
        {
            Solid("Dungeon rock",new Rect(x,y,width,height),level==2?"P3Stone":"V10Tile"+biome,0);
            Draw("Surface edge",level==2?"P3Edge":"V10Edge"+biome,new Vector2(x+width*.5f,y+height-.065f),new Vector2(width,.13f),1,null,true);
        }
        private void Solid(string name,Rect r,string sprite,int order){var g=Draw(name,sprite,r.center,r.size,order,null,true);g.gameObject.AddComponent<BoxCollider2D>().size=r.size;}
        private GameObject Obj(string name,Vector2 at){var item=new GameObject(name);item.transform.SetParent(root,false);item.transform.localPosition=at;return item;}
        private SpriteRenderer Draw(string name,string sprite,Vector2 pos,Vector2 size,int order,Color? tint=null,bool tiled=false){
            string visual=EnvironmentArt(sprite);
            if(visual.StartsWith("P16Tile")&&Mathf.Abs(Mathf.FloorToInt(pos.x*3f+pos.y*5f))%3==1)visual="RC3Tile"+visual.Substring(7)+"B";
            var view=DemoArt.Paint(Obj(name,pos),visual,size,order,tint,tiled);
            if(sprite=="RC2Vine")view.gameObject.AddComponent<LivingSurface16>().Setup("RC3Vine",8,Mathf.Abs(pos.x*.7f));
            if(sprite=="DChain"||sprite.StartsWith("V11Banner"))view.gameObject.AddComponent<LivingProp16>().Setup(true);
            else if(sprite.StartsWith("P16CrystalCluster")||sprite.StartsWith("P3Crystal")||sprite.StartsWith("AscDecor")||sprite.StartsWith("V12Prop")||sprite.StartsWith("P15Prop"))view.gameObject.AddComponent<LivingProp16>().Setup(false);
            return view;
        }
        private string EnvironmentArt(string sprite)
        {
            if(sprite.StartsWith("AscDecor")||sprite.StartsWith("V12Prop"))return "P15Prop"+biome;
            if(sprite=="P3Stone")return "P16TileCrystal";if(sprite=="P3Edge")return "P16EdgeCrystal";
            if(sprite.StartsWith("V10Tile")||sprite.StartsWith("V10Edge"))return "P16"+sprite.Substring(3);
            if(sprite.StartsWith("V10Column"))return "P15"+sprite.Substring(3);
            return sprite;
        }
    }
}
