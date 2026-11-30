using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class Box : MonoBehaviour
    {
        private Rigidbody2D body;
        private Player handler;
        private float offset;

        public float Mass => GetComponent<Rigidbody2D>().mass;
        public float HandlingSpeed { get {var rune=GetComponent<DungeonRuneBox>();return rune?rune.Speed:Mass>=5f?1.8f:2.65f;} }

        private void Awake() => body = GetComponent<Rigidbody2D>();

        public bool IsAvailable(Player player)
        {
            var rune = GetComponent<DungeonRuneBox>();
            return (!rune || rune.CanMove) && (!handler || handler == player)
                && Mathf.Abs(transform.position.x - player.transform.position.x) <= 1.30f
                && Mathf.Abs(transform.position.y - player.transform.position.y) <= 0.48f;
        }

        public bool TryGrab(Player player, float playerX)
        {
            if (!IsAvailable(player))
                return false;

            float separation = body.position.x - playerX;
            if (Mathf.Abs(separation) < 0.62f)
                return false;

            handler = player;
            offset = Mathf.Sign(separation) * Mathf.Clamp(Mathf.Abs(separation), 0.77f, 0.96f);
            return true;
        }

        public void Drive(Player player, float speed, float playerX)
        {
            if (handler != player)
                return;

            float correction = Mathf.Clamp((playerX + offset - body.position.x) * 12f, -2.2f, 2.2f);
            body.linearVelocityX = speed + correction;
        }

        public void Release(Player player)
        {
            if (handler != player)
                return;

            handler = null;
            var rune=GetComponent<DungeonRuneBox>();
            body.linearVelocityX = rune && rune.Element==Rune.Frost?body.linearVelocityX*.42f:0f;
        }
    }
}
