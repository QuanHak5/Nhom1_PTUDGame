using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        // Only called by BuildChamber20 for indices 8/9. Coordinates are room-local.
        private DungeonRelay KongRelay(DungeonSeal seal, string name, string instruction, Vector2 floor,
            DungeonRelay previous, params DungeonSeal[] required)
        {
            var v=Draw(name,"RC2Lever"+seal.Element+"Off",floor+Vector2.up*.34f,new Vector2(.56f,.68f),6);
            var relay=v.gameObject.AddComponent<DungeonRelay>();relay.Setup(run,seal,floor.y);
            relay.ConfigureKong(name,instruction,previous,required);seal.RequireRelay(relay);
            TutorialMark(floor+Vector2.up*1.4f,name+" • "+instruction);
            return relay;
        }
        private void BuildKongCircuit(DungeonRoom room,int n,float start,float roomWidth)
        {
            var s=room.Seals;
            if(n==0)
            {
                s[0].ConfigureKongRelayOrder();
                TutorialMark(new Vector2(start+2,1.65f),"Mạch khởi động: R1 kho cao → R2 hầm → R3 tầng xa → R4 hành lang.");
                if(level==8)
                {
                    var a=KongRelay(s[2],"A • Bóng tối","Neo B02 Lửa trước",new Vector2(start+28.1f,2.5f),null,s[1]);
                    KongRelay(s[4],"B • Gió","Bật A, neo B04 Từ tính",new Vector2(start+39.4f,0),a,s[3]);
                    KongSecret(room,s[4],start,4.4f,90,"Kho bí mật Vực Ma Thuật");
                }
                else
                {
                    var a=KongRelay(s[2],"A • Từ tính","Neo B01 Đá và B02 Băng",new Vector2(start+28.1f,2.3f),null,s[0],s[1]);
                    s[3].RequireKongSeal(s[2]);s[4].RequireKongSeal(s[2]);
                    KongRelay(s[5],"B • Gió","Bật A, neo B04 Ánh sáng và B05 Gỗ",new Vector2(start+40.0f,0),a,s[3],s[4]);
                    TutorialMark(new Vector2(start+32,1.6f),"Sau Từ tính: hai nhánh Ánh sáng và Gỗ, thứ tự tùy chọn.");
                }
            }
            else
            {
                if(level==8)
                {
                    var a=KongRelay(s[2],"C • Băng","Neo B07 Lửa trước",new Vector2(start+29.2f,0),null,s[1]);
                    KongRelay(s[4],"D • Gỗ","Bật C, neo B09 Đá",new Vector2(start+40.3f,0),a,s[3]);
                    var hazard=Draw("KONG • Cột sét phụ","P4StormWarning",new Vector2(start+roomWidth+7.5f,1.9f),new Vector2(1.44f,3.8f),8);
                    hazard.gameObject.AddComponent<KongArenaHazard>().Setup(room);
                    TutorialMark(new Vector2(start+roomWidth+2,1.5f),"Pha 2: cột sét giữa 2 ấn chỉ hoạt động khi giáp đã vỡ. Né dải cảnh báo.");
                }
                else
                {
                    var a=KongRelay(s[2],"C • Sét","Neo B08 Băng trước",new Vector2(start+29.2f,0),null,s[1]);
                    KongRelay(s[4],"D • Bóng tối","Bật C, neo B10 Đá",new Vector2(start+40.3f,0),a,s[3]);
                    KongSecret(room,s[4],start,4.4f,150,"Kho báu Cổ ngữ");
                }
            }
        }
        private void KongSecret(DungeonRoom room,DungeonSeal last,float start,float height,int gold,string name)
        {
            // A one-way optional loft above B01/B06, away from mirrors, gates and mandatory high decks.
            CampaignDeck(name,start+13f,5.4f,height);
            CampaignLadder(name+" • dây leo",start+14.6f,0,height);
            Draw(name+" • dấu cổ ngữ","DIconLight",new Vector2(start+14.6f,2.35f),Vector2.one*.36f,5,new Color(1,.85f,.45f,.85f));
            TutorialMark(new Vector2(start+14.6f,1.55f),"Dấu vàng: leo dây tới kho ẩn. Rương hiện khi đủ ấn và dọn quái.");
            CrystalBonus(room,last,new Vector2(start+16.7f,height+.52f),gold);
        }
    }
}
