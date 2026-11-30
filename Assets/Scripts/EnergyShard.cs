using UnityEngine;
namespace BoxPusher
{
    public sealed class EnergyShard : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        private bool taken;
        public void Configure(GameManager manager) => game = manager;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || !game || !other.GetComponent<Player>() || game.Completed) return;
            taken = true;
            game.CollectShard();
            DemoAudio.Play("Collect");
            gameObject.SetActive(false);
        }
        private void Update()
        {
            float s = 1f + Mathf.Sin(Time.time * 3f + transform.position.x) * .12f;
            // Animate the sprite only, not the trigger volume.
            var r = GetComponent<SpriteRenderer>();
            if (r) r.color = new Color(.8f, 1f, 1f, Mathf.Clamp01(s));
        }
    }
}