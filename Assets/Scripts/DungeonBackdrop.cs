using UnityEngine;

namespace BoxPusher
{
    public sealed class DungeonBackdrop : MonoBehaviour
    {
        private Camera cam;
        private SpriteRenderer view;
        private bool mist;

        public bool IsMist => mist;

        public void Setup(Camera camera, bool isMist = false)
        {
            cam = camera;
            view = GetComponent<SpriteRenderer>();
            mist = isMist;
        }

        private void LateUpdate()
        {
            if (cam && view)
                Frame(view, cam.transform.position, cam.orthographicSize, cam.aspect, mist);
        }

        public static void Frame(SpriteRenderer renderer, Vector3 cameraPosition, float halfHeight,
            float cameraAspect, bool mist)
        {
            float width = halfHeight * cameraAspect * 2f;
            float height = halfHeight * 2f;
            bool fog = renderer.sprite && renderer.sprite.name == "V08Mist";
            float driftX = Mathf.Sin(cameraPosition.x * (mist ? .082f : .041f)) * (mist ? 1.35f : .55f);
            float driftY = Mathf.Clamp((cameraPosition.y - 1f) * (mist ? .18f : .09f), -.7f, .7f);
            renderer.transform.position = new Vector3(cameraPosition.x + driftX,
                cameraPosition.y + (fog ? -1.05f : driftY), 0f);
            if (fog)
            {
                renderer.size = new Vector2(width + 4.5f, height + .2f);
                return;
            }

            float aspect = renderer.sprite ? renderer.sprite.rect.width / renderer.sprite.rect.height : 16f / 9f;
            float fit = Mathf.Max((width + 2.9f) / aspect, height + 1.5f);
            renderer.size = new Vector2(fit * aspect, fit);
        }
    }
}
