using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private PressureSwitch power;
        [SerializeField] private Vector2 travel = new(0f, 3.6f);
        [SerializeField] private float speed = 1.7f;
        [SerializeField] private float dwellTime = 1.5f;
        private Rigidbody2D body;
        private Vector2 origin;
        private float wait = 0.6f;
        private bool rising = true;

        public bool Powered => power && power.IsPressed;

        public void Configure(PressureSwitch input, Vector2 displacement)
        {
            power = input;
            travel = displacement;
        }

        private void Start()
        {
            body = GetComponent<Rigidbody2D>();
            origin = body.position;
        }

        private void FixedUpdate()
        {
            if (!Powered)
            {
                rising = true;
                wait = 0.6f;
                body.MovePosition(Vector2.MoveTowards(body.position, origin, speed * Time.fixedDeltaTime));
                return;
            }

            if (wait > 0f)
            {
                wait -= Time.fixedDeltaTime;
                return;
            }

            Vector2 target = rising ? origin + travel : origin;
            Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
            body.MovePosition(next);
            if ((next - target).sqrMagnitude < 0.0001f)
            {
                wait = dwellTime;
                rising = !rising;
            }
        }
    }
}
