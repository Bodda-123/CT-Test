using UnityEngine;
using TMPro; // TextMeshPro
using CTScanner.Core;

namespace CTScanner.UI
{
    public class LoginUI : MonoBehaviour
    {
        [SerializeField] private TMP_InputField usernameInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TextMeshProUGUI errorText;

        [SerializeField] private AuthManager authManager;

        public void OnLoginClicked()
        {
            if (authManager == null) authManager = FindObjectOfType<AuthManager>();

            string error;
            if (authManager.ValidateLogin(usernameInput.text, passwordInput.text, out error))
            {
                // Success
                errorText.text = "";
                UIManager.Instance.GoToDashboard();
            }
            else
            {
                // Fail
                errorText.text = error;
                // Shake effect or red text
                errorText.color = Color.red;
            }
        }
    }
}
