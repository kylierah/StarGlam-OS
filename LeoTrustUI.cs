using UnityEngine;
using UnityEngine.UI;

public class LeoTrustUI : MonoBehaviour
{
    [Header("폰트 (Unkempt-Bold.ttf 등, 비워두면 기본 폰트)")]
    public Font customFont;

    [Header("연결 (비워두면 씬에서 자동 검색)")]
    public LeoAIController leoController;

    [Header("표시 타이밍")]
    public bool startHidden = false;

    [Header("심플 상태바 팔레트")]
    public Color bgColor = new Color32(28, 22, 26, 200);          // 반투명 다크 배경
    public Color borderColor = new Color32(255, 248, 227, 110);   // 얇은 2px 테두리
    public Color textColor = new Color32(255, 248, 227, 255);     // 크림색 텍스트
    public Color trackColor = new Color32(255, 255, 255, 45);     // 게이지 빈 칸
    public Color friendlyColor = new Color32(43, 189, 179, 255);  // 터쿼이즈
    public Color nervousColor = new Color32(246, 196, 69, 255);   // 머스타드
    public Color defensiveColor = new Color32(226, 66, 94, 255);  // 체리

    private GameObject canvasObj;
    private GameObject rootObj;
    private Text titleText;
    private Text valueText;
    private Image fillImage;
    private Image moodDot;

    private Sprite roundedSprite;
    private int lastTrust = -1;
    private string lastMood = "";

    private void Awake()
    {
        if (leoController == null)
        {
            leoController = FindFirstObjectByType<LeoAIController>();
        }

        BuildMinimalUI();
        Refresh();

        if (rootObj != null)
        {
            rootObj.SetActive(!startHidden);
        }
    }

    private void Update()
    {
        if (leoController == null) return;

        if (leoController.leoTrust != lastTrust || leoController.currentMood != lastMood)
        {
            Refresh();
        }
    }

    public void Show()
    {
        if (rootObj == null) BuildMinimalUI();
        Refresh();
        if (rootObj != null) rootObj.SetActive(true);
    }

    public void Hide()
    {
        if (rootObj != null) rootObj.SetActive(false);
    }

    public void Refresh()
    {
        int trust = 1;
        string mood = "calm";

        if (leoController != null)
        {
            trust = Mathf.Clamp(leoController.leoTrust, 0, 5);
            mood = string.IsNullOrEmpty(leoController.currentMood) ? "calm" : leoController.currentMood;
        }

        lastTrust = trust;
        lastMood = mood;

        Color accentColor = GetMoodColor(mood);

        if (titleText != null)
            titleText.text = $"LEO  •  {mood.ToUpper()}";

        if (valueText != null)
            valueText.text = $"{trust}/5";

        if (moodDot != null)
            moodDot.color = accentColor;

        if (fillImage != null)
        {
            fillImage.color = accentColor;
            RectTransform rt = fillImage.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(Mathf.Clamp01(trust / 5f), 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    private Color GetMoodColor(string mood)
    {
        switch (mood.ToLower())
        {
            case "nervous": return nervousColor;
            case "defensive": return defensiveColor;
            default: return friendlyColor;
        }
    }

    private void BuildMinimalUI()
    {
        GameObject existing = GameObject.Find("LeoTrustCanvas");
        if (existing != null) Destroy(existing);

        roundedSprite = CreateRoundedRectSprite(32, 32, 8);
        Font activeFont = GetSafeFont();

        // 1. Canvas
        canvasObj = new GameObject("LeoTrustCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 2. 슬림한 Root (좌상단, 기존 대비 훨씬 작고 얇게)
        rootObj = new GameObject("LeoTrustRoot", typeof(RectTransform));
        rootObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rootRt = rootObj.GetComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(0f, 1f);
        rootRt.anchorMax = new Vector2(0f, 1f);
        rootRt.pivot = new Vector2(0f, 1f);
        rootRt.anchoredPosition = new Vector2(28f, -24f);
        rootRt.sizeDelta = new Vector2(260f, 54f);

        // 3. 얇은 단일 테두리(2px) + 반투명 다크 배경
        GameObject borderObj = CreatePanel("ThinBorder", rootObj.transform, borderColor);
        SetStretch(borderObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject bgObj = CreatePanel("BgPanel", borderObj.transform, bgColor);
        SetStretch(bgObj.GetComponent<RectTransform>(), 2f, -2f, 2f, -2f);

        // 4. 작은 상태 점
        GameObject dotObj = CreatePanel("MoodDot", bgObj.transform, friendlyColor);
        moodDot = dotObj.GetComponent<Image>();
        RectTransform dotRt = dotObj.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(0f, 1f);
        dotRt.anchorMax = new Vector2(0f, 1f);
        dotRt.pivot = new Vector2(0f, 0.5f);
        dotRt.anchoredPosition = new Vector2(14f, -18f);
        dotRt.sizeDelta = new Vector2(10f, 10f);

        // 5. 라벨 텍스트 (Bold 강제 해제 → Unity 6 렌더링 안정화)
        titleText = CreateText("TitleText", bgObj.transform, activeFont, 16, textColor, TextAnchor.MiddleLeft);
        RectTransform titleRt = titleText.rectTransform;
        titleRt.anchorMin = new Vector2(0f, 1f);
        titleRt.anchorMax = new Vector2(1f, 1f);
        titleRt.pivot = new Vector2(0f, 0.5f);
        titleRt.anchoredPosition = new Vector2(32f, -18f);
        titleRt.sizeDelta = new Vector2(-86f, 24f);
        titleText.text = "LEO  •  CALM";

        // 6. 수치 텍스트 (1/5)
        valueText = CreateText("ValueText", bgObj.transform, activeFont, 15, textColor, TextAnchor.MiddleRight);
        RectTransform valRt = valueText.rectTransform;
        valRt.anchorMin = new Vector2(1f, 1f);
        valRt.anchorMax = new Vector2(1f, 1f);
        valRt.pivot = new Vector2(1f, 0.5f);
        valRt.anchoredPosition = new Vector2(-14f, -18f);
        valRt.sizeDelta = new Vector2(46f, 24f);
        valueText.text = "1/5";

        // 7. 얇은 게이지 바 (높이 8px)
        GameObject trackObj = CreatePanel("BarTrack", bgObj.transform, trackColor);
        RectTransform trackRt = trackObj.GetComponent<RectTransform>();
        trackRt.anchorMin = new Vector2(0f, 0f);
        trackRt.anchorMax = new Vector2(1f, 0f);
        trackRt.pivot = new Vector2(0.5f, 0f);
        trackRt.anchoredPosition = new Vector2(0f, 11f);
        trackRt.sizeDelta = new Vector2(-28f, 8f);

        GameObject fillObj = CreatePanel("BarFill", trackObj.transform, friendlyColor);
        fillImage = fillObj.GetComponent<Image>();
        RectTransform fillRt = fillObj.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = new Vector2(0.2f, 1f);
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
    }

    private Font GetSafeFont()
    {
        if (customFont != null) return customFont;

        Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fallback == null) fallback = Font.CreateDynamicFontFromOSFont("Arial", 16);
        return fallback;
    }

    private GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.sprite = roundedSprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private Text CreateText(string name, Transform parent, Font font, int fontSize, Color color, TextAnchor align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        Text txt = go.GetComponent<Text>();
        if (font != null) txt.font = font;
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Normal;
        txt.color = color;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;
        return txt;
    }

    private void SetStretch(RectTransform rt, float left, float right, float bottom, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(right, top);
    }

    private Sprite CreateRoundedRectSprite(int width, int height, int radius)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixels = new Color32[width * height];
        float r = Mathf.Min(radius, Mathf.Min(width, height) * 0.5f - 1f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = Mathf.Max(r - x, 0f, x - (width - 1 - r));
                float dy = Mathf.Max(r - y, 0f, y - (height - 1 - r));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                byte alpha = dist <= r ? (byte)255 : (byte)0;
                pixels[y * width + x] = new Color32(255, 255, 255, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        Vector4 border = new Vector4(r + 1f, r + 1f, r + 1f, r + 1f);
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }
}