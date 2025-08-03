using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizSystem : MonoBehaviour
{
    public FirestoreQuizLoader quizLoader;

    [Header("문제 텍스트 (UI용 TextMeshProUGUI)")]
    public TextMeshProUGUI questionText;

    [Header("선택지 텍스트 (3D TextMeshPro)")]
    public TextMeshPro option1Text;
    public TextMeshPro option2Text;

    [Header("선택지 오브젝트")]
    public GameObject option1Object;
    public GameObject option2Object;

    [Header("퀴즈 UI & 타이머")]
    public GameObject quizCanvas;
    public Slider countdownSlider;

    [Header("플레이어 위치 기준")]
    public Transform playerTransform;
    public float playerSpeed = 5f;
    public float quizDuration = 10f;

    [Header("정답/오답 팝업")]
    public GameObject correctPopup;
    public GameObject wrongPopup;

    private QuizData currentQuiz;
    private bool isQuizActive = false;
    private bool isGameOver = false;
    private bool isAnswered = false;
    private float timeLeft = 10f;

    async void Start()
    {
        quizCanvas.SetActive(false);
        option1Object.SetActive(false);
        option2Object.SetActive(false);

        int level = DataManager.Instance.GetUserLevel();
        string langCode = DataManager.Instance.GetLanguageCode();

        await quizLoader.LoadQuizDataAsync(level, langCode);
        StartCoroutine(WaitForQuizLoadAndStart());
    }

    IEnumerator WaitForQuizLoadAndStart()
    {
        yield return new WaitUntil(() => quizLoader.IsQuizLoadCompleted);
        ShowNextQuiz();
    }

    void Update()
    {
        if (!isQuizActive || isGameOver) return;

        timeLeft -= Time.deltaTime;
        countdownSlider.value = timeLeft;

        if (timeLeft <= 0f)
        {
            Debug.Log("⏰ 제한 시간 초과 - 오답 처리");
            OnOptionCollision(false);
        }
    }

    void ShowNextQuiz()
    {
        if (isGameOver)
        {
            Debug.Log("[QuizSystem] 게임오버 상태 - 더 이상 문제 출제하지 않음");
            return;
        }

        currentQuiz = quizLoader.GetNextQuiz();
        if (currentQuiz == null)
        {
            Debug.Log("❗ 더 이상 퀴즈가 없습니다.");
            return;
        }

        string lang = DataManager.Instance.GetLanguageCode();
        string question = currentQuiz.GetLocalizedQuestion(lang);

        Debug.Log($"📘 문제 출제: {question}");

        questionText.text = question;
        option1Text.text = currentQuiz.option1;
        option2Text.text = currentQuiz.option2;

        // === 정답 여부 갱신 ===
        var option1Collider = option1Object.GetComponent<QuizOptionCollider>();
        var option2Collider = option2Object.GetComponent<QuizOptionCollider>();
        if (option1Collider != null) option1Collider.isCorrect = (currentQuiz.correctIndex == 1);
        if (option2Collider != null) option2Collider.isCorrect = (currentQuiz.correctIndex == 2);

        // 위치 재설정
        float spawnZ = playerTransform.position.z + playerSpeed * quizDuration;
        Vector3 center = new Vector3(0f, option1Object.transform.position.y, spawnZ);

        option1Object.transform.position = center + new Vector3(-1.5f, 0f, 0f);
        option2Object.transform.position = center + new Vector3(1.5f, 0f, 0f);

        option1Object.SetActive(true);
        option2Object.SetActive(true);
        quizCanvas.SetActive(true);

        // 타이머 초기화
        timeLeft = quizDuration;
        countdownSlider.maxValue = quizDuration;
        countdownSlider.value = quizDuration;
        isQuizActive = true;
        isAnswered = false;
    }

    public void OnOptionCollision(bool isCorrectOption)
    {
        if (!isQuizActive || isAnswered || isGameOver) return;

        Debug.Log($"🎯 옵션 충돌됨 - 정답 여부: {isCorrectOption}");
        HandleAnswer(isCorrectOption);
    }

    void HandleAnswer(bool isCorrect)
    {
        isAnswered = true;
        isQuizActive = false;

        if (currentQuiz != null)
        {
            string category = currentQuiz.category.ToLower();

            switch (category)
            {
                case "verbal":
                case "lexical_dyscalculia":
                    DataManager.Instance.IncrementVerbalTotal();
                    if (isCorrect) DataManager.Instance.IncrementVerbalCorrect();
                    break;

                case "practical":
                case "practical_dyscalculia":
                    DataManager.Instance.IncrementPracticalTotal();
                    if (isCorrect) DataManager.Instance.IncrementPracticalCorrect();
                    break;

                case "arithmetic":
                case "arithmetic_dyscalculia":
                    DataManager.Instance.IncrementArithmeticTotal();
                    if (isCorrect) DataManager.Instance.IncrementArithmeticCorrect();
                    break;

                default:
                    Debug.LogWarning($"[오류] 알 수 없는 카테고리: {category}");
                    break;
            }

            DataManager.Instance.LogQuizResult(currentQuiz.category, isCorrect);
        }

        if (isCorrect)
        {
            Debug.Log("✅ 정답입니다!");
            SFXManager.Instance.PlayCorrect();
            TimeManager.Instance.AddTime(10f);
            ShowPopup(correctPopup);
        }
        else
        {
            SFXManager.Instance.PlayWrong();
            Debug.Log("❌ 오답입니다!");
            TimeManager.Instance.SubtractTime(5f);
            ShowPopup(wrongPopup);
        }

        StartCoroutine(ShowNextQuizAfterDelay());
    }

    IEnumerator ShowNextQuizAfterDelay()
    {
        option1Object.SetActive(false);
        option2Object.SetActive(false);
        quizCanvas.SetActive(false);

        yield return new WaitForSeconds(3f);
        ShowNextQuiz();
    }

    public void StopQuiz()
    {
        isQuizActive = false;
        isGameOver = true;

        if (option1Object != null) option1Object.SetActive(false);
        if (option2Object != null) option2Object.SetActive(false);
        if (quizCanvas != null) quizCanvas.SetActive(false);

        CancelInvoke(nameof(HidePopups));

        Debug.Log("[QuizSystem] 퀴즈 중단 - 오브젝트 비활성화 완료");
    }

    private void ShowPopup(GameObject popup)
    {
        popup.SetActive(true);
        Invoke(nameof(HidePopups), 1.5f);
    }

    private void HidePopups()
    {
        correctPopup.SetActive(false);
        wrongPopup.SetActive(false);
    }

    public void ForceHidePopups()
    {
        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup != null) wrongPopup.SetActive(false);
        CancelInvoke(nameof(HidePopups));
    }
}
