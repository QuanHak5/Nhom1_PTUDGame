using UnityEngine;

namespace BoxPusher
{
    public sealed class DungeonGlow : MonoBehaviour
    {
        private SpriteRenderer view;
        private float strength;
        private float seed;

        public void Setup(float alpha)
        {
            view = GetComponent<SpriteRenderer>();
            strength = alpha;
            seed = transform.position.x * .37f;
        }

        public float OpacityAt(float time) => strength * (.85f + .15f * Mathf.Sin(time * 3.1f + seed));

        private void Update()
        {
            if (!view)
                return;

            Color color = view.color;
            color.a = OpacityAt(Time.time);
            view.color = color;
        }
    }
}
