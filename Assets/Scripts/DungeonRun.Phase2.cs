using UnityEngine;
using System.Collections.Generic;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  // Per-hit animation clock: active frame aligns to each real strike event (.30/.48/.66 or .50).
  public static float AttackCycleAt(float p,bool multi){
   p=Mathf.Clamp01(p);if(!multi)return p;
   float start=p<.39f?0:p<.57f?.39f:.57f;
   float peak=p<.39f?.30f:p<.57f?.48f:.66f;
   float end=p<.39f?.39f:p<.57f?.57f:1f;
   return p<=peak?.5f*Mathf.InverseLerp(start,peak,p):.5f+.5f*Mathf.InverseLerp(peak,end,p);
  }
  public float Phase2AttackCycle=>AttackCycleAt(AttackProgress,MultiStrike);
  public int Phase2AttackFrame=>Mathf.Clamp(Mathf.FloorToInt(Phase2AttackCycle*8),0,7);
  public string Phase2AttackKey(int frame)=>DungeonWeapons.Arts[(int)Equipped]+(specialStrike?"Special":chargedStrike>.35f?"Charged":"Attack")+Mathf.Clamp(frame,0,7);
  private Vector2 Phase2ResolveLegacyAim(Vector2 aim){
   if(!LegacyControls||!DungeonWeapons.Ranged(Equipped))return aim;
   var room=CurrentRoom();if(!room)return aim;float best=DungeonWeapons.Range[(int)Equipped];Vector2 p=Hero.transform.position;
   foreach(var foe in room.Enemies){if(!foe||!foe.Alive)continue;Vector2 d=(Vector2)foe.transform.position-p;if(d.x*Hero.Facing>0&&d.magnitude<best&&ClearAttackLine(p,foe.transform.position)){best=d.magnitude;aim=d.normalized;}}
   return aim;
  }
  private void Phase2GroundSlam(Vector2 at,float range,int damage){
   var room=CurrentRoom();if(!room)return;
   float left=ClipCombatRange(at,Vector2.left,range),right=ClipCombatRange(at,Vector2.right,range);
   foreach(var enemy in room.Enemies){if(!enemy||!enemy.Alive)continue;Vector2 d=(Vector2)enemy.transform.position-at;
    if(d.x< -left||d.x>right||Mathf.Abs(d.y)>.85f||!ClearAttackLine(at,enemy.transform.position))continue;
    int before=enemy.HP;enemy.Hit(damage,strikeElement==2,true);if(enemy.HP>=before)continue;
    enemy.CombatKnockback(at,4f);ElementAfterHit(enemy,strikeElement,damage,room,true,-1,true);ElementAreaAfterHit(room,enemy.transform.position,strikeElement,ElementRank(strikeElement),true,false);ImpactBurst(enemy.transform.position,CombatColor(strikeElement),true,CombatImpact(strikeElement));
   }
   string art=strikeElement==1?"P2SpellFlame_":strikeElement==2?"P2SpellFrost_":strikeElement==3?"P2SpellStorm_":"P16CFXAxeArcane2_";
   if(!v12Frames.TryGetValue(art,out var frames)){frames=new Sprite[8];for(int j=0;j<8;j++)frames[j]=DemoArt.GetSprite(art+j);v12Frames[art]=frames;}
   foreach(float side in new[]{-1f,1f}){float width=side<0?left:right;if(width<.05f)continue;var fx=FxPool.Spawn(art+"0",at+new Vector2(side*width*.5f,-.35f),new Vector2(width,1.4f),11,Color.white,.40f,Vector2.zero,0,side<0);if(fx)fx.Animate(frames);}
  }
  private int elementRanks;
  public int ElementRank(int e){if(e<1||e>3||!Has((Talent)(e+1)))return 0;return 1+Mathf.Clamp((elementRanks>>((e-1)*2))&3,0,3);}
  private static readonly string[,] ElementDescriptions={
   {"Thiêu đốt", "Cháy lâu hơn", "Tụ lực nổ lan", "Tuyệt kỹ vùng hỏa"},
   {"Làm chậm", "Chậm lâu hơn", "Ba dấu: đóng băng", "Tuyệt kỹ vùng băng"},
   {"Lan một mục tiêu", "Tăng tầm lan", "Lan hai mục tiêu", "Tia kết thúc mạnh"}};
  private void Phase2ElementShop(float x,float y){
   string[] names={"LỬA","BĂNG","SÉT"};string[] arts={"DIconFlame","DIconFrost","DIconStorm"};
   for(int e=1;e<=3;e++){
    float by=y+112+(e-1)*116;int rank=ElementRank(e);Panel(new Rect(x+25,by,930,108));DrawIcon(arts[e-1],new Rect(x+32,by+11,46,46));Label(x+83,by+8,100,28,names[e-1],sub);
    for(int k=1;k<=4;k++){float bx=x+184+(k-1)*191;bool owned=k<=rank;Label(bx,by+8,185,24,"CẤP "+k+(owned?" • ĐÃ MỞ":""),small);Label(bx,by+31,185,30,ElementDescriptions[e-1,k-1],small);
     int cost=35+25*k;bool can=rank>0&&k==rank+1;
     if(PriceButton(bx,by+65,181,30,owned?"ĐÃ MỞ":k==1?"MIỄN PHÍ ẢI "+(e+3):can?"NÂNG CẤP":"CHƯA MỞ",cost,can,can)){
      BeginShopConfirm(5,e-1);
     }
    }
   }
   Label(x+25,y+474,720,65,noticeTime>0?message:"Cấp 1 mở miễn phí. Cấp 2–4 tùy chọn; không ảnh hưởng điều kiện giải Box. Lưu khi qua ải.",body);
   if(Btn(x+760,y+484,190,48,"ĐÓNG / "+DungeonKeys.Text(10)))SetOverlay(false,false);
  }
  // A bounded timed zone uses an existing pooled VFX, with an explicit cap and no puzzle locks.
  private struct ElementZone {public DungeonRoom room;public Vector2 position;public int element,rank;public float ttl,next,radius;}
  private readonly List<ElementZone> elementZones=new();
  private void CreateElementZone(DungeonRoom room,Vector2 p,int e,int rank){
   if(!room||rank<4||(e!=1&&e!=2))return;
   foreach(var z in elementZones)if(z.element==e&&z.room==room&&Vector2.Distance(z.position,p)<1.25f)return;
   if(elementZones.Count>=8)return;
   float radius=e==1?1.45f:1.65f;
   elementZones.Add(new ElementZone{room=room,position=p,element=e,rank=rank,ttl=1.7f,next=0,radius=radius});
   string prefix=e==1?"P2SpellFlame_":"P2SpellFrost_";var fx=FxPool.Spawn(prefix+"4",p,new Vector2(radius*2,1.25f),8,new Color(1,1,1,.72f),1.7f,Vector2.zero);
   if(fx){if(!v12Frames.TryGetValue(prefix,out var frames)){frames=new Sprite[8];for(int j=0;j<8;j++)frames[j]=DemoArt.GetSprite(prefix+j);v12Frames[prefix]=frames;}fx.Animate(frames);}
  }
  private void TickElementZones(float dt){
   for(int i=elementZones.Count-1;i>=0;i--){var z=elementZones[i];z.ttl-=dt;z.next-=dt;if(z.ttl<=0||!z.room){elementZones.RemoveAt(i);continue;}
    if(z.next<=0){z.next=.55f;foreach(var enemy in z.room.Enemies)if(enemy&&enemy.Alive&&enemy.ElementVulnerable&&Vector2.Distance(z.position,enemy.transform.position)<=z.radius&&ClearAttackLine(z.position,enemy.transform.position)){
      if(z.element==1)enemy.Hit(1);else enemy.ApplyElement(2,z.rank);
    }}elementZones[i]=z;
   }
  }
  public void ElementAreaAfterHit(DungeonRoom room,Vector2 p,int e,int rank,bool power,bool heavy){
   if(!room||!power&&!heavy)return;
   if(e==1&&rank>=3){int count=0;foreach(var target in room.Enemies)if(target&&target.Alive&&target.ElementVulnerable&&Vector2.Distance(p,target.transform.position)<=1.10f&&ClearAttackLine(p,target.transform.position)){target.ApplyElement(1,rank);if(Vector2.Distance(p,target.transform.position)>.10f)target.FlameSplash();if(++count>=3)break;}}
   if(power)CreateElementZone(room,p,e,rank);
  }
 }
}
