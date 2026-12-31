using Personal.Simulation.Controls;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Cameras
{
    /// <summary>
    /// Pans an orthographic camera with WASD, keeping the view inside the bounds given to <see cref="Initialize"/>.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraPan : MonoBehaviour
    {
        [Tooltip("Pan speed in cells per second.")]
        [SerializeField, Min(0f)]
        private float _panSpeed = 15f;

        private Camera _camera;
        private Rect _bounds;
        private bool _isInitialized;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Assert.IsNotNull(_camera, $"{nameof(CameraPan)} requires a Camera.");
            Assert.IsTrue(_camera.orthographic, $"{nameof(CameraPan)} requires an orthographic camera.");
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

            // Unscaled time, so the camera can still be moved while the game is paused.
            Vector3 displacement = WasdInput.ReadDirection().normalized * (_panSpeed * Time.unscaledDeltaTime);
            transform.position = CameraBounds.Clamp(_camera, transform.position + displacement, _bounds);
        }
    }
}
