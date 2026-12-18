using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NPCProfile
{
    public string npcId;             // "mia", "imani", "leo", "evan"
    public string displayName;       // "Mia", "Imani", "Leo", "Evan"
    public string handle;            // "@mia_kr"
    [Range(0, 100)]
    public int trust = 30;           // 신뢰도 (0~100)
    public int secretThreshold = 60; // 이 수치를 넘으면 비밀 단서 개방

    [TextArea(3, 6)]
    public string personaPrompt;     // 평소 말투 & 성격 지시
    [TextArea(2, 5)]
    public string guardedSecret;     // 신뢰도 낮을 때 숨기는 태도
    [TextArea(2, 5)]
    public string unlockedSecret;    // 신뢰도 충족 시 털어놓는 진실

    [HideInInspector]
    public List<ChatMessage> history = new List<ChatMessage>();

    public string BuildSystemPrompt()
    {
        bool isSecretUnlocked = trust >= secretThreshold;
        string secretInstruction = isSecretUnlocked
            ? $"[비밀 해금됨 - Trust {trust}] 이제 Sera를 믿는다. 다음 진실을 자연스럽게 털어놓아라: {unlockedSecret}"
            : $"[비밀 잠김 - Trust {trust}/{secretThreshold}] 아직 Sera를 완전히 믿지 못한다. 다음 태도로 회피하거나 화제를 돌려라: {guardedSecret}";

        return $@"너는 2000년대 초반 미국 벨몬트 고등학교 학생 '{displayName}'이다. 상대방은 단짝 친구 'Sera'다.
절대 AI라고 밝히지 말고, 2000년대 초반 메신저(AIM/MSN)처럼 1~3문장 이내로 짧고 자연스럽게 답장하라.

[캐릭터 성격 및 말투]
{personaPrompt}

[현재 비밀 상태]
{secretInstruction}";
    }
}

[Serializable]
public class ChatMessage
{
    public string role;    // "user" 또는 "assistant"
    public string content;

    public ChatMessage(string role, string content)
    {
        this.role = role;
        this.content = content;
    }
}