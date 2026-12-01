using UnityEngine;

namespace BoxPusher
{
    public sealed class PressureSwitch : MonoBehaviour
    {
        [SerializeField] private float minimumMass = 1f;
        [SerializeField] private SpriteRenderer lamp;
        [SerializeField] private bool latching;
        private readonly Collider2D[] overlap = new Collider2D[24];

        public bool IsPressed { get; private set; }
        public float MinimumMass => minimumMass;
        public Box Occupant { get; private set; }

        public void Configure(float mass, SpriteRenderer indicator)
        {
            minimumMass = mass;
            lamp = indicator;
        }

        public void LatchOnFirstPress()
        {
            latching = true;
            if (lamp)
                lamp.color = new Color32(125, 170, 255, 255);
        }

        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.OverlapBox(position + Vector2.up * 0.16f,
                new Vector2(1.30f, 0.32f), 0f, filter, overlap);

            Occupant = null;
            for (int i = 0; i < count; i++)
            {
                Collider2D other = overlap[i];
                Box box = other.GetComponent<Box>();
                if (!box || !Accepts(box) || Mathf.Abs(other.bounds.center.x - position.x) > 0.60f)
                    continue;

                if (Mathf.Abs(other.bounds.min.y - position.y) <= 0.19f)
                {
                    Occupant = box;
                    break;
                }
            }

            bool pressed = Occupant != null || (latching && IsPressed);
            if (IsPressed == pressed)
                return;

            IsPressed = pressed;
            if (lamp)
                lamp.color = pressed ? DemoArt.Teal : minimumMass >= 5f ? DemoArt.Rose : Mathf.Approximately(minimumMass, LevelCatalog.EnergyThreshold) ? DemoArt.Cyan : DemoArt.Amber;
            if (pressed)
                DemoAudio.Play("Switch");
        }

        public bool Accepts(Box box) => box && (Mathf.Approximately(minimumMass, LevelCatalog.EnergyThreshold)
            ? Mathf.Approximately(box.Mass, LevelCatalog.EnergyMass) : box.Mass >= minimumMass);
    }
}
