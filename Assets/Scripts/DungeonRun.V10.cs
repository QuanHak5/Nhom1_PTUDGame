using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private Color BossTint()=>Level==4?DungeonDesign.RuneColor(Rune.Flame):Level==6?DungeonDesign.RuneColor(Rune.Frost):Level==7?DungeonDesign.RuneColor(Rune.Shadow):Level==8?DungeonDesign.RuneColor(Rune.Storm):DungeonDesign.RuneColor(Rune.Light);
  private void Fan(Vector2 p,Vector2 aim,DungeonRoom room,int count,float spacing,int damage=1){for(int k=0;k<count;k++)Fire(p,Quaternion.Euler(0,0,(k-(count-1)*.5f)*spacing)*aim,damage,room);}
  public void ElementalBossAttack(Vector2 p,Vector2 aim,DungeonRoom room,int pattern,bool enraged){
   Color c=BossTint();Pulse("DV06Ring",p,c,Vector2.one*.8f,Vector2.one*2.8f,.35f);Burst(p,c,12);
   if(Level==4){if(pattern==1){BossShockwave(p,room);return;}Fan(p,aim,room,pattern==0?(enraged?7:5):3,pattern==0?15:23);DirectionalEffect("V10Flame",p+aim*.8f,new Vector2(2.5f,1.6f),c,aim,.36f);return;}
   if(Level==6){if(pattern==1){Fan(p,Vector2.right,room,3,20);Fan(p,Vector2.left,room,3,20);}else Fan(p,aim,room,pattern==0?3:5,pattern==0?12:25);Pulse("V10Frost",p,c,Vector2.one,Vector2.one*3.3f,.48f);return;}
   if(Level==7){if(pattern==1){Fan(p,aim,room,4,24);Fire(p,Quaternion.Euler(0,0,75)*aim,1,room);Fire(p,Quaternion.Euler(0,0,-75)*aim,1,room);}else{Fire(p,aim,pattern==2?2:1,room);Fan(p,aim,room,2,45);}return;}
   if(Level==8){Fan(p,aim,room,pattern==0?7:pattern==1?3:5,pattern==1?8:17);DirectionalEffect("V10Storm",p+aim*.85f,new Vector2(3.4f,1.7f),c,aim,.36f);return;}
   if(pattern==1){BossShockwave(p,room);return;}Fan(p,aim,room,enraged?9:5,pattern==0?16:23);if(pattern==2)Pulse("V10Frost",p,c,Vector2.one,Vector2.one*3.4f,.45f);
  }
 }
}
