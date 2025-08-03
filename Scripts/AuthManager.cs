using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using System.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public GameObject loginPanel;
    public GameObject mainButtonPanel;
    public TextMeshProUGUI loginErrorText;

    private FirebaseAuth auth;
    private FirebaseFirestore db;
    private bool isEmailInputActive = false;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        emailInput.gameObject.SetActive(false);
        passwordInput.gameObject.SetActive(false);
        loginErrorText.gameObject.SetActive(false);

        if (auth.CurrentUser != null)
        {
            string userId = auth.CurrentUser.UserId;
            string email = auth.CurrentUser.Email;

            DataManager.Instance.SetGuestMode(false);
            DataManager.Instance.SetUserId(userId);

            loginPanel.SetActive(false);
            mainButtonPanel.SetActive(true);

            Debug.Log($"[AuthManager] 자동 로그인 성공 - UserId: {userId}, Email: {email}");

            // Firestore에서 언어 로드 및 사용자 데이터 로드
            LoadUserLanguageFromFirestore(userId);
            _ = LoadUserDataAndStart();
        }
        else
        {
            loginPanel.SetActive(true);
            mainButtonPanel.SetActive(false);
            Debug.Log("[AuthManager] 로그인 정보 없음 - 로그인 패널 활성화");
        }
    }

    public void OnEmailLoginButtonClicked()
    {
        SFXManager.Instance.PlayClick();
        if (!isEmailInputActive)
        {
            emailInput.gameObject.SetActive(true);
            passwordInput.gameObject.SetActive(true);
            isEmailInputActive = true;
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

            SignInWithEmail(email, password);
        }
    }

    public async void SignInWithEmail(string email, string password)
    {
        try
        {
            var result = await auth.SignInWithEmailAndPasswordAsync(email, password);
            if (result != null)
            {
                string userId = result.User.UserId;

                DataManager.Instance.SetGuestMode(false);
                DataManager.Instance.SetUserId(userId);

                loginPanel.SetActive(false);
                mainButtonPanel.SetActive(true);

                Debug.Log($"[AuthManager] 이메일 로그인 성공 - UserId: {userId}, Email: {result.User.Email}");

                LoadUserLanguageFromFirestore(userId);
                await LoadUserDataAndStart();
            }
        }
        catch (System.Exception ex)
        {
            ShowError("Login Failed.");
            Debug.LogError("[AuthManager] 이메일 로그인 실패: " + ex.Message);
        }
    }

    public void OnGuestLoginClicked()
    {
        string guestId = "guest_" + System.Guid.NewGuid().ToString();
        SFXManager.Instance.PlayClick();

        DataManager.Instance.SetGuestMode(true);
        DataManager.Instance.SetUserId(guestId);

        loginPanel.SetActive(false);
        mainButtonPanel.SetActive(true);

        Debug.Log($"[AuthManager] 게스트 로그인 - UserId: {guestId}");
    }

    void ShowError(string message)
    {
        loginErrorText.text = message;
        loginErrorText.gameObject.SetActive(true);
    }

    async Task LoadUserDataAndStart()
    {
        Debug.Log("[AuthManager] Firestore 사용자 데이터 로드 시작");
        await DataManager.Instance.LoadUserData();

        if (DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log($"[AuthManager] 사용자 데이터 로드 완료 - 레벨: {DataManager.Instance.Level}");
        }
        else
        {
            Debug.LogWarning("[AuthManager] 사용자 데이터 로드 실패 또는 미완료");
        }
    }

    async void LoadUserLanguageFromFirestore(string userId)
    {
        try
        {
            DocumentReference docRef = db.Collection("users").Document(userId);
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

            if (snapshot.Exists && snapshot.ContainsField("language"))
            {
                string langCode = snapshot.GetValue<string>("language");

                string unityLangCode = langCode.Replace("_", "-");
                DataManager.Instance.SetLanguageCode(unityLangCode);

                Debug.Log($"[AuthManager] Firestore에서 언어 설정 불러오기 성공 - language: {langCode} → Unity: {unityLangCode}");

                var locales = LocalizationSettings.AvailableLocales.Locales;
                Locale targetLocale = locales.Find(locale => locale.Identifier.Code == unityLangCode);

                if (targetLocale != null)
                {
                    LocalizationSettings.SelectedLocale = targetLocale;
                    Debug.Log($"[AuthManager] UI 언어 설정 적용됨: {unityLangCode}");
                }
                else
                {
                    Debug.LogWarning($"[AuthManager] 해당 언어 코드에 대한 Locale 없음: {unityLangCode}");
                }
            }
            else
            {
                Debug.LogWarning("[AuthManager] 언어 설정 필드 없음 - 기본 언어 사용");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[AuthManager] Firestore 언어 설정 불러오기 실패: " + ex.Message);
        }
    }
}
