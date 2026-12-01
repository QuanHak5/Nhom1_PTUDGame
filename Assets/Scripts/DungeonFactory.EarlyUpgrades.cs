using UnityEngine;

namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        private static readonly Color RouteColor = new Color32(111, 223, 198, 255);
        private static readonly Color TreasureColor = new Color32(250, 204, 109, 255);

        private void BuildForgottenGateExtras(DungeonRoom first, DungeonRoom second, DungeonSeal bridgeSeal,
            DungeonRelay bridgeLever, DungeonSeal secondSeal, DungeonSeal thirdSeal)
        {
            var lessons = new DungeonEarlyGuidance();
            run.EarlyGuidance = lessons;
            string push = "Giữ " + DungeonKeys.Text(5) + " + " + DungeonKeys.Text(0) + "/" +
                DungeonKeys.Text(1) + " để đẩy hoặc kéo hộp Gỗ.";
            string climb = DungeonKeys.Text(21) + "/" + DungeonKeys.Text(3) + " để leo dây.";
            string interact = run.LegacyControls ? DungeonKeys.Text(18) : "Chuột trái";
            lessons.Add(bridgeSeal.PuzzleCrate.transform, 1.7f, push, () => !bridgeSeal.PuzzleCrate.Sealed);
            lessons.Add(bridgeSeal.transform, 1.55f,
                "Đặt hộp Gỗ lên ấn, thả phím " + DungeonKeys.Text(5) + " rồi chờ ấn sáng.", () => !bridgeSeal.Lit);
            lessons.Add(Obj("Gợi ý chân dây leo", new Vector2(7.5f, .6f)).transform, 1.25f, climb);
            lessons.Add(bridgeLever.transform, 1.35f,
                interact + " khi đứng cạnh cần gạt để cấp điện cho ấn.", () => !bridgeLever.Lit);
            AddSealLesson(lessons, secondSeal, push);
            AddSealLesson(lessons, thirdSeal, push);

            EarlyMarker("L01 • hướng tới cầu", new Vector2(12.72f, 1.55f), RouteColor, 90f);
            EarlyMarker("L01 • hướng tới cửa cuối", new Vector2(28.65f, 1.52f), RouteColor, 90f);
            EarlyFeedback("L01 • phản hồi ấn cầu", bridgeSeal.transform.position, () => bridgeSeal.Lit, TreasureColor);
            EarlyFeedback("L01 • phản hồi ấn phòng 2 trái", secondSeal.transform.position, () => secondSeal.Lit, TreasureColor);
            EarlyFeedback("L01 • phản hồi ấn phòng 2 phải", thirdSeal.transform.position, () => thirdSeal.Lit, TreasureColor);
            EarlyFeedback("L01 • phản hồi cổng 1", new Vector2(14.3f, 1.55f), () => first.Open, RouteColor);
            EarlyFeedback("L01 • phản hồi cổng 2", new Vector2(30f, 1.55f), () => second.Open, RouteColor);

            CampaignDeck("L01-STEP • bậc nhánh cao", 5.72f, .90f, 2.23f);
            CampaignDeck("L01-LOFT • sàn kho bị quên", .90f, 4.52f, 2.84f);
            EarlyMarker("L01 • dấu đường thử thách", new Vector2(7.08f, 2.45f), TreasureColor, -90f);
            EarlyMarker("L01 • dấu bậc hẹp", new Vector2(6.12f, 2.68f), TreasureColor, 0f);
            var optional = CrystalBox(first, "L01-OPT", Rune.Wood,
                new Vector2(3.76f, 2.84f), new Vector2(2.22f, 2.84f), optional: true,
                placement: DungeonPositionId.BonusWoodCrate, minX: 3.48f, maxX: 3.90f);
            var lever = CrystalRelay(optional, "L01-OPT-LEVER • cần kho bị quên", new Vector2(4.73f, 2.84f));
            lessons.Add(lever.transform, 1.3f, interact + " để bật ấn của kho tùy chọn.", () => !lever.Lit);
            lessons.Add(optional.PuzzleCrate.transform, 1.35f, push, () => !optional.Lit);
            lessons.Add(optional.transform, 1.1f, "Đưa hộp phụ lên ấn để hiện bệ kho.", () => !optional.Lit);
            var shelf = Draw("L01-SECRET-SHELF", "P4Bridge", new Vector2(2.62f, 3.64f),
                new Vector2(2.55f, .22f), 3, null, true);
            var shelfCollider = shelf.gameObject.AddComponent<BoxCollider2D>();
            shelfCollider.size = shelf.size;
            shelfCollider.usedByEffector = true;
            shelf.gameObject.AddComponent<PlatformEffector2D>().useOneWay = true;
            shelf.gameObject.AddComponent<DungeonSealReward>().Setup(run, optional,
                notice: "Kho bị quên đã hiện bệ. Nhảy lên lấy thưởng.");
            CrystalBonus(first, optional, new Vector2(2.60f, 4.25f), 22,
                DungeonPositionId.UpperReward, 2.16f, 2.95f).name = "L01-SECRET-CHEST";
        }

        private void AddSealLesson(DungeonEarlyGuidance lessons, DungeonSeal seal, string push)
        {
            lessons.Add(seal.PuzzleCrate.transform, 1.35f, push, () => !seal.PuzzleCrate.Sealed);
            lessons.Add(seal.transform, 1.10f, "Đưa hộp đúng ấn rồi chờ hộp đứng yên.", () => !seal.Lit);
        }

        private void BuildMossRuinsExtras(DungeonRoom first, DungeonRoom second, DungeonRelay cellarLever,
            float low, float high)
        {
            Vector2 sideFloor = new Vector2(11.78f, low);
            var side = Draw("L02-CELLAR-RELAY", "RC2LeverWoodOff", sideFloor + Vector2.up * .34f,
                new Vector2(.56f, .68f), 6).gameObject.AddComponent<DungeonRelay>();
            side.SetupSideRelay(run, cellarLever, low);
            var cellarChest = CrystalBonus(first, null, new Vector2(9.27f, low + .52f), 18,
                DungeonPositionId.CellarReward, 9.05f, 9.51f);
            cellarChest.name = "L02-CELLAR-CHEST";
            cellarChest.RequiredRelay = side;
            EarlyMarker("L02 • dấu mạch phụ trong hầm", new Vector2(sideFloor.x, low + 1.02f), TreasureColor, 0f);

            // The regular route stays on its original floor. The copper marks are optional.
            EarlyMarker("L02 • tiếp tục theo sàn chính", new Vector2(37.0f, 1.1f), RouteColor, 90f);
            CampaignDeck("L02-LAUNCH • bệ đà", 35f, 1.55f, high);
            SpawnCrystalCrate("L02-OPT", Rune.Wood, new Vector2(35.37f, high),
                DungeonPositionId.BonusWoodCrate, 35.27f, 35.63f);
            const float launchX = 35.86f;
            EarlyMarker("L02 • dấu đặt hộp lấy đà", new Vector2(launchX, high + .22f), TreasureColor, 0f);
            TutorialMark(new Vector2(35.50f, high + 1.1f),
                "Nhánh cao • đặt hộp lên dấu, đứng trên hộp, nhảy rồi " + DungeonKeys.Text(4) + " sang phải.");
            CampaignDeck("L02-SECRET • ban công rêu", 38.12f, 1.42f, 3.56f);
            EarlyMarker("L02 • mép đáp ban công", new Vector2(38.35f, 3.91f), TreasureColor, 90f);
            CrystalBonus(second, null, new Vector2(39.08f, 4.08f), 30,
                DungeonPositionId.UpperReward, 38.75f, 39.16f).name = "L02-HIGH-CHEST";

            // The loot still comes from the original carrier and opens the original cage.
            EarlyMarker("L02 • dấu leo tới chìa", new Vector2(28.62f, 1.18f), TreasureColor, 180f);
            EarlyMarker("L02 • dấu kho chìa", new Vector2(32f, high + 1.17f), TreasureColor, 0f);
            var glow = Draw("L02-KEY-GLOW", "V09Light", new Vector2(32f, high + .61f),
                new Vector2(1.45f, 1.23f), 3, new Color(1f, .73f, .24f, .28f));
            glow.gameObject.AddComponent<DungeonGlow>().Setup(.28f);
        }

        private void EarlyMarker(string label, Vector2 point, Color color, float rotation)
        {
            // The pickup marker's unrotated triangle points down.
            var sign = Draw(label, "V12PickupMarker", point, new Vector2(.35f, .29f), 5, color);
            sign.transform.rotation = Quaternion.Euler(0f, 0f, rotation);
        }

        private void EarlyFeedback(string label, Vector2 point, System.Func<bool> ready, Color color)
        {
            Obj(label, point).AddComponent<DungeonEarlyFeedback>().Setup(run, ready, color);
        }
    }
}
