using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  public readonly List<DungeonArrowReceiver> ArrowTargets=new();
  public readonly List<Vector2> BowSupplies=new();
  public readonly List<(Vector2 pos,Weapon weapon)> WeaponSupplies=new();
  public bool TryArrowReceiver(DungeonRoom room,Vector2 a,Vector2 b,float wall,Weapon weapon){var d=b-a;DungeonArrowReceiver best=null;float bt=wall;foreach(var receiver in ArrowTargets){if(!receiver||receiver.Lit||receiver.Room!=room||receiver.RequiredWeapon!=weapon)continue;Vector2 p=receiver.transform.position;if(Vector2.Dot(p-a,d)<0)continue;float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.00001f,d.sqrMagnitude));if(t<bt&&Vector2.Distance(a+d*t,p)<.43f){best=receiver;bt=t;}}if(!best)return false;best.Activate();return true;}
  private bool TrySupplyBow(){foreach(var station in WeaponSupplies)if(TrySupply(station.pos,station.weapon))return true;foreach(var p in BowSupplies)if(TrySupply(p,Weapon.Bow))return true;return false;}
  private bool TrySupply(Vector2 p,Weapon weapon){if(Vector2.Distance(Hero.transform.position,p)>1.55f||!CanTarget(p,.85f)||Equipped==weapon)return false;int bow=(int)weapon;for(int i=weaponDrops.Count-1;i>=0;i--){var d=weaponDrops[i];if(d&&d.Index==bow){d.claimed=true;weaponDrops.RemoveAt(i);Destroy(d.gameObject);}}weapons|=1<<bow;EquipFromVault(bow);Notice("Đã trang bị miễn phí: "+DungeonWeapons.Names[bow]+". Dùng đúng vũ khí vào cơ quan.");return true;}
  private void TryMeleeReceiver(Vector2 origin,float range){var room=CurrentRoom();if(!room)return;foreach(var receiver in ArrowTargets){if(!receiver||receiver.Lit||receiver.Room!=room||receiver.RequiredWeapon!=Equipped)continue;Vector2 d=(Vector2)receiver.transform.position-origin;if(d.magnitude>range+.25f||d.sqrMagnitude>.04f&&Vector2.Dot(d.normalized,strikeAim)<.05f||!ClearAttackLine(origin,receiver.transform.position))continue;receiver.Activate();}}
  public bool PendingArrow(DungeonRoom room){foreach(var r in ArrowTargets)if(r&&r.Room==room&&!r.Lit)return true;return false;}
  private void MenuHome(float w,float h){
    Fill(new Rect(0,0,w,h),new Color(.012f,.023f,.047f,.16f));
    float x=Mathf.Max(36,w*.065f),y=(h-620)*.5f;float panelW=448;
    Fill(new Rect(x-20,y-12,panelW,628),new Color(.015f,.024f,.042f,.86f));
    Fill(new Rect(x-20,y-12,2,628),new Color32(210,166,89,255));Fill(new Rect(x-20,y-12,panelW,1),new Color32(155,130,81,220));Fill(new Rect(x-20,y+615,panelW,1),new Color32(155,130,81,220));
    Fill(new Rect(x,y+46,398,1),new Color32(170,137,81,255));
    Label(x,y,405,38,"E L E M E N T A L   C H R O N I C L E S",small);
    DrawIcon("P15MenuTitle",new Rect(x,y+53,412,116));
    Label(x,y+177,400,32,"HÀNH TRÌNH NGUYÊN TỐ",sub);
    Label(x,y+213,400,48,"Khám phá tàn tích cổ. Giải mã cổ ngữ.\nLàm chủ sức mạnh nguyên tố.",body);
    if(MenuButton15(x,y+265,400,42,"TIẾP TỤC  •  ẢI "+(Unlocked+1).ToString("00"))){SelectChallenge(0);Load(DungeonDesign.Scene(Unlocked));}
    if(MenuButton15(x,y+311,400,42,confirmReset?"XÁC NHẬN XÓA TIẾN ĐỘ":"HÀNH TRÌNH MỚI")){if(confirmReset){ResetSave();SelectChallenge(0);Load(DungeonDesign.Scene(0));}else confirmReset=true;}
    if(MenuButton15(x,y+357,400,42,"CHỌN ẢI / THỬ THÁCH")){confirmReset=false;menuPage=1;}
    if(MenuButton15(x,y+449,400,42,"CÀI ĐẶT")){confirmReset=false;menuPage=2;}
    if(MenuButton15(x,y+403,400,42,"TRANG PHỤC / DI VẬT")){confirmReset=false;menuPage=4;}
    if(MenuButton15(x,y+495,400,42,"THOÁT GAME"))Application.Quit();
    Label(x,y+549,400,30,"v1.0 RC6 • "+DungeonDifficulty.Names[DungeonDifficulty.Selected]+" • "+(Unlocked+1)+"/10 ải",small);
    // Use the real hero and cape at a modest scale; no poster rendered as gameplay.
    float heroX=w*.73f,heroY=h*.67f;
    DrawIcon("R1MenuSigil",new Rect(heroX-184,heroY-310,368,368));
    DrawIcon("P15MenuPedestal",new Rect(heroX-148,heroY-15,296,104));
    float mt=Time.unscaledTime;int pose=(int)(mt*5)%8;int cape=(int)(mt*4.1f)%8;
    Rect heroRect=new Rect(heroX-145,heroY-270,290,290);
    bool regaliaFX=PlayerPrefs.GetInt("BPA.ReduceVFX",0)==0;
    int regaliaFrame=(int)(mt*12f)%16;string regaliaPrefix="RC5Regalia"+Outfit1.Index;
    if(regaliaFX){Color previous=GUI.color;GUI.color=new Color(1,1,1,PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.48f:.82f);DrawIcon(regaliaPrefix+"Back"+regaliaFrame,heroRect);GUI.color=previous;}
    DrawIcon(Outfit1.Art("P16CapeIdle"+cape),heroRect);
    DrawIcon(Outfit1.Art("P16MenuBodyIdle"+pose),heroRect);
    if(regaliaFX){Color previous=GUI.color;GUI.color=new Color(1,1,1,PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.48f:.82f);DrawIcon(regaliaPrefix+"Front"+regaliaFrame,heroRect);GUI.color=previous;}
    // Independent weapon sparkle, not a static poster.
    DrawIcon("P16Mote"+((int)(mt*8)%8),new Rect(heroX+78,heroY-143+Mathf.Sin(mt*2)*6,32,32));
    Fill(new Rect(heroX-190,h-84,380,1),new Color32(170,137,81,255));
    var caption=new GUIStyle(small);caption.alignment=TextAnchor.MiddleCenter;
    Label(heroX-190,h-78,380,34,Outfit1.Name+"  •  TRANG PHỤC",caption);
  }
  private bool MenuButton15(float x,float y,float w,float h,string text){
    Rect r=new Rect(x,y,w,h);bool hover=r.Contains(Event.current.mousePosition);Color trim=hover?new Color32(248,216,139,255):new Color32(144,117,77,255);
    Fill(r,hover?new Color32(48,68,93,255):new Color32(18,34,52,255));Fill(new Rect(x,y,3,h),trim);Fill(new Rect(x+8,y,w-8,1),trim);Fill(new Rect(x+8,y+h-1,w-8,1),trim);
    Label(x+15,y,18,h,"◆",small);GUI.Label(r,text,button);bool click=GUI.Button(r,GUIContent.none,GUIStyle.none);if(click)DemoAudio.PlayUI("Coin");return click;
  }
  private void MenuSettings(float w,float h){float x=(w-650)/2,y=(h-430)/2;Panel(new Rect(x,y,650,430));Label(x+28,y+18,590,50,"CÀI ĐẶT",title);
    Label(x+28,y+95,200,30,"Âm lượng tổng",body);float v=GUI.HorizontalSlider(new Rect(x+230,y+106,380,20),AudioListener.volume,0,1);AudioListener.volume=v;PlayerPrefs.SetFloat("BPA.LostCore.Volume",v);
    Label(x+28,y+153,200,30,"Nhạc nền",body);PlayerPrefs.SetFloat("BPA.Music",GUI.HorizontalSlider(new Rect(x+230,y+164,380,20),PlayerPrefs.GetFloat("BPA.Music",.7f),0,1));
    Label(x+28,y+211,200,30,"Hiệu ứng âm thanh",body);PlayerPrefs.SetFloat("BPA.SFX",GUI.HorizontalSlider(new Rect(x+230,y+222,380,20),PlayerPrefs.GetFloat("BPA.SFX",.8f),0,1));
    if(Btn(x+28,y+267,285,42,LegacyControls?"BÀN PHÍM CŨ":"CHUỘT + BÀN PHÍM"))PlayerPrefs.SetInt("BPA.InputLegacy",LegacyControls?0:1);
    if(Btn(x+326,y+267,284,42,PlayerPrefs.GetInt("BPA.Shake",1)==1?"RUNG CAMERA: BẬT":"RUNG CAMERA: TẮT"))PlayerPrefs.SetInt("BPA.Shake",1-PlayerPrefs.GetInt("BPA.Shake",1));
    if(Btn(x+28,y+315,285,28,"TÙY CHỈNH PHÍM"))menuPage=3;
    if(Btn(x+326,y+315,284,28,"AMBIENT: "+Mathf.RoundToInt(PlayerPrefs.GetFloat("BPA.Ambient",.55f)*100)+"%")){PlayerPrefs.SetFloat("BPA.Ambient",(PlayerPrefs.GetFloat("BPA.Ambient",.55f)>.9f?0:Mathf.Min(1,PlayerPrefs.GetFloat("BPA.Ambient",.55f)+.15f)));}
    if(Btn(x+28,y+345,590,48,"LƯU / QUAY LẠI")){PlayerPrefs.Save();menuPage=0;}
  }
  private void Meter(Rect r,float fraction,Color tint){Fill(r,new Color32(12,17,28,255));Fill(new Rect(r.x+2,r.y+2,(r.width-4)*Mathf.Clamp01(fraction),r.height-4),tint);Fill(new Rect(r.x+2,r.y+2,(r.width-4)*Mathf.Clamp01(fraction),2),new Color(1,1,1,.27f));}
 }
}