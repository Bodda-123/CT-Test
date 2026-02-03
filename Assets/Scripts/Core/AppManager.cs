using UnityEngine;
using System;

namespace CTScanner.Core
{
    public class AppManager : MonoBehaviour
    {
        public static AppManager Instance { get; private set; }

        public UserProfile CurrentUser { get; private set; }
        
        public event Action<UserProfile> OnUserLoggedIn;
        public event Action OnUserLoggedOut;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetUser(UserProfile user)
        {
            CurrentUser = user;
            OnUserLoggedIn?.Invoke(user);
        }

        public void Logout()
        {
            CurrentUser = null;
            OnUserLoggedOut?.Invoke();
        }

        public bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role == "Admin";
        }
        
        public bool IsLoggedIn()
        {
            return CurrentUser != null;
        }
    }

    [System.Serializable]
    public class UserProfile
    {
        public string Username;
        public string FullName;
        public string Role; // "Admin", "Student"
    }
}
