using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private int shopConfirmKind,shopConfirmIndex;
  private bool phase5Settings,restoreConfirm;
  private bool OwnWeapon(int i)=>i>=0&&i<6&&(weapons&(1<<i))!=0;
  private bool WeaponOnGround(int i)=>weaponDrops.Exists(d=>d&&!d.claimed&&d.Index==i);
  private int OwnedWeaponCount(){int n=0;for(int i=0;i<6;i++)if(OwnWeapon(i))n++;return n;}
  private int SpecialMana(int i)=>DungeonWeapons.ManaCost[i]-(i==(int)Weapon.Staff&&Rank(i)>=3?6:i==(int)Weapon.Axe&&Rank(i)>=3?5:0);
  private float RecoveryFor(int i)=>DungeonWeapons.Recovery[i]*(i==(int)Weapon.Saber&&Rank(i)>=3?.85f:1f);
  private float SpecialDuration(int i)=>(Master(5)?4f:5.5f)-(Rank(i)>=4?.45f:0);
  private string RankPerk(int i,int rank){
   if(rank<3)return DungeonWeapons.Text[i];
   switch((Weapon)i){case Weapon.Sword:return "Kiếm khí xa thêm 0,6m";case Weapon.Staff:return "Tuyệt kỹ giảm 6 MP";case Weapon.Bow:return rank>=4?"Tên thường xuyên mục tiêu":"Tên tụ lực xa thêm 0,8m";case Weapon.Spear:return "Tầm đâm thêm 0,25m";case Weapon.Saber:return "Hồi đòn thường nhanh hơn 15%";default:return "Tuyệt kỹ giảm 5 MP";}
  }
  private void BeginShopConfirm(int kind,int i){if(!shop||kind<1||kind>5||i<0||i>=(kind==3?9:kind==5?3:6))return;shopConfirmKind=kind;shopConfirmIndex=i;}
  private void DrawShopConfirm(float w,float h){
   Fill(new Rect(0,0,w,h),new Color(.01f,.02f,.05f,.86f));float x=(w-620)/2,y=(h-410)/2;Panel(new Rect(x,y,620,410));int i=shopConfirmIndex,kind=shopConfirmKind;int cost=0;string name="",art="",desc="",effect="";bool valid=false;
   if(kind==1||kind==2){bool forge=kind==2;int rank=Rank(i);cost=forge?UpgradeCost(i):DungeonWeapons.Costs[i];name=DungeonWeapons.Names[i];art="DShop"+DungeonWeapons.Arts[i];desc=forge?RankNames[rank]+" → "+RankNames[Mathf.Min(4,rank+1)]:DungeonWeapons.Text[i];effect=forge?"ST cơ bản "+(DungeonWeapons.Damage[i]+RankBonus(i))+" → "+(DungeonWeapons.Damage[i]+(Mathf.Min(4,rank+1)+1)/2)+" • "+RankPerk(i,rank+1)+(rank==3?" • Hồi tuyệt kỹ -0,45s":""):"Trang bị ngay; quyền sở hữu lưu trong kho khi qua ải.";valid=!WeaponOnGround(i)&&(forge?OwnWeapon(i)&&rank<4:!OwnWeapon(i));}
   else if(kind==3){cost=DungeonDesign.Costs[i];name=DungeonDesign.TalentNames[i];art=SkillIcons[i];desc=DungeonDesign.TalentText[i];effect="Tài năng tùy chọn, không khóa đường giải đố.";valid=i>=6&&!Has((Talent)i);}
   else if(kind==4){cost=MasterCosts[i];name=MasterNames[i];art=MasteryIcons[i];desc=MasterText[i];effect="Nâng cấp tùy chọn • lưu khi hoàn thành ải.";valid=!Master(i)&&(i<3?Has((Talent)(i+2)):Level>=3);}
   else if(kind==5){int e=i+1,rank=ElementRank(e);cost=35+25*(rank+1);name=e==1?"Lửa":e==2?"Băng":"Sét";art=SkillIcons[e+1];desc="Cấp "+rank+" → "+Mathf.Min(4,rank+1);effect=ElementDescriptions[i,Mathf.Clamp(rank,0,3)];valid=rank>0&&rank<4;}
   valid=valid&&Gold-cost>=ReservedGold();Label(x+25,y+18,570,55,kind==2?"XÁC NHẬN RÈN":"XÁC NHẬN NÂNG CẤP",title);DrawIcon(art,new Rect(x+25,y+91,115,115));Label(x+155,y+85,430,40,name,sub);Label(x+155,y+128,430,54,desc,body);Label(x+25,y+202,570,62,effect,body);Label(x+25,y+266,570,43,"Giá: "+cost+" vàng  •  Còn lại: "+(Gold-cost),sub);
   if(Btn(x+25,y+337,275,47,"HỦY"))shopConfirmKind=0;
   if(Btn(x+320,y+337,275,47,valid?"XÁC NHẬN":"KHÔNG KHẢ DỤNG",valid)){
    if(kind==1){Gold-=cost;weapons|=1<<i;EquipFromVault(i);}else if(kind==2)UpgradeWeapon(i);else if(kind==3)Buy(i);else if(kind==4){Gold-=cost;masteries|=1<<i;if(i==4)Heal(2);Notice("Đã nâng cấp: "+MasterNames[i]);}else if(kind==5){int rank=ElementRank(i+1);Gold-=cost;int shift=i*2;elementRanks=(elementRanks&~(3<<shift))|(rank<<shift);Notice("Đã nâng "+name+" cấp "+(rank+1));}shopConfirmKind=0;DemoAudio.PlayUI("KeyPickup");
   }
  }
  // Previous committed progression, not a mid-level checkpoint. Preserve v012 namespace.
  [System.Serializable] private class ProgressBackup {public int[] values;public int[] present;public float[] times;public int[] timePresent;public int recordSchema20;public string record20;public int recordSchema1;public string record1;public int rc2Schema;public string rc2Record,rc2Challenge;public int rc4Schema;public string rc4Record,rc4Challenge;}
  private const string BackupKey=Save+"phase5Backup";
  private static string TimeKey(int i)=>i<10?"L"+i+"time":"challenge"+((i-10)/10+1)+"L"+((i-10)%10);
  private static string[] ProgressKeys(){var k=new System.Collections.Generic.List<string>{"gold","skills","unlocked","weapons","equipped","reserve","forgeRanks","masteries","phase2ElementRanks"};for(int i=0;i<10;i++){k.Add("L"+i+"stars");k.Add("L"+i+"score");}return k.ToArray();}
  private static string CaptureProgress(string prefix){var keys=ProgressKeys();var b=new ProgressBackup{values=new int[keys.Length],present=new int[keys.Length],times=new float[40],timePresent=new int[40],recordSchema20=1,record20=PlayerPrefs.GetString(prefix+Records20,""),recordSchema1=1,record1=PlayerPrefs.GetString(prefix+Records1,""),rc4Schema=1,rc4Record=PlayerPrefs.GetString(prefix+RecordsRC4,""),rc4Challenge=PlayerPrefs.GetString(prefix+ChallengesRC4,""),rc2Schema=1,rc2Record=PlayerPrefs.GetString(prefix+RecordsRC2,""),rc2Challenge=PlayerPrefs.GetString(prefix+ChallengesRC2,"")};for(int i=0;i<keys.Length;i++){b.present[i]=PlayerPrefs.HasKey(prefix+keys[i])?1:0;b.values[i]=PlayerPrefs.GetInt(prefix+keys[i]);}for(int i=0;i<40;i++){string k=prefix+TimeKey(i);b.timePresent[i]=PlayerPrefs.HasKey(k)?1:0;b.times[i]=PlayerPrefs.GetFloat(k);}return JsonUtility.ToJson(b);}
  private void BackupProgress(){PlayerPrefs.SetString(BackupKey,CaptureProgress(Save));PlayerPrefs.Save();}
  private bool RestoreProgress()=>Level<0&&PlayerPrefs.HasKey(BackupKey)&&RestoreSnapshot(Save,PlayerPrefs.GetString(BackupKey));
  private static bool RestoreSnapshot(string prefix,string json){ProgressBackup b;try{b=JsonUtility.FromJson<ProgressBackup>(json);}catch(System.Exception){return false;}var keys=ProgressKeys();if(b==null||b.values==null||b.present==null||b.times==null||b.timePresent==null||b.values.Length!=keys.Length||b.present.Length!=keys.Length||b.times.Length!=40||b.timePresent.Length!=40)return false;for(int i=0;i<keys.Length;i++){string k=prefix+keys[i];if(b.present[i]==1)PlayerPrefs.SetInt(k,b.values[i]);else PlayerPrefs.DeleteKey(k);}for(int i=0;i<40;i++){string k=prefix+TimeKey(i);if(b.timePresent[i]==1)PlayerPrefs.SetFloat(k,b.times[i]);else PlayerPrefs.DeleteKey(k);}if(b.recordSchema20==1){if(string.IsNullOrEmpty(b.record20))PlayerPrefs.DeleteKey(prefix+Records20);else PlayerPrefs.SetString(prefix+Records20,b.record20);}if(b.recordSchema1==1){if(string.IsNullOrEmpty(b.record1))PlayerPrefs.DeleteKey(prefix+Records1);else PlayerPrefs.SetString(prefix+Records1,b.record1);}if(b.rc2Schema==1){if(string.IsNullOrEmpty(b.rc2Record))PlayerPrefs.DeleteKey(prefix+RecordsRC2);else PlayerPrefs.SetString(prefix+RecordsRC2,b.rc2Record);if(string.IsNullOrEmpty(b.rc2Challenge))PlayerPrefs.DeleteKey(prefix+ChallengesRC2);else PlayerPrefs.SetString(prefix+ChallengesRC2,b.rc2Challenge);}if(b.rc4Schema==1){if(string.IsNullOrEmpty(b.rc4Record))PlayerPrefs.DeleteKey(prefix+RecordsRC4);else PlayerPrefs.SetString(prefix+RecordsRC4,b.rc4Record);if(string.IsNullOrEmpty(b.rc4Challenge))PlayerPrefs.DeleteKey(prefix+ChallengesRC4);else PlayerPrefs.SetString(prefix+ChallengesRC4,b.rc4Challenge);}PlayerPrefs.Save();return true;}
  private void VolumeRow(float x,float y,string caption,string key,float fallback){float v=Mathf.Clamp01(PlayerPrefs.GetFloat(key,fallback));Label(x,y,190,28,caption,body);float n=GUI.HorizontalSlider(new Rect(x+200,y+9,220,20),v,0,1);Label(x+433,y,65,28,Mathf.RoundToInt(n*100)+"%",small);if(Mathf.Abs(n-v)>.001f){PlayerPrefs.SetFloat(key,n);if(key=="BPA.LostCore.Volume")AudioListener.volume=n;}}
  private void SettingToggle(float x,float y,string key,string caption,int fallback){int val=PlayerPrefs.GetInt(key,fallback);if(Btn(x,y,280,39,caption+": "+(val!=0?"BẬT":"TẮT")))PlayerPrefs.SetInt(key,val==0?1:0);}
  private string settingsMessage="";
  private void Phase5Settings(float w,float h,bool inGame){
   Fill(new Rect(0,0,w,h),new Color(.01f,.02f,.05f,.9f));float x=(w-1040)/2,y=(h-590)/2;Panel(new Rect(x,y,1040,590));Label(x+28,y+14,984,55,"CÀI ĐẶT HÀNH TRÌNH",title);
   Label(x+28,y+82,490,35,"ÂM THANH",sub);VolumeRow(x+28,y+125,"Tổng","BPA.LostCore.Volume",.8f);VolumeRow(x+28,y+172,"Nhạc","BPA.Music",.7f);VolumeRow(x+28,y+219,"Chiến đấu / SFX","BPA.SFX",.8f);VolumeRow(x+28,y+266,"Môi trường","BPA.Ambient",.55f);VolumeRow(x+28,y+313,"Giao diện","BPA.UI",.75f);
   Label(x+570,y+82,430,35,"HIỂN THỊ & ĐIỀU KHIỂN",sub);SettingToggle(x+570,y+125,"BPA.Shake","RUNG CAMERA",1);SettingToggle(x+570,y+172,"BPA.ReduceFlash","GIẢM FLASH",0);SettingToggle(x+570,y+219,"BPA.ReduceVFX","GIẢM HẠT VFX",0);
   if(Btn(x+570,y+266,430,39,Screen.fullScreen?"CHUYỂN CỬA SỔ":"TOÀN MÀN HÌNH"))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
   if(Btn(x+570,y+313,205,39,"1280 × 720"))Screen.SetResolution(1280,720,FullScreenMode.Windowed);
   if(Btn(x+790,y+313,210,39,"1920 × 1080"))Screen.SetResolution(1920,1080,FullScreenMode.Windowed);
   if(Btn(x+570,y+360,430,39,LegacyControls?"BÀN PHÍM CŨ":"CHUỘT + BÀN PHÍM"))PlayerPrefs.SetInt("BPA.InputLegacy",LegacyControls?0:1);
   if(Btn(x+570,y+407,430,39,"TÙY CHỈNH PHÍM")){if(inGame)rebindInGame=true;else menuPage=3;}
   if(!inGame&&PlayerPrefs.HasKey(BackupKey)&&Btn(x+28,y+373,490,43,restoreConfirm?"XÁC NHẬN KHÔI PHỤC":"KHÔI PHỤC SAVE TRƯỚC")){if(restoreConfirm){settingsMessage=RestoreProgress()?"Đã khôi phục tiến độ trước đó.":"Backup không hợp lệ.";restoreConfirm=false;}else restoreConfirm=true;}
   if(!inGame){if(Btn(x+28,y+425,490,39,"ĐỘ KHÓ: "+DungeonDifficulty.Names[DungeonDifficulty.Selected]))DungeonDifficulty.Cycle();}else Label(x+28,y+425,490,53,"Độ khó: "+DungeonDifficulty.Names[DungeonDifficulty.Current]+" • đổi ở menu chính",small);Label(x+28,y+460,490,20,settingsMessage,small);Label(x+28,y+480,980,30,"Giảm VFX chỉ giảm hạt trang trí, giữ vùng cảnh báo và hiệu ứng chính.",small);
   if(Btn(x+28,y+523,984,44,"LƯU / QUAY LẠI")){PlayerPrefs.Save();restoreConfirm=false;settingsMessage="";if(inGame)phase5Settings=false;else menuPage=0;}
  }
 }
}
