using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Door : MonoBehaviour
    {
        [SerializeField] private PressureSwitch[] switches = System.Array.Empty<PressureSwitch>();
        [SerializeField] private Transform panel;
        [SerializeField] private SpriteRenderer status;
        private readonly Collider2D[] overlaps = new Collider2D[16];
        private BoxCollider2D blocker;
        private Vector3 closedPosition;
        private float opening;
        [SerializeField] private float duration;
        private float remaining;
        private bool previouslyPowered;
        public float SecondsLeft => remaining;
        public void SetTimer(float seconds) => duration = seconds;

        public bool IsOpen { get; private set; }

        public void Configure(PressureSwitch[] inputs, Transform slidingPanel, SpriteRenderer indicator)
        {
            switches = inputs;
            panel = slidingPanel;
            status = indicator;
            if (panel)
                closedPosition = panel.localPosition;
        }

        private void Awake()
        {
            blocker = GetComponent<BoxCollider2D>();
            if (panel)
                closedPosition = panel.localPosition;
        }

        private void FixedUpdate()
        {
            bool powered = true;
            foreach (PressureSwitch input in switches)
                powered &= input && input.IsPressed;

            if (duration > 0f)
            {
                if (powered && !previouslyPowered) remaining = duration;
                else remaining = Mathf.Max(0f, remaining - Time.fixedDeltaTime);
                previouslyPowered = powered;
                powered = remaining > 0f;
            }
            bool open = powered || (IsOpen && HasOccupant());
            if (open != IsOpen)
            {
                IsOpen = open;
                if (open) DemoAudio.Play("Door");
                blocker.enabled = !open;
                if (status)
                    status.color = open ? DemoArt.Teal : DemoArt.Rose;
            }

            opening = Mathf.MoveTowards(opening, IsOpen ? 1f : 0f, Time.fixedDeltaTime * 2.8f);
            if (panel)
            {
                panel.localPosition = closedPosition + Vector3.up * (opening * 0.32f);
                panel.localScale = new Vector3(1f, Mathf.Max(0.02f, 1f - opening * 0.97f), 1f);
            }
        }

        private bool HasOccupant()
        {
            var filter = new ContactFilter2D { useTriggers = false };
            Vector2 center = (Vector2)transform.position + blocker.offset;
            int count = Physics2D.OverlapBox(center, blocker.size + new Vector2(0.18f, 0f),
                0f, filter, overlaps);
            for (int i = 0; i < count; i++)
            {
                if (overlaps[i].attachedRigidbody && overlaps[i].attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
                    return true;
            }

            return false;
        }
    }
}
