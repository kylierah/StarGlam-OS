using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using LLMUnity;

public class StarGlamMessengerManager : MonoBehaviour
{
    [Header("LLM Engine Reference")]
    public LLMAgent llmAgent;

    [Header("OS 전체 캔버스 (비워두면 StarGlamOS_Canvas 자동 탐색)")]
    public GameObject osRootCanvas;

    [Header("모니터 인트로 Quad & 종료 시 실행할 이벤트")]
    public GameObject introMonitorQuad;
    public UnityEvent onOSClosed;

    [Header("Auto-Connected UI")]
    public InputField chatInputField;
    public Button sendButton;
    public Transform chatContentContainer;
    public Text activeChatHeaderText;
    public Text activeStatusText;
    public Text taskbarTabText;

    [Header("Story Evidence Photos (Drag Sprite Here)")]
    public Sprite leakedPartyPhotoSprite;

    [Header("Optional Custom Assets")]
    public Font customRetroFont;
    public Sprite customLeftBubbleSprite;
    public Sprite customRightBubbleSprite;

    [Header("Investigation State")]
    public string currentChatTarget = "@Mia_xo";
    public bool hasDiscoveredMirrorClue = false;
    public bool hasDiscoveredCamcorderClue = false;

    public SeraMoodUI seraMoodUI;
    private bool moodChangedFromLeak = false;

    private readonly string[] friendHandles = { "@Mia_xo", "@Evan_K", "@Imani_B", "@Leo_99" };
    private readonly string[] friendMoods = {
        "TODAY 204  |  TOTAL 9,812   ::   ★ MY MOOD: SHOOKETH!! ~* xoxo",
        "TODAY 88   |  TOTAL 4,120   ::   ★ STUDENT COUNCIL PREP & CHILL ~",
        "TODAY 315  |  TOTAL 12,409  ::   ⚡ SPILLING THE TEA RN!!",
        "TODAY 42   |  TOTAL 1,998   ::   📹 SKATEPARK + EDITING MINIDV..."
    };

    private Dictionary<string, string> characterPersonas = new Dictionary<string, string>();
    private Dictionary<string, List<ChatEntry>> chatHistories = new Dictionary<string, List<ChatEntry>>();
    private Dictionary<string, Sprite> avatarSprites = new Dictionary<string, Sprite>();
    private List<Button> contactButtons = new List<Button>();

    private ScrollRect chatScrollRect;
    private Button choiceBtn0;
    private Button choiceBtn1;
    private Text choiceTxt0;
    private Text choiceTxt1;

    private GameObject photoViewerModal;
    private Sprite generatedLeftBubble;
    private Sprite generatedRightBubble;

    private struct ChatEntry
    {
        public bool isPlayer;
        public string sender;
        public string message;
        public string time;
        public Sprite attachmentSprite;
        public string attachmentCaption;
    }

    private void Awake()
    {
        InitializePersonas();
        BuildPixelBubbleSprites();
    }

    private void Start()
    {
        SeedInitialChats();

        if (llmAgent == null)
        {
            GameObject engineObj = GameObject.Find("LLM_Engine");
            if (engineObj != null) llmAgent = engineObj.GetComponent<LLMAgent>();
        }

        if (llmAgent != null)
        {
            llmAgent.grammar = "";
        }

        if (!characterPersonas.ContainsKey(currentChatTarget))
        {
            currentChatTarget = "@Mia_xo";
        }

        AutoBindStarGlamUI();
        SwitchChatTarget(currentChatTarget);
    }

    private void Update()
    {
        if (chatInputField != null && chatInputField.isFocused)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                OnSendButtonClicked();
            }
        }
    }

    private void BuildPixelBubbleSprites()
    {
        generatedLeftBubble = CreatePixelSpeechBubbleSprite(isRightTail: false);
        generatedRightBubble = CreatePixelSpeechBubbleSprite(isRightTail: true);
    }

    private Sprite CreatePixelSpeechBubbleSprite(bool isRightTail)
    {
        int w = 28;
        int h = 24;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color clear = new Color(0, 0, 0, 0);
        Color fill = Color.white;

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, clear);

        int bodyLeft = isRightTail ? 0 : 6;
        int bodyRight = isRightTail ? w - 7 : w - 1;

        for (int y = 0; y < h; y++)
        {
            for (int x = bodyLeft; x <= bodyRight; x++)
            {
                bool isCorner =
                    ((x == bodyLeft || x == bodyRight) && (y == 0 || y == 1 || y == h - 1 || y == h - 2)) ||
                    ((x == bodyLeft + 1 || x == bodyRight - 1) && (y == 0 || y == h - 1));

                if (!isCorner)
                    tex.SetPixel(x, y, fill);
            }
        }

        if (!isRightTail)
        {
            for (int y = 9; y <= 14; y++) tex.SetPixel(5, y, fill);
            for (int y = 10; y <= 14; y++) tex.SetPixel(4, y, fill);
            for (int y = 10; y <= 13; y++) tex.SetPixel(3, y, fill);
            for (int y = 11; y <= 13; y++) tex.SetPixel(2, y, fill);
            for (int y = 11; y <= 12; y++) tex.SetPixel(1, y, fill);
            tex.SetPixel(0, 12, fill);
        }
        else
        {
            for (int y = 9; y <= 14; y++) tex.SetPixel(w - 6, y, fill);
            for (int y = 10; y <= 14; y++) tex.SetPixel(w - 5, y, fill);
            for (int y = 10; y <= 13; y++) tex.SetPixel(w - 4, y, fill);
            for (int y = 11; y <= 13; y++) tex.SetPixel(w - 3, y, fill);
            for (int y = 11; y <= 12; y++) tex.SetPixel(w - 2, y, fill);
            tex.SetPixel(w - 1, 12, fill);
        }

        tex.Apply();

        Vector4 border = isRightTail
            ? new Vector4(4, 4, 10, 4)
            : new Vector4(10, 4, 4, 4);

        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }

    private Font GetRetroFont()
    {
        if (customRetroFont != null) return customRetroFont;
        if (activeStatusText != null && activeStatusText.font != null) return activeStatusText.font;
        if (activeChatHeaderText != null && activeChatHeaderText.font != null) return activeChatHeaderText.font;
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    private Sprite ExtractAvatarFromCard(Transform cardTransform)
    {
        if (cardTransform == null) return null;
        Image[] imgs = cardTransform.GetComponentsInChildren<Image>(true);
        foreach (var img in imgs)
        {
            if (img.transform != cardTransform && img.sprite != null && img.sprite.name != "Background" && img.sprite.name != "UISprite")
            {
                return img.sprite;
            }
        }
        return null;
    }

    private Transform FindChildRecursive(Transform parent, string targetName)
    {
        if (parent == null) return null;
        if (parent.name == targetName) return parent;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindChildRecursive(parent.GetChild(i), targetName);
            if (found != null) return found;
        }
        return null;
    }

    private void AutoBindStarGlamUI()
    {
        GameObject winObj = null;

        if (osRootCanvas != null)
        {
            Transform found = FindChildRecursive(osRootCanvas.transform, "Window_Chat");
            if (found != null) winObj = found.gameObject;
        }

        if (winObj == null)
        {
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (var root in roots)
            {
                if (root.name == "StarGlamOS_Canvas" || osRootCanvas == null)
                {
                    Transform found = FindChildRecursive(root.transform, "Window_Chat");
                    if (found != null)
                    {
                        winObj = found.gameObject;
                        if (osRootCanvas == null && root.name == "StarGlamOS_Canvas")
                            osRootCanvas = root;
                        break;
                    }
                }
            }
        }

        if (winObj == null)
        {
            Debug.LogError("[StarGlamOS] Window_Chat을 씬 전체에서 찾지 못했습니다! Hierarchy의 정확한 이름을 확인하세요.");
            return;
        }

        Debug.Log("[StarGlamOS] Window_Chat 연결 성공: " + winObj.name);
        Transform win = winObj.transform;

        Transform titleBar = win.Find("TitleBar");
        if (titleBar != null)
        {
            if (titleBar.GetComponent<StarGlamWindowDragger>() == null)
            {
                var dragger = titleBar.gameObject.AddComponent<StarGlamWindowDragger>();
                dragger.targetWindow = win.GetComponent<RectTransform>();
            }
            Transform titleTxtTr = titleBar.Find("TitleText");
            if (titleTxtTr != null) activeChatHeaderText = titleTxtTr.GetComponent<Text>();

            Transform closeTr = titleBar.Find("CloseButton");
            if (closeTr != null)
            {
                Button closeBtn = closeTr.GetComponent<Button>() ?? closeTr.gameObject.AddComponent<Button>();
                closeBtn.targetGraphic = closeTr.GetComponent<Image>();
                closeBtn.onClick.RemoveAllListeners();
                closeBtn.onClick.AddListener(CloseOS);
            }

            Transform minTr = titleBar.Find("MinBtn");
            if (minTr != null)
            {
                Button minBtn = minTr.GetComponent<Button>() ?? minTr.gameObject.AddComponent<Button>();
                minBtn.targetGraphic = minTr.GetComponent<Image>();
                minBtn.onClick.RemoveAllListeners();
                minBtn.onClick.AddListener(() => winObj.SetActive(false));
            }
        }

        Transform statusBar = win.Find("StatusBar");
        if (statusBar != null)
        {
            Transform moodTr = statusBar.Find("MoodText");
            if (moodTr != null)
            {
                activeStatusText = moodTr.GetComponent<Text>();
                if (customRetroFont == null && activeStatusText != null)
                    customRetroFont = activeStatusText.font;
            }
        }

        Transform tabTr = osRootCanvas != null
            ? FindChildRecursive(osRootCanvas.transform, "ActiveWindowTab")
            : null;
        if (tabTr == null)
        {
            GameObject tabObj = GameObject.Find("ActiveWindowTab");
            if (tabObj != null) tabTr = tabObj.transform;
        }
        if (tabTr != null)
        {
            Transform tabTxtTr = tabTr.Find("TabText");
            if (tabTxtTr != null) taskbarTabText = tabTxtTr.GetComponent<Text>();
        }

        Transform sidebar = win.Find("Sidebar_Contacts");
        contactButtons.Clear();
        avatarSprites.Clear();

        if (sidebar != null)
        {
            Transform myCard = sidebar.Find("MyProfileCard");
            Sprite seraSprite = ExtractAvatarFromCard(myCard);
            if (seraSprite != null) avatarSprites["@Sera_V"] = seraSprite;

            for (int i = 0; i < friendHandles.Length; i++)
            {
                Transform cTr = sidebar.Find("Contact_" + i);
                if (cTr != null)
                {
                    string targetHandle = friendHandles[i];
                    Sprite friendSprite = ExtractAvatarFromCard(cTr);
                    if (friendSprite != null) avatarSprites[targetHandle] = friendSprite;

                    Button btn = cTr.GetComponent<Button>();
                    if (btn == null) btn = cTr.gameObject.AddComponent<Button>();
                    btn.targetGraphic = cTr.GetComponent<Image>();
                    contactButtons.Add(btn);

                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => SwitchChatTarget(targetHandle));
                }
            }
        }

        Transform msgArea = win.Find("Area_Messages");
        if (msgArea != null)
        {
            var oldVlg = msgArea.GetComponent<VerticalLayoutGroup>();
            if (oldVlg != null) Destroy(oldVlg);
            var oldCsf = msgArea.GetComponent<ContentSizeFitter>();
            if (oldCsf != null) Destroy(oldCsf);

            if (msgArea.GetComponent<RectMask2D>() == null)
                msgArea.gameObject.AddComponent<RectMask2D>();

            chatScrollRect = msgArea.GetComponent<ScrollRect>();
            if (chatScrollRect == null)
                chatScrollRect = msgArea.gameObject.AddComponent<ScrollRect>();

            Transform contentTr = msgArea.Find("ScrollContent");
            if (contentTr == null)
            {
                GameObject contentGo = new GameObject("ScrollContent", typeof(RectTransform));
                contentGo.transform.SetParent(msgArea, false);
                contentTr = contentGo.transform;

                RectTransform cRt = contentGo.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(0f, 1f);
                cRt.anchorMax = new Vector2(1f, 1f);
                cRt.pivot = new Vector2(0.5f, 1f);
                cRt.offsetMin = Vector2.zero;
                cRt.offsetMax = Vector2.zero;
            }

            for (int i = msgArea.childCount - 1; i >= 0; i--)
            {
                Transform child = msgArea.GetChild(i);
                if (child != contentTr)
                    Destroy(child.gameObject);
            }

            VerticalLayoutGroup vlg = contentTr.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = contentTr.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 12, 12);
            vlg.spacing = 10;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentTr.GetComponent<ContentSizeFitter>();
            if (csf == null) csf = contentTr.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            chatScrollRect.content = contentTr.GetComponent<RectTransform>();
            chatScrollRect.viewport = msgArea.GetComponent<RectTransform>();
            chatScrollRect.horizontal = false;
            chatScrollRect.vertical = true;
            chatScrollRect.scrollSensitivity = 28f;
            chatScrollRect.movementType = ScrollRect.MovementType.Clamped;

            chatContentContainer = contentTr;
        }

        Transform choiceArea = win.Find("Area_Choices");
        if (choiceArea != null)
        {
            Transform chTr0 = choiceArea.Find("ChoiceBtn_0");
            if (chTr0 != null)
            {
                choiceBtn0 = chTr0.GetComponent<Button>() ?? chTr0.gameObject.AddComponent<Button>();
                choiceBtn0.targetGraphic = chTr0.GetComponent<Image>();
                choiceTxt0 = chTr0.GetComponentInChildren<Text>();
            }

            Transform chTr1 = choiceArea.Find("ChoiceBtn_1");
            if (chTr1 != null)
            {
                choiceBtn1 = chTr1.GetComponent<Button>() ?? chTr1.gameObject.AddComponent<Button>();
                choiceBtn1.targetGraphic = chTr1.GetComponent<Image>();
                choiceTxt1 = chTr1.GetComponentInChildren<Text>();
            }

            Transform fakeInTr = choiceArea.Find("FakeInputBox");
            if (fakeInTr != null)
            {
                Image boxImg = fakeInTr.GetComponent<Image>();
                if (boxImg != null) boxImg.raycastTarget = true;

                chatInputField = fakeInTr.GetComponent<InputField>();
                if (chatInputField == null) chatInputField = fakeInTr.gameObject.AddComponent<InputField>();

                chatInputField.targetGraphic = boxImg;
                chatInputField.interactable = true;

                Transform placeholderTr = fakeInTr.Find("Placeholder");
                Text placeholderTxt = placeholderTr != null ? placeholderTr.GetComponent<Text>() : null;
                if (placeholderTxt != null)
                {
                    placeholderTxt.text = "Type a message to your BFF ~*";
                    placeholderTxt.raycastTarget = false;
                }

                Transform inputTxtTr = fakeInTr.Find("InputText");
                Text inputTxt;
                if (inputTxtTr == null)
                {
                    GameObject txtGo = new GameObject("InputText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                    txtGo.transform.SetParent(fakeInTr, false);
                    RectTransform rt = txtGo.GetComponent<RectTransform>();
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = new Vector2(14, 0);
                    rt.offsetMax = new Vector2(-14, 0);
                    inputTxt = txtGo.GetComponent<Text>();
                    inputTxt.font = (placeholderTxt != null && placeholderTxt.font != null)
                        ? placeholderTxt.font
                        : GetRetroFont();
                    inputTxt.fontSize = 19;
                    inputTxt.color = new Color(0.20f, 0.04f, 0.38f, 1f);
                    inputTxt.alignment = TextAnchor.MiddleLeft;
                }
                else
                {
                    inputTxt = inputTxtTr.GetComponent<Text>();
                    inputTxt.font = GetRetroFont();
                }

                inputTxt.supportRichText = false;
                inputTxt.raycastTarget = false;
                chatInputField.textComponent = inputTxt;
                chatInputField.placeholder = placeholderTxt;
            }

            Transform sendTr = choiceArea.Find("SendBtn");
            if (sendTr != null)
            {
                sendButton = sendTr.GetComponent<Button>();
                if (sendButton == null) sendButton = sendTr.gameObject.AddComponent<Button>();
                sendButton.targetGraphic = sendTr.GetComponent<Image>();
                sendButton.onClick.RemoveAllListeners();
                sendButton.onClick.AddListener(OnSendButtonClicked);
            }
        }

        UpdateChoiceButtonsForContext();
    }

   public void CloseOS()
{
    if (photoViewerModal != null)
    {
        Destroy(photoViewerModal);
        photoViewerModal = null;
    }

    GameObject targetOS = osRootCanvas != null ? osRootCanvas : GameObject.Find("StarGlamOS_Canvas");
    if (targetOS != null)
        targetOS.SetActive(false);

    Debug.Log($"[MoodCheck] CloseOS 호출됨 | mirrorClue={hasDiscoveredMirrorClue} | alreadyChanged={moodChangedFromLeak}");

    if (hasDiscoveredMirrorClue && !moodChangedFromLeak)
    {
        if (seraMoodUI == null)
            seraMoodUI = FindFirstObjectByType<SeraMoodUI>();

        Debug.Log($"[MoodCheck] seraMoodUI 찾음? {(seraMoodUI != null ? seraMoodUI.name : "NULL")}");

        if (seraMoodUI != null)
        {
            moodChangedFromLeak = true;
            seraMoodUI.SetMood("curious");
        }
    }

    onOSClosed?.Invoke();
}

    private void ScrollToBottom()
    {
        if (chatScrollRect == null || chatContentContainer == null) return;
        StartCoroutine(ScrollToBottomNextFrame());
    }

    private IEnumerator ScrollToBottomNextFrame()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        if (chatScrollRect != null)
            chatScrollRect.verticalNormalizedPosition = 0f;
    }

    private void UpdateChoiceButtonsForContext()
    {
        if (choiceBtn0 == null || choiceBtn1 == null) return;

        choiceBtn0.onClick.RemoveAllListeners();
        choiceBtn1.onClick.RemoveAllListeners();

        if (!hasDiscoveredMirrorClue)
        {
            if (currentChatTarget == "@Mia_xo")
            {
                if (choiceTxt0 != null) choiceTxt0.text = "♥ (REPLY) Ask Mia who is in the leaked photo!";
                choiceBtn0.onClick.AddListener(() => SendMessageText("Who is even in that leaked photo and who posted it?!"));

                if (choiceTxt1 != null) choiceTxt1.text = "🔍 (CLUE) Click the leaked photo above to zoom in!";
                choiceBtn1.onClick.AddListener(() => OpenPhotoInspector(leakedPartyPhotoSprite, "BuzzBoard_Leak_1148PM.jpg"));
            }
            else
            {
                if (choiceTxt0 != null) choiceTxt0.text = $"♥ (REPLY) Ask {currentChatTarget} about 11:48 PM!";
                choiceBtn0.onClick.AddListener(() => SendMessageText("Where were u at 11:48 PM when that photo got posted?!"));

                if (choiceTxt1 != null) choiceTxt1.text = "🔍 (HINT) Go back to @Mia_xo to inspect the leaked photo!";
                choiceBtn1.onClick.AddListener(() => SwitchChatTarget("@Mia_xo"));
            }
        }
        else
        {
            if (currentChatTarget == "@Leo_99")
            {
                if (choiceTxt0 != null) choiceTxt0.text = "♥ (CONFRONT) Ask Leo why Maya is holding his camcorder!";
                choiceBtn0.onClick.AddListener(() => SendMessageText("I zoomed into the mirror... why is Maya holding YOUR camcorder?!"));

                if (choiceTxt1 != null) choiceTxt1.text = "★ (CLUE) Ask about sequential files DSC_0412 & DSC_0413";
                choiceBtn1.onClick.AddListener(() => SendMessageText("Be honest Leo, why do Mia and Maya's photos have sequential file numbers?"));
            }
            else
            {
                if (choiceTxt0 != null) choiceTxt0.text = "★ (NEW CLUE) Switch to @Leo_99 & ask about his camcorder!";
                choiceBtn0.onClick.AddListener(() => SwitchChatTarget("@Leo_99"));

                if (choiceTxt1 != null) choiceTxt1.text = $"♥ (REPLY) Confront {currentChatTarget} about the mirror!";
                choiceBtn1.onClick.AddListener(() => SendMessageText("Look at the right wall mirror in the photo—Maya shouldn't even be there!"));
            }
        }
    }

    private void InitializePersonas()
    {
        string commonWorldContext =
            "You are in a 2006 Y2K teen mystery game at Belmont High. " +
            "Player is Sera (@Sera_V), investigating a leaked party photo on BuzzBoard (12/08 11:48 PM). " +
            "In the photo: Mia (@Mia_xo) & Evan (@Evan_K) in center, Imani (@Imani_B) cropped left, and Mia's fake twin Maya (@Maya_xo) holding Leo's (@Leo_99) camcorder in the right mirror. " +
            "Reply in 1-2 short 2000s AIM/MSN chat sentences (lol, omg, tbh, idk, :P, lowercase). Plain text only, no JSON or labels.";

        characterPersonas["@Mia_xo"] = commonWorldContext +
            " You are @Mia_xo, a South Korean international student in her first year at Belmont High who loves fashion and cares about her online image. " +
            "You occasionally use slightly Korean-influenced English phrasing. Out of loneliness, you secretly created the fake twin account @Maya_xo, and you are panicking because someone exposed Maya in the mirror.";

        characterPersonas["@Evan_K"] = commonWorldContext +
            " You are @Evan_K, the charismatic student council president who is secretly close friends with Leo and likes skating with him after school. " +
            "You try to smooth over tension, keep things light, and subtly deflect blame away from the group's drama.";

        characterPersonas["@Imani_B"] = commonWorldContext +
            " You are @Imani_B, sharp-eyed, dry-humored, and direct—and you were cropped out on the left. " +
            "You notice contradictions in people's stories and saw Leo grabbing his camcorder bag early to head to the Yearbook Club room.";

        characterPersonas["@Leo_99"] = commonWorldContext +
            " You are @Leo_99, the Yearbook Club photo editor who is into skating, tech, and internet culture. " +
            "You talk fast and deflect with jokes when nervous. You noticed Mia and Maya's files had sequential numbers (DSC_0412, DSC_0413) and realized something didn't add up.";
    }

    private void SeedInitialChats()
    {
        chatHistories["@Mia_xo"] = new List<ChatEntry> {
            new ChatEntry {
                isPlayer = false,
                sender = "@Mia_xo",
                time = "10:42 PM",
                message = "Sera!! OMG did u see the leaked party pic on BuzzBoard?!",
                attachmentSprite = leakedPartyPhotoSprite,
                attachmentCaption = "[ 🔍 Click photo to inspect ]"
            },
            new ChatEntry {
                isPlayer = true,
                sender = "@Sera_V",
                time = "10:44 PM",
                message = "Wait WHAT pic?! Let me zoom in on that right now!!"
            }
        };
        chatHistories["@Evan_K"] = new List<ChatEntry> {
            new ChatEntry { isPlayer = false, sender = "@Evan_K", time = "10:15 PM", message = "yo sera, everyone at school is trippin over that buzzboard post lol" }
        };
        chatHistories["@Imani_B"] = new List<ChatEntry> {
            new ChatEntry { isPlayer = false, sender = "@Imani_B", time = "10:30 PM", message = "tell me why they cropped me out of that pic... something sketchy happened at 11:48." }
        };
        chatHistories["@Leo_99"] = new List<ChatEntry> {
            new ChatEntry { isPlayer = false, sender = "@Leo_99", time = "10:38 PM", message = "hey sera, my MiniDV tape went missing right before midnight... don't tell Mia yet." }
        };
    }

    public void SwitchChatTarget(string handle)
    {
        if (!characterPersonas.ContainsKey(handle)) return;
        currentChatTarget = handle;

        int idx = Array.IndexOf(friendHandles, handle);
        if (activeChatHeaderText != null)
            activeChatHeaderText.text = $"♥ StarGlam Buddy :: Chatting w/ {handle}";
        if (taskbarTabText != null)
            taskbarTabText.text = $"♥ Buddy :: {handle}";
        if (activeStatusText != null && idx >= 0)
            activeStatusText.text = friendMoods[idx];

        for (int i = 0; i < contactButtons.Count; i++)
        {
            Image img = contactButtons[i].GetComponent<Image>();
            if (img != null)
                img.color = (i == idx) ? new Color(1f, 0.86f, 0.95f, 1f) : Color.white;
        }

        RefreshChatUI();
        UpdateChoiceButtonsForContext();
    }

    public void OnSendButtonClicked()
    {
        if (chatInputField == null || string.IsNullOrWhiteSpace(chatInputField.text)) return;
        string msg = chatInputField.text.Trim();
        chatInputField.text = "";
        chatInputField.ActivateInputField();
        SendMessageText(msg);
    }

    public async void SendMessageText(string playerMessage)
    {
        if (string.IsNullOrWhiteSpace(playerMessage)) return;

        string target = currentChatTarget;
        string nowTime = DateTime.Now.ToString("hh:mm tt");

        AppendChatEntry(target, new ChatEntry
        {
            isPlayer = true,
            sender = "@Sera_V",
            time = nowTime,
            message = playerMessage
        });

        if (llmAgent == null)
        {
            AppendChatEntry(target, new ChatEntry
            {
                isPlayer = false,
                sender = target,
                time = nowTime,
                message = "[System] LLM_Engine이 연결되지 않았습니다."
            });
            return;
        }

        if (activeStatusText != null)
            activeStatusText.text = $"✎ {target} is typing a message...";

        ChatEntry liveEntry = new ChatEntry
        {
            isPlayer = false,
            sender = target,
            time = DateTime.Now.ToString("hh:mm tt"),
            message = "typing... 💬"
        };
        chatHistories[target].Add(liveEntry);
        int entryIndex = chatHistories[target].Count - 1;

        GameObject liveBubbleObj = (target == currentChatTarget) ? CreateBubbleObject(liveEntry) : null;
        Text liveTextComp = liveBubbleObj != null ? liveBubbleObj.transform.Find("BubbleBox/Text")?.GetComponent<Text>() : null;
        ScrollToBottom();

        string prompt = BuildPrompt(target, playerMessage);
        string latestStreamText = "";

        try
        {
            string finalReply = await llmAgent.Chat(prompt, (partialReply) =>
            {
                latestStreamText = partialReply.Trim();
                if (liveTextComp != null && currentChatTarget == target)
                {
                    liveTextComp.text = $"{target}  [{liveEntry.time}]\n{latestStreamText}";
                }
            });

            string cleanReply = string.IsNullOrWhiteSpace(finalReply) ? latestStreamText : finalReply.Trim();
            liveEntry.message = cleanReply;
            chatHistories[target][entryIndex] = liveEntry;

            if (liveTextComp != null && currentChatTarget == target)
            {
                liveTextComp.text = $"{target}  [{liveEntry.time}]\n{cleanReply}";
                ScrollToBottom();
            }

            if (activeStatusText != null && currentChatTarget == target)
            {
                activeStatusText.text = $"★ {target} MOOD :: ONLINE ~* xoxo";
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[StarGlamOS] LLM Chat Error: {ex.Message}");
            liveEntry.message = "brb connection lag >.<";
            chatHistories[target][entryIndex] = liveEntry;
            if (liveTextComp != null && currentChatTarget == target)
            {
                liveTextComp.text = $"{target}  [{liveEntry.time}]\nbrb connection lag >.<";
            }
        }
    }

    private string BuildPrompt(string targetHandle, string latestPlayerMsg)
    {
        string clueState = hasDiscoveredMirrorClue
            ? "Sera already zoomed into the mirror and saw Maya holding Leo's camcorder."
            : "Sera has not zoomed into the mirror yet.";

        List<string> lines = new List<string>();
        var history = chatHistories[targetHandle];
        int endIdx = Mathf.Max(0, history.Count - 1);
        int startIdx = Mathf.Max(0, endIdx - 3);
        for (int i = startIdx; i < endIdx; i++)
        {
            lines.Add($"{history[i].sender}: {history[i].message}");
        }

        return $"{characterPersonas[targetHandle]}\n" +
               $"Clue status: {clueState}\n" +
               $"Recent chat:\n{string.Join("\n", lines)}\n" +
               $"Reply as {targetHandle} in 1-2 short sentences:";
    }

    private void AppendChatEntry(string handle, ChatEntry entry)
    {
        if (!chatHistories.ContainsKey(handle))
            chatHistories[handle] = new List<ChatEntry>();

        chatHistories[handle].Add(entry);
        if (handle == currentChatTarget)
        {
            CreateBubbleObject(entry);
            ScrollToBottom();
        }
    }

    private void RefreshChatUI()
    {
        if (chatContentContainer == null) return;
        for (int i = chatContentContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(chatContentContainer.GetChild(i).gameObject);
        }

        if (chatHistories.ContainsKey(currentChatTarget))
        {
            foreach (var entry in chatHistories[currentChatTarget])
            {
                CreateBubbleObject(entry);
            }
        }
        ScrollToBottom();
    }

    private GameObject CreateBubbleObject(ChatEntry entry)
    {
        if (chatContentContainer == null) return null;

        bool hasPhoto = entry.attachmentSprite != null || !string.IsNullOrEmpty(entry.attachmentCaption);
        float rowHeight = hasPhoto ? 172f : 80f;

        GameObject row = new GameObject("MessageRow", typeof(RectTransform));
        row.transform.SetParent(chatContentContainer, false);

        RectTransform rowRt = row.GetComponent<RectTransform>();
        rowRt.sizeDelta = new Vector2(0, rowHeight);

        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = rowHeight;
        le.preferredHeight = rowHeight;

        Color borderColor = entry.isPlayer ? new Color(1f, 0.15f, 0.60f, 1f) : new Color(0.62f, 0.35f, 0.95f, 1f);
        Color bubbleColor = entry.isPlayer ? new Color(1f, 0.84f, 0.94f, 1f) : new Color(0.93f, 0.87f, 1f, 1f);

        Sprite avatarSpr = avatarSprites.ContainsKey(entry.sender) ? avatarSprites[entry.sender] : null;
        float avatarSpace = 0f;

        if (avatarSpr != null)
        {
            avatarSpace = 76f;

            GameObject avatarBox = new GameObject("AvatarBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            avatarBox.transform.SetParent(row.transform, false);
            RectTransform avRt = avatarBox.GetComponent<RectTransform>();

            if (entry.isPlayer)
            {
                avRt.anchorMin = new Vector2(1f, 1f);
                avRt.anchorMax = new Vector2(1f, 1f);
                avRt.pivot = new Vector2(1f, 1f);
                avRt.anchoredPosition = new Vector2(0f, -6f);
            }
            else
            {
                avRt.anchorMin = new Vector2(0f, 1f);
                avRt.anchorMax = new Vector2(0f, 1f);
                avRt.pivot = new Vector2(0f, 1f);
                avRt.anchoredPosition = new Vector2(0f, -6f);
            }
            avRt.sizeDelta = new Vector2(64f, 64f);

            Image avImg = avatarBox.GetComponent<Image>();
            avImg.sprite = avatarSpr;
            avImg.preserveAspect = true;

            Outline avOut = avatarBox.AddComponent<Outline>();
            avOut.effectColor = borderColor;
            avOut.effectDistance = new Vector2(2f, -2f);
        }

        GameObject bubble = new GameObject("BubbleBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bubble.transform.SetParent(row.transform, false);

        RectTransform bubbleRt = bubble.GetComponent<RectTransform>();
        bubbleRt.anchorMin = Vector2.zero;
        bubbleRt.anchorMax = Vector2.one;
        bubbleRt.offsetMin = new Vector2(entry.isPlayer ? 40f : avatarSpace, 2f);
        bubbleRt.offsetMax = new Vector2(entry.isPlayer ? -avatarSpace : -40f, -2f);

        Image img = bubble.GetComponent<Image>();
        Sprite chosenSprite = entry.isPlayer
            ? (customRightBubbleSprite != null ? customRightBubbleSprite : generatedRightBubble)
            : (customLeftBubbleSprite != null ? customLeftBubbleSprite : generatedLeftBubble);

        img.sprite = chosenSprite;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 0.5f;
        img.color = bubbleColor;

        Outline outline = bubble.AddComponent<Outline>();
        outline.effectColor = borderColor;
        outline.effectDistance = new Vector2(2f, -2f);

        GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        txtGo.transform.SetParent(bubble.transform, false);
        RectTransform txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = new Vector2(0f, hasPhoto ? 0.52f : 0f);
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(entry.isPlayer ? 16f : 26f, 4f);
        txtRt.offsetMax = new Vector2(entry.isPlayer ? -26f : -16f, -6f);

        Text txt = txtGo.GetComponent<Text>();
        txt.text = $"{entry.sender}  [{entry.time}]\n{entry.message}";
        txt.font = GetRetroFont();
        txt.fontSize = 18;
        txt.color = entry.isPlayer ? new Color(0.45f, 0.02f, 0.25f, 1f) : new Color(0.20f, 0.04f, 0.38f, 1f);
        txt.alignment = entry.isPlayer ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;

        if (hasPhoto)
        {
            GameObject thumbBtnGo = new GameObject("PhotoAttachmentBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            thumbBtnGo.transform.SetParent(bubble.transform, false);
            RectTransform thRt = thumbBtnGo.GetComponent<RectTransform>();
            thRt.anchorMin = new Vector2(0f, 0f);
            thRt.anchorMax = new Vector2(1f, 0.52f);
            thRt.offsetMin = new Vector2(entry.isPlayer ? 18f : 28f, 8f);
            thRt.offsetMax = new Vector2(entry.isPlayer ? -28f : -18f, -2f);

            Image thBg = thumbBtnGo.GetComponent<Image>();
            thBg.color = new Color(1f, 1f, 1f, 0.95f);

            Outline thOut = thumbBtnGo.AddComponent<Outline>();
            thOut.effectColor = new Color(1f, 0.15f, 0.60f, 1f);
            thOut.effectDistance = new Vector2(1.5f, -1.5f);

            if (entry.attachmentSprite != null)
            {
                GameObject picGo = new GameObject("ThumbImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                picGo.transform.SetParent(thumbBtnGo.transform, false);
                RectTransform picRt = picGo.GetComponent<RectTransform>();
                picRt.anchorMin = new Vector2(0f, 0f);
                picRt.anchorMax = new Vector2(0f, 1f);
                picRt.pivot = new Vector2(0f, 0.5f);
                picRt.anchoredPosition = new Vector2(6f, 0f);
                picRt.sizeDelta = new Vector2(96f, -8f);

                Image picImg = picGo.GetComponent<Image>();
                picImg.sprite = entry.attachmentSprite;
                picImg.preserveAspect = true;
            }

            GameObject capGo = new GameObject("Caption", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            capGo.transform.SetParent(thumbBtnGo.transform, false);
            RectTransform capRt = capGo.GetComponent<RectTransform>();
            capRt.anchorMin = Vector2.zero;
            capRt.anchorMax = Vector2.one;
            capRt.offsetMin = new Vector2(entry.attachmentSprite != null ? 110f : 14f, 2f);
            capRt.offsetMax = new Vector2(-12f, -2f);

            Text capTxt = capGo.GetComponent<Text>();
            capTxt.text = string.IsNullOrEmpty(entry.attachmentCaption) ? "[ 🔍 Click photo to inspect ]" : entry.attachmentCaption;
            capTxt.font = GetRetroFont();
            capTxt.fontSize = 16;
            capTxt.color = new Color(0.85f, 0.05f, 0.45f, 1f);
            capTxt.alignment = TextAnchor.MiddleLeft;

            Sprite capturedSprite = entry.attachmentSprite;
            Button thBtn = thumbBtnGo.GetComponent<Button>();
            thBtn.onClick.AddListener(() => OpenPhotoInspector(capturedSprite, "BuzzBoard_Leak_1148PM.jpg"));
        }

        return row;
    }

    public void OpenPhotoInspector(Sprite photoSprite, string fileName)
    {
        if (photoViewerModal != null)
        {
            Destroy(photoViewerModal);
        }

        Canvas rootCanvas = osRootCanvas != null ? osRootCanvas.GetComponent<Canvas>() : GetComponentInParent<Canvas>();
        if (rootCanvas == null)
        {
            GameObject cObj = GameObject.Find("StarGlamOS_Canvas");
            if (cObj != null) rootCanvas = cObj.GetComponent<Canvas>();
        }
        if (rootCanvas == null) return;

        photoViewerModal = new GameObject("PhotoViewerModal", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        photoViewerModal.transform.SetParent(rootCanvas.transform, false);
        RectTransform modalRt = photoViewerModal.GetComponent<RectTransform>();
        modalRt.anchorMin = Vector2.zero;
        modalRt.anchorMax = Vector2.one;
        modalRt.offsetMin = Vector2.zero;
        modalRt.offsetMax = Vector2.zero;
        photoViewerModal.GetComponent<Image>().color = new Color(0.10f, 0.02f, 0.18f, 0.72f);

        GameObject win = new GameObject("PhotoWindow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        win.transform.SetParent(photoViewerModal.transform, false);
        RectTransform winRt = win.GetComponent<RectTransform>();
        winRt.sizeDelta = new Vector2(680f, 520f);
        win.GetComponent<Image>().color = new Color(1f, 0.94f, 0.98f, 1f);

        Outline winOut = win.AddComponent<Outline>();
        winOut.effectColor = new Color(1f, 0.15f, 0.60f, 1f);
        winOut.effectDistance = new Vector2(3f, -3f);

        GameObject titleBar = new GameObject("TitleBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        titleBar.transform.SetParent(win.transform, false);
        RectTransform tbRt = titleBar.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0f, 1f);
        tbRt.anchorMax = new Vector2(1f, 1f);
        tbRt.pivot = new Vector2(0.5f, 1f);
        tbRt.sizeDelta = new Vector2(0f, 40f);
        titleBar.GetComponent<Image>().color = new Color(1f, 0.15f, 0.60f, 1f);

        GameObject titleTxtGo = new GameObject("Title", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        titleTxtGo.transform.SetParent(titleBar.transform, false);
        RectTransform ttRt = titleTxtGo.GetComponent<RectTransform>();
        ttRt.anchorMin = Vector2.zero;
        ttRt.anchorMax = Vector2.one;
        ttRt.offsetMin = new Vector2(14f, 0f);
        ttRt.offsetMax = new Vector2(-46f, 0f);
        Text tt = titleTxtGo.GetComponent<Text>();
        tt.text = $"♥ StarGlam Photo Viewer :: {fileName}";
        tt.font = GetRetroFont();
        tt.fontSize = 18;
        tt.color = Color.white;
        tt.alignment = TextAnchor.MiddleLeft;

        GameObject closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        closeGo.transform.SetParent(titleBar.transform, false);
        RectTransform clRt = closeGo.GetComponent<RectTransform>();
        clRt.anchorMin = new Vector2(1f, 0.5f);
        clRt.anchorMax = new Vector2(1f, 0.5f);
        clRt.pivot = new Vector2(1f, 0.5f);
        clRt.anchoredPosition = new Vector2(-8f, 0f);
        clRt.sizeDelta = new Vector2(28f, 28f);
        closeGo.GetComponent<Image>().color = new Color(0.95f, 0.85f, 0.92f, 1f);

        GameObject clTxtGo = new GameObject("X", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        clTxtGo.transform.SetParent(closeGo.transform, false);
        RectTransform cxRt = clTxtGo.GetComponent<RectTransform>();
        cxRt.anchorMin = Vector2.zero;
        cxRt.anchorMax = Vector2.one;
        Text cx = clTxtGo.GetComponent<Text>();
        cx.text = "X";
        cx.font = GetRetroFont();
        cx.fontSize = 16;
        cx.color = new Color(0.35f, 0.02f, 0.20f, 1f);
        cx.alignment = TextAnchor.MiddleCenter;

        closeGo.GetComponent<Button>().onClick.AddListener(() => Destroy(photoViewerModal));

        // 1. 사진이 확대되어도 창 밖으로 안 삐져나오게 잡아주는 마스크 액자
        GameObject photoMask = new GameObject("PhotoMask", typeof(RectTransform), typeof(RectMask2D));
        photoMask.transform.SetParent(win.transform, false);
        RectTransform pmRt = photoMask.GetComponent<RectTransform>();
        pmRt.anchorMin = new Vector2(0f, 0f);
        pmRt.anchorMax = new Vector2(1f, 1f);
        pmRt.offsetMin = new Vector2(24f, 118f);
        pmRt.offsetMax = new Vector2(-24f, -54f);

        // 2. 실제 확대될 사진 이미지
        GameObject photoFrame = new GameObject("PhotoFrame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        photoFrame.transform.SetParent(photoMask.transform, false);
        RectTransform pfRt = photoFrame.GetComponent<RectTransform>();
        pfRt.anchorMin = Vector2.zero;
        pfRt.anchorMax = Vector2.one;
        pfRt.offsetMin = Vector2.zero;
        pfRt.offsetMax = Vector2.zero;
        pfRt.pivot = new Vector2(0.5f, 0.5f);

        Image pfImg = photoFrame.GetComponent<Image>();
        if (photoSprite != null)
        {
            pfImg.sprite = photoSprite;
            pfImg.preserveAspect = true;
            pfImg.color = Color.white;
        }
        else
        {
            pfImg.color = new Color(0.88f, 0.80f, 0.95f, 1f);
        }

        // 이미 단서를 찾은 상태로 다시 열었을 때는 바로 확대 상태 유지
        if (hasDiscoveredMirrorClue)
        {
            pfRt.localScale = Vector3.one * 2.4f;
            pfRt.anchoredPosition = new Vector2(-200f, 10f);
        }

        GameObject noteGo = new GameObject("ClueNote", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        noteGo.transform.SetParent(win.transform, false);
        RectTransform ntRt = noteGo.GetComponent<RectTransform>();
        ntRt.anchorMin = new Vector2(0f, 0f);
        ntRt.anchorMax = new Vector2(1f, 0f);
        ntRt.pivot = new Vector2(0.5f, 0f);
        ntRt.anchoredPosition = new Vector2(0f, 62f);
        ntRt.sizeDelta = new Vector2(-40f, 48f);
        Text nt = noteGo.GetComponent<Text>();
        nt.font = GetRetroFont();
        nt.fontSize = 16;
        nt.color = new Color(0.30f, 0.04f, 0.45f, 1f);
        nt.alignment = TextAnchor.MiddleCenter;
        nt.text = hasDiscoveredMirrorClue
            ? "★ CLUE UNLOCKED: @Maya_xo is holding @Leo_99's camcorder in the mirror!"
            : "Something looks weird in the right wall mirror... inspect closer!";

        GameObject inspectBtnGo = new GameObject("InspectMirrorBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        inspectBtnGo.transform.SetParent(win.transform, false);
        RectTransform ibRt = inspectBtnGo.GetComponent<RectTransform>();
        ibRt.anchorMin = new Vector2(0.5f, 0f);
        ibRt.anchorMax = new Vector2(0.5f, 0f);
        ibRt.pivot = new Vector2(0.5f, 0f);
        ibRt.anchoredPosition = new Vector2(0f, 14f);
        ibRt.sizeDelta = new Vector2(360f, 40f);
        inspectBtnGo.GetComponent<Image>().color = new Color(0.62f, 0.35f, 0.95f, 1f);

        GameObject ibTxtGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        ibTxtGo.transform.SetParent(inspectBtnGo.transform, false);
        RectTransform ibtRt = ibTxtGo.GetComponent<RectTransform>();
        ibtRt.anchorMin = Vector2.zero;
        ibtRt.anchorMax = Vector2.one;
        Text ibt = ibTxtGo.GetComponent<Text>();
        ibt.font = GetRetroFont();
        ibt.fontSize = 17;
        ibt.color = Color.white;
        ibt.alignment = TextAnchor.MiddleCenter;
        ibt.text = hasDiscoveredMirrorClue ? "✔ Mirror Clue Saved! (Close)" : "🔍 Zoom Into Right Wall Mirror";

        Button inspectBtn = inspectBtnGo.GetComponent<Button>();
        bool isZooming = false;

        inspectBtn.onClick.AddListener(() =>
        {
            if (isZooming) return;

            if (!hasDiscoveredMirrorClue)
            {
                isZooming = true;
                inspectBtn.interactable = false;
                StartCoroutine(ZoomMirrorRoutine(pfRt, () =>
                {
                    hasDiscoveredMirrorClue = true;
                    nt.text = "★ CLUE UNLOCKED: @Maya_xo is holding @Leo_99's camcorder in the mirror!";
                    ibt.text = "✔ Mirror Clue Saved! (Close)";
                    UpdateChoiceButtonsForContext();

                    if (activeStatusText != null)
                        activeStatusText.text = "★ NEW CLUE UNLOCKED :: MIRROR ANOMALY! Ask @Leo_99 ~*";

                    inspectBtn.interactable = true;
                    isZooming = false;
                }));
            }
            else
            {
                Destroy(photoViewerModal);
            }
        });
    }

    private IEnumerator ZoomMirrorRoutine(RectTransform target, Action onComplete)
    {
        float duration = 0.65f;
        float elapsed = 0f;

        Vector3 startScale = target.localScale;
        Vector3 endScale = Vector3.one * 2.4f; // 확대 배율

        Vector2 startPos = target.anchoredPosition;
        Vector2 endPos = new Vector2(-200f, 10f); // X를 더 왼쪽(-)으로 당겨서 오른쪽 거울에 맞춤

        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 3f); // 부드럽게 감속(Ease-Out)

            target.localScale = Vector3.Lerp(startScale, endScale, ease);
            target.anchoredPosition = Vector2.Lerp(startPos, endPos, ease);
            yield return null;
        }

        if (target != null)
        {
            target.localScale = endScale;
            target.anchoredPosition = endPos;
        }

        onComplete?.Invoke();
    }
}

public class StarGlamWindowDragger : MonoBehaviour, IDragHandler
{
    public RectTransform targetWindow;

    public void OnDrag(PointerEventData eventData)
    {
        if (targetWindow != null)
        {
            targetWindow.anchoredPosition += eventData.delta;
        }
    }
}