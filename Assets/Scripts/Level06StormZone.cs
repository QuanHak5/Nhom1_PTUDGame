using UnityEngine;

namespace BoxPusher
{
    // Handle the authored reset binding after DungeonRun has processed its overlays.
    [DefaultExecutionOrder(100)]
    public sealed class Level06StormZone : MonoBehaviour
    {
        [SerializeField] private Vector2 xRange;

        private const float SafeDuration = 2.3f;
        private const float WarningDuration = 1.3f;
        private const float LiveDuration = .85f;
        private const float DamageHeight = .95f;
        private const float CueDistance = 5f;

        private enum Phase { Safe, Warning, Live }

        private DungeonRun run;
        private Rect danger;
        private SpriteRenderer floorMark;
        private SpriteRenderer warning;
        private SpriteRenderer discharge;
        private DungeonTutorialMark status;
        private Phase phase;
        private float remaining;

        private void Start()
        {
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 5 || !run.Hero || xRange.x >= xRange.y)
                return;

            danger = Rect.MinMaxRect(xRange.x, 0f, xRange.y, DamageHeight);
            float center = danger.center.x;
            floorMark = Draw("Vạch vùng điện", "Solid", new Vector2(center, .035f), .07f);
            warning = Draw("Tam giác cảnh báo điện", "DWarning", new Vector2(center, .20f), .40f);
            discharge = Draw("Phóng điện", "DHazardStorm", danger.center, danger.height);

            var label = new GameObject("Trạng thái vùng điện");
            label.transform.SetParent(transform, false);
            label.transform.position = new Vector2(center, 1.38f);
            status = label.AddComponent<DungeonTutorialMark>();
            EnterPhase(Phase.Safe);
        }

        private void Update()
        {
            if (!status || !run.Active)
                return;

            if (DungeonKeys.Down(12))
            {
                EnterPhase(Phase.Safe);
                return;
            }

            remaining -= Time.deltaTime;
            // Start each phase with its full duration, even after a slow frame.
            if (remaining <= 0f)
                EnterPhase(phase == Phase.Safe ? Phase.Warning : phase == Phase.Warning ? Phase.Live : Phase.Safe);

            if (phase == Phase.Live && danger.Contains((Vector2)run.Hero.transform.position))
                run.Damage(1, danger.center.x);
        }

        private void EnterPhase(Phase next)
        {
            phase = next;
            (float duration, Color32 color, string message, string cue) = next switch
            {
                Phase.Warning => (WarningDuration, new Color32(255, 197, 79, 255), "CẢNH BÁO • Dừng ngoài vạch", "Warn"),
                Phase.Live => (LiveDuration, new Color32(202, 148, 255, 255), "CÓ ĐIỆN • Chờ tắt", "CastStorm"),
                _ => (SafeDuration, new Color32(85, 218, 185, 255), "AN TOÀN • Có thể đi qua", null)
            };
            remaining = duration;
            floorMark.color = color;
            warning.enabled = next == Phase.Warning;
            discharge.enabled = next == Phase.Live;
            status.Setup(run, message);

            if (cue != null && ((Vector2)run.Hero.transform.position - danger.center).sqrMagnitude <= CueDistance * CueDistance)
                DemoAudio.Play(cue);
        }

        private SpriteRenderer Draw(string name, string art, Vector2 at, float height)
        {
            var visual = new GameObject("Level06 • " + name);
            visual.transform.SetParent(transform, false);
            visual.transform.position = at;
            return DemoArt.Paint(visual, art, new Vector2(danger.width, height), 4);
        }
    }
}
