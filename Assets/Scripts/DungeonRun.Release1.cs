using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private static readonly string[] Chapter1={"I • THỨC TỈNH — Một cổ ngữ gọi tên người lữ hành.","II • DẤU VẾT — Rêu phủ những bậc thềm từng dẫn tới vương quốc.","III • PHA LÊ — Ánh sáng cổ xưa vẫn chưa tắt.","IV • LÒ LỬA — Học cách điều khiển sức nóng.","V • BĂNG VĨNH CỬU — Giáp dung nham canh giữ bí mật.","VI • MẠCH SẤM — Dòng điện đánh thức cỗ máy cổ.","VII • ĐỀN CHÌM — Ký ức ngủ dưới mặt nước.","VIII • BÓNG TỐI — Ánh sáng soi lối qua lời nguyền.","IX • VỰC MA THUẬT — Những ấn cuối cùng đang hội tụ.","X • HƯ VÔ — Khép lại lời nguyền của cổ ngữ."};
  private const string Records1="release1Records", RecordsRC2="release1RC2Records", RecordsRC4="release1RC4Records";
  [System.Serializable] private class RecordData1 {public float[] time=new float[160];public int[] points=new int[160];}
  private static RecordData1 ReadRecords1(){try{var d=JsonUtility.FromJson<RecordData1>(PlayerPrefs.GetString(Save+RecordsRC4,""));if(d!=null&&d.time!=null&&d.time.Length==160&&d.points!=null&&d.points.Length==160)return d;}catch(System.Exception){}return new RecordData1();}
  private int RecordIndex1()=>Mathf.Clamp(Level,0,9)+10*DungeonDifficulty.Current+40*relic1;
  private void RecordWin1(){var d=ReadRecords1();int i=RecordIndex1();d.time[i]=d.time[i]>0?Mathf.Min(d.time[i],elapsed):elapsed;d.points[i]=Mathf.Max(d.points[i],score);PlayerPrefs.SetString(Save+RecordsRC4,JsonUtility.ToJson(d));}
  private float BestTime1()=>ReadRecords1().time[RecordIndex1()];
  private int BestScore1()=>ReadRecords1().points[RecordIndex1()];
  private int relic1;
  public bool RelicRecovery1=>relic1==3;
  private static readonly string[] RelicNames1={"Không di vật","Ấn hộ vệ","Ấn minh triết","Ấn hồi sinh"};
  private static readonly string[] RelicText1={"Chỉ số gốc, phù hợp luyện tập.","+1 sinh lực tối đa.","Hồi mana tự nhiên nhanh hơn 15%.","Tinh thể sinh lực hồi thêm 1 HP."};
  private static readonly int[] RelicMilestones1={-1,2,4,6};
  private static bool RelicAvailable1(int i)=>i==0||PlayerPrefs.GetInt(Save+"L"+RelicMilestones1[i]+"stars",0)>0;
  private static int SelectedRelic1{get{int i=Mathf.Clamp(PlayerPrefs.GetInt("BPA.V1.Relic",0),0,3);return RelicAvailable1(i)?i:0;}}
  private void Wardrobe1(float w,float h){
   Fill(new Rect(0,0,w,h),new Color(.01f,.02f,.05f,.90f));float x=(w-1050)/2,y=(h-600)/2;Panel(new Rect(x,y,1050,600));Label(x+24,y+12,1002,50,"TRANG PHỤC & DI VẬT",title);
   Label(x+28,y+70,460,28,"TRANG PHỤC • Không đổi chỉ số",sub);Label(x+550,y+70,470,28,"DI VẬT • Chọn trước khi vào ải",sub);
   for(int i=0;i<4;i++){float by=y+112+i*91;Panel(new Rect(x+28,by,470,84));DrawIcon("R1Portrait"+i,new Rect(x+40,by+5,74,74));Label(x+125,by+4,250,32,Outfit1.GetName(i),body);if(Btn(x+125,by+42,345,34,Outfit1.Index==i?"ĐANG MẶC":"TRANG BỊ",Outfit1.Index!=i)){Outfit1.Select(i);DemoAudio.PlayUI("KeyPickup");}
    Panel(new Rect(x+550,by,472,84));Label(x+565,by+4,440,24,RelicNames1[i],body);Label(x+565,by+28,440,24,RelicText1[i],small);bool can=RelicAvailable1(i);if(Btn(x+565,by+53,442,26,!can?"MỞ SAU ẢI "+(RelicMilestones1[i]+1):SelectedRelic1==i?"ĐANG DÙNG":"CHỌN",can&&SelectedRelic1!=i)){PlayerPrefs.SetInt("BPA.V1.Relic",i);PlayerPrefs.Save();DemoAudio.PlayUI("KeyPickup");}}
   Label(x+28,y+486,994,38,"Di vật miễn phí theo thành tích; không dùng trong thử thách thời gian/chính xác. Không cần mua để giải đố.",small);if(Btn(x+28,y+535,994,42,"QUAY LẠI"))menuPage=0;
  }
  private void DrawChapter1(float w,float h){if(elapsed>5.5f||Level<0||Level>=Chapter1.Length)return;float alpha=Mathf.Clamp01(elapsed/.35f)*Mathf.Clamp01((5.5f-elapsed)/1.1f);var previous=GUI.color;GUI.color=new Color(1,1,1,alpha);float x=(w-680)/2;Label(x,180,680,38,Chapter1[Level],center);GUI.color=previous;}
 }
 public static class Outfit1 {
  private static readonly string[] Names={"Solar Paladin","Ashen Ronin","Frost Sentinel","Thunder Shogun"};
  public static int Index=>Mathf.Clamp(PlayerPrefs.GetInt("BPA.V1.Outfit",0),0,3);
  public static string Name=>Names[Index];public static string GetName(int i)=>Names[Mathf.Clamp(i,0,3)];public static void Select(int i){PlayerPrefs.SetInt("BPA.V1.Outfit",Mathf.Clamp(i,0,3));PlayerPrefs.Save();}
  public static void Cycle(){PlayerPrefs.SetInt("BPA.V1.Outfit",(Index+1)%Names.Length);PlayerPrefs.Save();}
  public static string Art(string baseName)=>Index==0?baseName:"R1O"+Index+baseName.Substring(3);
  public static string Rig(string part)=>Index==0?"P2Rig"+part:"RC3Rig"+Index+part;
 }
}