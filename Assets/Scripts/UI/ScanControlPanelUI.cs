using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CTScanner.Simulation;
using CTScanner.Core;

namespace CTScanner.UI
{
    public class ScanControlPanelUI : MonoBehaviour
    {
        [Header("Controls")]
        [SerializeField] private TMP_Dropdown protocolDropdown; // Head, Chest
        [SerializeField] private TMP_InputField kvInput;
        [SerializeField] private TMP_InputField maInput;
        [SerializeField] private TMP_InputField rangeInput; // mm
        [SerializeField] private TMP_InputField thicknessInput; // mm
        
        [Header("Buttons")]
        [SerializeField] private Button startScanButton;
        [SerializeField] private Button stopScanButton;
        
        [Header("Feedback")]
        [SerializeField] private Slider progressSlider;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private TextMeshProUGUI estimatedTimeText;

        [Header("References")]
        [SerializeField] private ScanManager scanManager;

        private void Start()
        {
            if (scanManager == null) scanManager = FindObjectOfType<ScanManager>();

            startScanButton.onClick.AddListener(OnStartClick);
            stopScanButton.onClick.AddListener(OnStopClick);
            
            // Inputs change -> Update Estimate
            kvInput.onValueChanged.AddListener(_ => UpdateEstimate());
            rangeInput.onValueChanged.AddListener(_ => UpdateEstimate());
            thicknessInput.onValueChanged.AddListener(_ => UpdateEstimate());

            scanManager.OnScanStarted += HandleScanStarted;
            scanManager.OnScanProgress += HandleScanProgress;
            scanManager.OnScanCompleted += HandleScanCompleted;
            scanManager.OnScanFailed += HandleScanFailed;
            
            // Check Role
            if (AppManager.Instance != null && AppManager.Instance.IsAdmin())
            {
               // Admin might see more options, but here Student runs scans.
            }

            ResetUI();
        }
        
        private void OnDestroy()
        {
            if (scanManager != null)
            {
                scanManager.OnScanStarted -= HandleScanStarted;
                scanManager.OnScanProgress -= HandleScanProgress;
                scanManager.OnScanCompleted -= HandleScanCompleted;
                scanManager.OnScanFailed -= HandleScanFailed;
            }
        }

        private void ResetUI()
        {
            startScanButton.interactable = true;
            stopScanButton.interactable = false;
            progressSlider.value = 0;
            statusText.text = "System Ready";
            statusText.color = Color.white;
            progressText.text = "0%";
            UpdateEstimate();
        }

        private void UpdateEstimate()
        {
            float range = float.Parse(rangeInput.text);
            float thick = float.Parse(thicknessInput.text);
            if (thick <= 0) thick = 1;
            int slices = (int)(range / thick);
            estimatedTimeText.text = $"Est. Slices: {slices}";
        }

        private void OnStartClick()
        {
            // Parse inputs
            ScanParameters p = new ScanParameters();
            p.ProtocolName = protocolDropdown.options[protocolDropdown.value].text;
            
            float.TryParse(kvInput.text, out p.kV);
            float.TryParse(maInput.text, out p.mA);
            float.TryParse(rangeInput.text, out p.scanRangeMM);
            float.TryParse(thicknessInput.text, out p.sliceThicknessMM);
            p.rotationTimeSec = 1.0f; // Fixed for now

            scanManager.StartScan(p);
        }

        private void OnStopClick()
        {
            scanManager.StopScan();
        }

        private void HandleScanStarted()
        {
            statusText.text = "Scanning...";
            statusText.color = Color.yellow;
            startScanButton.interactable = false;
            stopScanButton.interactable = true;
        }

        private void HandleScanProgress(float progress)
        {
            progressSlider.value = progress;
            progressText.text = $"{(progress * 100):0}%";
        }

        private void HandleScanCompleted()
        {
            statusText.text = "Scan Complete";
            statusText.color = Color.green;
            startScanButton.interactable = true;
            stopScanButton.interactable = false;
        }

        private void HandleScanFailed(string reason)
        {
            statusText.text = "Error: " + reason;
            statusText.color = Color.red;
            startScanButton.interactable = true;
            stopScanButton.interactable = false;
        }
    }
}
