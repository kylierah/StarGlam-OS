using UnityEngine;
using UnityEngine.UI;

public class SeraMoodUI : MonoBehaviour
{
    [Header("폰트 (Unkempt-Bold.ttf 등, 비워두면 기본 폰트)")]
    public Font customFont;

    [Header("초기 무드 & 표시 타이밍")]
    public string currentMood = "chill";
    public bool startHidden = false;

    [Header("세라 핑크 상태바 팔레트")]
    public Color bgColor = new Color32(42, 22, 34, 200);            // 반투명 딥 로즈/다크 배경
    public Color borderColor = new Color32(255, 182, 219, 140);     // 얇은 연핑크 2px 테두리
    public Color textColor = new Color32(255, 240, 247, 255);       // 크림 핑크 텍스트

    [Header("무드별 포인트 컬러")]
    public Color chillColor = new Color32(255, 102, 178, 255);      // 버블검 핑크 (기본/일상)
    public Color curiousColor = new Color32(255, 201, 60, 255);     // 머스타드 (이상한 낌새)
    public Color shookColor = new Color32(242, 56, 90, 255);        // 체리 (큰 사건/충격)
    public Color softColor = new Color32(180, 140, 255, 255);       // 라벤더 (씁쓸함/여운)

    private GameObject canvasObj;
    private GameObject rootObj;
    private Text moodText;
    private Image moodDot;

    private Sprite roundedSprite;
    private string lastMood = "";

    private void Awake()
    {
        BuildMinimalUI();
        Refresh();

        if (rootObj != null)
        {
            rootObj.SetActive(!startHidden);
        }
    }

    private void Update()
    {
        if (currentMood != lastMood)
        {
            Refresh();
        }
    }

    // 큰 사건이 터졌을 때 코드나 UnityEvent에서 호출용
    public void SetMood(string newMood)
    {
        currentMood = string.IsNullOrWhiteSpace(newMood) ? "chill" : newMood.Trim().ToLower();
        Refresh();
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
        string mood = string.IsNullOrWhiteSpace(currentMood) ? "chill" : currentMood.Trim().ToLower();
        lastMood = mood;

        Color accent = GetMoodColor(mood);

        if (moodText != null)
            moodText.text = $"SERA  •  {mood.ToUpper()}";

        if (moodDot != null)
            moodDot.color = accent;
    }

    private Color GetMoodColor(string mood)
    {
        switch (mood)
        {
            case "curious":
            case "suspicious":
                return curiousColor;
            case "shook":
            case "shocked":
            case "upset":
                return shookColor;
            case "soft":
            case "lonely":
                return softColor;
            default:
                return chillColor;
        }
    }

    private void BuildMinimalUI()
    {
        GameObject existing = GameObject.Find("SeraMoodCanvas");
        if (existing != null) Destroy(existing);

        roundedSprite = CreateRoundedRectSprite(32, 32, 10);
        Font activeFont = GetSafeFont();

        canvasObj = new GameObject("SeraMoodCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 115;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 슬림한 단일 필 (좌상단 — LeoTrustUI와 겹치지 않게 쓰려면 위치만 살짝 조절)
        rootObj = new GameObject("SeraMoodRoot", typeof(RectTransform));
        rootObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rootRt = rootObj.GetComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(0f, 1f);
        rootRt.anchorMax = new Vector2(0f, 1f);
        rootRt.pivot = new Vector2(0f, 1f);
        rootRt.anchoredPosition = new Vector2(28f, -24f);
        rootRt.sizeDelta = new Vector2(220f, 40f);

        GameObject borderObj = CreatePanel("ThinBorder", rootObj.transform, borderColor);
        SetStretch(borderObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject bgObj = CreatePanel("BgPanel", borderObj.transform, bgColor);
        SetStretch(bgObj.GetComponent<RectTransform>(), 2f, -2f, 2f, -2f);

        // 무드 포인트 점
        GameObject dotObj = CreatePanel("MoodDot", bgObj.transform, chillColor);
        moodDot = dotObj.GetComponent<Image>();
        RectTransform dotRt = dotObj.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(0f, 0.5f);
        dotRt.anchorMax = new Vector2(0f, 0.5f);
        dotRt.pivot = new Vector2(0f, 0.5f);
        dotRt.anchoredPosition = new Vector2(14f, 0f);
        dotRt.sizeDelta = new Vector2(10f, 10f);

        // 텍스트
        moodText = CreateText("MoodText", bgObj.transform, activeFont, 16, textColor, TextAnchor.MiddleLeft);
        RectTransform txtRt = moodText.rectTransform;
        txtRt.anchorMin = new Vector2(0f, 0f);
        txtRt.anchorMax = new Vector2(1f, 1f);
        txtRt.offsetMin = new Vector2(32f, 0f);
        txtRt.offsetMax = new Vector2(-14f, 0f);
        moodText.text = "SERA  •  CHILL";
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