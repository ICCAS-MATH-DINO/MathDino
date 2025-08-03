using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;
using Firebase.Auth;
using Firebase.Firestore;
using System.Collections.Generic;


public class OptionsController : MonoBehaviour
{
    [Header("Audio Sliders")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("Panels")]
    public GameObject optionsPanel;
    public GameObject mainButtonPanel; // 추가됨

    [Header("Language Flags")]
    public GameObject buttonUS;
    public GameObject buttonUK;
    public GameObject buttonKR;
    public GameObject buttonDE;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("User Info")]
    public TextMeshProUGUI userInfoText;
    public Button logoutButton;

    void Start()
    {
        UpdateUserInfo(); // 사용자 이름 표시
        SFXManager.Instance.PlayClick();
        logoutButton.onClick.AddListener(OnLogoutButtonClicked);

        if (bgmSlider != null)
            bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1.0f);

        if (sfxSource != null)
            sfxSlider.value = sfxSource.volume;
    }

    // 옵션 열기 (외부에서 호출해야 함)
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
        SFXManager.Instance.PlayClick();
        if (mainButtonPanel != null)
            mainButtonPanel.SetActive(false);
        UpdateUserInfo();
    }

    public void OnBackButton()
    {
        SFXManager.Instance.PlayClick();
        optionsPanel.SetActive(false);
        if (mainButtonPanel != null)
            mainButtonPanel.SetActive(true);
    }

    public void OnBgmVolumeChanged(float value)
    {
        if (BGMManager.Instance != null)
            BGMManager.Instance.SetVolume(value);
    }

    public void OnSfxVolumeChanged(float value)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.SetVolume(value);
    }

    public void OnLanguageSelected(string langCode)
{
    PlayerPrefs.SetString("language", langCode);
    Debug.Log("Language set to: " + langCode);

    DataManager.Instance.SetLanguageCode(langCode);

    Locale selectedLocale = null;

    foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
    {
        if (locale.Identifier.Code == langCode)
        {
            selectedLocale = locale;
            break;
        }
    }

    if (selectedLocale != null)
    {
        LocalizationSettings.SelectedLocale = selectedLocale;
        Debug.Log("Changed locale to: " + selectedLocale.Identifier);
    }
    else
    {
        Debug.LogWarning("Locale not found for code: " + langCode);
    }

    // ✅ Firestore에 언어 정보 업데이트
    if (!DataManager.Instance.GetIsGuest())
    {
        string userId = DataManager.Instance.GetUserId();
        Firebase.Firestore.FirebaseFirestore db = Firebase.Firestore.FirebaseFirestore.DefaultInstance;

        Dictionary<string, object> update = new Dictionary<string, object>
        {
            { "language", langCode }
        };

        db.Collection("users").Document(userId).UpdateAsync(update).ContinueWith(task =>
        {
            if (task.IsCompleted && !task.IsFaulted)
            {
                Debug.Log("✅ Firestore에 언어 설정 업데이트 완료: " + langCode);
            }
            else
            {
                Debug.LogWarning("⚠️ Firestore 언어 업데이트 실패: " + task.Exception);
            }
        });
    }
    else
    {
        Debug.Log("👤 게스트 계정이므로 Firestore 업데이트 생략");
    }
}


    public void OnAnalysisButton()
    {
        SceneManager.LoadScene("AnalysisScene");
    }

        public void UpdateUserInfo()
    {
        if (DataManager.Instance.GetIsGuest())
        {
            userInfoText.text = "Hello, guest";
        }
        else
        {
            string id = DataManager.Instance.GetUserId();
            string email = FirebaseAuth.DefaultInstance?.CurrentUser?.Email;
            userInfoText.text = (!string.IsNullOrEmpty(email) ? email : id);
        }
    }

    public void OnLogoutButtonClicked()
    {
        Debug.Log("🔒 로그아웃 버튼 클릭됨");

        // 1. Firebase 로그아웃
        FirebaseAuth.DefaultInstance.SignOut();

        // 2. DataManager 초기화
        DataManager.Instance.SetGuestMode(true);
        DataManager.Instance.SetUserId("guest_" + System.Guid.NewGuid());

        // 3. 로그인 UI로 복귀
        SceneManager.LoadScene("MainMenu"); // 씬 새로고침 → Start()에서 로그인 여부 감지
    }

}
