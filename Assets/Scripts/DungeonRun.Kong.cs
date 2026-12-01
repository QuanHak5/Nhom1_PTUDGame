using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        // Campaign-only completion, after existing Win() writes progress. No new save schema.
        private void DrawKongEnding(float w,float h)
        {
            Fill(new Rect(0,0,w,h),new Color(.015f,.025f,.065f,.94f));
            float x=(w-780)/2,y=(h-520)/2;
            Panel(new Rect(x,y,780,520));
            DrawIcon("DIconLight",new Rect(x+348,y+18,84,84));
            Label(x+25,y+98,730,55,"HÀNH TRÌNH HOÀN TẤT",title);
            Label(x+40,y+157,700,55,"Vua Cổ ngữ đã ngã xuống. Ánh sáng trở lại Thánh điện Hư Vô.",center);
            Label(x+40,y+215,700,38,"THÀNH TÍCH ẢI 10 • "+stars+"/3 SAO     •     "+score+" ĐIỂM",center);
            int seconds=Mathf.FloorToInt(elapsed);
            Label(x+40,y+256,700,34,"Thời gian: "+(seconds/60).ToString("00")+":"+(seconds%60).ToString("00")+"  •  Lượt Box: "+Hero.Moves+"  •  Reset: "+resets,center);
            Label(x+40,y+293,700,34,"Vàng nhận: "+earnedGold+"  •  Lượt ngã/gục: "+falls+"  •  Mất HP: "+damageTaken,center);
            Label(x+40,y+330,700,33,"Kỷ lục lưu: "+BestTime1().ToString("0.0")+"s  •  Điểm cao: "+BestScore1(),center);
            Label(x+40,y+365,700,33,"Cảm ơn bạn đã đồng hành cùng Box Pusher Adventure.",center);
            if(Btn(x+40,y+423,340,56,"VỀ MENU CHÍNH"))Load("MainMenu");
            if(Btn(x+400,y+423,340,56,"CHƠI LẠI ẢI 10"))Load(DungeonDesign.Scene(Level));
        }
    }
}
