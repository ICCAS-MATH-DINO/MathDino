using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

public class ResultPanelManager : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject resultPanel;
    public GameObject topPanel;
    public GameObject blackOverlay;

    public TextMeshProUGUI adviceText;
    public TextMeshProUGUI feedbackText;
    public Image medalImage;

    public Sprite goldMedal;
    public Sprite silverMedal;
    public Sprite bronzeMedal;

    public TextMeshProUGUI verbalResultText;
    public TextMeshProUGUI practicalResultText;
    public TextMeshProUGUI arithmeticResultText;
    public TextMeshProUGUI scoreText;

    [Header("Gemini 연동")]
    [SerializeField] private GeminiRequester geminiRequester;  // ← 여기에 추가

    private int verbalTotal, verbalCorrect;
    private int practicalTotal, practicalCorrect;
    private int arithmeticTotal, arithmeticCorrect;
    private int totalScore;
    private float playDuration;

    void Start()
    {
        resultPanel.SetActive(false);
        if (geminiRequester == null) // gemini를 위한 코드
        {
            geminiRequester = FindFirstObjectByType<GeminiRequester>();
            if (geminiRequester == null)
                Debug.LogError("Start()에서 GeminiRequester를 찾을 수 없습니다.");
        }
    }

    public void ShowResultPanel()
    {
        Debug.Log("[ResultPanelManager] ShowResultPanel 실행");

        if (topPanel != null) topPanel.SetActive(false);
        resultPanel.SetActive(true);

        int totalCorrect = verbalCorrect + practicalCorrect + arithmeticCorrect;
        int totalQuestions = verbalTotal + practicalTotal + arithmeticTotal;
        float accuracy = totalQuestions > 0 ? (float)totalCorrect / totalQuestions : 0f;

        // Advice 텍스트
        if (accuracy >= 0.9f)
            adviceText.text = "Excellent!";
        else if (accuracy >= 0.75f)
            adviceText.text = "Great!";
        else
            adviceText.text = "Cheer Up!";

        // Feedback은 추후 구현
        //feedbackText.text = "✨ You did a good job! Keep practicing!";

        string currentLang = DataManager.Instance.GetLanguageCode();
        string language = "";

        switch (currentLang)
        {
            case "ko-KR":
                language = "Korean";
                break;
            case "de-DE ":
                language = "German";
                break;
            case "en-UK":
                language = "British English";
                break;
            default:
                language = "English";
                break;
        }

        feedbackText.text = $"Loading...";



        // 프롬프트
        string prompt = $"Verbal 유형: {verbalTotal}문제 중 {verbalCorrect}개 맞춤. " +
                        $"Practical 유형: {practicalTotal}문제 중 {practicalCorrect}개 맞춤. " +
                        $"Arithmetic 유형: {arithmeticTotal}문제 중 {arithmeticCorrect}개 맞춤. " +
                        $"너는 선생님 제인이야. 강산이는 6~12세 난산증 어린이야. " +
                        $"친절하고 간단한 조언을 {language}로 50자 이내로 줘. " +
                        $"조언 문장 하나만 출력하고, 인삿말이나 설명은 하지 마.";
        print(prompt);
                // Inspector에서 연결한 geminiRequester로 요청
                if (geminiRequester == null)
                    {
            Debug.LogError("ResultPanelManager: GeminiRequester가 할당되지 않았습니다.");
                    }
                else
                    {
            StartCoroutine(geminiRequester.RequestGeminiFeedback(prompt, response =>
                        {
                feedbackText.text = response;
                            }));
                   }


        // 메달
        medalImage.sprite = accuracy >= 0.9f ? goldMedal :
                            accuracy >= 0.75f ? silverMedal : bronzeMedal;

        // 정답/전체 문제 표시
        verbalResultText.text = $"{verbalCorrect} / {verbalTotal}";
        practicalResultText.text = $"{practicalCorrect} / {practicalTotal}";
        arithmeticResultText.text = $"{arithmeticCorrect} / {arithmeticTotal}";

        // 점수
        scoreText.text = totalScore.ToString();

        // 블랙 오버레이 페이드아웃
        if (blackOverlay != null)
            StartCoroutine(FadeOutBlackOverlay());

        // 파이어스토어 업로드
        UploadResultIfNeeded();
    }

    private IEnumerator FadeOutBlackOverlay()
    {
        CanvasGroup canvasGroup = blackOverlay.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogWarning("BlackOverlay에 CanvasGroup이 없음");
            yield break;
        }

        float duration = 1.5f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;
        }

        blackOverlay.SetActive(false);
    }

    private void UploadResultIfNeeded()
    {
        if (DataManager.Instance == null || DataManager.Instance.GetIsGuest()) return;

        GameResultData result = new GameResultData
        {
            user_id = DataManager.Instance.GetUserId(),
            score = totalScore,
            verbal_total = verbalTotal,
            verbal_correct = verbalCorrect,
            practical_total = practicalTotal,
            practical_correct = practicalCorrect,
            arithmetic_total = arithmeticTotal,
            arithmetic_correct = arithmeticCorrect,
            duration_ms = (long)(playDuration * 1000),
            timestamp = DateTime.UtcNow
        };

        FirestoreUploader.Instance.UploadGameResult(result);
    }

    public void SetResultData(int score,
                              int vTotal, int vCorrect,
                              int pTotal, int pCorrect,
                              int aTotal, int aCorrect,
                              float duration)
    {
        totalScore = score;
        verbalTotal = vTotal;
        verbalCorrect = vCorrect;
        practicalTotal = pTotal;
        practicalCorrect = pCorrect;
        arithmeticTotal = aTotal;
        arithmeticCorrect = aCorrect;
        playDuration = duration;
        Debug.Log($"[ResultPanelManager] SetResultData 호출됨");
        Debug.Log($"점수: {totalScore}, 어휘: {verbalCorrect}/{verbalTotal}, 실용: {practicalCorrect}/{practicalTotal}, 연산: {arithmeticCorrect}/{arithmeticTotal}, 시간: {duration}");
    }

    public void OnAnalysisButton() => SceneManager.LoadScene("AnalysisScene");
    public void OnRestartButton() => SceneManager.LoadScene("GameScene");
    public void OnMenuButton() => SceneManager.LoadScene("MainMenu");
    

}
