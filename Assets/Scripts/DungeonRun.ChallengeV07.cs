using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        private static int challengeChoice;
        private int challengeMode;
        private bool challengePassed;
        private static string dailyKey;
        private static string today=>System.DateTime.Now.ToString("yyyyMMdd");
        private static readonly string[] ChallengeNames={"CỐT TRUYỆN","ĐUA THỜI GIAN","GIẢI ĐỐ TỐI ƯU","KHÔNG MẤT MÁU"};
        private void SelectChallenge(int mode){challengeChoice=mode;dailyKey=null;}
        private void DailyChallenge(){var list=new System.Collections.Generic.List<int>();for(int i=0;i<DungeonDesign.Count;i++)if(ChallengeAvailable(i))list.Add(i);if(list.Count==0){Notice("Hoàn thành ít nhất một ải để mở thử thách ngày.");return;}int seed=int.Parse(today);challengeChoice=1+seed%3;int index=list[(seed/3)%list.Count];dailyKey=today;Load(DungeonDesign.Scene(index));}
        private string ChallengeRecord(int index){float v=ChallengeTime20(challengeChoice,index);return v>0?v.ToString("0.0")+"s":"CHƯA ĐẠT";}
        private void ChallengeMenu(float x,float y){for(int i=0;i<4;i++)if(Btn(x+38+i*232,y+216,220,32,ChallengeNames[i],challengeChoice!=i))SelectChallenge(i);}
        private bool ChallengeAvailable(int index)=>PlayerPrefs.GetInt(Save+"L"+index+"stars",0)>0;
        private void FinishChallenge(){challengePassed=challengeMode==1?elapsed<=DungeonDesign.TargetTime(Level):challengeMode==2?Hero.Moves<=DungeonDesign.TargetMoves(Level)&&resets==0&&falls==0:damageTaken==0&&falls==0;
            if(challengePassed){RecordChallenge20();if(!string.IsNullOrEmpty(dailyKey))PlayerPrefs.SetInt(Save+"daily"+dailyKey,1);PlayerPrefs.Save();}}
        private string ChallengeSummary()=>ChallengeNames[challengeMode]+" • "+(challengePassed?"ĐẠT":"CHƯA ĐẠT")+" • "+elapsed.ToString("0.0")+"s • "+Hero.Moves+" lượt • Không lưu vàng/trang bị";
    }
}
