using Personal.Simulation.Controls;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Cameras
{
    /// <summary>
    /// Pans an orthographic camera with WASD and zooms it with the scroll wheel, keeping the view inside the bounds
    /// given to <see cref="Initialize"/>.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [Tooltip("Pan speed in cells per second.")]
        [SerializeField, Min(0f)]
        private float _panSpeed = 15f;

        [Tooltip("Closest zoom, as orthographic size (half the view height in cells).")]
        [SerializeField, Min(0.1f)]
        private float _minZoom = 5f;

        [Tooltip("Farthest zoom, as orthographic size (half the view height in cells).")]
        [SerializeField, Min(0.1f)]
        private float _maxZoom = 30f;

        [Tooltip("How much one scroll notch zooms, as a fraction of the current size.")]
        [SerializeField, Range(0.01f, 0.5f)]
        private float _zoomSensitivity = 0.15f;

        [Tooltip("Roughly the seconds it takes to reach a new zoom. Higher is floatier.")]
        [SerializeField, Min(0f)]
        private float _zoomSmoothTime = 0.15f;

        private Camera _camera;
        private Rect _bounds;
        private bool _isInitialized;
        private float _targetZoom;
        private float _zoomVelocity;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Assert.IsNotNull(_camera, $"{nameof(CameraController)} requires a Camera.");
            Assert.IsTrue(_camera.orthographic, $"{nameof(CameraController)} requires an orthographic camera.");
            _targetZoom = Mathf.Clamp(_camera.orthographicSize, _minZoom, _maxZoom);
        }

        private void OnValidate()
        {
            _maxZoom = Mathf.Max(_maxZoom, _minZoom);
        }

        /// <summary>
        /// Sets the area the view must stay inside and centres the camera on it.
        /// </summary>
        public void Initialize(Rect bounds)
        {
            _bounds = bounds;
            _isInitialized = true;
            transform.position = new Vector3(bounds.center.x, bounds.center.y, transform.position.z);
        }

        private void Update()
        {
            if (!_isInitialized)
            {
                return;
            }

            // Zoom first, so the bounds below are applied to this frame's view size.
            UpdateZoom();

            // Unscaled time, so the camera can still be moved while the game is paused.
            Vector3 displacement = KeyboardInput.ReadDirection().normalized * (_panSpeed * Time.unscaledDeltaTime);
            transform.position = CameraBounds.Clamp(_camera, transform.position + displacement, _bounds);
        }

        private void UpdateZoom()
        {
            _targetZoom = CameraZoom.ApplyScroll(
                _targetZoom, MouseInput.ReadScroll(_camera), _zoomSensitivity, _minZoom, _maxZoom);
            _camera.orthographicSize = Mathf.SmoothDamp(
                _camera.orthographicSize, _targetZoom, ref _zoomVelocity, _zoomSmoothTime, Mathf.Infinity,
                Time.unscaledDeltaTime);
        }
    }
}
