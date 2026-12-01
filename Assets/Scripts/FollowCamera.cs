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
        private float shake;
        private Vector3 smoothPosition;
        public void Impulse(float magnitude){if(PlayerPrefs.GetInt("BPA.Shake",1)!=0)shake=Mathf.Max(shake,magnitude);}

        public void Configure(Transform player, float width)
        {
            target = player;
            levelWidth = width;
            view = GetComponent<Camera>();
            transform.position = smoothPosition = GetPosition();
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            if (target)
                transform.position = smoothPosition = GetPosition();
        }

        private void LateUpdate()
        {
            if (target)
                {smoothPosition=Vector3.SmoothDamp(smoothPosition, GetPosition(), ref velocity, .13f);shake=Mathf.MoveTowards(shake,0,Time.deltaTime*.8f);transform.position=smoothPosition+(shake>0&&Time.deltaTime>0?(Vector3)(Random.insideUnitCircle*shake):Vector3.zero);}
        }

        private Vector3 GetPosition()
        {
            float halfWidth = view.orthographicSize * view.aspect;
            float x = levelWidth <= halfWidth * 2f
                ? levelWidth * 0.5f
                : Mathf.Clamp(target.position.x + 0.5f, halfWidth, levelWidth - halfWidth);
            return new Vector3(x, Mathf.Clamp(target.position.y + 0.65f, -0.75f, 5.3f), -10f);
        }
    }
}
