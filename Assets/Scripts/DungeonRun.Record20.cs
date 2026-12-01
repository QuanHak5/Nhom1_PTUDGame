using UnityEngine;
namespace BoxPusher {
 public sealed partial class DungeonRun {
  private const string Records20="world20Records", ChallengesRC2="release1RC2Challenges", ChallengesRC4="release1RC4Challenges";
  [System.Serializable] private class RecordData20 {public float[] time=new float[40];public int[] points=new int[40];public float[] challenge=new float[30];}
  private static RecordData20 ReadRecords20(){try{var d=JsonUtility.FromJson<RecordData20>(PlayerPrefs.GetString(Save+Records20,""));if(d!=null&&d.time!=null&&d.time.Length==40&&d.points!=null&&d.points.Length==40&&d.challenge!=null&&d.challenge.Length==30)return d;}catch(System.Exception){}return new RecordData20();}
  private static int RecordIndex20(int level)=>Mathf.Clamp(level,0,9)+DungeonDifficulty.Current*10;
  private void RecordWin20(){var d=ReadRecords20();int i=RecordIndex20(Level);d.time[i]=d.time[i]>0?Mathf.Min(d.time[i],elapsed):elapsed;d.points[i]=Mathf.Max(d.points[i],score);PlayerPrefs.SetString(Save+Records20,JsonUtility.ToJson(d));}
  private static float BestTime20(int level)=>ReadRecords20().time[RecordIndex20(level)];
  private static int BestScore20(int level)=>ReadRecords20().points[RecordIndex20(level)];
  private static RecordData20 ReadChallengesRC2(){try{var d=JsonUtility.FromJson<RecordData20>(PlayerPrefs.GetString(Save+ChallengesRC4,""));if(d!=null&&d.challenge!=null&&d.challenge.Length==30)return d;}catch(System.Exception){}return new RecordData20();}
  private static float ChallengeTime20(int mode,int level)=>ReadChallengesRC2().challenge[(Mathf.Clamp(mode,1,3)-1)*10+Mathf.Clamp(level,0,9)];
  private void RecordChallenge20(){var d=ReadChallengesRC2();int i=(challengeMode-1)*10+Level;d.challenge[i]=d.challenge[i]>0?Mathf.Min(d.challenge[i],elapsed):elapsed;PlayerPrefs.SetString(Save+ChallengesRC4,JsonUtility.ToJson(d));}
 }
}
