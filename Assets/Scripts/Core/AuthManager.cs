using UnityEngine;
using System;

namespace CTScanner.Core
{
    public class AuthManager : MonoBehaviour
    {
        [Header("Debug configuration")]
        [SerializeField] private bool bypassLogin = false;

        public bool ValidateLogin(string username, string password, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                errorMsg = "Fields cannot be empty.";
                return false;
            }

            // Mock validation
            if (username.ToLower() == "student" && password == "123")
            {
                var profile = new UserProfile
                {
                    Username = username,
                    FullName = "Medical Student",
                    Role = "Student"
                };
                AppManager.Instance.SetUser(profile);
                return true;
            }
             
            if (username.ToLower() == "admin" && password == "admin")
            {
                var profile = new UserProfile
                {
                    Username = username,
                    FullName = "System Administrator",
                    Role = "Admin"
                };
                AppManager.Instance.SetUser(profile);
                return true;
            }

            errorMsg = "Invalid username or password.";
            return false;
        }
    }
}
