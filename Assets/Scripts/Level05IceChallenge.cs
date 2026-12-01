using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    // The scene builds its rooms in DemoScene.Awake. Sample grabs after Player.FixedUpdate.
    [DefaultExecutionOrder(100)]
    public sealed class Level05IceChallenge : MonoBehaviour
    {
        [SerializeField] private Vector2 iceRange;

        private DungeonRun run;
        private DungeonRuneBox crate;
        private Box box;
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private PhysicsMaterial2D normalContact;
        private PhysicsMaterial2D iceContact;
        private Vector2 spawn;
        private Vector2 lastPosition;
        private Vector2? moveStart;
        private Vector2? undoPosition;
        private bool wasHandling;
        private readonly List<Collider2D> obstructions = new();

        private static KeyCode UndoKey => DungeonKeys.Alias(KeyCode.U) ? KeyCode.U :
            DungeonKeys.Alias(KeyCode.Backspace) ? KeyCode.Backspace : KeyCode.None;

        private void Start()
        {
            run = GetComponentInChildren<DungeonRun>();
            if (!run || run.Level != 4 || run.Rooms.Count == 0 || run.Rooms[0].Seals.Count == 0
                || iceRange.x >= iceRange.y)
                return;

            crate = run.Rooms[0].Seals[0].PuzzleCrate;
            if (!crate || crate.Element != Rune.Frost)
                return;

            box = crate.GetComponent<Box>();
            body = crate.GetComponent<Rigidbody2D>();
            shape = crate.GetComponent<BoxCollider2D>();
            spawn = lastPosition = body.position;
            normalContact = shape.sharedMaterial;
            iceContact = new PhysicsMaterial2D("Level05 B01 ice")
            {
                friction = 0f,
                frictionCombine = PhysicsMaterialCombine2D.Minimum
            };

            run.IceLanes20.Add(iceRange);
            float center = (iceRange.x + iceRange.y) * .5f;
            var ice = new GameObject("Level05 • Băng trơn B01");
            ice.transform.SetParent(transform, false);
            ice.transform.position = new Vector2(center, .045f);
            DemoArt.Paint(ice, "DTileIce", new Vector2(iceRange.y - iceRange.x, .16f), 2,
                new Color(.65f, .93f, 1f), true);

            var hint = new GameObject("Level05 • Hướng dẫn băng B01");
            hint.transform.SetParent(ice.transform, false);
            hint.transform.position = new Vector2(center, 1.25f);
            string undo = UndoKey == KeyCode.None ? "" : $" • {UndoKey} hoàn tác";
            hint.AddComponent<DungeonTutorialMark>().Setup(run,
                $"Giữ {DungeonKeys.Text(5)} đẩy B01 • thả tay trên băng{undo} • {DungeonKeys.Text(12)} đặt lại");
        }

        private bool Handling => run.Hero.HeldBox == box || crate.Carried;

        private bool OnMainFloor(Vector2 position) => Mathf.Abs(position.y - spawn.y) <= .09f;

        private void FixedUpdate()
        {
            if (!body)
                return;

            Vector2 position = body.position;
            bool onIce = crate.CanMove && OnMainFloor(position)
                && position.x >= iceRange.x && position.x <= iceRange.y;
            var contact = onIce ? iceContact : normalContact;
            if (shape.sharedMaterial != contact)
                shape.sharedMaterial = contact;

            TrackMovement(position);
            lastPosition = position;
        }

        private void TrackMovement(Vector2 before)
        {
            bool handling = Handling;
            if (handling && !wasHandling && OnMainFloor(before))
                moveStart = before;
            if (!handling && moveStart.HasValue)
            {
                if (HasMovedFrom(moveStart.Value))
                    undoPosition = moveStart;
                moveStart = null;
            }
            wasHandling = handling;
        }

        private bool HasMovedFrom(Vector2 position) => (body.position - position).sqrMagnitude > .0004f;

        private void LateUpdate()
        {
            if (!body || !run.Active)
                return;

            bool reset = DungeonKeys.Down(12);
            bool atSpawn = Mathf.Abs(body.position.x - spawn.x) < .01f && OnMainFloor(body.position);
            if (crate.Sealed || body.position.y < -2.6f || (atSpawn && (reset || lastPosition.y < -2.3f)))
            {
                moveStart = undoPosition = null;
                wasHandling = false;
            }
            else
            {
                // Picking up with F begins in DungeonRun.Update, between physics steps.
                TrackMovement(lastPosition);
                KeyCode undoKey = UndoKey;
                if (!reset && undoKey != KeyCode.None && Input.GetKeyDown(undoKey))
                    TryUndo();
            }
            lastPosition = body.position;
        }

        private void TryUndo()
        {
            Vector2? target = moveStart.HasValue && HasMovedFrom(moveStart.Value) ? moveStart : undoPosition;
            if (!target.HasValue || (!crate.CanMove && !crate.Carried) ||
                Vector2.Distance(run.Hero.transform.position, body.position) > 3.5f ||
                (run.Hero.HeldBox && run.Hero.HeldBox != box) || (run.Carrying && !crate.Carried))
                return;

            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.OverlapBox(target.Value + shape.offset, shape.size - Vector2.one * .04f, 0f, filter, obstructions);
            foreach (var obstacle in obstructions)
            {
                if (obstacle == shape)
                    continue;
                run.Notice("Chỗ hoàn tác B01 đang bị chắn. Hãy dời ra rồi thử lại.");
                return;
            }

            run.ReleaseHeld();
            body.position = target.Value;
            body.transform.position = target.Value;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            moveStart = undoPosition = null;
            wasHandling = false;
            run.Notice("Đã hoàn tác lượt dịch chuyển B01.");
        }

        private void OnDestroy()
        {
            if (!iceContact)
                return;
            if (run)
                run.IceLanes20.Remove(iceRange);
            if (shape && shape.sharedMaterial == iceContact)
                shape.sharedMaterial = normalContact;
            Destroy(iceContact);
        }
    }
}
