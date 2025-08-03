using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;        // 메인 메뉴 패널
    public GameObject optionsPanel;         // 옵션 패널
    public GameObject mobileExitNoticePanel; // 모바일 종료 안내창

    private bool isLoading = false;

    public async void OnStartButton()
    {
        if (isLoading) return;
        isLoading = true;

        SFXManager.Instance.PlayClick();

        // === 데이터 로드 완료 여부 확인 ===
        if (!DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log("[MainMenuManager] 사용자 데이터 로드 대기 중...");
            await DataManager.Instance.LoadUserData();
        }

        if (DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log($"[MainMenuManager] 데이터 로드 완료 - 레벨: {DataManager.Instance.Level}");
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.LogError("[MainMenuManager] 사용자 데이터 로드 실패 - 게임 시작 중단");
        }

        isLoading = false;
    }

    public void OnOptionsButton()
    {
        SFXManager.Instance.PlayClick();
        optionsPanel.SetActive(true);  // 옵션 패널 활성화
    }

    public void OnBackButton()
    {
        SFXManager.Instance.PlayClick();
        optionsPanel.SetActive(false);
    }

    public void OnExitButton()
    {
        SFXManager.Instance.PlayClick();
#if UNITY_ANDROID || UNITY_IOS
        mobileExitNoticePanel.SetActive(true);
#else
        Application.Quit();
#endif
    }

    public void CloseExitNotice()
    {
        SFXManager.Instance.PlayClick();
        mobileExitNoticePanel.SetActive(false);
    }
}
