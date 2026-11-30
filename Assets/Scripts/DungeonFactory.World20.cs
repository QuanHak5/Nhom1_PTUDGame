using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonFactory {
  // Each room is authored separately. All coordinates refer to walkable surface tops.
  private sealed class Slot20 {public readonly float X,Y;public readonly bool Reverse;public Slot20(float x,float y,bool rev){X=x;Y=y;Reverse=rev;}}
  private sealed class Plan20 {public readonly float Width,PitX,PitW,GalleryX,GalleryW,GalleryY;public readonly Slot20[] Slots;public Plan20(float w,float px,float pw,float gx,float gw,float gy,Slot20[] slots){Width=w;PitX=px;PitW=pw;GalleryX=gx;GalleryW=gw;GalleryY=gy;Slots=slots;}}
  private static readonly Plan20[] Plans20={
new Plan20(34f,23f,8f,3f,7f,1.8f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(23f,-1.35f,true)}),
new Plan20(42f,4f,6f,3f,7f,2.2f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(22f,1.9f,true),new Slot20(31f,0f,false)}),
new Plan20(34f,4f,6f,3f,7f,2.1f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(23f,1.9f,true)}),
new Plan20(46f,4f,6f,3f,7f,2.0f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(20f,0f,true),new Slot20(28f,1.9f,false),new Slot20(36f,0f,true)}),
new Plan20(40f,29f,8f,3f,7f,2.2f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,1.9f,true),new Slot20(29f,-1.35f,false)}),
new Plan20(40f,4f,6f,3f,7f,2.0f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,0f,true),new Slot20(30f,2.2f,false)}),
new Plan20(50f,32f,8f,3f,7f,2.4f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,0f,true),new Slot20(21f,2.1f,false),new Slot20(32f,-1.35f,true),new Slot20(40f,0f,false)}),
new Plan20(42f,4f,6f,3f,7f,2.4f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,2.4f,false),new Slot20(31f,0f,true)}),
new Plan20(50f,4f,6f,3f,7f,2.6f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,0f,true),new Slot20(21f,2.4f,false),new Slot20(32f,0f,true),new Slot20(40f,3.4f,false)}),
new Plan20(49f,39f,8f,3f,7f,2.3f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,2.2f,false),new Slot20(30f,0f,false),new Slot20(39f,-1.35f,true)}),
new Plan20(50f,32f,8f,3f,7f,2.8f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,0f,true),new Slot20(21f,2.5f,false),new Slot20(32f,-1.35f,true),new Slot20(40f,3.4f,false)}),
new Plan20(51f,4f,6f,3f,7f,2.5f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,2.2f,false),new Slot20(30f,0f,false),new Slot20(30f,3.5f,true),new Slot20(41f,0f,false)}),
new Plan20(51f,41f,8f,3f,7f,2.7f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,0f,true),new Slot20(21f,2.3f,false),new Slot20(31f,0f,true),new Slot20(31f,3.4f,false),new Slot20(41f,-1.35f,true)}),
new Plan20(51f,41f,8f,3f,7f,2.6f,new Slot20[]{new Slot20(12f,0f,false),new Slot20(21f,2.3f,false),new Slot20(30f,0f,false),new Slot20(30f,3.5f,true),new Slot20(41f,-1.35f,false)})
};
  internal static int ElevatedCount20(int chapter){int c=0;for(int r=0;r<2;r++)foreach(var a in Plans20[(chapter-3)*2+r].Slots)if(a.Y>0)c++;return c;}
  internal static float Width20(int chapter,int room)=>Plans20[(chapter-3)*2+room].Width+(DungeonDesign.HasBoss(chapter,room)?18f:0f);
  private void BuildWorld20(Camera cam){
   Plan20 a=Plans20[(level-3)*2],b=Plans20[(level-3)*2+1];float endA=Width20(level,0),gap=level==4?5f:level==5?6.4f:level==6?5f:2.4f,startB=endA+gap,endB=startB+Width20(level,1),width=endB+3f;
   var hero=CampaignHero(width-1.3f);BuildChamber20(0,0,a);BuildChamber20(1,startB,b);
   Floor(endB,3,-1,1);CampaignWalls(width);
   if(level==5){var ferry=Draw("L06 • bè Sét", "DTileStorm",new Vector2(endA+1.04f,-.10f),new Vector2(2.25f,.22f),3,null,true);ferry.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(2.25f,.22f);var rb=ferry.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;ferry.gameObject.AddComponent<DungeonFerry>().Setup(run.Rooms[0],endA+1.04f,startB-1.04f);}
   else {var bridge=Draw("Cầu mở sau khi giải phòng",level==4||level==6?"DTileIce":"P4Bridge",new Vector2(endA+gap*.5f,-.13f),new Vector2(gap+.06f,.26f),3,null,true);bridge.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(gap+.06f,.26f);bridge.gameObject.AddComponent<DungeonCrossing>().Setup(run.Rooms[0]);}
   Draw("Vực giữa hai khu", "DHazard"+biome,new Vector2(endA+gap*.5f,-.48f),new Vector2(gap,.58f),2);
   TutorialMark(new Vector2(endA-2,1.8f),level==5?"Dọn phòng để cấp điện cho bè • chờ bè về":"Dọn phòng và hoàn thành các ấn để mở cầu");
   CampaignFinish(cam,hero,width,width-1.3f);
  }
  private bool Reaction20(int n,int i,Rune rune)=> (int)rune>=5||(n==0&&i==0&&(rune==Rune.Flame||rune==Rune.Frost||rune==Rune.Storm))||(level==3&&n==1&&i==0&&rune==Rune.Frost);
  private void Deck20(string name,float x,float w,float y){CampaignDeck(name,x,w,y);CampaignLadder(name+" • thang trái",x+.38f,0,y);CampaignLadder(name+" • thang phải",x+w-.38f,0,y);}
  private void BuildChamber20(int n,float start,Plan20 plan){
   bool boss=DungeonDesign.HasBoss(level,n);float end=start+plan.Width+(boss?18f:0),gx=start+plan.GalleryX,px=start+plan.PitX;
   var room=CrystalRoom(n,start,end,end-.85f,new Vector2(start+10.9f,.52f),!(level==9&&n==0));
   Floor(start,plan.PitX,-1,1);Floor(px+plan.PitW,end-px-plan.PitW,-1,1);Floor(px,plan.PitW,-2.15f,.8f);
   CampaignDeck("Sàn hầm một chiều",px,plan.PitW,0);CampaignLadder("Thang hầm trái",px+.4f,-1.35f,0);CampaignLadder("Thang hầm phải",px+plan.PitW-.4f,-1.35f,0);
   Draw("Vòm hầm "+biome,"V12Arch"+biome,new Vector2(px+plan.PitW*.5f,-.66f),new Vector2(plan.PitW,1.35f),-6);
   Deck20("Kho trên cao",gx,plan.GalleryW,plan.GalleryY);room.SetElevatedKey(new Vector2(gx+plan.GalleryW*.58f,plan.GalleryY+.62f));
   foreach(var slot in plan.Slots)if(slot.Y>0)Deck20("Hành lang cơ quan",start+slot.X,8f,slot.Y);
   // Distinct landmark and environmental motion per biome, entirely decorative.
   Draw("Landmark v0.20 • "+biome,"P20Landmark"+biome,new Vector2(start+7f,3.5f),new Vector2(7.2f,6.4f),-10);
   for(int j=0;j<plan.Slots.Length;j++){float x=start+plan.Slots[j].X+3.9f,y=plan.Slots[j].Y;Draw("Vòm khu cơ quan","V12Arch"+biome,new Vector2(x,y+2.45f),new Vector2(5.8f,4.9f),-11);Draw("Đuốc động","DTorch",new Vector2(x+2.6f,y+2.0f),new Vector2(.4f,.8f),-3).gameObject.AddComponent<DungeonTorch>();Draw("Ánh đuốc","V09Light",new Vector2(x+2.6f,y+2.15f),Vector2.one*2.6f,-2,new Color(1,.57f,.3f,.18f)).gameObject.AddComponent<DungeonGlow>().Setup(.18f);Draw("Chi tiết vật liệu","P15Prop"+biome,new Vector2(x-2.1f,y+.5f),new Vector2(1.5f,1f),-4);}
   if(level==4||level==5){var h=Draw("Bẫy có báo trước","DHazard"+biome,new Vector2(start+11.6f,.12f),new Vector2(.82f,.15f),4);h.gameObject.AddComponent<DungeonTrap>().Setup(run,n*.9f);}
   if(level==3){var flame=Draw("Miệng phun lửa Ngục Lửa","DHazard"+biome,new Vector2(start+11.6f,.12f),new Vector2(.82f,.13f),4);var halo=Draw("Ánh cảnh báo phun lửa","V09Light",new Vector2(start+11.6f,.65f),new Vector2(2.2f,2.2f),3);flame.gameObject.AddComponent<Level04FlameJet>().Setup(run,n*.65f,halo);TutorialMark(new Vector2(start+8.5f,1.6f),"Quan sát đèn đỏ → lửa phun → tắt; chờ tắt rồi đi qua");}
   if(level==4){run.IceLanes20.Add(new Vector2(start+1.5f,start+11.2f));Draw("Mặt băng trơn","DTileIce",new Vector2(start+6.35f,.035f),new Vector2(9.7f,.09f),3,null,true);TutorialMark(new Vector2(start+2,1.6f),"Sàn trơn • thả phím sớm • Box Băng làm nguội bẫy");}
   if(level==6){run.WaterLanes20.Add(new Vector2(px,px+plan.PitW));Draw("Dòng nước hầm","P16FallWater0",new Vector2(px+plan.PitW*.5f,-.65f),new Vector2(plan.PitW,1.25f),-8).gameObject.AddComponent<LivingSurface16>().Setup("P16FallWater",12,n*4);}
   CrystalSupply(new Vector2(start+1.15f,.55f));CrystalSupply(new Vector2(gx+1.0f,plan.GalleryY+.55f));
   if(boss)BuildBoss20(room,start+plan.Width,end);
   var foes=DungeonDesign.Enemies(level,n);int ordinary=0;foreach(var f in foes)if(f!=Foe.Guardian)ordinary++;int k=0;
   foreach(var f in foes){if(f==Foe.Guardian){var v=Draw("Boss • "+DungeonDesign.BossTitle(level,n),DungeonDesign.BossArt(level,n)+"0",new Vector2(end-5.2f,.84f),new Vector2(1.65f,1.75f),7);var ai=v.gameObject.AddComponent<DungeonEnemy>();ai.Setup(room,f,v.transform.position,start+plan.Width+2,end-2);room.Enemies.Add(ai);continue;}
    float x=start+2.4f+k++*7.4f/Mathf.Max(1,ordinary-1),y=f==Foe.Bat?1.9f:.46f,left=start+1.8f,right=start+10.6f;
    if((f==Foe.Archer||f==Foe.Mage)&&k%2==0){x=gx+plan.GalleryW*.5f;y=plan.GalleryY+.46f;left=gx+.4f;right=gx+plan.GalleryW-.4f;}
    CrystalEnemy(room,f,x,y,left,right);
   }
   int extraMelee=level>=7?3:level>=3?2:1;
   for(int j=0;j<extraMelee;j++){float ex=gx+1.15f+j*(plan.GalleryW-2.3f)/Mathf.Max(1,extraMelee-1);CrystalEnemy(room,level>=6&&j==extraMelee-1?Foe.Shield:Foe.Skeleton,ex,plan.GalleryY+.46f,gx+.55f,gx+plan.GalleryW-.55f);}
   var runes=n==0?DungeonDesign.First[level]:DungeonDesign.Second[level];
   for(int i=0;i<runes.Length;i++){
    var slot=plan.Slots[i];float x=start+slot.X,y=slot.Y;Rune rune=runes[i];bool reaction=Reaction20(n,i,rune);bool rev=slot.Reverse&&!reaction;
    var from=new Vector2(x+(rev?5.9f:1.35f),y);var to=new Vector2(x+(rev?1.35f:5.9f),y);
    var seal=CrystalBox(room,"L"+(level+1).ToString("00")+"-B"+(i+1+(n==1?DungeonDesign.First[level].Length:0)).ToString("00"),rune,from,to);seal.Elevated=y>0;
    var crate=seal.PuzzleCrate;Vector2 p=from+Vector2.up*.7f;
    if(n==1&&(i==0||(level>=7&&i==2))){var cage=Draw("Lồng chìa vàng","DCage",p,new Vector2(1.38f,1.5f),6,new Color(1,.8f,.44f));var c=cage.gameObject.AddComponent<DungeonCage>();c.Setup(room,crate);run.Cages.Add(c);if(i>0)room.LinkKey(c.KeyId,room.Seals[i-1]);}
    DungeonMirror optical=null;
    if(i==0&&(n==0||level>=7&&n==1))optical=Mirror20(crate,gx,plan.GalleryY,p,n);
    if(i==1)Receiver20(room,seal,x,y,p,Weapon.Bow);
    Weapon? extra=DungeonDesign.ExtraWeapon(level,n,i);if(extra.HasValue)Receiver20(room,seal,x,y,p,extra.Value);
    if(reaction){var v=Draw("Phản ứng "+rune,"V07Barrier"+(rune==Rune.Flame&&level>=7?"Melt":rune.ToString()),new Vector2(x+3.65f,y+.66f),new Vector2(.55f,1.32f),5);v.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(.42f,1.32f);var r=v.gameObject.AddComponent<DungeonElementBarrier>();r.Setup(run,crate,rune==Rune.Flame&&level>=7);seal.Reaction=r;}
    if(i>0&&(DungeonDesign.SealUnlock(level,n,i)||DungeonDesign.SealCharge(level,n,i,rune))){var link=Draw("Liên kết ấn trước","V10Link",p+Vector2.up,Vector2.one*.45f,8);link.gameObject.AddComponent<DungeonSealLink>().Setup(run,room.Seals[i-1],crate,DungeonDesign.SealUnlock(level,n,i),DungeonDesign.SealCharge(level,n,i,rune));}
    if(level==3&&rune==Rune.Frost){crate.RequireStation20();BuildCrystalChargeStation("Trạm làm nguội miễn phí",from+new Vector2(-.65f,.65f),crate);}
    if(i==0&&n==0){
     var upperRelay=CrystalRelay(seal,"R1 • cần gạt kho cao",new Vector2(gx+plan.GalleryW-(level<5?1.7f:.95f),plan.GalleryY));
     if(level==3&&optical){
      var sensor=Draw("Cảm biến hộp Lửa","DReceiver",new Vector2(x+4.75f,y+.48f),Vector2.one*.55f,5);
      var circuit=Obj("Chuỗi Lửa • tia • cần gạt",Vector2.zero).AddComponent<Level04CircuitPrerequisite>();
      circuit.Setup(run,optical,crate,sensor);upperRelay.RequireLevel04Circuit(circuit);
      TutorialMark(new Vector2(x+4.8f,1.85f),"1 Tia A→B→C • 2 Nạp Lửa qua cảm biến • 3 Bật cần gạt kho");
     }
     CrystalRelay(seal,"R2 • cần gạt cuối hầm",new Vector2(px+plan.PitW-(level<5?1.8f:.95f),-1.35f));
     if(level>=6){Slot20 high=null,other=null;foreach(var site in plan.Slots)if(site.Y>0){if(high==null||site.Y>high.Y){other=high;high=site;}else if(other==null||site.Y>other.Y)other=site;}if(high!=null)CrystalRelay(seal,"R3 • cần gạt tầng sâu",new Vector2(start+high.X+7.0f,high.Y));if(level>=8&&other!=null)CrystalRelay(seal,"R4 • cần gạt hành lang xa",new Vector2(start+other.X+.95f,other.Y));}
    }
    TutorialMark(new Vector2(x+.65f,y+1.85f),(i+1)+" • "+DungeonDesign.RuneName(rune)+(reaction?" • phản ứng trước":""));
   }
   CrystalBonus(room,room.Seals[0],new Vector2(gx+plan.GalleryW-.85f,plan.GalleryY+.52f),20+level*4);
   if(level==3&&n==0){
    CampaignDeck("Lối thưởng trên cao",start+18.7f,3.7f,2.25f);
    CampaignLadder("Thang nhánh thưởng",start+19.1f,0,2.25f);
    CrystalBonus(room,room.Seals[0],new Vector2(start+21f,2.77f),48);
    TutorialMark(new Vector2(start+19.3f,1.65f),"Nhánh phụ ↑ mở rương sau khi hoàn thành ấn Lửa");
   }
   CrystalBonus(room,room.Seals[room.Seals.Count-1],new Vector2(px+plan.PitW-.8f,-.83f),25+level*4);
   if(n==0&&level==9)TutorialMark(new Vector2(start+5,1.8f),"Ba tuyến • sàn chính, tầng cao, hầm • giải theo thứ tự tùy chọn, giữ liên kết ấn");
  }
  private DungeonMirror Mirror20(DungeonRuneBox box,float x,float y,Vector2 p,int roomIndex){
   int count=level>=9?6:level>=7?5:level>=5?4:3;int steps=level>=7?8:4;
   float left=x+1.15f,span=4.25f;var nodes=new SpriteRenderer[count];
   for(int j=0;j<count;j++){float xx=left+span*j/(count-1),yy=y+.90f+(j%2==0?.0f:.52f);nodes[j]=Draw("Gương "+(char)('A'+j),"DMirror",new Vector2(xx,yy),Vector2.one*.46f,7);}
   Vector2 src=new Vector2(left,y+2.35f),end=new Vector2(left+span,y+2.35f);
   var rec=Draw("Bia nhận sáng","DReceiver",end,Vector2.one*.52f,7,new Color(.48f,.74f,.92f));
   Draw("Nguồn sáng","DReceiver",src,Vector2.one*.48f,7,Color.yellow);
   var rays=new SpriteRenderer[count+1];for(int j=0;j<rays.Length;j++)rays[j]=Draw("Tia gương","Solid",src,Vector2.one,6,new Color(1,.83f,.4f,.8f));
   var ward=Draw("Khóa gương","DCage",p,new Vector2(1.38f,1.5f),6,new Color(.45f,.82f,1,.74f));
   TutorialMark(new Vector2(x+3.25f,y+2.9f),"Click gương • dẫn tia tới đích • tránh lõi đỏ");
   var m=Obj("Mạch gương",Vector2.zero).AddComponent<DungeonMirror>();m.SetupChain(run,box,nodes,rec,rays,src,ward,steps,level*17+roomIndex*7);run.Mirrors.Add(m);
   if(level==3)foreach(var node in nodes)Draw("Ánh gương Ngục Lửa","V09Light",node.transform.position,Vector2.one*1.1f,5).gameObject.AddComponent<LevelPuzzleGlow>().Setup(null,m,new Color(1f,.52f,.18f));
   return m;
  }
  private void Receiver20(DungeonRoom room,DungeonSeal seal,float x,float y,Vector2 p,Weapon w){Vector2 supply=new Vector2(x+.6f,y+.55f);if(w==Weapon.Bow)CrystalSupply(supply);else{Draw("Giá miễn phí "+w,"DShop"+DungeonWeapons.Arts[(int)w],supply,Vector2.one*.64f,5);run.WeaponSupplies.Add((supply,w));}var target=Draw("Bia "+w,w==Weapon.Bow?"V08Target":"DShop"+DungeonWeapons.Arts[(int)w],new Vector2(x+2.8f,y+(w==Weapon.Bow||w==Weapon.Staff?1.35f:.82f)),Vector2.one*.65f,7);var ward=Draw("Khóa vũ khí","DCage",p,new Vector2(1.38f,1.5f),6,new Color(.4f,1,.6f,.82f));var receiver=target.gameObject.AddComponent<DungeonArrowReceiver>();receiver.Setup(run,room,seal.PuzzleCrate,ward,w);run.ArrowTargets.Add(receiver);seal.ArrowTarget=receiver;}
  private void BuildBoss20(DungeonRoom room,float arena,float end){var g=Draw("Cổng đấu trường","DGate",new Vector2(arena,3.8f),new Vector2(.65f,7.6f),6);g.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(.56f,7.6f);g.gameObject.AddComponent<DungeonArenaGate>().Setup(room);Draw("Đền boss","P20Landmark"+biome,new Vector2(end-7,3.4f),new Vector2(11,6.8f),-9);var ob=SceneFactory.CreateActor(SceneFactory.BoxPrefab,root);Vector2 at=new Vector2(arena+2.5f,.48f);ob.transform.position=at;ob.GetComponent<Rigidbody2D>().position=at;Rune rune=DungeonDesign.BossRune(level,room.Index);var box=ob.AddComponent<DungeonRuneBox>();box.Setup(run,rune,at);box.BossBox=true;box.PrechargeBoss();run.Crates.Add(box);var a=Draw("Ấn phá giáp I","DSeal"+rune,new Vector2(arena+5,0),new Vector2(1.35f,.3f),3);var b=Draw("Ấn phá giáp II","DSeal"+rune,new Vector2(arena+10,0),new Vector2(1.35f,.3f),3);Draw("I","V07PlateI",new Vector2(arena+5,1.08f),Vector2.one*.36f,-2);Draw("II","V07PlateII",new Vector2(arena+10,1.08f),Vector2.one*.36f,-2);room.BossPuzzle=Obj("Boss puzzle",Vector2.zero).AddComponent<DungeonBossPuzzle>();room.BossPuzzle.Setup(run,box,a,b);}
 }
}
