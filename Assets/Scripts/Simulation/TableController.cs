using UnityEngine;

namespace CTScanner.Simulation
{
    public class TableController : MonoBehaviour
    {
        [Header("Table Settings")]
        [SerializeField] private Transform tableTop; // The moving bed
        [SerializeField] private float moveSpeed = 0.5f; // meters per second
        
        [Header("Limits (Local Position)")]
        [SerializeField] private float minZ = 0f; // Fully out
        [SerializeField] private float maxZ = 2.0f; // Fully in
        [SerializeField] private float minY = 0.8f; // Low
        [SerializeField] private float maxY = 1.2f; // High

        private Vector3 targetPosition;
        private bool isMoving = false;

        private void Start()
        {
            if (tableTop != null)
                targetPosition = tableTop.localPosition;
        }

        private void Update()
        {
            if (tableTop == null) return;

            if (Vector3.Distance(tableTop.localPosition, targetPosition) > 0.001f)
            {
                tableTop.localPosition = Vector3.MoveTowards(tableTop.localPosition, targetPosition, moveSpeed * Time.deltaTime);
                isMoving = true;
            }
            else
            {
                isMoving = false;
            }
        }

        public void MoveTableIn()
        {
            Vector3 newPos = targetPosition;
            newPos.z = maxZ;
            targetPosition = newPos;
        }

        public void MoveTableOut()
        {
            Vector3 newPos = targetPosition;
            newPos.z = minZ;
            targetPosition = newPos;
        }

        public void MoveTableUp()
        {
            Vector3 newPos = targetPosition;
            newPos.y = maxY;
            targetPosition = newPos;
        }

        public void MoveTableDown()
        {
            Vector3 newPos = targetPosition;
            newPos.y = minY;
            targetPosition = newPos;
        }

        public void SetManualTarget(Vector3 localPos)
        {
            targetPosition = new Vector3(
                targetPosition.x,
                Mathf.Clamp(localPos.y, minY, maxY),
                Mathf.Clamp(localPos.z, minZ, maxZ)
            );
        }
        
        public float GetProgressNormalized()
        {
            return Mathf.InverseLerp(minZ, maxZ, tableTop.localPosition.z);
        }
    }
}
