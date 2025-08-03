using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
//using UnityEditor.Localization.Plugins.XLIFF.V12;

public class GeminiRequester : MonoBehaviour
{
    [SerializeField] private string apiKey = "AIzaSyDkoJcbrJNLCa6rlPHbSUoPqnK48TFL3uM";
    private string apiUrl =>
      $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";

    public IEnumerator RequestGeminiFeedback(string prompt, System.Action<string> onResult)
    {
        string requestJson = "{\"contents\":[{\"parts\":[{\"text\":\"" + prompt + "\"}]}]}";

        using var request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(requestJson);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            
            string responseText = request.downloadHandler.text;
            string extracted = ExtractTextFromGeminiResponse(responseText);
            print(responseText);
            print(extracted);
            onResult?.Invoke(extracted);
        }
        else
        {
            Debug.LogError("Gemini 요청 실패: " + request.error);
            onResult?.Invoke("⚠️ 피드백 생성 실패. 다시 시도해 주세요.");
        }
    }

    private string ExtractTextFromGeminiResponse(string json)
    {
        int idx = json.IndexOf("\"text\":");
        if (idx == -1) return "❌ 응답 분석 실패";

        int start = json.IndexOf("\"", idx + 7) + 1;
        int end = json.IndexOf("\"", start);
        return json.Substring(start, end - start).Replace("\\n", "\n");
    }
}
