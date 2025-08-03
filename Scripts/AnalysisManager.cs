using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase.Firestore;
using UnityEngine.Localization;   // 추가
using UnityEngine.Localization.Settings;

public class AnalysisManager : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button totalButton;
    public Button verbalButton;
    public Button practicalButton;
    public Button arithmeticButton;
    public Button menuButton;

    [Header("Graph")]
    public RectTransform graphAreaPanel;
    public GameObject[] pointObjects = new GameObject[11];
    public RectTransform linePrefab;
    private List<RectTransform> lineSegments = new List<RectTransform>();

    [Header("Text")]
    public TextMeshProUGUI improvementText;
    public TextMeshProUGUI categoryNameText;
    public TextMeshProUGUI averageAccuracyText;

    [Header("Localization Keys")]
    public LocalizedString averageKey;       // Smart String: "Average : {0}%"
    public LocalizedString improvementKey;
    public LocalizedString totalKey;         // "Total"
    public LocalizedString verbalKey;        // "Verbal"
    public LocalizedString practicalKey;     // "Practical"
    public LocalizedString arithmeticKey;    // "Arithmetic"

    private enum Category { Total, Verbal, Practical, Arithmetic }
    private Category currentCategory = Category.Total;

    private List<GameResultData> gameResults = new List<GameResultData>();

    void Start()
    {
        totalButton.onClick.AddListener(() => { currentCategory = Category.Total; DrawGraph(); SFXManager.Instance.PlayClick(); });
        verbalButton.onClick.AddListener(() => { currentCategory = Category.Verbal; DrawGraph(); SFXManager.Instance.PlayClick(); });
        practicalButton.onClick.AddListener(() => { currentCategory = Category.Practical; DrawGraph(); SFXManager.Instance.PlayClick(); });
        arithmeticButton.onClick.AddListener(() => { currentCategory = Category.Arithmetic; DrawGraph(); SFXManager.Instance.PlayClick(); });
        menuButton.onClick.AddListener(() => { UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); SFXManager.Instance.PlayClick(); });

        gameResults = DataManager.Instance.GetAnalysisResults();
        DrawGraph();
    }

    void DrawGraph()
    {
        foreach (var point in pointObjects)
            point.SetActive(false);
        ClearLines();

        if (gameResults == null || gameResults.Count == 0)
        {
            improvementText.text = "No data available.";
            categoryNameText.text = "";
            averageAccuracyText.text = "";
            return;
        }

        gameResults.Sort((a, b) => b.timestamp.CompareTo(a.timestamp));

        List<float> validAccuracies = new List<float>();
        foreach (var data in gameResults)
        {
            float acc = GetAccuracy(data, currentCategory);
            if (!float.IsNaN(acc))
                validAccuracies.Add(acc);
        }

        // 향상도 계산
        if (validAccuracies.Count < 2)
            improvementText.text = "Not enough data.";
        else
        {
            float first = validAccuracies[validAccuracies.Count - 1];
            float last = validAccuracies[0];
            int improvement = Mathf.RoundToInt((last - first) * 100f);
            improvementText.text = improvementKey.GetLocalizedString(improvement);
        }

        // 평균 정확도 계산
        if (validAccuracies.Count > 0)
        {
            float avg = 0f;
            foreach (var acc in validAccuracies) avg += acc;
            avg /= validAccuracies.Count;
            UpdateTexts(avg);  // Localization 적용
        }
        else
        {
            averageAccuracyText.text = averageKey.GetLocalizedString(0); // 데이터 없으면 0%
            UpdateCategoryName();
        }

        int pointCount = Mathf.Min(gameResults.Count, pointObjects.Length);

        // 점 좌표 + 점 활성화
        Vector2[] allPositions = new Vector2[pointCount];
        bool[] hasValue = new bool[pointCount];

        for (int i = 0; i < pointCount; i++)
        {
            float acc = GetAccuracy(gameResults[i], currentCategory);
            bool valid = !float.IsNaN(acc);

            float y = valid ? Mathf.Lerp(-450f, 450f, acc) : 0f;
            float x = GetXPosition(pointObjects.Length - 1 - i);
            Vector2 anchoredPos = new Vector2(x, y);
            allPositions[i] = anchoredPos;
            hasValue[i] = valid;

            if (valid)
            {
                pointObjects[pointObjects.Length - 1 - i].GetComponent<RectTransform>().anchoredPosition = anchoredPos;
                pointObjects[pointObjects.Length - 1 - i].SetActive(true);
            }
        }

        // 선 연결 (유효한 점만 연결)
        Vector2? lastValidPos = null;
        for (int i = 0; i < pointCount; i++)
        {
            if (hasValue[i])
            {
                if (lastValidPos.HasValue)
                    CreateLine(lastValidPos.Value, allPositions[i]);
                lastValidPos = allPositions[i];
            }
        }
    }

    void UpdateTexts(float avg)
    {
        averageAccuracyText.text = averageKey.GetLocalizedString(Mathf.RoundToInt(avg * 100f));
        UpdateCategoryName();
    }

    void UpdateCategoryName()
    {
        switch (currentCategory)
        {
            case Category.Total:
                categoryNameText.text = totalKey.GetLocalizedString();
                break;
            case Category.Verbal:
                categoryNameText.text = verbalKey.GetLocalizedString();
                break;
            case Category.Practical:
                categoryNameText.text = practicalKey.GetLocalizedString();
                break;
            case Category.Arithmetic:
                categoryNameText.text = arithmeticKey.GetLocalizedString();
                break;
        }
    }

    void CreateLine(Vector2 start, Vector2 end)
    {
        Vector2 dir = end - start;
        float length = dir.magnitude;

        RectTransform line = Instantiate(linePrefab, graphAreaPanel);
        line.sizeDelta = new Vector2(length, 7f);
        line.anchoredPosition = start + dir * 0.5f;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        line.localRotation = Quaternion.Euler(0, 0, angle);

        lineSegments.Add(line);
    }

    void ClearLines()
    {
        foreach (var line in lineSegments)
            Destroy(line.gameObject);
        lineSegments.Clear();
    }

    float GetXPosition(int index)
    {
        float spacing = 1000f / (pointObjects.Length - 1);
        return -500f + index * spacing;
    }

    float GetAccuracy(GameResultData data, Category cat)
    {
        switch (cat)
        {
            case Category.Verbal:
                return data.verbal_total == 0 ? float.NaN : (float)data.verbal_correct / data.verbal_total;
            case Category.Practical:
                return data.practical_total == 0 ? float.NaN : (float)data.practical_correct / data.practical_total;
            case Category.Arithmetic:
                return data.arithmetic_total == 0 ? float.NaN : (float)data.arithmetic_correct / data.arithmetic_total;
            case Category.Total:
                int totalCorrect = data.verbal_correct + data.practical_correct + data.arithmetic_correct;
                int totalCount = data.verbal_total + data.practical_total + data.arithmetic_total;
                return totalCount == 0 ? float.NaN : (float)totalCorrect / totalCount;
            default:
                return float.NaN;
        }
    }
}
