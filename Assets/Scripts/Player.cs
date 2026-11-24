using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class Player : MonoBehaviour
    {
        public const float JumpSpeed = 8.5f;
        public const float GravityScale = 3f;
        private const float MoveSpeed = 5f;
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[12];
        private readonly Collider2D[] nearby = new Collider2D[16];
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private SpriteRenderer sprite;
        private Box held;
        private float move;
        private bool grab;
        private float jumpBuffer;
        private float coyoteTime;

        public bool Interactive { get; set; } = true;
        public bool ExternalInput { get; set; }
        public bool Grounded { get; private set; }
        public Box HeldBox => held;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<BoxCollider2D>();
            sprite = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (ExternalInput || !Interactive)
                return;

            bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            SetInput((right ? 1 : 0) - (left ? 1 : 0),
                Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow),
                Input.GetKey(KeyCode.E));
        }

        public void SetInput(float direction, bool jump, bool hold)
        {
            move = Mathf.Clamp(direction, -1f, 1f);
            grab = hold;
            if (jump)
                jumpBuffer = 0.13f;
        }

        private void FixedUpdate()
        {
            CheckGround();
            coyoteTime = Grounded ? 0.10f : Mathf.Max(0f, coyoteTime - Time.fixedDeltaTime);

            if (!Interactive || !grab || !Grounded || (held && !held.IsAvailable(this)))
                ReleaseBox();

            if (Interactive && grab && Grounded && !held)
                TryGrab();

            float speed = Interactive ? move * MoveSpeed : 0f;
            if (held)
            {
                speed = move * held.HandlingSpeed;
                held.Drive(this, speed, body.position.x);
            }

            Vector2 velocity = body.linearVelocity;
            velocity.x = speed;
            if (Interactive && !held && jumpBuffer > 0f && coyoteTime > 0f)
            {
                velocity.y = JumpSpeed;
                jumpBuffer = 0f;
                coyoteTime = 0f;
                DemoAudio.Play("Jump");
            }

            jumpBuffer = Mathf.Max(0f, jumpBuffer - Time.fixedDeltaTime);
            body.linearVelocity = velocity;

            if (sprite && Mathf.Abs(speed) > 0.01f && !held)
                sprite.flipX = speed < 0f;
        }

        private void CheckGround()
        {
            Grounded = false;
            if (body.linearVelocityY > 0.25f)
                return;

            Bounds bounds = shape.bounds;
            Vector2 origin = new(bounds.center.x, bounds.min.y + 0.045f);
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.BoxCast(origin, new Vector2(bounds.size.x * 0.74f, 0.045f),
                0f, Vector2.down, filter, groundHits, 0.10f);

            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].collider != shape && groundHits[i].normal.y > 0.55f)
                {
                    Grounded = true;
                    break;
                }
            }
        }

        private void TryGrab()
        {
            Bounds bounds = shape.bounds;
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.OverlapBox(bounds.center, new Vector2(2.18f, 0.58f),
                0f, filter, nearby);

            Box closest = null;
            float distance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                Box candidate = nearby[i].GetComponent<Box>();
                if (!candidate || !candidate.IsAvailable(this))
                    continue;

                float offset = Mathf.Abs(candidate.transform.position.x - transform.position.x);
                if (offset < distance)
                {
                    closest = candidate;
                    distance = offset;
                }
            }

            if (closest && closest.TryGrab(this, body.position.x))
            {
                held = closest;
                if (sprite)
                    sprite.flipX = closest.transform.position.x < transform.position.x;
                DemoAudio.Play("Grab");
            }
        }

        private void ReleaseBox()
        {
            if (held)
                held.Release(this);
            held = null;
        }

        private void OnDisable() => ReleaseBox();
    }
}
