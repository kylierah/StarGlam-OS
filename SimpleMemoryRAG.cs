using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MemoryItem
{
    public string id;
    public string memoryGroup;   // 예: "Locker_Clues", "Hallway_Rumors"
    public string[] keywords;    // 검색 키워드
    public int minTrust;         // 이 신뢰도 이상일 때만 꺼냄
    [TextArea] public string content;
}

public class SimpleMemoryRAG : MonoBehaviour
{
    public List<MemoryItem> leoMemories = new List<MemoryItem>()
    {
        new MemoryItem {
            id = "mem_locker_date",
            memoryGroup = "Locker_Clues",
            keywords = new[] { "locker", "code", "password", "number", "사물함", "비번", "비밀번호" },
            minTrust = 1,
            content = "Leo remembers the locker combo starts with April (04)."
        },
        new MemoryItem {
            id = "mem_locker_day",
            memoryGroup = "Locker_Clues",
            keywords = new[] { "locker", "buzz", "board", "date", "사물함", "게시판", "날짜" },
            minTrust = 2,
            content = "Leo saw Evan staring at a 12th-day note near the BuzzBoard."
        },
        new MemoryItem {
            id = "mem_camcorder",
            memoryGroup = "Hallway_Rumors",
            keywords = new[] { "camera", "camcorder", "video", "mia", "캠코더", "영상", "미아" },
            minTrust = 0,
            content = "Leo heard Mia went to the cafeteria with a camcorder after class."
        }
    };

    // 플레이어 질문과 현재 신뢰도에 맞는 기억 최대 2개 반환
    public string RetrieveMemories(string playerInput, int currentTrust)
    {
        string lowerInput = playerInput.ToLower();
        List<string> results = new List<string>();

        foreach (var mem in leoMemories)
        {
            if (currentTrust < mem.minTrust) continue;

            foreach (var kw in mem.keywords)
            {
                if (lowerInput.Contains(kw.ToLower()))
                {
                    results.Add($"[{mem.memoryGroup}] {mem.content}");
                    break;
                }
            }

            if (results.Count >= 2) break;
        }

        if (results.Count == 0)
            return "No specific memories triggered.";

        return string.Join("\n", results);
    }
}