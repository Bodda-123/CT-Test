using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using CTScanner.Simulation;
using CTScanner.Imaging;

namespace CTScanner.UI
{
    public class ImageViewerUI : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private RawImage sliceDisplay;
        [SerializeField] private Scrollbar stackScroll;
        [SerializeField] private TextMeshProUGUI sliceInfoText;

        [Header("Windowing Controls")]
        [SerializeField] private Slider windowSlider; 
        [SerializeField] private Slider levelSlider;
        [SerializeField] private TMP_Dropdown presetDropdown; 

        [Header("Empty State")]
        [SerializeField] private GameObject emptyStateObject;
        [SerializeField] private GameObject displayParamsObject;

        private List<CTSlice> currentRawData; // Changed from Texture2D
        private Texture2D displayTexture;
        private int currentIndex = 0;

        private void Start()
        {
            if(presetDropdown != null)
            {
                presetDropdown.ClearOptions();
                presetDropdown.AddOptions(new List<string> { "Custom", "Brain (W:80 L:40)", "Bone (W:2000 L:500)", "Lung (W:1500 L:-600)" });
                presetDropdown.onValueChanged.AddListener(ApplyPreset);
            }
            
            // Init texture container
            displayTexture = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            sliceDisplay.texture = displayTexture;
        }

        private void OnEnable()
        {
            LoadScanData();
        }

        public void LoadScanData()
        {
            if (ScanManager.Instance != null && ScanManager.Instance.RawScanData != null && ScanManager.Instance.RawScanData.Count > 0)
            {
                currentRawData = ScanManager.Instance.RawScanData;
                emptyStateObject.SetActive(false);
                displayParamsObject.SetActive(true);
                
                SetupScrollbar();
                
                // Set default W/L
                ApplyPreset(1); // Brain
            }
            else
            {
                currentRawData = null;
                emptyStateObject.SetActive(true);
                displayParamsObject.SetActive(false);
                sliceInfoText.text = "";
            }
        }

        private void SetupScrollbar()
        {
            stackScroll.numberOfSteps = currentRawData.Count;
            stackScroll.onValueChanged.RemoveAllListeners();
            stackScroll.onValueChanged.AddListener(OnScrollChange);
            stackScroll.value = 0;
            currentIndex = 0;
            RenderCurrentSlice();
        }

        private void OnScrollChange(float val)
        {
            if (currentRawData == null) return;
            currentIndex = Mathf.Clamp((int)(val * (currentRawData.Count - 1)), 0, currentRawData.Count - 1);
            RenderCurrentSlice();
        }

        private void RenderCurrentSlice()
        {
            if (currentRawData == null || currentIndex < 0 || currentIndex >= currentRawData.Count) return;

            CTSlice slice = currentRawData[currentIndex];
            
            // Apply W/L
            float w = windowSlider.value * 2000f; // Map slider 0-1 to 0-2000 roughly (scaled for our sim range 0-1)
            // Wait, our data is 0-1. So Window should be 0-1.
            // Let's redefine Sliders. 
            // Better: Sliders are 0-1.
            
            float winVal = windowSlider.value; // 0.05 to 1.0
            if (winVal < 0.01f) winVal = 0.01f;
            float levVal = levelSlider.value; // 0.0 to 1.0

            Color[] pixels = SliceGenerator.ApplyWindowLevel(slice, winVal, levVal);
            
            displayTexture.SetPixels(pixels);
            displayTexture.Apply();

            // Info
            var p = ScanManager.Instance.LastUsedParams;
            sliceInfoText.text = $"Im: {currentIndex + 1}/{currentRawData.Count}\nZ: {slice.zPos:F1}\nKV: {p.kV} MA: {p.mA}";
        }

        public void ApplyPreset(int index)
        {
            // Tune these for our 0.0-1.0 data range
            // Air=0.05, Brain=0.45, Bone=0.95
            switch (index)
            {
                case 1: // Brain
                    // Center ~0.5, Window ~0.2
                    SetWL(0.2f, 0.5f); 
                    break;
                case 2: // Bone
                    // Center ~0.8, Window ~0.5
                    SetWL(0.6f, 0.7f); 
                    break;
                case 3: // Lung (Air is 0.05)
                    // Center ~0.15, Window ~0.3
                    SetWL(0.3f, 0.2f); 
                    break;
            }
            RenderCurrentSlice();
        }

        private void SetWL(float w, float l)
        {
            windowSlider.setValueWithoutNotify(w);
            levelSlider.setValueWithoutNotify(l);
            RenderCurrentSlice();
        }

        public void OnWindowLevelChanged()
        {
            presetDropdown.setValueWithoutNotify(0); // Custom
            RenderCurrentSlice();
        }

        public void ResetView()
        {
            ApplyPreset(1); 
            stackScroll.value = 0;
        }
    }
}
