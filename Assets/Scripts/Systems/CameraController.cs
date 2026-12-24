using UnityEngine;

namespace DesertTribes
{
    /// <summary>Orbit camera: drag to rotate, wheel/pinch to zoom, smooth focus moves.</summary>
    public class CameraController : MonoBehaviour
    {
        public Vector3 Target = Vector3.zero;
        public float Yaw = 35f;
        public float Pitch = 42f;
        public float Distance = 34f;

        private Vector3 _smoothTarget;
        private float _smoothDistance;
        private Vector2 _lastPointer;
        private bool _dragging;
        private float _lastPinchDistance;

        private void Start()
        {
            _smoothTarget = Target;
            _smoothDistance = Distance;
            Apply(immediate: true);
        }

        public void FocusOn(Vector3 target, float distance = 34f)
        {
            Target = target;
            Distance = distance;
        }

        private void Update()
        {
            HandleMouse();
            HandleTouch();
            Pitch = Mathf.Clamp(Pitch, 18f, 68f);
            Distance = Mathf.Clamp(Distance, 14f, 62f);
            _smoothTarget = Vector3.Lerp(_smoothTarget, Target, Time.deltaTime * 3.5f);
            _smoothDistance = Mathf.Lerp(_smoothDistance, Distance, Time.deltaTime * 6f);
            Apply(immediate: false);
        }

        private void Apply(bool immediate)
        {
            Vector3 target = immediate ? Target : _smoothTarget;
            float dist = immediate ? Distance : _smoothDistance;
            Quaternion rot = Quaternion.Euler(Pitch, Yaw, 0f);
            transform.position = target + rot * new Vector3(0f, 0f, -dist);
            transform.LookAt(target + Vector3.up * 1.2f);
        }

        private void HandleMouse()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                _dragging = true;
                _lastPointer = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(0) && !Input.GetMouseButton(1)) _dragging = false;
            if (Input.GetMouseButtonUp(1) && !Input.GetMouseButton(0)) _dragging = false;

            if (_dragging && (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
            {
                Vector2 now = Input.mousePosition;
                Vector2 delta = now - _lastPointer;
                _lastPointer = now;
                // Small movements are clicks (building placement), not camera drags.
                if (delta.magnitude > 1.5f)
                {
                    Yaw -= delta.x * 0.22f;
                    Pitch -= delta.y * 0.16f;
                }
            }

            float wheel = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(wheel) > 0.001f) Distance -= wheel * 26f;
        }

        private void HandleTouch()
        {
            if (Input.touchCount == 1)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Moved)
                {
                    Yaw -= t.deltaPosition.x * 0.16f;
                    Pitch -= t.deltaPosition.y * 0.12f;
                }
            }
            else if (Input.touchCount == 2)
            {
                Touch a = Input.GetTouch(0);
                Touch b = Input.GetTouch(1);
                float dist = Vector2.Distance(a.position, b.position);
                if (_lastPinchDistance > 0f)
                    Distance -= (dist - _lastPinchDistance) * 0.045f;
                _lastPinchDistance = dist;
            }
            else
            {
                _lastPinchDistance = 0f;
            }
        }
    }
}
