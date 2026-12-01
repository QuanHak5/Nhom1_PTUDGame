using UnityEngine;
namespace BoxPusher
{
    public sealed class CrystalChargeStation:MonoBehaviour
    {
        private DungeonRun run; private DungeonRuneBox crate;
        public void Setup(DungeonRun owner,DungeonRuneBox target){run=owner;crate=target;}
        public bool TryCharge(int selected)
        {
            if(!run||!run.Active||!crate||crate.Sealed||crate.Caged||crate.Carried||crate.Charged)return false;
            Vector2 p=transform.position;
            if(Vector2.Distance(run.Hero.transform.position,p)>1.8f||Vector2.Distance(crate.transform.position,p)>2.0f)return false;
            if(selected!=0&&!DungeonRuneBox.MatchesCast(crate.Element,selected)){run.Notice("Trạm "+DungeonDesign.RuneName(crate.Element)+" • chọn trung tính ("+DungeonKeys.Text(20)+") rồi nạp.");return true;}
            if(!crate.ChargeFromCrystalStation())return false;
            run.Burst(crate.transform.position,DungeonDesign.RuneColor(crate.Element));run.Notice("Trạm đã nạp "+DungeonDesign.RuneName(crate.Element)+" miễn phí cho Box. Không mở phép chiến đấu.");DemoAudio.Play("Rune");return true;
        }
    }
    public sealed partial class DungeonRun
    {
        public readonly System.Collections.Generic.List<CrystalChargeStation> CrystalStations=new();
        private bool TryCrystalCharge(){foreach(var s in CrystalStations)if(s&&s.TryCharge(element))return true;return false;}
    }
}
