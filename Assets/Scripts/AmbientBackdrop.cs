using UnityEngine;
namespace BoxPusher
{
    public sealed class AmbientBackdrop : MonoBehaviour
    {
        private Vector3 start;
        private float cameraX;
        private Camera view;
        private void Start()
        {
            start = transform.localPosition;
            view = Camera.main;
            if (view) cameraX = view.transform.position.x;
        }
        private void LateUpdate()
        {
            if (!view) return;
            transform.localPosition = start + Vector3.right * ((view.transform.position.x-cameraX)*0.16f);
        }
    }
}