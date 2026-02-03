using UnityEngine;

namespace CTScanner.Simulation
{
    public class OrbitCamera : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;
        
        [Header("Orbit Settings")]
        public float sensitivity = 5f;
        public float smoothTime = 0.1f;
        public float minZoom = 2f;
        public float maxZoom = 15f;
        public bool limitY = true;
        public float minYAngle = 5f;
        public float maxYAngle = 85f;

        [Header("Pan Settings")]
        public float panSpeed = 0.01f;

        // State
        private Vector3 _focusPoint;
        private Vector3 _currentRotation;
        private Vector3 _rotationSmoothVelocity;
        private Vector3 _targetRotation;
        
        private float _currentDistance;
        private float _distanceVelocity;
        private float _targetDistance;

        private void Start()
        {
            if (target == null)
            {
                var g = GameObject.Find("Gantry");
                if (g) target = g.transform;
            }

            if (target != null) _focusPoint = target.position;

            _targetRotation = transform.eulerAngles;
            _currentRotation = _targetRotation;
            
            _targetDistance = Vector3.Distance(transform.position, _focusPoint);
            _currentDistance = _targetDistance;
        }

        private void LateUpdate()
        {
            HandleInput();
            ApplyTransform();
        }

        private void HandleInput()
        {
            // 1. Orbit (Right Mouse)
            if (Input.GetMouseButton(1)) 
            {
                float mouseX = Input.GetAxis("Mouse X") * sensitivity;
                float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

                _targetRotation.y += mouseX;
                _targetRotation.x -= mouseY;

                if (limitY)
                {
                    _targetRotation.x = Mathf.Clamp(_targetRotation.x, minYAngle, maxYAngle);
                }
            }

            // 2. Pan (Middle Mouse)
            if (Input.GetMouseButton(2))
            {
                float panX = -Input.GetAxis("Mouse X") * panSpeed * _currentDistance;
                float panY = -Input.GetAxis("Mouse Y") * panSpeed * _currentDistance;
                
                Vector3 right = transform.right;
                Vector3 up = transform.up;
                
                _focusPoint += (right * panX) + (up * panY);
            }

            // 3. Zoom (Scroll)
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _targetDistance -= scroll * 5f;
                _targetDistance = Mathf.Clamp(_targetDistance, minZoom, maxZoom);
            }
        }

        private void ApplyTransform()
        {
            // Smoothing
            _currentRotation = Vector3.SmoothDamp(_currentRotation, _targetRotation, ref _rotationSmoothVelocity, smoothTime);
            _currentDistance = Mathf.SmoothDamp(_currentDistance, _targetDistance, ref _distanceVelocity, smoothTime);

            // Calculate Position
            Quaternion rotation = Quaternion.Euler(_currentRotation.x, _currentRotation.y, 0);
            Vector3 position = _focusPoint - (rotation * Vector3.forward * _currentDistance);

            transform.rotation = rotation;
            transform.position = position;
        }
    }
}
