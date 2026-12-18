using System.Collections.Generic;
using UnityEngine;

public class LeoAIController : MonoBehaviour
{
    [Header("게임이 직접 추적하는 상태")]
    public int leoTrust = 1;                 // 0 ~ 5
    public int currentDay = 2;
    public string currentMood = "calm";
    public List<string> unlockedClues = new List<string>();

    [Header("Mini-RAG 연결")]
    public SimpleMemoryRAG memoryRAG;

    [Header("UI 연결")]
    public LeoTrustUI trustUI;

    // Trust UI를 화면에 표시하고 현재 상태로 갱신
    public void UpdateTrustUI()
    {
        if (trustUI != null)
        {
            trustUI.Show();
        }
    }

    // 1) 모델에 보낼 시스템 프롬프트 생성 (상태 + RAG 포함)
    public string BuildPrompt(string playerMessage)
    {
        string retrieved = memoryRAG != null
            ? memoryRAG.RetrieveMemories(playerMessage, leoTrust)
            : "None";

        string cluesText = unlockedClues.Count > 0
            ? string.Join(", ", unlockedClues)
            : "none";

        return
            "You are Leo, a high school student in a Y2K mystery game.\n" +
            "Keep replies short (1-2 sentences), natural, and in-character.\n\n" +
            "[Current Game State]\n" +
            "- Day: " + currentDay + "\n" +
            "- Trust toward player (0-5): " + leoTrust + "\n" +
            "- Current Mood: " + currentMood + "\n" +
            "- Player's Known Clues: " + cluesText + "\n\n" +
            "[Retrieved Memories]\n" + retrieved + "\n\n" +
            "[Rules]\n" +
            "Respond ONLY with valid JSON matching this schema:\n" +
            "{\n" +
            "  \"reply\": \"short dialogue line\",\n" +
            "  \"trust_delta\": -1 or 0 or 1,\n" +
            "  \"mood\": \"calm\" | \"nervous\" | \"defensive\" | \"friendly\",\n" +
            "  \"unlock_clue\": \"none\" | \"locker_hint_04\" | \"locker_hint_12\" | \"camcorder_rumor\"\n" +
            "}\n" +
            "Player says: \"" + playerMessage + "\"";
    }

    // 2) 모델 응답(JSON) 파싱 -> 게임 상태 변경 (Raw 출력은 플레이어에게 숨김)
    public string ApplyModelResponse(string rawJson)
    {
        try
        {
            NPCResponseData data = JsonUtility.FromJson<NPCResponseData>(rawJson);
            if (data == null || string.IsNullOrEmpty(data.reply))
                return "...";

            // Trust 범위 제한 (-1 ~ 1만 허용, 전체 0 ~ 5)
            int clampedDelta = Mathf.Clamp(data.trust_delta, -1, 1);
            leoTrust = Mathf.Clamp(leoTrust + clampedDelta, 0, 5);

            // Closed list 체크 (허용된 값만 반영)
            if (data.mood == "calm" || data.mood == "nervous" ||
                data.mood == "defensive" || data.mood == "friendly")
            {
                currentMood = data.mood;
            }

            if (data.unlock_clue != "none" && !string.IsNullOrEmpty(data.unlock_clue))
            {
                if (!unlockedClues.Contains(data.unlock_clue))
                {
                    unlockedClues.Add(data.unlock_clue);
                    Debug.Log("[GameState] 새 단서 해금됨: " + data.unlock_clue);
                }
            }

            Debug.Log("[GameState] Trust: " + leoTrust + ", Mood: " + currentMood);
            UpdateTrustUI();

            // 플레이어에게는 정제된 대사만 반환
            return data.reply;
        }
        catch
        {
            Debug.LogWarning("[LeoAIController] JSON 파싱 실패, 기본 응답 사용");
            return "Uh, what did you just say?";
        }
    }
}