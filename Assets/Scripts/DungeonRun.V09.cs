using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private DungeonFxPool fxPool;
  public DungeonFxPool FxPool {get {if(!fxPool)fxPool=gameObject.AddComponent<DungeonFxPool>();return fxPool;}}
  private bool rebindInGame; private int binding=-1;private string bindingNote="Chọn một thao tác, sau đó nhấn phím mới.";
  private void BindingMenu(float w,float h){Fill(new Rect(0,0,w,h),new Color(.01f,.02f,.04f,.93f));float x=(w-980)/2,y=(h-620)/2;Panel(new Rect(x,y,980,620));Label(x+25,y+12,925,60,"TÙY CHỈNH PHÍM",title);Label(x+25,y+72,925,35,bindingNote,body);var e=Event.current;if(binding>=0&&e.type==EventType.KeyDown){if(DungeonKeys.Bind(binding,e.keyCode)){binding=-1;bindingNote="Đã lưu phím mới.";}else bindingNote="Phím đã dùng hoặc không hợp lệ. Chọn phím khác.";e.Use();}for(int i=0;i<DungeonKeys.Defaults.Length;i++){float xx=x+25+(i/11)*470,yy=y+120+(i%11)*36;Label(xx,yy,265,34,DungeonKeys.Names[i],body);if(Btn(xx+265,yy,180,32,binding==i?"NHẤN PHÍM...":DungeonKeys.Text(i))){binding=i;bindingNote="Đang đổi: "+DungeonKeys.Names[i];}}if(Btn(x+25,y+525,285,45,"WASD GỌN")){DungeonKeys.Reset();binding=-1;bindingNote="Đã chọn cụm phím quanh S.";}if(Btn(x+330,y+525,285,45,"BỘ PHÍM CŨ")){DungeonKeys.ClassicPreset();binding=-1;bindingNote="Đã chọn bộ phím v0.20.";}if(Btn(x+635,y+525,315,45,"LƯU / QUAY LẠI")){binding=-1;rebindInGame=false;menuPage=2;if(Level>=0)phase5Settings=true;}}
  private float chargeTime,chargedStrike; private bool charging; private float chargeSpark;
  public bool Charging=>charging; public float ChargeFraction=>Mathf.Clamp01(chargeTime/.85f);
  public Vector2 WeaponAim=>Attacking?strikeAim:Casting?spellAim:Aim;
  public float SwingAngle {get {if(Charging)return DungeonWeapons.Ranged(Equipped)||Equipped==Weapon.Spear?0:65f; if(!Attacking||DungeonWeapons.Ranged(Equipped)||Equipped==Weapon.Spear)return 0;
   float p=Phase2AttackCycle;float wind=Equipped==Weapon.Axe?110f:Equipped==Weapon.Saber?100f:85f;float end=Equipped==Weapon.Axe?-105f:Equipped==Weapon.Saber?-100f:-80f;
   float angle=p<.5f?Mathf.Lerp(wind,0,Mathf.SmoothStep(0,1,p*2)):Mathf.Lerp(0,end,Mathf.SmoothStep(0,1,(p-.5f)*2));
   return Equipped==Weapon.Sword&&combo==2?-angle:angle;}}
  private void StartCharge(){if(attackCooldown>.22f||HurtPose>0||Casting||Hero.Dashing||Hero.HeldBox||Carrying)return;charging=true;chargeTime=0;chargeSpark=0;Hero.FaceForAction();}
  private void CancelCharge(){charging=false;chargeTime=0;chargeSpark=0;}
  private void TickCharge(float dt){if(!charging)return;if(!Active||HurtPose>0||Hero.Dashing||Hero.HeldBox||Carrying||Casting){CancelCharge();return;}if(Input.GetMouseButtonUp(0)){float c=chargeTime<.22f?0:ChargeFraction;CancelCharge();if(WorldClick)BeginWeaponAttack(false,c);return;}if(!Input.GetMouseButton(0)){CancelCharge();return;}float before=chargeTime;chargeTime=Mathf.Min(.85f,chargeTime+dt);if(before<.85f&&chargeTime>=.85f)DemoAudio.Play("V11Charged");chargeSpark-=dt;if(chargeTime>=.22f&&chargeSpark<=0){chargeSpark=.16f;if(SelectedElement>0){var tint=CombatColor(SelectedElement);Burst(Hero.WeaponMuzzle(WeaponAim),tint,chargeTime>=.85f?3:1);}}}
  private void DirectionalEffect(string art,Vector2 at,Vector2 size,Color tint,Vector2 aim,float life){FxPool.Spawn(art,at,size,10,tint,life,Vector2.zero,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);}
 }
}