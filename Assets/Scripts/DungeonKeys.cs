using UnityEngine;
using System.Collections.Generic;
namespace BoxPusher {
 public static class DungeonKeys {
  // Stable indices 0–20 from previous saves. 21 is now the explicit climb action.
  public static readonly KeyCode[] Defaults={KeyCode.A,KeyCode.D,KeyCode.Space,KeyCode.S,KeyCode.LeftShift,KeyCode.E,KeyCode.F,KeyCode.Q,KeyCode.Tab,KeyCode.G,KeyCode.C,KeyCode.V,KeyCode.X,KeyCode.R,KeyCode.Escape,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.T,KeyCode.B,KeyCode.Z,KeyCode.W};
  private static readonly KeyCode[] Classic={KeyCode.A,KeyCode.D,KeyCode.Space,KeyCode.S,KeyCode.LeftShift,KeyCode.E,KeyCode.F,KeyCode.Q,KeyCode.Tab,KeyCode.G,KeyCode.P,KeyCode.I,KeyCode.T,KeyCode.R,KeyCode.Escape,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.J,KeyCode.K,KeyCode.Alpha0,KeyCode.W};
  public static readonly string[] Names={"Trái","Phải","Nhảy","Xuống thang / bệ","Lướt","Đẩy/kéo","Nhấc/đặt","Phép / nạp Box","Đổi vũ khí","Thả vũ khí","Cửa hàng","Hồ sơ","Đặt lại Box","Chơi lại","Tạm dừng","Chọn Lửa","Chọn Băng","Chọn Sét","Đánh (phím phụ)","Tuyệt chiêu (phím phụ)","Chọn trung tính","Leo lên"};
  private const string Prefix="BPA.V1.Key.";
  private static readonly KeyCode[] keys=Load();
  private static bool Valid(KeyCode k)=>k!=KeyCode.None&&System.Enum.IsDefined(typeof(KeyCode),k)&&!((int)k>=(int)KeyCode.Mouse0&&(int)k<=(int)KeyCode.Mouse6)&&!k.ToString().StartsWith("Joystick");
  private static KeyCode[] Load(){var a=(KeyCode[])Defaults.Clone();var used=new HashSet<KeyCode>();for(int i=0;i<a.Length;i++){var k=(KeyCode)PlayerPrefs.GetInt(Prefix+i,(int)a[i]);if(!Valid(k)||used.Contains(k)){k=Defaults[i];if(used.Contains(k))k=Classic[i];if(used.Contains(k)){foreach(var candidate in Defaults)if(!used.Contains(candidate)){k=candidate;break;}}}a[i]=k;used.Add(k);}return a;}
  public static KeyCode Get(int i)=>keys[i];
  public static string Text(int i){var k=keys[i];string s=k.ToString();if(s.StartsWith("Alpha"))return s.Substring(5);return k==KeyCode.LeftShift?"Shift":k==KeyCode.Escape?"Esc":s;}
  public static bool Bind(int i,KeyCode k){if(i<0||i>=keys.Length||!Valid(k))return false;for(int j=0;j<keys.Length;j++)if(j!=i&&keys[j]==k)return false;keys[i]=k;PlayerPrefs.SetInt(Prefix+i,(int)k);PlayerPrefs.Save();return true;}
  public static void Reset(){Preset(Defaults);PlayerPrefs.SetInt("BPA.InputLegacy",0);PlayerPrefs.Save();}
  public static void ClassicPreset()=>Preset(Classic);
  private static void Preset(KeyCode[] preset){for(int i=0;i<keys.Length;i++){keys[i]=preset[i];PlayerPrefs.SetInt(Prefix+i,(int)keys[i]);}PlayerPrefs.Save();}
  public static bool Down(int i)=>Input.GetKeyDown(keys[i]);public static bool Held(int i)=>Input.GetKey(keys[i]);public static bool Up(int i)=>Input.GetKeyUp(keys[i]);
  public static bool Alias(KeyCode k){foreach(var a in keys)if(a==k)return false;return true;}
 }
}