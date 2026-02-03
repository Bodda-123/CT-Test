using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using CTScanner.Imaging;
using CTScanner.Core;

namespace CTScanner.Simulation
{
    [System.Serializable]
    public struct ScanParameters
    {
        public string ProtocolName;
        public float kV;
        public float mA;
        public float scanRangeMM; // Length of scan
        public float sliceThicknessMM;
        public float rotationTimeSec;
    }

    public class ScanManager : MonoBehaviour
    {
        public static ScanManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private GantryController gantry;
        [SerializeField] private TableController table;

        [Header("Default Defaults")]
        public ScanParameters currentParams;

        // Data Storage - Now storing Raw CTSlices
        public List<CTSlice> RawScanData { get; private set; }
        public ScanParameters LastUsedParams { get; private set; }

        public event Action OnScanStarted;
        public event Action<float> OnScanProgress; // 0.0 to 1.0
        public event Action OnScanCompleted;
        public event Action<string> OnScanFailed;

        private Coroutine scanRoutine;
        private DataManager dataManager;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            RawScanData = new List<CTSlice>();
            
            currentParams = new ScanParameters
            {
                ProtocolName = "Head Routine",
                kV = 120,
                mA = 200,
                scanRangeMM = 150, 
                sliceThicknessMM = 5,
                rotationTimeSec = 1.0f
            };
        }

        private void Start()
        {
            dataManager = DataManager.Instance;
        }

        public void StartScan(ScanParameters parameters)
        {
            if (AppManager.Instance != null && !AppManager.Instance.IsLoggedIn())
            {
                 OnScanFailed?.Invoke("Auth Required");
                 return;
            }

            if (parameters.sliceThicknessMM <= 0.1f)
            {
                 OnScanFailed?.Invoke("Invalid Thickness");
                 return;
            }

            if (scanRoutine != null) StopCoroutine(scanRoutine);
            currentParams = parameters;
            scanRoutine = StartCoroutine(ScanSequence());
        }

        public void StopScan()
        {
            if (scanRoutine != null)
            {
                StopCoroutine(scanRoutine);
                scanRoutine = null;
                if (gantry) gantry.StopRotation();
                OnScanFailed?.Invoke("Stopped by User");
            }
        }

        private IEnumerator ScanSequence()
        {
            OnScanStarted?.Invoke();
            RawScanData.Clear();
            LastUsedParams = currentParams;

            int totalSlices = Mathf.CeilToInt(currentParams.scanRangeMM / currentParams.sliceThicknessMM);
            float totalScanTime = totalSlices * (currentParams.rotationTimeSec * 0.1f); 
            if (totalScanTime < 4f) totalScanTime = 4f;

            Debug.Log($"Scan Start: {totalSlices} slices.");

            if (table) table.MoveTableOut();
            yield return new WaitForSeconds(1.5f);
            
            if (gantry) gantry.StartRotation();
            yield return new WaitForSeconds(2.0f); 

            if (table) table.MoveTableIn();
            
            float timer = 0f;
            int generatedCount = 0;

            while (timer < totalScanTime)
            {
                timer += Time.deltaTime;
                float progress = timer / totalScanTime;
                
                int expectedSlices = (int)(progress * totalSlices);
                while (generatedCount < expectedSlices && generatedCount < totalSlices)
                {
                    // Generate raw data
                    float z = generatedCount * currentParams.sliceThicknessMM;
                    RawScanData.Add(SliceGenerator.GenerateSliceData(256, 256, z));
                    generatedCount++;
                }

                OnScanProgress?.Invoke(progress);
                yield return null;
            }

            // Finish up
            while (generatedCount < totalSlices)
            {
                float z = generatedCount * currentParams.sliceThicknessMM;
                RawScanData.Add(SliceGenerator.GenerateSliceData(256, 256, z));
                generatedCount++;
            }

            if (gantry) gantry.StopRotation();
            OnScanProgress?.Invoke(1.0f);
            OnScanCompleted?.Invoke();

            // Log Metrics
            LogSession(totalSlices, totalScanTime);
            
            scanRoutine = null;
        }

        private void LogSession(int slices, float duration)
        {
            if (dataManager != null)
            {
                var rec = new ScanRecord
                {
                    scanId = Guid.NewGuid().ToString(),
                    date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    protocol = currentParams.ProtocolName,
                    sliceCount = slices
                };
                // Adding 'Duration' to ScanRecord in DataManager would be better, but we stick to existing struct or generic
                // Assuming DataManager was updated or we assume we can add it. 
                // For now using the existing method.
                dataManager.AddScanToPatient("P001", rec);
                Debug.Log($"Scan Logged: {slices} slices in {duration:F1}s");
            }
        }
    }
}
