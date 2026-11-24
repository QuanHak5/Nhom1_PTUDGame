using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float levelWidth;
        private Camera view;
        private Vector3 velocity;

        public void Configure(Transform player, float width)
        {
            target = player;
            levelWidth = width;
            view = GetComponent<Camera>();
            transform.position = GetPosition();
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            if (target)
                transform.position = GetPosition();
        }

        private void LateUpdate()
        {
            if (target)
                transform.position = Vector3.SmoothDamp(transform.position, GetPosition(), ref velocity, 0.18f);
        }

        private Vector3 GetPosition()
        {
            float halfWidth = view.orthographicSize * view.aspect;
            float x = levelWidth <= halfWidth * 2f
                ? levelWidth * 0.5f
                : Mathf.Clamp(target.position.x + 0.5f, halfWidth, levelWidth - halfWidth);
            return new Vector3(x, Mathf.Clamp(target.position.y + 0.65f, 2.8f, 4.3f), -10f);
        }
    }
}
