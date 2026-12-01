using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private int strikeElement;
  public int WeaponElement=>Attacking?strikeElement:SelectedElement;
  private readonly Stack<DungeonHeroBolt> boltPool=new();
  private int boltCreated;
  public int BoltCreated=>boltCreated;
  private static string ElementKey(int e)=>e==1?"Flame":e==2?"Frost":e==3?"Storm":"Arcane";
  public static Color CombatColor(int e)=>e==1?new Color32(255,120,42,255):e==2?new Color32(95,220,255,255):e==3?new Color32(190,135,255,255):new Color32(115,205,255,255);
  public static string CombatImpact(int e)=>e==1?"DV06FireHit":e==2?"DV06FrostHit":e==3?"DV06ThunderHit":"DV06ArcaneHit";
  private DungeonHeroBolt LaunchBolt(DungeonRoom room,Vector2 at,Vector2 direction,string shape,int e,int dmg,float speed,float range,bool piercing,bool power,float splash,Weapon? source,bool special=false,bool heavy=false){
   if(!room)return null; if(direction.sqrMagnitude<.001f)direction=Vector2.right*Hero.Facing;direction.Normalize();
   DungeonHeroBolt bolt=null;while(boltPool.Count>0&&!bolt)bolt=boltPool.Pop();
   string art="P16CF"+shape+ElementKey(e)+"0";
   if(!bolt){if(boltCreated>=64)return null;var go=new GameObject("Pooled hero projectile");go.transform.SetParent(transform,false);DemoArt.Paint(go,art,Vector2.one,10);bolt=go.AddComponent<DungeonHeroBolt>();boltCreated++;}
   var v=bolt.GetComponent<SpriteRenderer>();v.sprite=DemoArt.GetSprite(art);v.color=Color.white;v.size=shape=="Arrow"?new Vector2(1.05f,.40f):shape=="Wave"?new Vector2(.95f,power?2.05f:1.35f):Vector2.one*(power?.95f:.68f);
   bolt.transform.position=at;bolt.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
   bolt.Setup(this,room,direction,speed,range,dmg,piercing,e==2,CombatColor(e),power,splash,CombatImpact(e),source);
   bolt.ConfigureAscension(e,"P16CF"+shape+ElementKey(e),shape=="Wave"?(power?.84f:.60f):shape=="Orb"?.48f:.38f,ElementRank(e),special,heavy);bolt.gameObject.SetActive(true);return bolt;
  }
  public void ReturnBolt(DungeonHeroBolt bolt){if(!bolt||!bolt.gameObject.activeSelf)return;bolt.gameObject.SetActive(false);boltPool.Push(bolt);}
  private void SwordWave(DungeonRoom room,Vector2 origin,int damage,bool power,bool heavy){Vector2 aim=strikeAim;LaunchBolt(room,origin,aim,"Wave",strikeElement,damage,power?10.8f:9f,(power?5.2f:heavy?3.9f:2.25f)+(Rank((int)Weapon.Sword)>=3?.6f:0),power||heavy,power||heavy,0,null,power,heavy);}
  private bool hitStopActive;
  private void CombatHitStop(){if(hitStopActive||!Active||Time.timeScale<.99f)return;StartCoroutine(HitStopRoutine());}
  private System.Collections.IEnumerator HitStopRoutine(){hitStopActive=true;Time.timeScale=.12f;yield return new WaitForSecondsRealtime(.045f);if(Active&&Mathf.Abs(Time.timeScale-.12f)<.001f)Time.timeScale=1;hitStopActive=false;}
  public void ElementAfterHit(DungeonEnemy enemy,int e,int damage,DungeonRoom room,bool chain,int rank=-1,bool power=false){
   if(!enemy||e==0)return;if(rank<0)rank=ElementRank(e);if(rank<=0)return;
   if(enemy.Alive&&enemy.ElementVulnerable)enemy.ApplyElement(e,rank);
   if(e!=3||!chain||!room||enemy.Alive&&!enemy.ElementVulnerable)return;
   var visited=new HashSet<DungeonEnemy>{enemy};Vector2 p=enemy.transform.position;int hops=rank>=3?2:1;
   for(int i=0;i<hops;i++){
    DungeonEnemy closest=null;float best=rank>=2?2.65f:1.85f;
    foreach(var other in room.Enemies){if(!other||visited.Contains(other)||!other.Alive||!other.ElementVulnerable)continue;float d=Vector2.Distance(p,other.transform.position);if(d<best&&ClearAttackLine(p,other.transform.position)){best=d;closest=other;}}
    if(!closest)break;visited.Add(closest);Vector2 q=closest.transform.position;closest.Hit(Mathf.Max(1,damage/3)+(rank>=4&&power&&i==hops-1?1:0));closest.ApplyElement(3,rank);var arc=FxPool.Spawn("P2ChainStorm0",(p+q)*.5f,new Vector2(best,.35f),12,Color.white,.16f,Vector2.zero,Mathf.Atan2(q.y-p.y,q.x-p.x)*Mathf.Rad2Deg);
    if(arc){if(!v12Frames.TryGetValue("P2ChainStorm",out var arcFrames)){arcFrames=new Sprite[4];for(int f=0;f<4;f++)arcFrames[f]=DemoArt.GetSprite("P2ChainStorm"+f);v12Frames["P2ChainStorm"]=arcFrames;}arc.Animate(arcFrames);}p=q;
   }
  }
 }
}
