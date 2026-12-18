using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LockerInteract : MonoBehaviour
{
    [Header("연결 설정")]
    public HallwayDialogueUI dialogueUI;
    public Transform player;          // Sera 오브젝트
    public Transform lockerDoor;      // (선택) 회전시킬 사물함 문 오브젝트

    [Header("상호작용 설정")]
    public float interactDistance = 2.2f;
    public KeyCode interactKey = KeyCode.E;
    public string correctCode = "0412"; // 예: DSC_0412 파일 번호 힌트
    public Font uiFont;                 // 선택지랑 같은 폰트 파일(.ttf) 연결 가능

    [Header("문 열림 각도 (lockerDoor 연결 시)")]
    public Vector3 openRotationEuler = new Vector3(0f, -100f, 0f);
    public float openSpeed = 4f;

    private bool isUnlocked = false;
    private bool isKeypadOpen = false;
    private string currentInput = "";
    private Quaternion closedRot;
    private Quaternion openRot;

    private GameObject keypadCanvasGo;
    private Text displayText;
    private Text statusText;

    void Start()
    {
        if (dialogueUI == null)
            dialogueUI = FindFirstObjectByType<HallwayDialogueUI>();

        if (lockerDoor != null)
        {
            closedRot = lockerDoor.localRotation;
            openRot = closedRot * Quaternion.Euler(openRotationEuler);
        }
    }

    void Update()
    {
        // 문 부드럽게 열기
        if (isUnlocked && lockerDoor != null)
        {
            lockerDoor.localRotation = Quaternion.Lerp(lockerDoor.localRotation, openRot, Time.deltaTime * openSpeed);
        }

        // 키패드 열려 있을 때 ESC로 닫기
        if (isKeypadOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseKeypad();
        }
    }

    void LateUpdate()
    {
        // 키패드나 대화창이 이미 열려 있으면 무시
        if (isKeypadOpen || (dialogueUI != null && dialogueUI.IsOpen)) return;

        // 마우스 왼쪽 클릭 시
        if (Input.GetMouseButtonDown(0))
        {
            // UI 버튼 위를 클릭한 거라면 무시
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // 클릭한 게 LeoLockerTrigger(또는 그 자식)인지 확인
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    // Sera가 가까이 있을 때만 열리게 (원거리 클릭 허용하려면 이 if문 삭제)
                    if (player == null || Vector3.Distance(player.position, transform.position) <= interactDistance)
                    {
                        OnInteract();
                    }
                }
            }
        }
    }

    private void OnInteract()
    {
        if (ClueManager.Instance != null)
            ClueManager.Instance.hasInspectedLocker = true;

        if (isUnlocked)
        {
            ShowLines(new List<HallwayDialogueLine>
            {
                new HallwayDialogueLine { speaker = "Sera", text = "(It's already unlocked. Leo's MiniDV tape is tucked behind the gym bag.)" }
            });
            return;
        }

        OpenKeypad();
    }

    private void OpenKeypad()
    {
        if (keypadCanvasGo == null)
            CreateKeypadUI();

        currentInput = "";
        UpdateDisplay();
        if (statusText != null) statusText.text = "ENTER 4-DIGIT CODE";

        isKeypadOpen = true;
        keypadCanvasGo.SetActive(true);
    }

    public void CloseKeypad()
    {
        isKeypadOpen = false;
        if (keypadCanvasGo != null)
            keypadCanvasGo.SetActive(false);
    }

    private void PressDigit(string d)
    {
        if (currentInput.Length >= 4) return;
        currentInput += d;
        UpdateDisplay();

        if (currentInput.Length == 4)
        {
            CheckCode();
        }
    }

    private void PressClear()
    {
        currentInput = "";
        UpdateDisplay();
        if (statusText != null) statusText.text = "ENTER 4-DIGIT CODE";
    }

    private void CheckCode()
    {
        if (currentInput == correctCode)
        {
            isUnlocked = true;
            if (ClueManager.Instance != null)
            {
                ClueManager.Instance.hasUnlockedLocker = true;
                ClueManager.Instance.hasFoundCamcorderClue = true;
            }

            CloseKeypad();
            ShowLines(new List<HallwayDialogueLine>
            {
                new HallwayDialogueLine { speaker = "Sera", text = "Wait, no way... did he seriously set it to 0412?!" },
                new HallwayDialogueLine { speaker = "Sera", text = "Okay, classic Leo. Wait... what's his camcorder doing under a gym hoodie?" }
            });
        }
        else
        {
            if (statusText != null) statusText.text = "WRONG CODE!";
            currentInput = "";
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        if (displayText == null) return;
        string shown = "";
        for (int i = 0; i < 4; i++)
        {
            shown += (i < currentInput.Length) ? currentInput[i] : "_";
            if (i < 3) shown += " ";
        }
        displayText.text = shown;
    }

    private void ShowLines(List<HallwayDialogueLine> lines)
    {
        if (dialogueUI != null && lines.Count > 0)
            dialogueUI.ShowSequence(lines);
    }

    // Y2K 스타일 비밀번호 팝업 자동 생성
    private void CreateKeypadUI()
    {
        Font fontToUse = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        keypadCanvasGo = new GameObject("LockerKeypadCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = keypadCanvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;

        CanvasScaler scaler = keypadCanvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // 메인 패널
        GameObject panel = new GameObject("KeypadPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Shadow));
        panel.transform.SetParent(keypadCanvasGo.transform, false);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.sizeDelta = new Vector2(360f, 480f);
        pRt.anchoredPosition = new Vector2(0f, 20f);

        Image pImg = panel.GetComponent<Image>();
        pImg.sprite = CreateBorderSprite(128, 128, 22, 5, 7,
            new Color(0.99f, 0.97f, 0.93f, 1f),
            new Color(0.05f, 0.80f, 0.82f, 1f),
            new Color(0.08f, 0.06f, 0.12f, 1f));
        pImg.type = Image.Type.Sliced;

        Shadow pShadow = panel.GetComponent<Shadow>();
        pShadow.effectColor = new Color(0.08f, 0.06f, 0.12f, 0.95f);
        pShadow.effectDistance = new Vector2(0f, -6f);

        // 상태 라벨
        statusText = CreateText(panel.transform, "StatusText", "ENTER 4-DIGIT CODE", fontToUse, 18,
            new Vector2(0f, 195f), new Vector2(280f, 32f), new Color(1f, 0.20f, 0.58f, 1f));

        // 숫자 표시창
        GameObject screen = new GameObject("DisplayBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        screen.transform.SetParent(panel.transform, false);
        RectTransform sRt = screen.GetComponent<RectTransform>();
        sRt.sizeDelta = new Vector2(260f, 62f);
        sRt.anchoredPosition = new Vector2(0f, 138f);
        screen.GetComponent<Image>().color = new Color(0.12f, 0.10f, 0.18f, 1f);

        displayText = CreateText(screen.transform, "DisplayText", "_ _ _ _", fontToUse, 34,
            Vector2.zero, new Vector2(240f, 54f), new Color(0.70f, 1f, 0.98f, 1f));

        // 닫기(X) 버튼
        CreateKeyButton(panel.transform, "X", fontToUse, new Vector2(138f, 200f), new Vector2(44f, 44f),
            new Color(1f, 0.25f, 0.65f, 1f), Color.white, CloseKeypad);

        // 3x4 숫자 키패드
        string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" };
        float startX = -86f;
        float startY = 58f;
        float stepX = 86f;
        float stepY = 74f;

        for (int i = 0; i < keys.Length; i++)
        {
            int row = i / 3;
            int col = i % 3;
            string k = keys[i];
            Vector2 pos = new Vector2(startX + col * stepX, startY - row * stepY);

            Color bg = (k == "C") ? new Color(1f, 0.88f, 0.95f, 1f)
                     : (k == "OK") ? new Color(0.85f, 1f, 0.98f, 1f)
                     : Color.white;

            CreateKeyButton(panel.transform, k, fontToUse, pos, new Vector2(74f, 62f), bg,
                new Color(0.14f, 0.10f, 0.18f, 1f), () =>
                {
                    if (k == "C") PressClear();
                    else if (k == "OK") CheckCode();
                    else PressDigit(k);
                });
        }
    }

    private Text CreateText(Transform parent, string name, string content, Font font, int size, Vector2 pos, Vector2 boxSize, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = boxSize;

        Text t = go.GetComponent<Text>();
        t.text = content;
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        return t;
    }

    private void CreateKeyButton(Transform parent, string label, Font font, Vector2 pos, Vector2 size, Color bg, Color textColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject("Key_" + label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(Outline));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = bg;

        Outline outline = go.GetComponent<Outline>();
        outline.effectColor = new Color(0.08f, 0.06f, 0.12f, 1f);
        outline.effectDistance = new Vector2(2f, -2f);

        CreateText(go.transform, "Label", label, font, 24, Vector2.zero, size, textColor);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);
    }

    private Sprite CreateBorderSprite(int w, int h, int radius, int outerB, int innerB, Color fill, Color rim, Color outer)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        float hw = w * 0.5f, hh = h * 0.5f;
        Color[] px = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - hw) - (hw - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - hh) - (hh - radius), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > radius) px[y * w + x] = Color.clear;
                else if (d > radius - outerB) px[y * w + x] = outer;
                else if (d > radius - outerB - innerB) px[y * w + x] = rim;
                else px[y * w + x] = fill;
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        int s = radius + 2;
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(s, s, s, s));
    }
}