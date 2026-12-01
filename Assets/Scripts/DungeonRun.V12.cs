using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private readonly List<PickupV12> pickups=new();
  public readonly List<Vector3> LaddersV12=new(); // x, bottom, top
  public bool LadderAtV12(Vector2 pos,out Vector3 ladder,bool up=false,bool down=false){ladder=Vector3.zero;bool found=false;float best=float.MaxValue;foreach(var l in LaddersV12){if(Mathf.Abs(l.x-pos.x)>=.48f||pos.y<l.y-.12f||pos.y>l.z+.18f)continue;float cost=Mathf.Abs(l.x-pos.x)+(up&&pos.y>=l.z-.04f||down&&pos.y<=l.y+.04f?2f:0f);if(cost<best){best=cost;ladder=l;found=true;}}return found;}
  public void RegisterPickup(PickupV12 item){if(!pickups.Contains(item))pickups.Add(item);}
  public void UnregisterPickup(PickupV12 item){pickups.Remove(item);}
  private PickupV12 SelectedPickup(){
   if(!Active||!Hero||Carrying||Hero.HeldBox||Attacking||Casting||Hero.Dashing||HurtPose>0||Charging)return null;
   PickupV12 best=null;float score=float.PositiveInfinity;Vector2 hero=Hero.transform.position;
   Vector2 mouse=Camera.main?(Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition):hero;
   foreach(var item in pickups){if(!item||!item.Available)continue;if(item.GetComponent<DungeonWeaponDrop>()&&!SafeToPickWeapon(CurrentRoom()))continue;Vector2 pos=item.transform.position;float distance=Vector2.Distance(hero,pos);
    if(distance>1.8f||!ClearAttackLine(hero,pos))continue;
    float d=Vector2.Distance(mouse,pos);float rank=distance+(d<.85f?d-3f:0f);
    // For equal scores keep the first eligible pickup in registration order.
    // No Unity instance/entity identifier API is needed for this tie-break.
    if(rank<score-.0001f){score=rank;best=item;}
   }return best;
  }
  private bool TryPickupV12(){var item=SelectedPickup();if(!item)return false;CancelCharge();attackQueued=false;item.Collect();return true;}
  private void DrawPickupV12(float scale,float w,float h){
   var item=SelectedPickup();if(!item||!Camera.main)return;Vector3 pos=Camera.main.WorldToScreenPoint(item.transform.position+Vector3.up*(.65f+.07f*Mathf.Sin(Time.time*5)));
   if(pos.z<0)return;float x=pos.x/scale,y=(Screen.height-pos.y)/scale;if(x<0||x>w||y<0||y>h)return;
   DrawIcon("V12PickupMarker",new Rect(x-12,y-12,24,22));float left=Mathf.Clamp(x-140,4,w-284);Panel(new Rect(left,y-45,280,30));Label(left+4,y-44,272,28,item.Prompt,center);
  }
  private readonly Dictionary<string,Sprite[]> v12Frames=new();
  private void WeaponFxV12(int weapon,int mode,Vector2 position,Vector2 aim,Vector2 size,float duration){
   string prefix="P16CFX"+DungeonWeapons.Arts[weapon]+ElementKey(strikeElement)+mode+"_";
   if(!v12Frames.TryGetValue(prefix,out var frames)){frames=new Sprite[8];for(int i=0;i<8;i++)frames[i]=DemoArt.GetSprite(prefix+i);v12Frames[prefix]=frames;}
   bool ranged=DungeonWeapons.Ranged((Weapon)weapon);float width=ranged?ClipCombatRange(position,aim,size.x):size.x;
   // For melee, geometry is measured from the origin; spear range has already been wall-clipped.
   if(weapon!=(int)Weapon.Spear&&!ranged)width=ClipCombatRange(position,aim,width);
   if(width<=.05f)return;size.x=width;position+=aim*width*.5f;
   var fx=FxPool.Spawn(prefix+"0",position,size,11,new Color(1,1,1,PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.65f:1f),duration,Vector2.zero,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(fx)fx.Animate(frames);
  }
  private void SpellFxV12(int chosen,Vector2 position,Vector2 aim){string prefix="P2Spell"+(chosen==1?"Flame":chosen==2?"Frost":"Storm")+"_";if(!v12Frames.TryGetValue(prefix,out var frames)){frames=new Sprite[8];for(int j=0;j<8;j++)frames[j]=DemoArt.GetSprite(prefix+j);v12Frames[prefix]=frames;}Vector2 size=chosen==2?new Vector2(5.8f,2.4f):new Vector2(2.9f,1.7f);if(chosen!=2){Vector2 origin=(Vector2)Hero.transform.position;size.x=ClipCombatRange(origin,aim,size.x);if(size.x<.05f)return;position=origin+aim*size.x*.5f;}var fx=FxPool.Spawn(prefix+"0",position,size,12,new Color(1,1,1,PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.65f:1f),.48f,Vector2.zero,chosen==2?0:Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(fx)fx.Animate(frames);}
  private readonly float[] weaponRemaining=new float[6],weaponDuration=new float[6],spellRemaining=new float[3],spellDuration=new float[3];
  private float specialCooldown=>weaponRemaining[(int)Equipped];
  private float castCooldown=>element>0?spellRemaining[element-1]:0;
  private void TickCooldownV12(float dt){bool ready=false;for(int i=0;i<6;i++){float prev=weaponRemaining[i];weaponRemaining[i]=Mathf.Max(0,prev-dt);if(i==(int)Equipped&&prev>0&&weaponRemaining[i]==0)ready=true;}for(int i=0;i<3;i++){float prev=spellRemaining[i];spellRemaining[i]=Mathf.Max(0,prev-dt);if(i==element-1&&prev>0&&spellRemaining[i]==0)ready=true;}if(ready)DemoAudio.Play("V11Charged");}
  private void StartWeaponCooldownV12(){int i=(int)Equipped;weaponRemaining[i]=weaponDuration[i]=SpecialDuration(i);}
  private void StartSpellCooldownV12(){int i=element-1;spellRemaining[i]=spellDuration[i]=Master(5)?1.2f:1.8f;}
  private void CooldownSlot(float x,float y,string art,string key,float remaining,float duration,int cost,bool unlocked){
   var rect=new Rect(x,y,116,40);Fill(rect,new Color(.016f,.029f,.048f,.80f));Fill(new Rect(x,y,116,1),new Color(.65f,.77f,.86f,.58f));
   var icon=new Rect(x+4,y+4,32,32);DrawIcon(art,icon);
   if(remaining>0){int frame=Mathf.Clamp(Mathf.CeilToInt(24*remaining/Mathf.Max(.01f,duration)),1,24);DrawIcon("V12Radial"+frame,icon);}
   else if(!unlocked||Mana<cost)Fill(icon,new Color(.01f,.02f,.07f,.72f));
   Label(x+40,y+1,74,19,key,small);
   string state=!unlocked?"Khóa":remaining>0?remaining.ToString("0.0")+"s":Mana<cost?"Thiếu MP":"Sẵn sàng";
   Label(x+40,y+18,74,20,state,small);
   Fill(new Rect(x+40,y+37,72*(unlocked?(remaining>0?1-Mathf.Clamp01(remaining/Mathf.Max(.01f,duration)):1):0),2),unlocked&&remaining<=0&&Mana>=cost?new Color(.35f,.85f,.68f):new Color(.43f,.65f,.9f));
  }
  private void DrawCooldownV12(float w,float h){int i=(int)Equipped;float x=(w-240)*.5f,y=12;
   CooldownSlot(x,y,"P5Special"+DungeonWeapons.Arts[i],LegacyControls?DungeonKeys.Text(19):"Chuột phải",weaponRemaining[i],weaponDuration[i],SpecialMana(i),true);
   int e=Mathf.Clamp(element-1,0,2);CooldownSlot(x+124,y,element==0?"DShopFocus":"DIcon"+(e==0?"Flame":e==1?"Frost":"Storm"),DungeonKeys.Text(7)+(element==0?"":e==0?" • Lửa":e==1?" • Băng":" • Sét"),element==0?0:spellRemaining[e],spellDuration[e],SpellMana[e],element>0);
  }

  private bool ElementInfusedV12=>strikeElement>0;
  private Rune CurrentRuneV12=>strikeElement==1?Rune.Flame:strikeElement==2?Rune.Frost:Rune.Storm;
  private bool ElementIsFrostV12=>strikeElement==2;
  private Color ElementColorV12=>ElementInfusedV12?DungeonDesign.RuneColor(CurrentRuneV12):Color.white;
  private string ElementImpactArtV12(string fallback)=>!ElementInfusedV12?fallback:strikeElement==1?"DV06FireHit":strikeElement==2?"DV06FrostHit":"DV06ThunderHit";
  private string ElementWaveArtV12()=>strikeElement==1?"V10Flame":strikeElement==2?"V10Frost":"V10Storm";
  private string StaffProjectileArtV12()=>strikeElement==1?"DV06Fire":strikeElement==3?"DV06Thunder":"DV06Arcane";
  private Color InfusedWeaponTintV12(int weapon){return !ElementInfusedV12?DungeonWeapons.Colors[weapon]:Color.Lerp(DungeonWeapons.Colors[weapon],ElementColorV12,.62f);} 
  private int ElementBonusDamageV12(int weapon,bool ranged,bool power,bool heavy){if(!ElementInfusedV12)return 0;int bonus=1;if(weapon==(int)Weapon.Staff&&strikeElement==1)bonus++;if(ranged&&strikeElement==3)bonus++;if((power||heavy)&&strikeElement==1)bonus++;return bonus;}
  private void SpawnElementalSwingV12(Vector2 origin,Vector2 aim,float range,bool power,bool heavy){
   if(!ElementInfusedV12)return;string prefix="Asc"+(Equipped==Weapon.Spear?"Arrow":"Wave")+ElementKey(strikeElement);if(!v12Frames.TryGetValue(prefix,out var frames)){frames=new Sprite[4];for(int j=0;j<4;j++)frames[j]=DemoArt.GetSprite(prefix+j);v12Frames[prefix]=frames;}
   float scale=power?1.2f:heavy?1.05f:.85f;Vector2 p=origin+aim*Mathf.Min(range*.65f,1.15f);Vector2 size=Equipped==Weapon.Spear?new Vector2(2.2f*scale,.65f*scale):new Vector2(.85f*scale,1.65f*scale);
   if(Equipped==Weapon.Sword){p=origin+aim*.50f;size*=.65f;}var fx=FxPool.Spawn(prefix+"0",p,size,12,Color.white,power?.27f:heavy?.23f:.16f,Vector2.zero,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(fx)fx.Animate(frames);
  }
  private void SpawnProjectileAuraV12(GameObject host,Vector2 dir,bool bow,float scale=1f){if(!ElementInfusedV12||!host)return;var aura=new GameObject("Elemental aura");aura.transform.SetParent(host.transform,false);Color tint=ElementColorV12;string art=strikeElement==1?"DV06Fire":strikeElement==2?"DV06Flash":"DV06Thunder";Vector2 size=bow?new Vector2(.72f,.40f):new Vector2(.76f,.52f);if(strikeElement==2)size=Vector2.one*.28f*scale;else size*=scale;var sr=DemoArt.Paint(aura,art,size,8,new Color(tint.r,tint.g,tint.b,strikeElement==2?.85f:.95f));aura.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);if(sr&&strikeElement==2)sr.drawMode=SpriteDrawMode.Sliced;}
 }
}
