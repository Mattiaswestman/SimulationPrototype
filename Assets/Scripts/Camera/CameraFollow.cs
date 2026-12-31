using UnityEngine;
using UnityEngine.Assertions;

// Not "Personal.Simulation.Camera": that namespace would hide the UnityEngine.Camera type.
namespace Personal.Simulation.Cameras
{
    /// <summary>
    /// Smoothly follows a target with an orthographic camera, keeping the view inside the given bounds.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        [Tooltip("Approximate time in seconds to catch up with the target. Lower is snappier.")]
        [SerializeField, Min(0f)]
        private float _smoothTime = 0.15f;

        private Camera _camera;
        private Transform _target;
        private Rect _bounds;
        private bool _hasBounds;
        private Vector3 _velocity;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Assert.IsNotNull(_camera, $"{nameof(CameraFollow)} requires a Camera.");
            Assert.IsTrue(_camera.orthographic, $"{nameof(CameraFollow)} requires an orthographic camera.");
        }

        public void SetBounds(Rect bounds)
        {
            _bounds = bounds;
            _hasBounds = true;
        }

        public void SetTarget(Transform target)
        {
            Assert.IsNotNull(target, "Camera follow target cannot be null.");

            bool isFirstTarget = _target == null;
            _target = target;

            if (isFirstTarget)
            {
                transform.position = GetDesiredPosition();
                _velocity = Vector3.zero;
            }
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            transform.position = Vector3.SmoothDamp(transform.position, GetDesiredPosition(), ref _velocity, _smoothTime);
        }

        private Vector3 GetDesiredPosition()
        {
            Vector3 desired = _target.position;
            desired.z = transform.position.z;

            if (_hasBounds)
            {
                desired = CameraBounds.Clamp(_camera, desired, _bounds);
            }

            return desired;
        }
    }
}
