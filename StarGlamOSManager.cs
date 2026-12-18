using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LLMUnity;

public class StarletOSManager : MonoBehaviour
{
    [Header("LLM 연결 (LLM_Engine 오브젝트의 LLMCharacter)")]
    public LLMCharacter llmCharacter;

    [Header("NPC 프로필 데이터 (Mia, Imani, Leo, Evan)")]
    public List<NPCProfile> npcProfiles = new List<NPCProfile>();

    [Header("PinkMail UI 연결")]
    public TextMeshProUGUI partnerNameText;   // Text_PartnerName
    public TextMeshProUGUI trustStatusText;   // Text_TrustStatus
    public TextMeshProUGUI chatLogText;       // Scroll View 안의 채팅 내용 Text
    public TMP_InputField messageInput;       // 메시지 입력창
    public Button sendButton;                 // 전송 버튼

    [Header("친구 선택 버튼")]
    public Button btnMia;
    public Button btnImani;
    public Button btnLeo;
    public Button btnEvan;

    private NPCProfile currentNPC;
    private bool isGenerating = false;

    private void Start()
    {
        if (npcProfiles.Count == 0)
        {
            InitDefaultNPCs();
        }

        if (btnMia != null) btnMia.onClick.AddListener(() => SelectNPC("mia"));
        if (btnImani != null) btnImani.onClick.AddListener(() => SelectNPC("imani"));
        if (btnLeo != null) btnLeo.onClick.AddListener(() => SelectNPC("leo"));
        if (btnEvan != null) btnEvan.onClick.AddListener(() => SelectNPC("evan"));

        if (sendButton != null) sendButton.onClick.AddListener(OnSendMessage);
        if (messageInput != null)
        {
            messageInput.onSubmit.AddListener(_ => OnSendMessage());
        }

        // 기본으로 첫 번째 친구(Mia) 선택
        if (npcProfiles.Count > 0)
        {
            SelectNPC(npcProfiles[0].npcId);
        }
    }

    private void InitDefaultNPCs()
    {
        npcProfiles.Add(new NPCProfile
        {
            npcId = "mia",
            displayName = "Mia",
            handle = "@mia_glam",
            trust = 45,
            secretThreshold = 60,
            personaPrompt = "벨몬트 고교의 퀸카. 새침하지만 Sera에겐 은근히 다정하고, 'OMG', 'literally', 'totes' 같은 2000년대 하이틴 슬랭을 섞어 쓴다.",
            guardedSecret = "어젯밤 파티에서 무슨 일이 있었는지 묻는 질문에는 네일 아트나 쇼핑 얘기로 딴청을 피운다.",
            unlockedSecret = "사실 어젯밤 체육관 뒤편에서 Evan이 누군가의 사물함 열쇠를 몰래 챙기는 걸 봤다."
        });

        npcProfiles.Add(new NPCProfile
        {
            npcId = "imani",
            displayName = "Imani",
            handle = "@imani_beats",
            trust = 50,
            secretThreshold = 65,
            personaPrompt = "쿨하고 직설적인 음악 천재. 이모티콘을 적게 쓰고 핵심만 쿨하게 말하지만 의리가 깊다.",
            guardedSecret = "학교 가십 사이트(TheSlap) 관리자 계정에 대해서는 '관심 없다'며 선을 긋는다.",
            unlockedSecret = "TheSlap에 익명 폭로글을 올린 IP가 학교 방송실 컴퓨터에서 접속된 기록을 찾아냈다."
        });

        npcProfiles.Add(new NPCProfile
        {
            npcId = "leo",
            displayName = "Leo",
            handle = "@leo_sk8",
            trust = 35,
            secretThreshold = 55,
            personaPrompt = "장난기 많고 느긋한 스케이터 보이. 'yo', 'chill', 'dude'를 자주 쓰며 농담을 던진다.",
            guardedSecret = "캠코더 영상 파일(Cam_Clips)이 지워진 이유에 대해선 '기계가 낡아서 날아간 거겠지'라며 얼버무린다.",
            unlockedSecret = "삭제된 캠코더 원본 백업 테이프를 자기 백팩 안쪽 주머니에 숨겨두었다."
        });

        npcProfiles.Add(new NPCProfile
        {
            npcId = "evan",
            displayName = "Evan",
            handle = "@evan_official",
            trust = 25,
            secretThreshold = 70,
            personaPrompt = "모범생 학생회장이지만 속을 알 수 없는 미스터리한 성격. 예의 바르고 정돈된 문장을 구사한다.",
            guardedSecret = "사물함 사건이나 비밀 다이어리에 대해서는 철저히 규정과 원칙 얘기만 하며 방어한다.",
            unlockedSecret = "사실 누군가의 협박 쪽지를 받고 증거를 없애기 위해 사물함을 열 수밖에 없었다고 고백한다."
        });
    }

    public void SelectNPC(string id)
    {
        if (isGenerating) return;

        NPCProfile found = npcProfiles.Find(n => n.npcId == id);
        if (found == null) return;

        currentNPC = found;

        if (llmCharacter != null)
        {
            llmCharacter.SetPrompt(currentNPC.BuildSystemPrompt(), true);
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (currentNPC == null) return;

        if (partnerNameText != null)
            partnerNameText.text = $"{currentNPC.displayName} ({currentNPC.handle})";

        if (trustStatusText != null)
        {
            string lockState = currentNPC.trust >= currentNPC.secretThreshold ? "UNLOCKED" : "LOCKED";
            trustStatusText.text = $"Trust: {currentNPC.trust}% [{lockState}]";
        }

        if (chatLogText != null)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (var msg in currentNPC.history)
            {
                string sender = msg.role == "user" ? "<color=#FF1493><b>Sera:</b></color>" : $"<color=#6A5ACD><b>{currentNPC.displayName}:</b></color>";
                sb.AppendLine($"{sender} {msg.content}");
            }
            chatLogText.text = sb.ToString();
        }
    }

    public async void OnSendMessage()
    {
        if (isGenerating || currentNPC == null || messageInput == null) return;

        string userText = messageInput.text.Trim();
        if (string.IsNullOrEmpty(userText)) return;

        messageInput.text = "";
        isGenerating = true;
        if (sendButton != null) sendButton.interactable = false;

        // 유저 메시지 기록
        currentNPC.history.Add(new ChatMessage("user", userText));

        // 친밀한 대화 시 신뢰도 소폭 상승 (예시: 메시지당 +5)
        currentNPC.trust = Mathf.Clamp(currentNPC.trust + 5, 0, 100);
        if (llmCharacter != null)
        {
            llmCharacter.SetPrompt(currentNPC.BuildSystemPrompt(), false);
        }

        RefreshUI();

        string aiReply = "...";
        if (llmCharacter != null)
        {
            aiReply = await llmCharacter.Chat(userText);
        }
        else
        {
            await Task.Delay(300);
            aiReply = "(LLMCharacter가 연결되지 않았습니다. Inspector에서 연결해 주세요.)";
        }

        currentNPC.history.Add(new ChatMessage("assistant", aiReply.Trim()));

        isGenerating = false;
        if (sendButton != null) sendButton.interactable = true;

        RefreshUI();
    }
}
