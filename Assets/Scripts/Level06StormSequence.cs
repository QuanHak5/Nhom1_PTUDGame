using UnityEngine;

namespace BoxPusher
{
    [DefaultExecutionOrder(100)]
    public sealed class Level06StormSequence : MonoBehaviour
    {
        [SerializeField] private float sourceX;
        [SerializeField] private float relayX;
        [SerializeField] private float loadX;
        [SerializeField] private Vector2 bypassSpan;

        private const float InteractionRadius = .78f;
        private const float BypassTop = 1.06f;
        private const float BypassThickness = .10f;
        private static readonly string[] DeviceNames = { "Nguồn", "Rơ-le", "Tải" };

        private readonly SpriteRenderer[] devices = new SpriteRenderer[DeviceNames.Length];
        private DungeonRun run;
        private DungeonSeal powerSeal;
        private GameObject bypass;
        private DungeonTutorialMark deviceHint;
        private Sprite leverOff;
        private Sprite leverOn;
        private int nextDevice;
        private int hintedDevice = -1;

        private void Start()
        {
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 5 || !run.Hero || run.Rooms.Count == 0 ||
                run.Rooms[0].Seals.Count == 0 || bypassSpan.x >= bypassSpan.y)
                return;

            powerSeal = run.Rooms[0].Seals[0];
            if (!powerSeal || powerSeal.Element != Rune.Storm)
                return;

            leverOff = DemoArt.GetSprite("RC2LeverStormOff");
            leverOn = DemoArt.GetSprite("RC2LeverStormOn");
            float[] positions = { sourceX, relayX, loadX };
            for (int i = 0; i < devices.Length; i++)
            {
                var lever = Place(DeviceNames[i], new Vector2(positions[i], .34f));
                devices[i] = DemoArt.Paint(lever, "RC2LeverStormOff", new Vector2(.56f, .68f), 6);
            }

            var clue = Place("Gợi ý mạch điện", new Vector2(loadX, 2.45f));
            clue.AddComponent<DungeonTutorialMark>().Setup(run,
                "Mạch phụ lấy điện từ ấn Sét B01.\nNguồn cấp rơ-le, rơ-le cấp tải.");

            deviceHint = Place("Tương tác thiết bị", Vector2.zero).AddComponent<DungeonTutorialMark>();
            deviceHint.enabled = false;

            Vector2 deckSize = new(bypassSpan.y - bypassSpan.x, BypassThickness);
            bypass = Place("Lối phụ vượt vùng điện",
                new Vector2((bypassSpan.x + bypassSpan.y) * .5f, BypassTop - BypassThickness * .5f));
            bypass.SetActive(false);
            DemoArt.Paint(bypass, "DTileStorm", deckSize, 3, new Color(.72f, .88f, 1f), true);
            var deck = bypass.AddComponent<BoxCollider2D>();
            deck.size = deckSize;
            deck.usedByEffector = true;
            bypass.AddComponent<PlatformEffector2D>().useOneWay = true;
        }

        private void Update()
        {
            if (!bypass || !run.Active || bypass.activeSelf)
                return;

            if (DungeonKeys.Down(12))
            {
                if (nextDevice > 0)
                    ResetSequence();
                return;
            }

            int device = NearbyDevice();
            if (device != hintedDevice)
            {
                hintedDevice = device;
                deviceHint.enabled = device >= 0;
                if (device >= 0)
                {
                    deviceHint.transform.position = devices[device].transform.position + Vector3.up * .61f;
                    deviceHint.Setup(run, $"{DungeonKeys.Text(5)} • {DeviceNames[device]}");
                }
            }

            if (device >= 0 && DungeonKeys.Down(5))
                Activate(device);
        }

        private int NearbyDevice()
        {
            if (!run.Hero.Grounded || run.Hero.HeldBox || run.Carrying)
                return -1;

            Vector2 hero = run.Hero.transform.position;
            float closest = InteractionRadius * InteractionRadius;
            int found = -1;
            for (int i = 0; i < devices.Length; i++)
            {
                float distance = ((Vector2)devices[i].transform.position - hero).sqrMagnitude;
                if (distance > closest)
                    continue;
                closest = distance;
                found = i;
            }
            return found;
        }

        private void Activate(int device)
        {
            // The main seal already guarantees the correct, charged B01 box.
            if (!powerSeal.Lit)
            {
                run.Notice("Mạch phụ chưa có điện. Hãy neo hộp Sét B01 vào ấn chính.");
                return;
            }

            if (device != nextDevice)
            {
                ResetSequence();
                DemoAudio.Play("Warn");
                run.Notice("Sai thứ tự. Mạch đã ngắt, hãy bắt đầu lại từ Nguồn.");
                return;
            }

            devices[device].sprite = leverOn;
            nextDevice++;
            run.Burst(devices[device].transform.position, DungeonDesign.RuneColor(Rune.Storm));
            if (nextDevice == devices.Length)
            {
                bypass.SetActive(true);
                deviceHint.enabled = false;
                DemoAudio.Play("V11Awaken");
                run.Notice("Đã mở lối phụ. Nhảy lên bệ từ hai bên để vượt vùng điện.");
                return;
            }

            DemoAudio.Play("Rune");
            run.Notice($"{DeviceNames[device]} đã có điện ({nextDevice}/{devices.Length}).");
        }

        private void ResetSequence()
        {
            nextDevice = 0;
            foreach (var device in devices)
                device.sprite = leverOff;
        }

        private GameObject Place(string name, Vector2 position)
        {
            var item = new GameObject("Level06 • " + name);
            item.transform.SetParent(transform, false);
            item.transform.position = position;
            return item;
        }
    }
}
