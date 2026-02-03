using UnityEngine;

namespace CTScanner.Simulation
{
    public class GantryController : MonoBehaviour
    {
        [Header("Gantry Settings")]
        [SerializeField] private float rotationSpeedRPM = 60f; // 1 rotation per second
        [SerializeField] private Transform rotatingPart; // The part that spins
        [SerializeField] private bool isRotating = false;

        private void Update()
        {
            if (isRotating && rotatingPart != null)
            {
                // Deg/sec = RPM * 360 / 60 = RPM * 6
                float speedDegPerSec = rotationSpeedRPM * 6f;
                // Rotate around Z axis (bore axis) - usually Z is forward into tunnel
                rotatingPart.Rotate(Vector3.forward, speedDegPerSec * Time.deltaTime);
            }
        }

        public void StartRotation()
        {
            isRotating = true;
        }

        public void StopRotation()
        {
            isRotating = false;
        }

        public void SetSpeed(float rpm)
        {
            rotationSpeedRPM = rpm;
        }
    }
}
