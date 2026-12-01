using UnityEngine;

namespace BoxPusher
{
    public sealed class Level05IceBridge : MonoBehaviour
    {
        [SerializeField] private Vector2 runePosition;
        [SerializeField] private Vector2 bridgeSpan;
        [SerializeField] private float bridgeTop;

        private const float ActivationRadius = .6f;
        private const float DeckThickness = .22f;
        private const int RewardGold = 35;

        private DungeonRun run;
        private DungeonRuneBox frostBox;
        private GameObject bridge;
        private SpriteRenderer marker;
        private DungeonTutorialMark hint;

        private void Start()
        {
            // DemoScene builds the rooms in Awake.
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 4 || run.Rooms.Count == 0 ||
                run.Rooms[0].Seals.Count == 0 || bridgeSpan.x >= bridgeSpan.y)
                return;

            frostBox = run.Rooms[0].Seals[0].PuzzleCrate;
            if (!frostBox || frostBox.Element != Rune.Frost)
                return;

            Vector2 deckSize = new(bridgeSpan.y - bridgeSpan.x, DeckThickness);
            Vector2 deckCenter = new((bridgeSpan.x + bridgeSpan.y) * .5f, bridgeTop - DeckThickness * .5f);
            bridge = new GameObject("Level05 • Cầu Băng phụ");
            bridge.SetActive(false);
            bridge.transform.SetParent(transform, false);
            bridge.transform.position = deckCenter;
            DemoArt.Paint(bridge, "DTileIce", deckSize, 3, new Color(.72f, .94f, 1f), true);
            var deck = bridge.AddComponent<BoxCollider2D>();
            deck.size = deckSize;
            deck.usedByEffector = true;
            bridge.AddComponent<PlatformEffector2D>().useOneWay = true;
            AddRewardSign(bridgeSpan.x + .75f, pointsLeft: false);
            AddRewardSign(bridgeSpan.y - .75f, pointsLeft: true);

            var rune = new GameObject("Level05 • Dấu mở cầu Băng phụ");
            rune.transform.SetParent(transform, false);
            rune.transform.position = runePosition;
            marker = DemoArt.Paint(rune, "DIconFrost", Vector2.one * .46f, 4, new Color(.62f, .72f, .82f));

            var prompt = new GameObject("Level05 • Hướng dẫn cầu Băng phụ");
            prompt.transform.SetParent(rune.transform, false);
            prompt.transform.localPosition = Vector3.up * .55f;
            hint = prompt.AddComponent<DungeonTutorialMark>();
            hint.Setup(run, "Lối thưởng • đưa B01 đã nạp Băng tới dấu này");
        }

        private void FixedUpdate()
        {
            if (!bridge || !run.Active || !frostBox || !frostBox.CanMove || !frostBox.Charged ||
                ((Vector2)frostBox.transform.position - runePosition).sqrMagnitude > ActivationRadius * ActivationRadius)
                return;

            bridge.SetActive(true);
            AddRewardChest();
            marker.color = DungeonDesign.RuneColor(Rune.Frost);
            hint.enabled = false;
            run.ImpactBurst(runePosition, marker.color, false, "DV06FrostHit");
            DemoAudio.Play("CastFrost");
            run.Notice("Lối thưởng đã mở. Nhảy lên cầu từ kho cao hoặc hành lang B02, rồi theo mũi tên tới rương.");
            enabled = false;
        }

        private void AddRewardSign(float x, bool pointsLeft)
        {
            var sign = new GameObject("Level05 • Mũi tên tới rương cầu Băng");
            sign.transform.SetParent(bridge.transform, false);
            sign.transform.position = new Vector2(x, bridgeTop + .85f);
            DemoArt.Paint(sign, "DArrow", new Vector2(.70f, .27f), 4,
                new Color(1f, .83f, .43f)).flipX = pointsLeft;
        }

        private void AddRewardChest()
        {
            // The shared chest interaction checks proximity even for inactive objects.
            var reward = new GameObject("Level05 • Rương thưởng cầu Băng");
            reward.transform.SetParent(bridge.transform, false);
            reward.transform.position = new Vector2(bridge.transform.position.x, bridgeTop + .56f);
            DemoArt.Paint(reward, "V11ChestRare", new Vector2(1.14f, 1.12f), 4);
            var chest = reward.AddComponent<DungeonBonusChest>();
            chest.Setup(run, RewardGold, run.Rooms[0]);
            run.BonusChests.Add(chest);
        }
    }
}
