using UnityEngine;
using UnityEngine.UI;

public class FloatingTalkPrompt : MonoBehaviour
{
    [Header("표시할 키 & 위치 설정")]
    public string keyLabel = "E";
    public float heightOffset = 1.15f;       // Leo 머리 위 높이 (안 맞으면 여기서 조절)
    public float promptScale = 0.0035f;
    public float showDistance = 4.0f;       // 이 거리 안으로 오면 표시

    [Header("반투명 & 애니메이션")]
    [Range(0.1f, 1f)]
    public float maxAlpha = 0.72f;          // 살짝 투명한 정도 (0.72 추천)
    public float fadeSpeed = 8f;
    public float bobAmplitude = 0.08f;      // 위아래 둥둥 폭
    public float bobSpeed = 3.2f;           // 둥둥 속도

    [Header("선택 연결 (비워두면 자동 탐색)")]
    public Transform player;
    public HallwayDialogueUI dialogueUI;

    private GameObject canvasObj;
    private RectTransform canvasRT;
    private CanvasGroup canvasGroup;
    private Camera mainCam;
    private float baseY;

    void Start()
    {
        mainCam = Camera.main;

        if (player == null)
        {
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null) player = pObj.transform;
        }

        if (dialogueUI == null)
            dialogueUI = FindFirstObjectByType<HallwayDialogueUI>();

        baseY = heightOffset;
        BuildWorldPromptUI();
    }

    void LateUpdate()
    {
        if (canvasObj == null) return;
        if (mainCam == null) mainCam = Camera.main;

        // 1. 머리 위에서 둥둥 떠다니기
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        canvasRT.localPosition = new Vector3(0f, baseY + bob, 0f);

        // 2. 항상 카메라를 바라보기 (빌보드)
        if (mainCam != null)
            canvasRT.rotation = mainCam.transform.rotation;

        // 3. 가까이 왔고 대화창이 닫혀 있을 때만 표시
        bool isDialogueOpen = (dialogueUI != null && dialogueUI.IsOpen);
        bool isNear = true;
        if (player != null)
            isNear = Vector3.Distance(transform.position, player.position) <= showDistance;

        float targetAlpha = (isNear && !isDialogueOpen) ? maxAlpha : 0f;
        canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, Time.unscaledDeltaTime * fadeSpeed);
    }

    private void BuildWorldPromptUI()
    {
        canvasObj = new GameObject("TalkPromptUI");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 50;

        canvasRT = canvasObj.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(1.0f, 1.0f);
        canvasRT.localPosition = new Vector3(0f, baseY, 0f);
        canvasRT.localScale = new Vector3(promptScale, promptScale, promptScale); // 3D 월드 적당한 크기

        canvasGroup = canvasObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        // 둥근 배지 배경 (웜 크림 + 진한 잉크 테두리)
        GameObject bgObj = new GameObject("BadgeBG", typeof(RectTransform));
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRT = bgObj.GetComponent<RectTransform>();
        bgRT.sizeDelta = new Vector2(68f, 68f);

        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.sprite = CreateRoundedSprite(64, 18f, new Color(1f, 0.973f, 0.906f, 1f), new Color(0.094f, 0.075f, 0.102f, 1f), 5f);

        // 키 텍스트 ("E")
        GameObject txtObj = new GameObject("KeyText", typeof(RectTransform));
        txtObj.transform.SetParent(bgObj.transform, false);
        RectTransform txtRT = txtObj.GetComponent<RectTransform>();
        txtRT.anchorMin = Vector2.zero;
        txtRT.anchorMax = Vector2.one;
        txtRT.offsetMin = Vector2.zero;
        txtRT.offsetMax = Vector2.zero;

        Text keyText = txtObj.AddComponent<Text>();
        keyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        keyText.text = keyLabel;
        keyText.fontSize = 36;
        keyText.fontStyle = FontStyle.Bold;
        keyText.color = new Color(0.094f, 0.075f, 0.102f, 1f);
        keyText.alignment = TextAnchor.MiddleCenter;
    }

    private Sprite CreateRoundedSprite(int size, float radius, Color fill, Color stroke, float strokeWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float boxHalf = half - 2f;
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

                float outerA = Mathf.Clamp01(0.5f - dist);
                if (outerA <= 0f)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                float innerA = Mathf.Clamp01(0.5f - (dist + strokeWidth));
                Color c = Color.Lerp(stroke, fill, innerA);
                c.a *= outerA;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
