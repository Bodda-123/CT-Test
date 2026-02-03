using UnityEngine;
using UnityEngine.UI;
using CTScanner.Core;

namespace CTScanner.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Pages")]
        [SerializeField] private GameObject loginPage;
        [SerializeField] private GameObject dashboardPage;
        [SerializeField] private GameObject scanRoomPage;
        [SerializeField] private GameObject viewerPage;
        [SerializeField] private GameObject settingsPage;
        [SerializeField] private GameObject aboutPage;
        
        [Header("Role-Based Elements")]
        [SerializeField] private GameObject adminButton; // Assign in Inspector

        private List<GameObject> allPages;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            
            allPages = new List<GameObject> 
            { 
                loginPage, dashboardPage, scanRoomPage, viewerPage, settingsPage, aboutPage 
            };
        }

        private void Start()
        {
            ShowPage(loginPage);
        }

        public void ShowPage(GameObject pageToShow)
        {
            foreach (var page in allPages)
            {
                if (page != null) page.SetActive(page == pageToShow);
            }
            
            // Post-switch logic
            if (pageToShow == dashboardPage) UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            if (adminButton != null && AppManager.Instance != null)
            {
                adminButton.SetActive(AppManager.Instance.IsAdmin());
            }
        }

        // Navigation
        public void GoToDashboard() 
        {
            if (!AppManager.Instance.IsLoggedIn()) { GoToLogin(); return; }
            ShowPage(dashboardPage);
        }
        
        public void GoToScanRoom() => ShowPage(scanRoomPage);
        public void GoToViewer() => ShowPage(viewerPage);
        public void GoToSettings() => ShowPage(settingsPage);
        public void GoToAbout() => ShowPage(aboutPage);
        
        public void Logout()
        {
            AppManager.Instance.Logout();
            GoToLogin();
        }
        
        public void GoToLogin() => ShowPage(loginPage);
        public void GoBack() => GoToDashboard();
    }
}
