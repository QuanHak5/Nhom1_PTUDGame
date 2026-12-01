using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    public sealed class Level05GolemTelegraph : MonoBehaviour
    {
        private const float LanePreviewLength = 7.5f;
        private const float ShockwaveTop = .45f;
        private const float ShockwaveBottom = -1.1f;
        private static readonly Color32 WarningEdge = new(255, 196, 104, 255);

        private DungeonRun run;
        private DungeonRoom room;
        private DungeonEnemy golem;
        private SpriteRenderer bossView;
        private SpriteRenderer campaignWarning;
        private Sprite windSprite;
        private Sprite legacyWarningSprite;

        private GameObject warningRoot;
        private SpriteRenderer alert;
        private SpriteRenderer areaOutline;
        private SpriteRenderer waveFill;
        private SpriteRenderer waveEdge;
        private readonly SpriteRenderer[] lanes = new SpriteRenderer[7];
        private readonly List<DungeonFx> effects = new();
        private bool windingUp;

        private void Start()
        {
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 4 || run.Rooms.Count < 2)
                return;

            room = run.Rooms[1];
            golem = room.Enemies.Find(enemy => enemy && enemy.IsBoss);
            if (!golem)
                return;

            bossView = golem.GetComponent<SpriteRenderer>();
            var campaignMarker = golem.transform.Find("Boss strike telegraph");
            if (campaignMarker)
                campaignWarning = campaignMarker.GetComponent<SpriteRenderer>();
            windSprite = DemoArt.GetSprite("P20V08BossFireWind");
            legacyWarningSprite = DemoArt.GetSprite("DWarning");
            if (!bossView || !windSprite)
                return;

            warningRoot = new GameObject("Level05 • Báo đòn Golem Lửa");
            warningRoot.transform.SetParent(transform, false);
            warningRoot.SetActive(false);
            alert = CreateVisual("Dấu hiệu lấy đà", "P20Warning", 12, WarningEdge);
            areaOutline = CreateVisual("Viền vùng nổ", "P4WarningRing", 12, WarningEdge);
            waveFill = CreateVisual("Vùng địa chấn", "Solid", 5, new Color32(247, 94, 49, 78));
            waveEdge = CreateVisual("Mép trên địa chấn", "DWarning", 12, WarningEdge);
            for (int i = 0; i < lanes.Length; i++)
                lanes[i] = CreateVisual("Hướng cầu lửa", "Solid", 11, new Color32(255, 169, 78, 200));
        }

        private void LateUpdate()
        {
            if (!warningRoot)
                return;

            // The wind sprite separates the real windup from recovery in AttackBusy20.
            bool isWindup = golem && golem.Alive && room.BossReady &&
                golem.AttackBusy20 && bossView.sprite == windSprite;
            if (isWindup && !windingUp)
                CaptureWarning();
            windingUp = isWindup;
            warningRoot.SetActive(isWindup && run.Active);
        }

        private void CaptureWarning()
        {
            Vector2 origin = golem.transform.position;
            alert.transform.position = origin + Vector2.up * 1.55f;
            alert.size = Vector2.one * .48f;
            areaOutline.enabled = waveFill.enabled = waveEdge.enabled = false;
            foreach (var lane in lanes)
                lane.enabled = false;

            // The persistent marker has the authored center and bounds of both area strikes.
            if (campaignWarning && campaignWarning.enabled)
            {
                areaOutline.transform.SetPositionAndRotation(campaignWarning.transform.position,
                    campaignWarning.transform.rotation);
                areaOutline.size = campaignWarning.size;
                areaOutline.enabled = true;
                return;
            }

            float legacyWidth = GetLegacyWarningWidth(origin + Vector2.down * .55f);
            if (legacyWidth > 3f)
            {
                float height = ShockwaveTop - ShockwaveBottom;
                waveFill.transform.position = origin + Vector2.up * ((ShockwaveTop + ShockwaveBottom) * .5f);
                waveFill.size = new Vector2(legacyWidth, height);
                waveFill.enabled = true;
                waveEdge.transform.position = origin + Vector2.up * ShockwaveTop;
                waveEdge.size = new Vector2(legacyWidth, .23f);
                waveEdge.enabled = true;

                Vector2 launch = origin + Vector2.down * .25f;
                ShowLane(lanes[0], launch, Vector2.left);
                ShowLane(lanes[1], launch, Vector2.right);
            }
            else if (legacyWidth > 0f)
            {
                // Aim at the player position sampled when the windup begins, like the boss.
                Vector2 aim = ((Vector2)run.Hero.transform.position - origin).normalized;
                if (aim.sqrMagnitude < .01f)
                    aim = bossView.flipX ? Vector2.left : Vector2.right;
                int count = golem.HP <= golem.MaxHP / 2 ? 7 : 5;
                for (int i = 0; i < count; i++)
                    ShowLane(lanes[i], origin, Quaternion.Euler(0f, 0f, (i - (count - 1) * .5f) * 15f) * aim);
            }
        }

        private float GetLegacyWarningWidth(Vector2 position)
        {
            // Read the pooled marker once, before its fade can end ahead of the windup.
            run.GetComponentsInChildren(false, effects);
            foreach (var effect in effects)
            {
                if (((Vector2)effect.transform.position - position).sqrMagnitude > .09f)
                    continue;
                var view = effect.GetComponent<SpriteRenderer>();
                if (view && view.sprite == legacyWarningSprite)
                    return view.size.x;
            }
            return 0f;
        }

        private void ShowLane(SpriteRenderer view, Vector2 from, Vector2 direction)
        {
            float length = LanePreviewLength;
            if (Mathf.Abs(direction.x) > .001f)
                length = Mathf.Min(length, ((direction.x > 0 ? room.EndX : room.StartX) - from.x) / direction.x);
            length = Mathf.Max(0f, length);
            length *= Mathf.Clamp01(run.WallFraction(from, from + direction * length));
            if (length < .08f)
                return;

            view.transform.position = from + direction * (length * .5f);
            view.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            view.size = new Vector2(length, .065f);
            view.enabled = true;
        }

        private SpriteRenderer CreateVisual(string name, string art, int order, Color color)
        {
            var visual = new GameObject(name);
            visual.transform.SetParent(warningRoot.transform, false);
            return DemoArt.Paint(visual, art, Vector2.one, order, color);
        }

        private void OnDisable()
        {
            if (warningRoot)
                warningRoot.SetActive(false);
        }
    }
}
