using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogueTrigger : MonoBehaviour
{
    [Header("연결 설정")]
    public HallwayDialogueUI dialogueUI;
    public Transform player; // Sera 오브젝트 연결
    [Tooltip("비워두면 HallwayDialogueUI에 연결된 StarGlamOS_Canvas를 자동으로 사용")]
    public GameObject starGlamOSCanvas;

    [Header("상호작용 설정")]
    public float talkDistance = 2.5f;
    public KeyCode interactKey = KeyCode.E;
    [Tooltip("체크하면 거리 상관없이 E키로 즉시 테스트 가능")]
    public bool allowTestFromAnywhere = true;

    [Header("초반 대화 내용 (Leo -> Sera -> Evan)")]
    public List<HallwayDialogueLine> lines = new List<HallwayDialogueLine>();

    [Header("선택지 설정 (Inspector에서 수정 가능)")]
    public string choiceAText = "Wait, did u guys see the BuzzBoard pic?";
    public List<HallwayDialogueLine> branchALines = new List<HallwayDialogueLine>();

    public string choiceBText = "Nice save. Teach me that trick later!";
    public List<HallwayDialogueLine> branchBLines = new List<HallwayDialogueLine>();

    [Header("직접 만든 선택지 UI 연결 (비워두면 자동 생성)")]
    public GameObject choicePanel;
    public Button choiceButtonA;
    public Button choiceButtonB;

    public Font choiceFont;

    [Header("내부 기록 플래그 (UI 없이 상태만 저장)")]
    public bool hasAskedAboutPhoto = false;
    public bool isFriendlyWithBoys = false;
    public bool hasFinishedIntroEvent = false;

    private enum DialogueState
    {
        Idle,
        PlayingIntro,
        ShowingChoices,
        PlayingBranch
    }

    private DialogueState currentState = DialogueState.Idle;

    void Start()
    {
        if (dialogueUI == null)
            dialogueUI = FindFirstObjectByType<HallwayDialogueUI>();

        // 1. 기본 도입부 대사 (Inspector가 비어 있을 때만 채움)
        if (lines.Count == 0)
        {
            lines.Add(new HallwayDialogueLine { speaker = "Leo", text = "Hey Sera! Did you see Evan's new skate trick?" });
            lines.Add(new HallwayDialogueLine { speaker = "Sera", text = "Wait, is he even allowed to ride that in the hallway?" });
            lines.Add(new HallwayDialogueLine { speaker = "Evan", text = "Relax, nobody saw anything." });
        }

        // 2. 선택지 A (미스터리 직진: 회피 + 넘김)
        if (branchALines.Count == 0)
        {
            branchALines.Add(new HallwayDialogueLine { speaker = "Leo", text = "uhh, nope! my brain is strictly skate-tricks-only rn lol" });
            branchALines.Add(new HallwayDialogueLine { speaker = "Evan", text = "Relax, it's probably just a prank. People love drama here." });
            branchALines.Add(new HallwayDialogueLine { speaker = "Sera", text = "(Hmm... both of them are acting kinda sus.)" });
        }

        // 3. 선택지 B (일상/장난 받아주기)
        if (branchBLines.Count == 0)
        {
            branchBLines.Add(new HallwayDialogueLine { speaker = "Leo", text = "YES! finally someone with taste! evan, u owe her a lesson." });
            branchBLines.Add(new HallwayDialogueLine { speaker = "Evan", text = "Only if she doesn't snitch to the principal." });
            branchBLines.Add(new HallwayDialogueLine { speaker = "Sera", text = "(Okay, maybe I'll bring up that photo later...)" });
        }

        SetupChoiceUI();
        if (choicePanel != null)
            choicePanel.SetActive(false);
    }

    void Update()
    {
        if (dialogueUI == null) return;

        // StarGlamOS가 열려 있으면 복도 대화/선택지/E키 입력 전부 차단
        if (IsStarGlamOSOpen())
        {
            if (choicePanel != null && choicePanel.activeSelf)
                choicePanel.SetActive(false);

            if (currentState != DialogueState.Idle)
                currentState = DialogueState.Idle;

            return;
        }

        // 도입부 3줄이 끝나면 선택지 패널 띄우기
        if (currentState == DialogueState.PlayingIntro && !dialogueUI.IsOpen)
        {
            ShowChoices();
            return;
        }

        // 선택지 후속 대사가 끝나면 대기 상태로 복귀
        if (currentState == DialogueState.PlayingBranch && !dialogueUI.IsOpen)
        {
            currentState = DialogueState.Idle;
            hasFinishedIntroEvent = true;
            return;
        }

        // 대화 중이거나 선택지가 떠 있을 때는 E키 무시
        if (currentState != DialogueState.Idle || dialogueUI.IsOpen) return;

        // 1. E 키로 어디서든 즉시 테스트
        if (allowTestFromAnywhere && Input.GetKeyDown(KeyCode.E))
        {
            StartDialogue();
            return;
        }

        // 2. Sera가 NPC 근처에 와서 E 키를 눌렀을 때 대화 시작
        if (player != null && Input.GetKeyDown(interactKey))
        {
            float dist = Vector3.Distance(player.position, transform.position);
            if (dist <= talkDistance)
            {
                StartDialogue();
            }
        }
    }

    private bool IsStarGlamOSOpen()
    {
        if (starGlamOSCanvas != null)
            return starGlamOSCanvas.activeInHierarchy;

        if (dialogueUI != null && dialogueUI.starGlamOSCanvas != null)
            return dialogueUI.starGlamOSCanvas.activeInHierarchy;

        return false;
    }

    public void StartDialogue()
    {
        if (IsStarGlamOSOpen()) return;
        if (dialogueUI == null || lines.Count == 0) return;

        dialogueUI.ShowSequence(lines);
        if (dialogueUI.IsOpen)
            currentState = DialogueState.PlayingIntro;
    }

    private void ShowChoices()
    {
        if (IsStarGlamOSOpen()) return;

        currentState = DialogueState.ShowingChoices;

        if (choicePanel == null)
            CreateDefaultChoiceUI();

        if (choicePanel != null)
            choicePanel.SetActive(true);
    }

    private void OnSelectChoiceA()
    {
        if (choicePanel != null) choicePanel.SetActive(false);
        if (IsStarGlamOSOpen())
        {
            currentState = DialogueState.Idle;
            return;
        }

        hasAskedAboutPhoto = true;
        currentState = DialogueState.PlayingBranch;
        dialogueUI.ShowSequence(branchALines);
    }

    private void OnSelectChoiceB()
    {
        if (choicePanel != null) choicePanel.SetActive(false);
        if (IsStarGlamOSOpen())
        {
            currentState = DialogueState.Idle;
            return;
        }

        isFriendlyWithBoys = true;
        currentState = DialogueState.PlayingBranch;
        dialogueUI.ShowSequence(branchBLines);
    }

    private void SetupChoiceUI()
    {
        if (choicePanel == null) return;

        if (choiceButtonA != null)
        {
            choiceButtonA.onClick.RemoveAllListeners();
            choiceButtonA.onClick.AddListener(OnSelectChoiceA);
            Text txtA = choiceButtonA.GetComponentInChildren<Text>();
            if (txtA != null) txtA.text = choiceAText;
        }

        if (choiceButtonB != null)
        {
            choiceButtonB.onClick.RemoveAllListeners();
            choiceButtonB.onClick.AddListener(OnSelectChoiceB);
            Text txtB = choiceButtonB.GetComponentInChildren<Text>();
            if (txtB != null) txtB.text = choiceBText;
        }
    }

    // Inspector에 choicePanel을 연결하지 않았을 때 자동으로 Y2K 스타일 버튼 2개 생성
    private void CreateDefaultChoiceUI()
    {
        GameObject canvasGo = new GameObject(
            "HallwayChoiceCanvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );
        Canvas targetCanvas = canvasGo.GetComponent<Canvas>();
        targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        targetCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        choicePanel = new GameObject("HallwayChoicePanel", typeof(RectTransform), typeof(VerticalLayoutGroup));
        choicePanel.transform.SetParent(targetCanvas.transform, false);

        RectTransform panelRt = choicePanel.GetComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.pivot = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = new Vector2(0f, -40f);
        panelRt.sizeDelta = new Vector2(720f, 190f);

        VerticalLayoutGroup vlg = choicePanel.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 18f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = true;

        // 선택지 A: 핑크 네온 테두리 (미스터리 - Sera 이름표 톤)
        choiceButtonA = CreateChoiceButton(
            "ChoiceBtn_A",
            choiceAText,
            new Color(0.99f, 0.97f, 0.93f, 1f), // 대화창과 같은 따뜻한 크림색 바탕
            new Color(1f, 0.25f, 0.65f, 1f),    // 핫핑크 이중 테두리
            new Color(1f, 0.85f, 0.93f, 1f),    // 별(✦) 포인트 색
            OnSelectChoiceA
        );

        // 선택지 B: 민트/시안 네온 테두리 (일상 - 대화창/Evan 톤)
        choiceButtonB = CreateChoiceButton(
            "ChoiceBtn_B",
            choiceBText,
            new Color(0.99f, 0.97f, 0.93f, 1f), // 크림색 바탕
            new Color(0.05f, 0.80f, 0.82f, 1f), // 시안/민트 이중 테두리
            new Color(0.80f, 1f, 0.98f, 1f),    // 별(✦) 포인트 색
            OnSelectChoiceB
        );
    }

    private Button CreateChoiceButton(
        string objName,
        string label,
        Color fillColor,
        Color rimColor,
        Color starColor,
        UnityEngine.Events.UnityAction onClick)
    {
        // 1. 바깥쪽 그림자용 컨테이너
        GameObject btnGo = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(Shadow));
        btnGo.transform.SetParent(choicePanel.transform, false);

        Image img = btnGo.GetComponent<Image>();
        img.sprite = CreateRoundedDoubleBorderSprite(
            128, 80,
            radius: 26,
            outerBorder: 5,
            innerBorder: 7,
            fillColor: fillColor,
            rimColor: rimColor,
            outerColor: new Color(0.08f, 0.06f, 0.12f, 1f) // 짙은 검정 외곽선
        );
        img.type = Image.Type.Sliced;
        img.color = Color.white;

        Shadow shadow = btnGo.GetComponent<Shadow>();
        shadow.effectColor = new Color(0.08f, 0.06f, 0.12f, 0.95f);
        shadow.effectDistance = new Vector2(0f, -6f);

        // 2. 왼쪽 반짝이 배지 (이름표 감성의 ✦ 아이콘)
        GameObject badgeGo = new GameObject("StarBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        badgeGo.transform.SetParent(btnGo.transform, false);
        RectTransform badgeRt = badgeGo.GetComponent<RectTransform>();
        badgeRt.anchorMin = new Vector2(0f, 0.5f);
        badgeRt.anchorMax = new Vector2(0f, 0.5f);
        badgeRt.pivot = new Vector2(0.5f, 0.5f);
        badgeRt.anchoredPosition = new Vector2(46f, 0f);
        badgeRt.sizeDelta = new Vector2(42f, 42f);

        Image badgeImg = badgeGo.GetComponent<Image>();
        badgeImg.sprite = CreateSparkleSprite(64, rimColor, starColor);
        badgeImg.preserveAspect = true;
        badgeImg.raycastTarget = false;

        // 3. 대사 텍스트
        GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        txtGo.transform.SetParent(btnGo.transform, false);

        RectTransform txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(82f, 10f);
        txtRt.offsetMax = new Vector2(-28f, -10f);

        Text txt = txtGo.GetComponent<Text>();
        txt.text = label;
        txt.font = choiceFont != null ? choiceFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 26;
        txt.fontStyle = FontStyle.Bold;
        txt.color = new Color(0.14f, 0.10f, 0.18f, 1f);
        txt.alignment = TextAnchor.MiddleLeft;
        txt.raycastTarget = false;

        Button btn = btnGo.GetComponent<Button>();
        btn.targetGraphic = img;

        // 마우스 올렸을 때 살짝 반응
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.85f, 1f);
        colors.pressedColor = new Color(0.92f, 0.92f, 0.96f, 1f);
        btn.colors = colors;

        btn.onClick.AddListener(onClick);
        return btn;
    }

    // 둥근 모서리 + 검정 외곽선 + 네온 이중 테두리 스프라이트 생성
    private Sprite CreateRoundedDoubleBorderSprite(
        int w, int h, int radius, int outerBorder, int innerBorder,
        Color fillColor, Color rimColor, Color outerColor)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float halfW = w * 0.5f;
        float halfH = h * 0.5f;
        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - halfW) - (halfW - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - halfH) - (halfH - radius), 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > radius)
                {
                    pixels[y * w + x] = Color.clear;
                }
                else if (dist > radius - outerBorder)
                {
                    pixels[y * w + x] = outerColor;
                }
                else if (dist > radius - outerBorder - innerBorder)
                {
                    pixels[y * w + x] = rimColor;
                }
                else
                {
                    pixels[y * w + x] = fillColor;
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        int slice = radius + 2;
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(slice, slice, slice, slice));
    }

    // 4각 반짝이 별(✦) 아이콘 스프라이트 생성
    private Sprite CreateSparkleSprite(int size, Color borderColor, Color coreColor)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = size * 0.5f;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = Mathf.Abs((x + 0.5f - half) / (half * 0.85f));
                float ny = Mathf.Abs((y + 0.5f - half) / (half * 0.85f));
                float starVal = Mathf.Pow(nx, 0.55f) + Mathf.Pow(ny, 0.55f);

                if (starVal <= 0.72f)
                    pixels[y * size + x] = coreColor;
                else if (starVal <= 0.92f)
                    pixels[y * size + x] = borderColor;
                else
                    pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}