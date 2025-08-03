using Firebase.Firestore;
using UnityEngine;
using System.Collections.Generic; // ✅ Dictionary 사용을 위한 네임스페이스


public class FirestoreUploader : MonoBehaviour
{
    public static FirestoreUploader Instance;

    private FirebaseFirestore db;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            db = FirebaseFirestore.DefaultInstance;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ✅ GameResultData를 받아 업로드하는 메서드
    public async void UploadGameResult(GameResultData result)
    {
        try
        {
            DocumentReference docRef = db.Collection("game_results").Document();

            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "user_id", result.user_id },
                { "score", result.score },
                { "verbal_total", result.verbal_total },
                { "verbal_correct", result.verbal_correct },
                { "practical_total", result.practical_total },
                { "practical_correct", result.practical_correct },
                { "arithmetic_total", result.arithmetic_total },
                { "arithmetic_correct", result.arithmetic_correct },
                { "duration_ms", result.duration_ms },
                { "timestamp", Timestamp.GetCurrentTimestamp() }  // Firebase Timestamp 형식 사용
            };

            await docRef.SetAsync(data);
            Debug.Log("[FirestoreUploader] 게임 결과 업로드 성공");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[FirestoreUploader] 게임 결과 업로드 실패: " + e.Message);
        }
    }
}
