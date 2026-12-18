using UnityEngine;
using UnityEngine.UI;

public class GameClockUI : MonoBehaviour
{
    public static GameClockUI Instance { get; private set; }

    [Header("폰트 (대사창 / SeraMoodUI와 동일한 폰트)")]
    public Font customFont;

    [Header("초기 날짜 & 시간 (핑크룸 = 2006년 4월 2일 일요일)")]
    public string currentDateLabel = "SUN • APR 2, 2006";
    public string currentTimeLabel = "11:52 PM";

    [Header("대사창과 맞춘 팔레트")]
    public Color bgColor = new Color32(42, 22, 34, 205);          // 반투명 딥 로즈/다크
    public Color borderColor = new Color32(255, 182, 219, 145);   // 얇은 연핑크 2px 테두리
    public Color textColor = new Color32(255, 240, 247, 255);     // 크림 핑크 텍스트
    public Color nightDotColor = new Color32(180, 140, 255, 255); // 일요일 밤 (라벤더)
    public Color dayDotColor = new Color32(255, 102, 178, 255);   // 월요일 아침 (버블검 핑크)

    private GameObject canvasObj;
    private Text clockText;
    private Image statusDot;
    private Sprite roundedSprite;
    private bool isDaytime = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // 방 → 복도 씬 전환 시에도 유지

        BuildUI();
        Refresh();
    }

    // 원하는 날짜/시간으로 직접 변경
    public void SetDateTime(string dateLabel, string timeLabel, bool daytime = true)
    {
        currentDateLabel = dateLabel;
        currentTimeLabel = timeLabel;
        isDaytime = daytime;
        Refresh();
    }

    // 방 밖으로 나갈 때 호출: 2006년 4월 3일 월요일 아침으로 전환
    public void GoToNextDayMonday()
    {
        SetDateTime("MON • APR 3, 2006", "08:15 AM", true);
    }

    public void Refresh()
    {
        if (clockText != null)
            clockText.text = $"{currentDateLabel}   |   {currentTimeLabel}";

        if (statusDot != null)
            statusDot.color = isDaytime ? dayDotColor : nightDotColor;
    }

    private void BuildUI()
    {
        GameObject existing = GameObject.Find("GameClockCanvas");
        if (existing != null) Destroy(existing);

        roundedSprite = CreateRoundedRectSprite(32, 32, 10);
        Font activeFont = customFont != null ? customFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        canvasObj = new GameObject("GameClockCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 112;
        DontDestroyOnLoad(canvasObj);

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // 우하단 슬림 필
        GameObject rootObj = new GameObject("GameClockRoot", typeof(RectTransform));
        rootObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rootRt = rootObj.GetComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(1f, 0f);
        rootRt.anchorMax = new Vector2(1f, 0f);
        rootRt.pivot = new Vector2(1f, 0f);
        rootRt.anchoredPosition = new Vector2(-28f, 24f);
        rootRt.sizeDelta = new Vector2(360f, 40f);

        GameObject borderObj = CreatePanel("ThinBorder", rootObj.transform, borderColor);
        SetStretch(borderObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject bgObj = CreatePanel("BgPanel", borderObj.transform, bgColor);
        SetStretch(bgObj.GetComponent<RectTransform>(), 2f, -2f, 2f, -2f);

        // 밤/낮 포인트 점
        GameObject dotObj = CreatePanel("TimeDot", bgObj.transform, nightDotColor);
        statusDot = dotObj.GetComponent<Image>();
        RectTransform dotRt = dotObj.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(0f, 0.5f);
        dotRt.anchorMax = new Vector2(0f, 0.5f);
        dotRt.pivot = new Vector2(0f, 0.5f);
        dotRt.anchoredPosition = new Vector2(14f, 0f);
        dotRt.sizeDelta = new Vector2(9f, 9f);

        // 날짜/시간 텍스트
        GameObject txtGo = new GameObject("ClockText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        txtGo.transform.SetParent(bgObj.transform, false);
        clockText = txtGo.GetComponent<Text>();
        if (activeFont != null) clockText.font = activeFont;
        clockText.fontSize = 15;
        clockText.color = textColor;
        clockText.alignment = TextAnchor.MiddleRight;
        clockText.raycastTarget = false;

        RectTransform txtRt = clockText.rectTransform;
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(30f, 0f);
        txtRt.offsetMax = new Vector2(-16f, 0f);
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
                pixels[y * width + x] = new Color32(255, 255, 255, dist <= r ? (byte)255 : (byte)0);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        Vector4 border = new Vector4(r + 1f, r + 1f, r + 1f, r + 1f);
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }
}
