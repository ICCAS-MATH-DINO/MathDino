using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine.UI;
using System.Globalization;
using System.Threading.Tasks;

public class SignUpManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public GameObject loginPanel;
    public GameObject mainButtonPanel;
    public TextMeshProUGUI signUpErrorText;

    private FirebaseAuth auth;
    private FirebaseFirestore db;

    private bool isInputActive = false;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        emailInput.gameObject.SetActive(false);
        passwordInput.gameObject.SetActive(false);
        signUpErrorText.gameObject.SetActive(false);

        loginPanel.SetActive(true);
        mainButtonPanel.SetActive(false);

    }

    public void OnSignUpButtonClicked()
    {
        SFXManager.Instance.PlayClick();
        if (!isInputActive)
        {
            emailInput.gameObject.SetActive(true);
            passwordInput.gameObject.SetActive(true);
            isInputActive = true;
        }
        else
        {
            string email = emailInput.text.Trim();
            string password = passwordInput.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Email and password cannot be empty.");
                return;
            }

            SignUp(email, password);
        }
    }

    public async void SignUp(string email, string password)
    {
        try
        {
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            if (result != null)
            {
                string userId = result.User.UserId;
                string username = email.Split('@')[0];

                // 현재 시스템 언어 코드 가져오기
                string languageCode = CultureInfo.CurrentCulture.Name;  // 예: ko-KR, en-US

                // Firestore에 사용자 문서 생성
                DocumentReference docRef = db.Collection("users").Document(userId);
                await docRef.SetAsync(new
                {
                    username = username,
                    level = 30,
                    total_score = 0,
                    is_guest = false,
                    language_code = languageCode
                });

                // DataManager에 정보 저장
                DataManager.Instance.SetGuestMode(false);
                DataManager.Instance.SetUserId(userId);
                DataManager.Instance.SetLanguageCode(languageCode);

                loginPanel.SetActive(false);
                mainButtonPanel.SetActive(true);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("SignUp Failed: " + ex.Message);
            ShowError("Sign up failed!");
        }
    }

    private void ShowError(string message)
    {
        signUpErrorText.text = message;
        signUpErrorText.gameObject.SetActive(true);
    }
}
