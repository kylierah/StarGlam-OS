using UnityEngine;

public class ClueManager : MonoBehaviour
{
    public static ClueManager Instance { get; private set; }

    [Header("Day 1 — 밤 (StarGlamOS)")]
    public bool hasSeenLeakedPhoto = false;
    public bool hasDiscoveredMirrorClue = false;

    [Header("Day 2 — Hallway")]
    public bool hasAskedBoysAboutPhoto = false;
    public bool isFriendlyWithBoys = false;
    public bool hasInspectedLocker = false;
    public bool hasUnlockedLocker = false;
    public bool hasFoundCamcorderClue = false;

    [Header("Day 2 — Cafeteria & Yearbook Club")]
    public bool hasTalkedToMia = false;
    public bool hasHeardMayaHint = false;
    public bool hasTalkedToImani = false;
    public bool hasSeenCroppedPhotoClue = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 나중에 LLM 시스템 프롬프트(미니 RAG)에 그대로 이어 붙일 수 있는 상태 요약
    public string GetClueSummaryForLLM()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (hasAskedBoysAboutPhoto) sb.AppendLine("- Sera already asked Leo & Evan about the leaked BuzzBoard photo.");
        if (hasUnlockedLocker) sb.AppendLine("- Sera unlocked Leo's hallway locker.");
        if (hasFoundCamcorderClue) sb.AppendLine("- Sera found Leo's camcorder / MiniDV tape inside his locker.");
        if (hasHeardMayaHint) sb.AppendLine("- Mia hinted at something personal involving Maya.");
        if (hasSeenCroppedPhotoClue) sb.AppendLine("- Imani noticed she was cropped out of the yearbook photo.");
        return sb.ToString();
    }
}