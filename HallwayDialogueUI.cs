using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

[Serializable]
public class HallwayDialogueLine
{
    public string speaker; // "Sera", "Leo", "Evan"
    [TextArea(2, 4)]
    public string text;
}

public class HallwayDialogueUI : MonoBehaviour
{
    [Header("폰트 설정 (비워두면 기본 폰트 사용)")]
    public Font titleFont; // 이름표용 (추천: Baloo 2, Fredoka)
    public Font bodyFont;  // 본문용 (추천: Fredoka, Nunito)

    [Header("카툰 테마 팔레트 (Mixtape Alibi 스타일)")]
    public Color inkColor          = new Color(0.094f, 0.075f, 0.102f, 1f); // #18131A
    public Color inkSoftColor      = new Color(0.180f, 0.149f, 0.212f, 1f); // #2E2636
    public Color creamColor        = new Color(1.000f, 0.973f, 0.906f, 1f); // #FFF8E7
    public Color electricBlueColor = new Color(0.173f, 0.490f, 0.969f, 1f); // #2C7DF7
    public Color turquoiseColor    = new Color(0.122f, 0.820f, 0.776f, 1f); // #1FD1C6
    public Color mustardColor      = new Color(1.000f, 0.788f, 0.235f, 1f); // #FFC93C
    public Color cherryColor       = new Color(0.949f, 0.220f, 0.353f, 1f); // #F2385A
    public Color bubblegumColor    = new Color(1.000f, 0.400f, 0.698f, 1f); // #FF66B2
    public Color limeColor         = new Color(0.549f, 0.902f, 0.180f, 1f); // #8CE62E

    [Header("캐릭터별 이름표 색상 (내부 / 테두리)")]
    public Color seraNameBg     = new Color(1.000f, 0.400f, 0.698f, 1f); // 버블검 핑크
    public Color seraNameAccent = new Color(0.949f, 0.220f, 0.353f, 1f); // 체리
    public Color leoNameBg      = new Color(1.000f, 0.788f, 0.235f, 1f); // 머스타드
    public Color leoNameAccent  = new Color(0.949f, 0.220f, 0.353f, 1f); // 체리
    public Color evanNameBg     = new Color(0.122f, 0.820f, 0.776f, 1f); // 터쿼이즈
    public Color evanNameAccent = new Color(0.173f, 0.490f, 0.969f, 1f); // 일렉트릭 블루

    [Header("연출 설정")]
    public float typingSpeed = 0.025f;
    public bool closeOnLastLine = true;

    [Header("타이핑 보이스 효과음 (외부 파일 없이 자동 생성)")]
    public bool enableVoiceBlip = true;
    [Range(0f, 1f)]
    public float voiceVolume = 0.22f;
    [Tooltip("몇 글자마다 한 번씩 소리가 날지 (기본 3)")]
    public int voiceCharInterval = 3;
    public float seraBasePitchHz = 520f;
    public float leoBasePitchHz = 340f;
    public float evanBasePitchHz = 240f;
    public float defaultBasePitchHz = 390f;

    [Header("캐릭터 애니메이션 연동")]
    public Animator leoAnimator;
    public string talkingParamName = "isTalking";

    [Header("대화 종료 이벤트")]
    public UnityEvent onDialogueClosed;

    [Header("UI 충돌 방지")]
    public GameObject starGlamOSCanvas;

    public bool IsOpen { get; private set; }

    // 내부 UI 참조
    private GameObject panelRoot;
    private RectTransform nameplatePivot;
    private Image nameplateAccentImg;
    private Image nameplateFillImg;
    private Text titleText;
    private Text bodyText;
    private RectTransform bezelStarRT;
    private RectTransform playButtonRT;
    private Image playButtonCircle;
    private Image playTriangleImg;
    private Text hintText;

    // 보이스 효과음 관련
    private AudioSource voiceAudioSource;
    private AudioClip seraBlipClip;
    private AudioClip leoBlipClip;
    private AudioClip evanBlipClip;
    private AudioClip defaultBlipClip;
    private AudioClip currentSpeakerClip;
    private int lastBlipIndex = -1;

    // 생성된 스프라이트/클립 정리용
    private readonly List<UnityEngine.Object> generatedAssets = new List<UnityEngine.Object>();

    private readonly Queue<HallwayDialogueLine> lineQueue = new Queue<HallwayDialogueLine>();
    private Coroutine typingCoroutine;
    private string currentRawText = "";
    private bool isTyping = false;
    private float animTime = 0f;
    private float nameplatePop = 1f;
    private float playButtonBaseY = 56f;

    private enum VoiceWaveType { Sine, Triangle, SoftSquare }

    void Awake()
    {
        BuildVoiceAudio();
        BuildUI();
        panelRoot.SetActive(false);
    }

    void OnDestroy()
    {
        foreach (var asset in generatedAssets)
        {
            if (asset != null) Destroy(asset);
        }
        generatedAssets.Clear();
    }

    void Update()
    {
        if (IsStarGlamOSOpen())
        {
            if (IsOpen) Hide();
            return;
        }

        if (!IsOpen) return;

        animTime += Time.unscaledDeltaTime;

        // 1. 이름표 팝 바운스 연출
        if (nameplatePop < 1f && nameplatePivot != null)
        {
            nameplatePop = Mathf.Min(1f, nameplatePop + Time.unscaledDeltaTime * 4.5f);
            float popScale = 1f + Mathf.Sin(nameplatePop * Mathf.PI) * 0.12f;
            nameplatePivot.localScale = new Vector3(popScale, popScale, 1f);
        }

        // 2. 우상단 별 펄스
        if (bezelStarRT != null)
        {
            float pulse = 1f + Mathf.Sin(animTime * 4.2f) * 0.1f;
            bezelStarRT.localScale = new Vector3(pulse, pulse, 1f);
        }

        // 3. 우하단 재생 버튼 통통 바운스
        if (playButtonRT != null)
        {
            float bobY = Mathf.Sin(animTime * 6.5f) * 5.5f;
            playButtonRT.anchoredPosition = new Vector2(playButtonRT.anchoredPosition.x, playButtonBaseY + bobY);
        }

        // 4. 진행 입력
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetMouseButtonDown(0))
        {
            OnAdvancePressed();
        }
    }

    // 단일 대사 띄우기 (UnityLLM 응답 바로 연결할 때 사용)
    public void ShowLine(string speaker, string message)
    {
        if (IsStarGlamOSOpen()) return;

        lineQueue.Clear();
        lineQueue.Enqueue(new HallwayDialogueLine { speaker = speaker, text = message });
        OpenAndShowNext();
    }

    // 여러 줄 연속 재생
    public void ShowSequence(List<HallwayDialogueLine> lines)
    {
        if (IsStarGlamOSOpen()) return;
        if (lines == null || lines.Count == 0) return;

        lineQueue.Clear();
        foreach (var line in lines)
            lineQueue.Enqueue(line);

        OpenAndShowNext();
    }

    public void Hide()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        isTyping = false;
        IsOpen = false;
        panelRoot.SetActive(false);
        SetLeoTalking(false);
        onDialogueClosed?.Invoke();
    }

    private bool IsStarGlamOSOpen()
    {
        return starGlamOSCanvas != null && starGlamOSCanvas.activeInHierarchy;
    }

    private void OpenAndShowNext()
    {
        if (IsStarGlamOSOpen()) return;

        IsOpen = true;
        panelRoot.SetActive(true);
        DisplayNextLine();
    }

    private void OnAdvancePressed()
    {
        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            bodyText.text = FormatRichText(currentRawText, int.MaxValue);
            isTyping = false;
            UpdateAdvanceButtonVisual();
        }
        else if (lineQueue.Count > 0)
        {
            DisplayNextLine();
        }
        else if (closeOnLastLine)
        {
            Hide();
        }
    }

    private void DisplayNextLine()
    {
        if (lineQueue.Count == 0)
        {
            Hide();
            return;
        }

        HallwayDialogueLine line = lineQueue.Dequeue();
        ApplySpeakerStyle(line.speaker);

        currentRawText = line.text ?? "";
        nameplatePop = 0f;
        lastBlipIndex = -voiceCharInterval;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(currentRawText));
    }

    private void ApplySpeakerStyle(string speaker)
    {
        string normalized = string.IsNullOrWhiteSpace(speaker) ? "..." : speaker.Trim();
        titleText.text = normalized.ToUpper();

        // 화자 이름 길이에 맞춰 이름표 폭 자동 조절
        float targetWidth = Mathf.Max(260f, normalized.Length * 26f + 110f);
        nameplatePivot.sizeDelta = new Vector2(targetWidth, 74f);

        Color bg = mustardColor;
        Color accent = cherryColor;
        currentSpeakerClip = defaultBlipClip;

        switch (normalized.ToLower())
        {
            case "sera":
                bg = seraNameBg;
                accent = seraNameAccent;
                currentSpeakerClip = seraBlipClip;
                break;
            case "leo":
                bg = leoNameBg;
                accent = leoNameAccent;
                currentSpeakerClip = leoBlipClip;
                break;
            case "evan":
                bg = evanNameBg;
                accent = evanNameAccent;
                currentSpeakerClip = evanBlipClip;
                break;
        }

        nameplateFillImg.color = bg;
        nameplateAccentImg.color = accent;
        SetLeoTalking(normalized.ToLower() == "leo");
    }

    private void SetLeoTalking(bool talking)
    {
        if (leoAnimator == null || string.IsNullOrEmpty(talkingParamName)) return;
        leoAnimator.SetBool(talkingParamName, talking);
    }

    private void UpdateAdvanceButtonVisual()
    {
        bool complete = !isTyping;
        playButtonCircle.color = complete ? limeColor : bubblegumColor;
        playTriangleImg.color = complete ? bubblegumColor : mustardColor;
        hintText.text = complete ? "SPACE / TAP" : "TAP TO SKIP";
    }

    private IEnumerator TypeText(string rawText)
    {
        isTyping = true;
        UpdateAdvanceButtonVisual();

        string plainText = StripEmphasis(rawText);
        int plainLen = plainText.Length;
        int interval = Mathf.Max(1, voiceCharInterval);

        for (int i = 0; i <= plainLen; i++)
        {
            bodyText.text = FormatRichText(rawText, i);

            // 공백이 아닌 글자가 나올 때 일정 간격으로 뾱뾱이 재생
            if (i > 0 && i < plainLen && !char.IsWhiteSpace(plainText[i - 1]))
            {
                if (i - lastBlipIndex >= interval)
                {
                    lastBlipIndex = i;
                    PlayVoiceBlip();
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        UpdateAdvanceButtonVisual();
    }

    private string StripEmphasis(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return "";
        return raw.Replace("*", "");
    }

    // *단어* 문법을 체리색 볼드 강조로 변환 (타자기 도중에도 태그가 안 깨짐)
    private string FormatRichText(string raw, int visiblePlainChars)
    {
        if (string.IsNullOrEmpty(raw) || visiblePlainChars <= 0) return "";

        string cherryHex = ColorUtility.ToHtmlStringRGB(cherryColor);
        StringBuilder sb = new StringBuilder(raw.Length + 32);
        bool emphasized = false;
        int shown = 0;

        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if (c == '*')
            {
                if (!emphasized) sb.Append("<color=#").Append(cherryHex).Append("><b>");
                else sb.Append("</b></color>");
                emphasized = !emphasized;
                continue;
            }

            if (shown >= visiblePlainChars) break;
            sb.Append(c);
            shown++;
        }

        if (emphasized) sb.Append("</b></color>");
        return sb.ToString();
    }

    // ========================================================
    // 절차적 캐릭터 보이스 뾱뾱이 효과음 생성 & 재생
    // ========================================================
    private void BuildVoiceAudio()
    {
        voiceAudioSource = gameObject.GetComponent<AudioSource>();
        if (voiceAudioSource == null)
            voiceAudioSource = gameObject.AddComponent<AudioSource>();

        voiceAudioSource.playOnAwake = false;
        voiceAudioSource.loop = false;
        voiceAudioSource.spatialBlend = 0f; // 2D UI 사운드

        seraBlipClip    = CreateVoiceBlipClip("SeraBlip",    seraBasePitchHz,    VoiceWaveType.Sine,       0.048f);
        leoBlipClip     = CreateVoiceBlipClip("LeoBlip",     leoBasePitchHz,     VoiceWaveType.Triangle,   0.048f);
        evanBlipClip    = CreateVoiceBlipClip("EvanBlip",    evanBasePitchHz,    VoiceWaveType.SoftSquare, 0.050f);
        defaultBlipClip = CreateVoiceBlipClip("DefaultBlip", defaultBasePitchHz, VoiceWaveType.Triangle,   0.045f);
        currentSpeakerClip = defaultBlipClip;
    }

    private void PlayVoiceBlip()
    {
        if (!enableVoiceBlip || voiceAudioSource == null || currentSpeakerClip == null) return;

        // 매번 ±7% 랜덤 음높이로 자연스럽게 말하듯 연출
        voiceAudioSource.pitch = 1f + UnityEngine.Random.Range(-0.07f, 0.07f);
        voiceAudioSource.PlayOneShot(currentSpeakerClip, voiceVolume);
    }

    private AudioClip CreateVoiceBlipClip(string clipName, float startFreqHz, VoiceWaveType waveType, float durationSec)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * durationSec));
        float[] data = new float[sampleCount];

        float endFreqHz = startFreqHz * 1.12f; // 살짝 올라가는 귀여운 억양
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / (sampleCount - 1);
            float freq = Mathf.Lerp(startFreqHz, endFreqHz, t);
            phase += (2f * Mathf.PI * freq) / sampleRate;

            float wave = 0f;
            switch (waveType)
            {
                case VoiceWaveType.Sine:
                    wave = Mathf.Sin(phase);
                    break;
                case VoiceWaveType.Triangle:
                    wave = Mathf.Asin(Mathf.Sin(phase)) * (2f / Mathf.PI);
                    break;
                case VoiceWaveType.SoftSquare:
                    // 딱딱한 전자음 대신 부드럽게 깎은 사각파
                    wave = (float)Math.Tanh(Mathf.Sin(phase) * 2.2f);
                    break;
            }

            // 시작/끝 뚝 끊기는 팝 노이즈 방지용 엔벨로프
            float attack = Mathf.Clamp01(t / 0.12f);
            float decay = Mathf.Pow(1f - t, 1.35f);
            data[i] = wave * attack * decay * 0.65f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(data, 0);
        generatedAssets.Add(clip);
        return clip;
    }

    // ========================================================
    // Y2K 카툰 3단 프레임 대화창 자동 생성
    // ========================================================
    private void BuildUI()
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Font activeTitleFont = titleFont != null ? titleFont : defaultFont;
        Font activeBodyFont = bodyFont != null ? bodyFont : activeTitleFont;

        // 9-slice 둥근 카툰 박스 스프라이트 생성
        Sprite shadowBoxSprite  = CreateRoundedBoxSprite(96, 32, inkColor, Color.clear, 0f);
        Sprite outerFrameSprite = CreateRoundedBoxSprite(96, 32, electricBlueColor, inkColor, 6f);
        Sprite midFrameSprite   = CreateRoundedBoxSprite(96, 26, turquoiseColor, inkColor, 5f);
        Sprite innerCreamSprite = CreateRoundedBoxSprite(96, 20, creamColor, inkColor, 4.5f);
        Sprite highlightSprite  = CreateRoundedBoxSprite(64, 12, new Color(1f, 1f, 1f, 0.72f), Color.clear, 0f);
        Sprite badgeShadowSpr   = CreateRoundedBoxSprite(64, 20, inkColor, Color.clear, 0f);
        Sprite badgeAccentSpr   = CreateRoundedBoxSprite(64, 20, Color.white, inkColor, 5.5f);
        Sprite badgeFillSpr     = CreateRoundedBoxSprite(64, 14, Color.white, inkColor, 4f);
        Sprite bezelPillSprite  = CreateRoundedBoxSprite(64, 18, mustardColor, inkColor, 4f);
        Sprite circleFilledSpr  = CreateCircleSprite(64, Color.white, inkColor, 5f);
        Sprite circleShadowSpr  = CreateCircleSprite(64, inkColor, Color.clear, 0f);
        Sprite star5Sprite      = CreateStarSprite(64, 5, 0.46f, creamColor, inkColor, 3.5f);
        Sprite star4Sprite      = CreateStarSprite(64, 4, 0.45f, creamColor, inkColor, 3.5f);
        Sprite playTriSprite    = CreatePlayTriangleSprite(64, Color.white, inkColor, 5f);
        Sprite cassetteSprite   = CreateRoundedBoxSprite(40, 6, turquoiseColor, inkColor, 3f);

        // Canvas 생성
        GameObject canvasObj = new GameObject("HallwayDialogueCanvas");
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 전체 대화창 루트 (하단 중앙, 가로 넉넉한 비율)
        panelRoot = CreateRect("DialogueOuterBorder", canvasObj.transform);
        RectTransform rootRT = panelRoot.GetComponent<RectTransform>();
        rootRT.anchorMin = new Vector2(0.06f, 0.035f);
        rootRT.anchorMax = new Vector2(0.94f, 0.305f);
        rootRT.offsetMin = Vector2.zero;
        rootRT.offsetMax = Vector2.zero;

        // 1. 단단한 잉크 드롭 섀도우
        Image shadowImg = CreateSlicedImage("DropShadow", panelRoot.transform, shadowBoxSprite, Color.white);
        RectTransform shadowRT = shadowImg.rectTransform;
        shadowRT.anchorMin = Vector2.zero;
        shadowRT.anchorMax = Vector2.one;
        shadowRT.offsetMin = new Vector2(12f, -14f);
        shadowRT.offsetMax = new Vector2(12f, -14f);

        // 2. 일렉트릭 블루 외곽 밴드
        Image outerImg = CreateSlicedImage("ElectricBlueFrame", panelRoot.transform, outerFrameSprite, Color.white);
        Stretch(outerImg.rectTransform, 0f);

        // 3. 터쿼이즈 중간 밴드
        Image midImg = CreateSlicedImage("TurquoiseRim", outerImg.transform, midFrameSprite, Color.white);
        Stretch(midImg.rectTransform, 14f);

        // 4. 웜 크림 메인 본문 영역
        Image creamImg = CreateSlicedImage("CreamBody", midImg.transform, innerCreamSprite, Color.white);
        Stretch(creamImg.rectTransform, 14f);

        // 상단 셀 광택 하이라이트 줄
        Image glossImg = CreateSlicedImage("TopGlossStrip", creamImg.transform, highlightSprite, Color.white);
        RectTransform glossRT = glossImg.rectTransform;
        glossRT.anchorMin = new Vector2(0f, 1f);
        glossRT.anchorMax = new Vector2(1f, 1f);
        glossRT.offsetMin = new Vector2(28f, -21f);
        glossRT.offsetMax = new Vector2(-240f, -10f);

        // 5. 우상단 Y2K 머스타드 베젤 필 (3색 광택 점 + 별 + 카세트)
        Image bezelImg = CreateSlicedImage("TopRightBezel", panelRoot.transform, bezelPillSprite, Color.white);
        RectTransform bezelRT = bezelImg.rectTransform;
        bezelRT.anchorMin = new Vector2(1f, 1f);
        bezelRT.anchorMax = new Vector2(1f, 1f);
        bezelRT.pivot = new Vector2(1f, 0.5f);
        bezelRT.anchoredPosition = new Vector2(-36f, -10f);
        bezelRT.sizeDelta = new Vector2(204f, 40f);

        Color[] dotColors = { cherryColor, limeColor, bubblegumColor };
        for (int i = 0; i < dotColors.Length; i++)
        {
            GameObject dotObj = CreateRect("BezelDot_" + i, bezelImg.transform);
            RectTransform dRT = dotObj.GetComponent<RectTransform>();
            dRT.anchorMin = new Vector2(0f, 0.5f);
            dRT.anchorMax = new Vector2(0f, 0.5f);
            dRT.anchoredPosition = new Vector2(26f + i * 32f, 0f);
            dRT.sizeDelta = new Vector2(20f, 20f);
            Image dotImg = dotObj.AddComponent<Image>();
            dotImg.sprite = circleFilledSpr;
            dotImg.color = dotColors[i];

            // 점 안의 작은 흰색 광택
            GameObject shineObj = CreateRect("Shine", dotObj.transform);
            RectTransform sRT = shineObj.GetComponent<RectTransform>();
            sRT.anchoredPosition = new Vector2(-3.2f, 3.2f);
            sRT.sizeDelta = new Vector2(5.5f, 5.5f);
            Image sImg = shineObj.AddComponent<Image>();
            sImg.sprite = circleShadowSpr;
            sImg.color = Color.white;
        }

        // 반짝이는 5각 별
        GameObject bStarObj = CreateRect("BezelStar", bezelImg.transform);
        bezelStarRT = bStarObj.GetComponent<RectTransform>();
        bezelStarRT.anchorMin = new Vector2(0f, 0.5f);
        bezelStarRT.anchorMax = new Vector2(0f, 0.5f);
        bezelStarRT.anchoredPosition = new Vector2(128f, 0f);
        bezelStarRT.sizeDelta = new Vector2(28f, 28f);
        Image bStarImg = bStarObj.AddComponent<Image>();
        bStarImg.sprite = star5Sprite;
        bStarImg.preserveAspect = true;

        // 미니 카세트 아이콘
        Image cassImg = CreateSlicedImage("MiniCassette", bezelImg.transform, cassetteSprite, Color.white);
        RectTransform cRT = cassImg.rectTransform;
        cRT.anchorMin = new Vector2(0f, 0.5f);
        cRT.anchorMax = new Vector2(0f, 0.5f);
        cRT.anchoredPosition = new Vector2(168f, 0f);
        cRT.sizeDelta = new Vector2(36f, 24f);

        for (int r = 0; r < 2; r++)
        {
            GameObject reel = CreateRect("Reel_" + r, cassImg.transform);
            RectTransform rRT = reel.GetComponent<RectTransform>();
            rRT.anchoredPosition = new Vector2(r == 0 ? -7f : 7f, 0f);
            rRT.sizeDelta = new Vector2(7f, 7f);
            Image rImg = reel.AddComponent<Image>();
            rImg.sprite = circleShadowSpr;
            rImg.color = inkColor;
        }

        // 6. 본문 대사 텍스트 (*강조* 리치텍스트 지원)
        GameObject bodyTextObj = CreateRect("BodyText", creamImg.transform);
        RectTransform bodyRT = bodyTextObj.GetComponent<RectTransform>();
        bodyRT.anchorMin = new Vector2(0f, 0f);
        bodyRT.anchorMax = new Vector2(1f, 1f);
        bodyRT.offsetMin = new Vector2(46f, 34f);
        bodyRT.offsetMax = new Vector2(-210f, -44f);

        bodyText = bodyTextObj.AddComponent<Text>();
        bodyText.font = activeBodyFont;
        bodyText.fontSize = 40;
        bodyText.fontStyle = FontStyle.Bold;
        bodyText.color = inkColor;
        bodyText.supportRichText = true;
        bodyText.lineSpacing = 1.15f;
        bodyText.alignment = TextAnchor.MiddleLeft;
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;

        // 7. 우하단 통통 튀는 원형 플레이 버튼 + 힌트 텍스트
        GameObject playRoot = CreateRect("AdvanceButton", panelRoot.transform);
        playButtonRT = playRoot.GetComponent<RectTransform>();
        playButtonRT.anchorMin = new Vector2(1f, 0f);
        playButtonRT.anchorMax = new Vector2(1f, 0f);
        playButtonRT.pivot = new Vector2(0.5f, 0.5f);
        playButtonRT.anchoredPosition = new Vector2(-78f, playButtonBaseY);
        playButtonRT.sizeDelta = new Vector2(68f, 68f);

        GameObject pbShadow = CreateRect("PlayShadow", playRoot.transform);
        RectTransform pbSRT = pbShadow.GetComponent<RectTransform>();
        Stretch(pbSRT, 0f);
        pbSRT.anchoredPosition = new Vector2(4f, -5f);
        pbShadow.AddComponent<Image>().sprite = circleShadowSpr;

        GameObject pbCircle = CreateRect("PlayCircle", playRoot.transform);
        Stretch(pbCircle.GetComponent<RectTransform>(), 0f);
        playButtonCircle = pbCircle.AddComponent<Image>();
        playButtonCircle.sprite = circleFilledSpr;
        playButtonCircle.color = bubblegumColor;

        GameObject pbTri = CreateRect("PlayTriangle", pbCircle.transform);
        RectTransform triRT = pbTri.GetComponent<RectTransform>();
        triRT.anchoredPosition = new Vector2(3f, 0f);
        triRT.sizeDelta = new Vector2(32f, 32f);
        playTriangleImg = pbTri.AddComponent<Image>();
        playTriangleImg.sprite = playTriSprite;
        playTriangleImg.color = mustardColor;
        playTriangleImg.preserveAspect = true;

        GameObject hintObj = CreateRect("NextHint", panelRoot.transform);
        RectTransform hintRT = hintObj.GetComponent<RectTransform>();
        hintRT.anchorMin = new Vector2(1f, 0f);
        hintRT.anchorMax = new Vector2(1f, 0f);
        hintRT.pivot = new Vector2(1f, 0.5f);
        hintRT.anchoredPosition = new Vector2(-126f, 52f);
        hintRT.sizeDelta = new Vector2(200f, 30f);

        hintText = hintObj.AddComponent<Text>();
        hintText.font = activeBodyFont;
        hintText.fontSize = 20;
        hintText.fontStyle = FontStyle.Bold;
        hintText.color = inkSoftColor;
        hintText.alignment = TextAnchor.MiddleRight;
        hintText.text = "TAP TO SKIP";

        // 8. 좌상단 살짝 기울어진 2단 카툰 이름표 배지
        GameObject badgeObj = CreateRect("NameplateBadge", panelRoot.transform);
        nameplatePivot = badgeObj.GetComponent<RectTransform>();
        nameplatePivot.anchorMin = new Vector2(0f, 1f);
        nameplatePivot.anchorMax = new Vector2(0f, 1f);
        nameplatePivot.pivot = new Vector2(0.5f, 0.5f);
        nameplatePivot.anchoredPosition = new Vector2(205f, -4f);
        nameplatePivot.sizeDelta = new Vector2(290f, 74f);
        nameplatePivot.localRotation = Quaternion.Euler(0f, 0f, 2.6f);

        Image badgeShImg = CreateSlicedImage("BadgeShadow", badgeObj.transform, badgeShadowSpr, Color.white);
        Stretch(badgeShImg.rectTransform, 0f);
        badgeShImg.rectTransform.anchoredPosition = new Vector2(6f, -7f);

        nameplateAccentImg = CreateSlicedImage("BadgeAccent", badgeObj.transform, badgeAccentSpr, leoNameAccent);
        Stretch(nameplateAccentImg.rectTransform, 0f);

        nameplateFillImg = CreateSlicedImage("BadgeFill", nameplateAccentImg.transform, badgeFillSpr, leoNameBg);
        Stretch(nameplateFillImg.rectTransform, 7f);

        // 이름표 왼쪽 4각 별 리벳
        GameObject nStarObj = CreateRect("NameplateStar", nameplateFillImg.transform);
        RectTransform nsRT = nStarObj.GetComponent<RectTransform>();
        nsRT.anchorMin = new Vector2(0f, 0.5f);
        nsRT.anchorMax = new Vector2(0f, 0.5f);
        nsRT.anchoredPosition = new Vector2(28f, 0f);
        nsRT.sizeDelta = new Vector2(24f, 24f);
        Image nsImg = nStarObj.AddComponent<Image>();
        nsImg.sprite = star4Sprite;
        nsImg.preserveAspect = true;

        // 화자 텍스트 (흰 글씨 + 두꺼운 잉크 외곽선)
        GameObject titleTextObj = CreateRect("TitleText", nameplateFillImg.transform);
        RectTransform ttRT = titleTextObj.GetComponent<RectTransform>();
        ttRT.anchorMin = Vector2.zero;
        ttRT.anchorMax = Vector2.one;
        ttRT.offsetMin = new Vector2(46f, 2f);
        ttRT.offsetMax = new Vector2(-14f, 0f);

        titleText = titleTextObj.AddComponent<Text>();
        titleText.font = activeTitleFont;
        titleText.fontSize = 38;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAnchor.MiddleCenter;

        Outline titleOutline = titleTextObj.AddComponent<Outline>();
        titleOutline.effectColor = inkColor;
        titleOutline.effectDistance = new Vector2(3.5f, -3.5f);

        Shadow titleShadow = titleTextObj.AddComponent<Shadow>();
        titleShadow.effectColor = inkColor;
        titleShadow.effectDistance = new Vector2(2f, -3f);
    }

    // ========================================================
    // 절차적 안티앨리어싱 카툰 스프라이트 생성 헬퍼
    // ========================================================
    private Sprite CreateRoundedBoxSprite(int size, float radius, Color fill, Color stroke, float strokeWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float pad = 1.5f;
        float boxHalf = half - pad;
        float r = Mathf.Min(radius, boxHalf - 1f);

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = Mathf.Abs(x + 0.5f - half) - (boxHalf - r);
                float py = Mathf.Abs(y + 0.5f - half) - (boxHalf - r);
                float dist = Mathf.Sqrt(Mathf.Max(px, 0f) * Mathf.Max(px, 0f) + Mathf.Max(py, 0f) * Mathf.Max(py, 0f))
                             + Mathf.Min(Mathf.Max(px, py), 0f) - r;

                float outerAlpha = Mathf.Clamp01(0.5f - dist);
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                if (strokeWidth > 0f && stroke.a > 0f)
                {
                    float innerAlpha = Mathf.Clamp01(0.5f - (dist + strokeWidth));
                    Color c = Color.Lerp(stroke, fill, innerAlpha);
                    c.a *= outerAlpha;
                    pixels[y * size + x] = c;
                }
                else
                {
                    Color c = fill;
                    c.a *= outerAlpha;
                    pixels[y * size + x] = c;
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        float border = Mathf.Clamp(Mathf.Ceil(radius + strokeWidth + 2f), 4f, size * 0.45f);
        Sprite sprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(border, border, border, border)
        );
        generatedAssets.Add(tex);
        generatedAssets.Add(sprite);
        return sprite;
    }

    private Sprite CreateCircleSprite(int size, Color fill, Color stroke, float strokeWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float radius = half - 1.5f;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) - radius;
                float outerAlpha = Mathf.Clamp01(0.5f - d);
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                if (strokeWidth > 0f && stroke.a > 0f)
                {
                    float innerAlpha = Mathf.Clamp01(0.5f - (d + strokeWidth));
                    Color c = Color.Lerp(stroke, fill, innerAlpha);
                    c.a *= outerAlpha;
                    pixels[y * size + x] = c;
                }
                else
                {
                    Color c = fill;
                    c.a *= outerAlpha;
                    pixels[y * size + x] = c;
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        generatedAssets.Add(tex);
        generatedAssets.Add(sprite);
        return sprite;
    }

    private Sprite CreateStarSprite(int size, int points, float innerRatio, Color fill, Color stroke, float strokeWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float outerR = half - strokeWidth - 2f;
        float innerR = outerR * innerRatio;
        Vector2[] verts = new Vector2[points * 2];

        for (int i = 0; i < points * 2; i++)
        {
            float r = (i % 2 == 0) ? outerR : innerR;
            float ang = (i * Mathf.PI) / points + Mathf.PI * 0.5f;
            verts[i] = new Vector2(half + Mathf.Cos(ang) * r, half + Mathf.Sin(ang) * r);
        }

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                bool inside = PointInPolygon(p, verts);
                float edgeDist = DistanceToPolygon(p, verts);
                float signedDist = inside ? -edgeDist : edgeDist;

                float outerAlpha = Mathf.Clamp01(0.5f - (signedDist - strokeWidth * 0.65f));
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                float innerAlpha = Mathf.Clamp01(0.5f - (signedDist + strokeWidth * 0.2f));
                Color c = Color.Lerp(stroke, fill, innerAlpha);
                c.a *= outerAlpha;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        generatedAssets.Add(tex);
        generatedAssets.Add(sprite);
        return sprite;
    }

    private Sprite CreatePlayTriangleSprite(int size, Color fill, Color stroke, float strokeWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Vector2[] verts =
        {
            new Vector2(size * 0.24f, size * 0.16f),
            new Vector2(size * 0.84f, size * 0.50f),
            new Vector2(size * 0.24f, size * 0.84f)
        };

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                bool inside = PointInPolygon(p, verts);
                float edgeDist = DistanceToPolygon(p, verts);
                float signedDist = inside ? -edgeDist : edgeDist;

                float outerAlpha = Mathf.Clamp01(0.5f - (signedDist - strokeWidth * 0.65f));
                if (outerAlpha <= 0f)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                float innerAlpha = Mathf.Clamp01(0.5f - (signedDist + strokeWidth * 0.25f));
                Color c = Color.Lerp(stroke, fill, innerAlpha);
                c.a *= outerAlpha;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        generatedAssets.Add(tex);
        generatedAssets.Add(sprite);
        return sprite;
    }

    private bool PointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y + 1e-6f) + poly[i].x))
                inside = !inside;
        }
        return inside;
    }

    private float DistanceToPolygon(Vector2 p, Vector2[] poly)
    {
        float minD = float.MaxValue;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            Vector2 a = poly[j];
            Vector2 b = poly[i];
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / (ab.sqrMagnitude + 1e-6f));
            float d = Vector2.Distance(p, a + ab * t);
            if (d < minD) minD = d;
        }
        return minD;
    }

    private Image CreateSlicedImage(string name, Transform parent, Sprite sprite, Color color)
    {
        GameObject obj = CreateRect(name, parent);
        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        return img;
    }

    private GameObject CreateRect(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private void Stretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }
}