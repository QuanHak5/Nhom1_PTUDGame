using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    // Read the ferry's motion and add cargo support after Player has applied its push.
    [DefaultExecutionOrder(100)]
    public sealed class Level06FerryCargo : MonoBehaviour
    {
        private const float PickupOffset = 1.70f;
        private const float SpawnInset = .80f;
        private const float DeliveryInset = 1.85f;
        private const float FallHeight = -1.2f;
        private const float RewardShelfTop = 2.70f;
        private const float RewardShelfThickness = .22f;
        private const int RewardGold = 40;

        private static readonly Color32 Ready = new(107, 240, 173, 255);
        private static readonly Color32 Waiting = new(255, 189, 89, 255);

        private DungeonRun run;
        private DungeonRoom departure;
        private DungeonFerry ferry;
        private Rigidbody2D ferryBody;
        private Box cargo;
        private Rigidbody2D cargoBody;
        private Vector2 cargoSize;
        private Vector2 spawn;
        private float leftBank, rightBank, deckHalfWidth, deckTopOffset, deliveryX;
        private DungeonTutorialMark westSign, eastSign;
        private SpriteRenderer deckMark, deliveryMark;
        private readonly List<Collider2D> spawnHits = new();
        private bool started, waitingForCargo, ridingEast, crossed, delivered;

        private static KeyCode RecallKey => DungeonKeys.Alias(KeyCode.U) ? KeyCode.U :
            DungeonKeys.Alias(KeyCode.Backspace) ? KeyCode.Backspace : KeyCode.None;

        private bool AtWestDock => Mathf.Abs(ferry.CarrySpeed) < .01f &&
            ferryBody.position.x - deckHalfWidth <= leftBank + .02f;
        private bool AtEastDock => Mathf.Abs(ferry.CarrySpeed) < .01f &&
            ferryBody.position.x + deckHalfWidth >= rightBank - .02f;

        private void Start()
        {
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 5 || !run.Hero || run.Rooms.Count < 2)
                return;

            ferry = GetComponentInChildren<DungeonFerry>();
            if (!ferry)
                return;

            departure = run.Rooms[0];
            leftBank = departure.EndX;
            rightBank = run.Rooms[1].StartX;
            ferryBody = ferry.GetComponent<Rigidbody2D>();
            var deck = ferry.GetComponent<BoxCollider2D>();
            deckHalfWidth = deck.size.x * .5f;
            deckTopOffset = deck.offset.y + deck.size.y * .5f;

            spawn = new Vector2(leftBank - SpawnInset, LevelCatalog.CrateHalfSize + .03f);
            deliveryX = rightBank + DeliveryInset;
            cargo = SceneFactory.CreateActor(SceneFactory.BoxPrefab, transform).GetComponent<Box>();
            cargo.gameObject.name = "Level06 • Hộp hàng tùy chọn";
            cargoBody = cargo.GetComponent<Rigidbody2D>();
            cargoSize = cargo.GetComponent<BoxCollider2D>().size;
            cargo.gameObject.SetActive(false);

            westSign = Sign("Bến trái", new Vector2(leftBank - PickupOffset, 1.08f));
            eastSign = Sign("Bến phải", new Vector2(rightBank + .90f, 1.35f));
            deckMark = PaintMark("Vạch đặt hộp trên bè", ferry.transform,
                new Vector2(deck.offset.x, deckTopOffset + .03f));
            deliveryMark = PaintMark("Ô nhận hàng", transform, new Vector2(deliveryX, .04f));
            UpdateSigns();
        }

        private void Update()
        {
            if (!cargo || !run.Active)
                return;

            Vector2 hero = run.Hero.transform.position;
            if (!started && departure.Open && run.Hero.Grounded && hero.y < 1f &&
                Mathf.Abs(hero.x - (leftBank - PickupOffset)) <= .82f && DungeonKeys.Down(5))
            {
                started = true;
                waitingForCargo = true;
            }

            if (started && !delivered)
            {
                KeyCode recall = RecallKey;
                bool nearCrossing = hero.x >= leftBank - 4f && hero.x <= rightBank + 4f;
                bool reset = DungeonKeys.Down(12);
                bool callBack = nearCrossing && recall != KeyCode.None && Input.GetKeyDown(recall);
                if (reset || callBack)
                {
                    RecallCargo();
                    if (callBack && !reset)
                        run.Notice("Đã gọi hộp về bến trái. Nếu ô nhận bị chắn, hãy dời ra.");
                }
                if (waitingForCargo)
                    TryPlaceCargo();
            }

            UpdateSigns();
        }

        private void FixedUpdate()
        {
            if (!cargo || !cargo.gameObject.activeSelf || !run.Active)
                return;

            Vector2 position = cargoBody.position;
            if (position.y < FallHeight)
            {
                RecallCargo();
                run.Notice("Hộp rơi. Hộp hàng sẽ trở lại bến trái khi ô nhận hộp trống.");
                return;
            }

            Vector2 boat = ferryBody.position;
            float halfHeight = cargoSize.y * .5f;
            float bottom = position.y - halfHeight;
            float deckTop = boat.y + deckTopOffset;
            float step = deckTop - bottom;
            // Square cargo can catch the small raised lip where the original deck overlaps the shore.
            if (AtWestDock && run.Hero.HeldBox == cargo && cargoBody.linearVelocityX > 0f &&
                position.x < leftBank && position.x + cargoSize.x * .5f >= boat.x - deckHalfWidth - .06f &&
                step > 0f && step <= .045f)
            {
                cargoBody.position = position = new Vector2(position.x, deckTop + halfHeight);
                bottom = deckTop;
            }

            bool onDeck = Mathf.Abs(bottom - deckTop) <= .09f &&
                Mathf.Abs(position.x - boat.x) <= deckHalfWidth - cargoSize.x * .5f + .04f &&
                cargoBody.linearVelocityY <= .15f;
            if (onDeck)
            {
                float push = run.Hero.HeldBox == cargo ? cargoBody.linearVelocityX : 0f;
                cargoBody.linearVelocityX = push + ferry.CarrySpeed;
                if (ferry.CarrySpeed > .01f)
                    ridingEast = true;
                if (ridingEast && AtEastDock)
                    crossed = true;
            }
            else if (!crossed)
            {
                ridingEast = false;
            }

            if (crossed && Mathf.Abs(position.x - deliveryX) <= .42f && Mathf.Abs(bottom) <= .09f)
            {
                delivered = true;
                if (run.Hero.HeldBox == cargo)
                    run.Hero.DropHeld();
                cargo.gameObject.SetActive(false);
                OpenRewardRoute();
            }
        }

        private void OpenRewardRoute()
        {
            var ladder = PlaceAt("Dây leo lối thưởng", new Vector2(deliveryX, RewardShelfTop * .5f));
            DemoArt.Paint(ladder, "RC2Vine", new Vector2(.42f, RewardShelfTop), 5, null, true);
            run.LaddersV12.Add(new Vector3(deliveryX, .55f, RewardShelfTop + .60f));

            Vector2 shelfSize = new(1.65f, RewardShelfThickness);
            var shelf = PlaceAt("Bệ thưởng bến phải",
                new Vector2(deliveryX + .15f, RewardShelfTop - RewardShelfThickness * .5f));
            DemoArt.Paint(shelf, "DTileStorm", shelfSize, 3, null, true);
            var deck = shelf.AddComponent<BoxCollider2D>();
            deck.size = shelfSize;
            deck.usedByEffector = true;
            shelf.AddComponent<PlatformEffector2D>().useOneWay = true;

            var reward = PlaceAt("Rương thưởng bến phải", new Vector2(deliveryX + .48f, RewardShelfTop + .56f));
            DemoArt.Paint(reward, "V11ChestRare", new Vector2(1.02f, 1.12f), 4);
            var chest = reward.AddComponent<DungeonBonusChest>();
            // Delivery already requires clearing the departure room.
            chest.Setup(run, RewardGold, departure);
            run.BonusChests.Add(chest);

            run.Burst(new Vector2(deliveryX, .55f), Ready);
            DemoAudio.Play("V11Awaken");
            run.Notice("Đã giao hộp. Dây leo ở ô nhận dẫn lên rương thưởng!");
        }

        private void RecallCargo()
        {
            if (run.Hero.HeldBox == cargo)
                run.Hero.DropHeld();
            cargo.gameObject.SetActive(false);
            ridingEast = crossed = false;
            waitingForCargo = true;
        }

        private void TryPlaceCargo()
        {
            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.OverlapBox(spawn, cargoSize * .94f, 0f, filter, spawnHits);
            if (spawnHits.Count > 0)
                return;

            cargo.transform.position = spawn;
            cargo.gameObject.SetActive(true);
            cargoBody.position = spawn;
            cargoBody.linearVelocity = Vector2.zero;
            cargoBody.angularVelocity = 0f;
            waitingForCargo = false;
        }

        private void UpdateSigns()
        {
            string grab = DungeonKeys.Text(5);
            string recall = RecallKey == KeyCode.None ? DungeonKeys.Text(12) : RecallKey.ToString();
            string west = !departure.Open ? "Chở hộp tùy chọn • mở cổng trước" :
                delivered ? "Đã giao hộp ở bến phải" :
                !started ? $"{grab} • Nhận hộp chở bè (tùy chọn)" :
                waitingForCargo ? "Hộp sẽ về bến trái • lùi khỏi ô nhận" :
                AtWestDock ? $"Bè cập bến • giữ {grab} đẩy hộp tới vạch giữa, rồi thả" :
                $"Chờ bè cập bến trái • {recall} gọi lại hộp";
            string east = delivered ? $"Lối thưởng • giữ {DungeonKeys.Text(21)} ở vạch xanh để leo" :
                crossed && AtEastDock ? $"Bè cập bến • giữ {grab} đẩy hộp xuống ô nhận" :
                $"Chờ bè cập sát bờ rồi đẩy xuống • {recall} gọi lại hộp";
            westSign.Setup(run, west);
            eastSign.Setup(run, east);
            eastSign.enabled = started;
            deckMark.enabled = started && !delivered;
            deckMark.color = AtWestDock || AtEastDock ? Ready : Waiting;
            deliveryMark.enabled = started;
            deliveryMark.color = delivered || (crossed && AtEastDock) ? Ready : Waiting;
        }

        private DungeonTutorialMark Sign(string name, Vector2 at)
        {
            return PlaceAt(name, at).AddComponent<DungeonTutorialMark>();
        }

        private GameObject PlaceAt(string name, Vector2 at)
        {
            var item = new GameObject("Level06 • " + name);
            item.transform.SetParent(transform, false);
            item.transform.position = at;
            return item;
        }

        private static SpriteRenderer PaintMark(string name, Transform parent, Vector2 at)
        {
            var mark = new GameObject("Level06 • " + name);
            mark.transform.SetParent(parent, false);
            mark.transform.localPosition = at;
            return DemoArt.Paint(mark, "Solid", new Vector2(.84f, .07f), 4);
        }
    }
}
