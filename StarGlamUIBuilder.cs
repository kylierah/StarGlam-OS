#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class StarGlamUIBuilder : EditorWindow
{
    [MenuItem("StarGlam/Build All OS UI")]
    public static void BuildAllUI()
    {
        BuildChatUI();
        BuildTaskbar();
    }

    static Font GetMainFont()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/StarGlam/Y2KFont.ttf");
        if (font != null) return font;

        string[] guids = AssetDatabase.FindAssets("Pixelify t:Font");
        if (guids.Length > 0)
        {
            font = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guids[0]));
            if (font != null) return font;
        }

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    static Font GetClockFont()
    {
        string[] guids = AssetDatabase.FindAssets("VT323 t:Font");
        if (guids.Length > 0)
        {
            Font font = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guids[0]));
            if (font != null) return font;
        }
        return GetMainFont();
    }

    [MenuItem("StarGlam/Build Chat Window UI")]
    public static void BuildChatUI()
    {
        GameObject windowObj = GameObject.Find("Window_Chat");
        if (windowObj == null)
        {
            Debug.LogError("Window_Chat not found in Hierarchy!");
            return;
        }

        for (int i = windowObj.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(windowObj.transform.GetChild(i).gameObject);
        }
        foreach (var oldOutline in windowObj.GetComponents<Outline>())
        {
            DestroyImmediate(oldOutline);
        }

        RectTransform winRt = windowObj.GetComponent<RectTransform>();
        if (winRt != null)
        {
            winRt.sizeDelta = new Vector2(1120, 720);
            winRt.anchoredPosition = new Vector2(125, 25);
        }

        Image winImg = windowObj.GetComponent<Image>();
        if (winImg != null) winImg.color = new Color(1f, 0.94f, 0.99f, 1f);

        AddY2KWindowFrame(windowObj);

        Font uiFont = GetMainFont();

        // 1. Top Title Bar
        GameObject titleBar = CreatePanel("TitleBar", windowObj.transform, new Color(1f, 0.08f, 0.58f, 1f));
        RectTransform titleRt = titleBar.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0, 1);
        titleRt.anchorMax = new Vector2(1, 1);
        titleRt.pivot = new Vector2(0.5f, 1);
        titleRt.sizeDelta = new Vector2(0, 56);
        titleRt.anchoredPosition = Vector2.zero;

        GameObject titleShine = CreatePanel("TitleShine", titleBar.transform, new Color(1f, 0.72f, 0.88f, 1f));
        RectTransform shineRt = titleShine.GetComponent<RectTransform>();
        shineRt.anchorMin = new Vector2(0, 0);
        shineRt.anchorMax = new Vector2(1, 0);
        shineRt.pivot = new Vector2(0.5f, 0);
        shineRt.sizeDelta = new Vector2(0, 4);
        shineRt.anchoredPosition = Vector2.zero;

        CreateText("TitleText", titleBar.transform, "♥ StarGlam Buddy :: Chatting w/ @Mia_xo", 24, Color.white, FontStyle.Normal, TextAnchor.MiddleLeft, uiFont, new Vector2(20, 0), new Vector2(-120, 0), true);

        CreateWindowBtn("MinBtn", titleBar.transform, "_", new Vector2(-56, 0), new Color(0.88f, 0.78f, 1f, 1f), new Color(0.25f, 0.05f, 0.45f, 1f), uiFont);
        CreateWindowBtn("CloseButton", titleBar.transform, "X", new Vector2(-12, 0), new Color(1f, 0.85f, 0.95f, 1f), new Color(0.85f, 0.05f, 0.45f, 1f), uiFont);

        // 1-2. Minihompy Status Bar
        GameObject statusBar = CreatePanel("StatusBar", windowObj.transform, new Color(0.93f, 0.85f, 1f, 1f));
        RectTransform stBarRt = statusBar.GetComponent<RectTransform>();
        stBarRt.anchorMin = new Vector2(0, 1);
        stBarRt.anchorMax = new Vector2(1, 1);
        stBarRt.pivot = new Vector2(0.5f, 1);
        stBarRt.sizeDelta = new Vector2(0, 36);
        stBarRt.anchoredPosition = new Vector2(0, -56);
        AddBevel(statusBar, new Color(0.75f, 0.55f, 0.95f, 1f), Color.white);

        CreateText("MoodText", statusBar.transform, "TODAY 204  |  TOTAL 9,812   ::   ★ MY MOOD: SHOOKETH!! ~* xoxo", 18, new Color(0.35f, 0.06f, 0.58f, 1f), FontStyle.Normal, TextAnchor.MiddleLeft, uiFont, new Vector2(18, 0), new Vector2(-18, 0), false);

        // 2. Left Sidebar
        GameObject sidebar = CreatePanel("Sidebar_Contacts", windowObj.transform, new Color(0.96f, 0.89f, 1f, 1f));
        RectTransform sideRt = sidebar.GetComponent<RectTransform>();
        sideRt.anchorMin = new Vector2(0, 0);
        sideRt.anchorMax = new Vector2(0, 1);
        sideRt.pivot = new Vector2(0, 0.5f);
        sideRt.offsetMin = new Vector2(0, 0);
        sideRt.offsetMax = new Vector2(290, -92);
        AddBevel(sidebar, new Color(0.78f, 0.55f, 0.92f, 1f), Color.white);

        GameObject myProfile = CreatePanel("MyProfileCard", sidebar.transform, new Color(0.24f, 0.06f, 0.38f, 1f));
        AddBevel(myProfile, new Color(0.12f, 0.02f, 0.22f, 1f), new Color(1f, 0.55f, 0.85f, 1f));
        RectTransform mpRt = myProfile.GetComponent<RectTransform>();
        mpRt.anchorMin = new Vector2(0, 1);
        mpRt.anchorMax = new Vector2(1, 1);
        mpRt.pivot = new Vector2(0.5f, 1);
        mpRt.sizeDelta = new Vector2(-16, 78);
        mpRt.anchoredPosition = new Vector2(0, -10);

        CreateAvatarIcon("MyAvatar", myProfile.transform, "avatar_sera", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), 58);

        CreateText("MyHandle", myProfile.transform, "★ ME: @Sera_V", 20, new Color(1f, 0.85f, 0.96f, 1f), FontStyle.Normal, TextAnchor.UpperLeft, uiFont, new Vector2(76, -12), new Vector2(-8, -10), true);
        CreateText("MyBadge", myProfile.transform, "♥ online ~* iconic", 16, new Color(0.65f, 1f, 0.85f, 1f), FontStyle.Normal, TextAnchor.LowerLeft, uiFont, new Vector2(76, 12), new Vector2(-8, 10), false);

        GameObject buddyHeader = CreatePanel("BuddyHeader", sidebar.transform, new Color(0.78f, 0.42f, 0.96f, 1f));
        RectTransform bhRt = buddyHeader.GetComponent<RectTransform>();
        bhRt.anchorMin = new Vector2(0, 1);
        bhRt.anchorMax = new Vector2(1, 1);
        bhRt.pivot = new Vector2(0.5f, 1);
        bhRt.sizeDelta = new Vector2(-16, 32);
        bhRt.anchoredPosition = new Vector2(0, -96);
        CreateText("HeaderTxt", buddyHeader.transform, "♥ ILCHON / BFF LIST ♥", 18, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter, uiFont, Vector2.zero, Vector2.zero, true);

        string[] friendNames = { "@Mia_xo", "@Evan_K", "@Imani_B", "@Leo_99" };
        string[] friendStatus = { "♥ online ~*", "☾ away zZz", "⚡ busy!!", "♥ online ~*" };
        string[] avatarFiles = { "avatar_mia", "avatar_evan", "avatar_imani", "avatar_leo" };

        for (int i = 0; i < friendNames.Length; i++)
        {
            bool isSelected = (i == 0);
            Color cardColor = isSelected ? new Color(1f, 0.86f, 0.95f, 1f) : Color.white;
            GameObject item = CreatePanel("Contact_" + i, sidebar.transform, cardColor);
            item.AddComponent<Button>();
            AddBevel(item, isSelected ? new Color(1f, 0.15f, 0.60f, 1f) : new Color(0.78f, 0.62f, 0.95f, 1f), Color.white);

            RectTransform itemRt = item.GetComponent<RectTransform>();
            itemRt.anchorMin = new Vector2(0, 1);
            itemRt.anchorMax = new Vector2(1, 1);
            itemRt.pivot = new Vector2(0.5f, 1);
            itemRt.sizeDelta = new Vector2(-18, 76);
            itemRt.anchoredPosition = new Vector2(0, -138 - (i * 86));

            CreateAvatarIcon("Avatar", item.transform, avatarFiles[i], new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), 56);

            Color nameCol = isSelected ? new Color(0.90f, 0.05f, 0.48f, 1f) : new Color(0.25f, 0.08f, 0.42f, 1f);
            Color statusCol = friendStatus[i].Contains("online") ? new Color(0.10f, 0.62f, 0.36f, 1f) : new Color(0.58f, 0.32f, 0.72f, 1f);

            CreateText("Name", item.transform, friendNames[i], 22, nameCol, FontStyle.Normal, TextAnchor.UpperLeft, uiFont, new Vector2(76, -11), new Vector2(-8, -10), false);
            CreateText("SubStatus", item.transform, friendStatus[i], 17, statusCol, FontStyle.Normal, TextAnchor.LowerLeft, uiFont, new Vector2(76, 11), new Vector2(-8, 10), false);
        }

        // 3. Messages Area (둥근 꼬리 말풍선 적용!)
        GameObject msgArea = CreatePanel("Area_Messages", windowObj.transform, Color.white);
        RectTransform msgRt = msgArea.GetComponent<RectTransform>();
        msgRt.anchorMin = new Vector2(0, 0);
        msgRt.anchorMax = new Vector2(1, 1);
        msgRt.offsetMin = new Vector2(290, 215);
        msgRt.offsetMax = new Vector2(0, -92);

        // [상대방 @Mia_xo 둥근 꼬리 말풍선]
        GameObject bubble1 = CreateSpeechBubble("Bubble_Incoming", msgArea.transform, true, new Color(0.93f, 0.87f, 1f, 1f), new Color(0.62f, 0.35f, 0.95f, 1f));
        RectTransform b1Rt = bubble1.GetComponent<RectTransform>();
        b1Rt.anchorMin = new Vector2(0, 1);
        b1Rt.anchorMax = new Vector2(0, 1);
        b1Rt.pivot = new Vector2(0, 1);
        b1Rt.sizeDelta = new Vector2(540, 100);
        b1Rt.anchoredPosition = new Vector2(84, -24);
        CreateText("Msg1", bubble1.transform, "@Mia_xo  [10:42 PM]\nSera!! OMG did u see the leaked party pic on BuzzBoard?!", 21, new Color(0.20f, 0.04f, 0.38f, 1f), FontStyle.Normal, TextAnchor.MiddleLeft, uiFont, new Vector2(28, 8), new Vector2(-18, -8), false);

        CreateAvatarIcon("Avatar_Incoming", msgArea.transform, "avatar_mia", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -22), 58);

        // [내 말풍선 @Sera_V 둥근 꼬리 말풍선]
        GameObject bubble2 = CreateSpeechBubble("Bubble_Outgoing", msgArea.transform, false, new Color(1f, 0.84f, 0.94f, 1f), new Color(1f, 0.15f, 0.60f, 1f));
        RectTransform b2Rt = bubble2.GetComponent<RectTransform>();
        b2Rt.anchorMin = new Vector2(1, 1);
        b2Rt.anchorMax = new Vector2(1, 1);
        b2Rt.pivot = new Vector2(1, 1);
        b2Rt.sizeDelta = new Vector2(480, 92);
        b2Rt.anchoredPosition = new Vector2(-84, -148);
        CreateText("Msg2", bubble2.transform, "@Sera_V  [10:44 PM]\nWait WHAT pic?! Let me check right now!!", 21, new Color(0.45f, 0.02f, 0.25f, 1f), FontStyle.Normal, TextAnchor.MiddleRight, uiFont, new Vector2(18, 8), new Vector2(-28, -8), false);

        CreateAvatarIcon("Avatar_Outgoing", msgArea.transform, "avatar_sera", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-18, -146), 58);

        // 4. Choices & Fake Input Bar (FontStyle.Normal로 c/o 선명하게!)
        GameObject choiceArea = CreatePanel("Area_Choices", windowObj.transform, new Color(0.98f, 0.90f, 0.97f, 1f));
        RectTransform chRt = choiceArea.GetComponent<RectTransform>();
        chRt.anchorMin = new Vector2(0, 0);
        chRt.anchorMax = new Vector2(1, 0);
        chRt.pivot = new Vector2(0.5f, 0);
        chRt.offsetMin = new Vector2(290, 0);
        chRt.offsetMax = new Vector2(0, 215);
        AddBevel(choiceArea, new Color(0.85f, 0.45f, 0.78f, 1f), Color.white);

        string[] choices = {
            "♥ [REPLY] Ask Mia who is in the leaked photo!",
            "★ [CLUE] Check Secret Diary before replying"
        };
        for (int i = 0; i < choices.Length; i++)
        {
            GameObject btn = CreatePanel("ChoiceBtn_" + i, choiceArea.transform, Color.white);
            btn.AddComponent<Button>();
            AddBevel(btn, new Color(1f, 0.12f, 0.58f, 1f), new Color(1f, 0.80f, 0.92f, 1f));

            RectTransform btnRt = btn.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0, 1);
            btnRt.anchorMax = new Vector2(1, 1);
            btnRt.pivot = new Vector2(0.5f, 1);
            btnRt.sizeDelta = new Vector2(-32, 54);
            btnRt.anchoredPosition = new Vector2(0, -14 - (i * 64));

            CreateText("ChoiceText", btn.transform, choices[i], 22, new Color(0.88f, 0.05f, 0.48f, 1f), FontStyle.Normal, TextAnchor.MiddleLeft, uiFont, new Vector2(18, 0), new Vector2(-18, 0), false);
        }

        GameObject fakeInput = CreatePanel("FakeInputBox", choiceArea.transform, Color.white);
        AddBevel(fakeInput, new Color(0.65f, 0.45f, 0.85f, 1f), Color.white);
        RectTransform inRt = fakeInput.GetComponent<RectTransform>();
        inRt.anchorMin = new Vector2(0, 0);
        inRt.anchorMax = new Vector2(1, 0);
        inRt.pivot = new Vector2(0, 0);
        inRt.offsetMin = new Vector2(16, 14);
        inRt.offsetMax = new Vector2(-140, 56);
        CreateText("Placeholder", fakeInput.transform, "Pick a reply above ~* |", 19, new Color(0.65f, 0.45f, 0.75f, 1f), FontStyle.Normal, TextAnchor.MiddleLeft, uiFont, new Vector2(14, 0), new Vector2(-14, 0), false);

        GameObject sendBtn = CreatePanel("SendBtn", choiceArea.transform, new Color(1f, 0.08f, 0.58f, 1f));
        AddBevel(sendBtn, new Color(0.55f, 0.02f, 0.30f, 1f), new Color(1f, 0.75f, 0.90f, 1f));
        RectTransform sdRt = sendBtn.GetComponent<RectTransform>();
        sdRt.anchorMin = new Vector2(1, 0);
        sdRt.anchorMax = new Vector2(1, 0);
        sdRt.pivot = new Vector2(1, 0);
        sdRt.sizeDelta = new Vector2(114, 42);
        sdRt.anchoredPosition = new Vector2(-16, 14);
        CreateText("SendTxt", sendBtn.transform, "SEND ♥", 21, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter, uiFont, Vector2.zero, Vector2.zero, true);

        Debug.Log("StarGlam Messenger UI (Crisp Font + Speech Bubbles) updated!");
    }

    [MenuItem("StarGlam/Build Taskbar UI")]
    public static void BuildTaskbar()
    {
        GameObject canvasObj = GameObject.Find("StarGlamOS_Canvas");
        if (canvasObj == null) return;

        Transform oldTaskbar = canvasObj.transform.Find("Taskbar");
        if (oldTaskbar != null) DestroyImmediate(oldTaskbar.gameObject);

        Font mainFont = GetMainFont();
        Font clockFont = GetClockFont();

        GameObject taskbar = CreatePanel("Taskbar", canvasObj.transform, new Color(0.95f, 0.85f, 1f, 1f));
        taskbar.transform.SetAsFirstSibling();
        RectTransform tbRt = taskbar.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0, 0);
        tbRt.anchorMax = new Vector2(1, 0);
        tbRt.pivot = new Vector2(0.5f, 0);
        tbRt.sizeDelta = new Vector2(0, 60);
        tbRt.anchoredPosition = Vector2.zero;
        AddBevel(taskbar, new Color(0.65f, 0.20f, 0.85f, 1f), Color.white);

        GameObject startBtn = CreatePanel("StartButton", taskbar.transform, new Color(1f, 0.08f, 0.58f, 1f));
        startBtn.AddComponent<Button>();
        AddBevel(startBtn, new Color(0.45f, 0.02f, 0.28f, 1f), new Color(1f, 0.78f, 0.92f, 1f));
        RectTransform stRt = startBtn.GetComponent<RectTransform>();
        stRt.anchorMin = new Vector2(0, 0.5f);
        stRt.anchorMax = new Vector2(0, 0.5f);
        stRt.pivot = new Vector2(0, 0.5f);
        stRt.sizeDelta = new Vector2(170, 44);
        stRt.anchoredPosition = new Vector2(14, 0);
        CreateText("StartText", startBtn.transform, "★ StarOS", 23, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter, mainFont, Vector2.zero, Vector2.zero, true);

        GameObject activeTab = CreatePanel("ActiveWindowTab", taskbar.transform, Color.white);
        AddBevel(activeTab, new Color(1f, 0.15f, 0.60f, 1f), new Color(1f, 0.85f, 0.95f, 1f));
        RectTransform tabRt = activeTab.GetComponent<RectTransform>();
        tabRt.anchorMin = new Vector2(0, 0.5f);
        tabRt.anchorMax = new Vector2(0, 0.5f);
        tabRt.pivot = new Vector2(0, 0.5f);
        tabRt.sizeDelta = new Vector2(280, 44);
        tabRt.anchoredPosition = new Vector2(198, 0);
        CreateText("TabText", activeTab.transform, "♥ Buddy :: @Mia_xo", 20, new Color(0.85f, 0.05f, 0.48f, 1f), FontStyle.Normal, TextAnchor.MiddleCenter, mainFont, Vector2.zero, Vector2.zero, false);

        GameObject clockBox = CreatePanel("ClockBox", taskbar.transform, new Color(0.20f, 0.04f, 0.32f, 1f));
        AddBevel(clockBox, new Color(0.10f, 0.01f, 0.18f, 1f), new Color(1f, 0.60f, 0.88f, 1f));
        RectTransform clkRt = clockBox.GetComponent<RectTransform>();
        clkRt.anchorMin = new Vector2(1, 0.5f);
        clkRt.anchorMax = new Vector2(1, 0.5f);
        clkRt.pivot = new Vector2(1, 0.5f);
        clkRt.sizeDelta = new Vector2(235, 44);
        clkRt.anchoredPosition = new Vector2(-14, 0);
        CreateText("ClockText", clockBox.transform, "♥ 12/09 10:45 PM", 26, new Color(0.68f, 1f, 0.88f, 1f), FontStyle.Normal, TextAnchor.MiddleCenter, clockFont, Vector2.zero, Vector2.zero, true);

        GameObject bgmBtn = CreatePanel("BGMButton", taskbar.transform, new Color(0.28f, 0.06f, 0.44f, 1f));
        bgmBtn.AddComponent<Button>();
        AddBevel(bgmBtn, new Color(0.12f, 0.01f, 0.22f, 1f), new Color(1f, 0.55f, 0.85f, 1f));
        RectTransform bgmRt = bgmBtn.GetComponent<RectTransform>();
        bgmRt.anchorMin = new Vector2(1, 0.5f);
        bgmRt.anchorMax = new Vector2(1, 0.5f);
        bgmRt.pivot = new Vector2(1, 0.5f);
        bgmRt.sizeDelta = new Vector2(310, 44);
        bgmRt.anchoredPosition = new Vector2(-262, 0);
        CreateText("BGMText", bgmBtn.transform, "♫ BGM :: Starlet_Crush [▶]", 18, new Color(1f, 0.65f, 0.90f, 1f), FontStyle.Normal, TextAnchor.MiddleCenter, mainFont, Vector2.zero, Vector2.zero, true);
    }

    // 둥근 모서리 + 말풍선 꼬리가 달린 9-Slice 스프라이트 생성기
    static GameObject CreateSpeechBubble(string name, Transform parent, bool tailOnLeft, Color fillColor, Color borderColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        Image img = go.GetComponent<Image>();
        img.sprite = GenerateBubbleSprite(tailOnLeft, fillColor, borderColor);
        img.type = Image.Type.Sliced;
        return go;
    }

    static Sprite GenerateBubbleSprite(bool tailOnLeft, Color fill, Color border)
    {
        int w = 64, h = 64;
        int tailW = 12;
        int radius = 14;
        int stroke = 3;

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color clear = new Color(0, 0, 0, 0);
        int boxMinX = tailOnLeft ? tailW : 0;
        int boxMaxX = tailOnLeft ? w - 1 : w - 1 - tailW;
        int boxMinY = 0;
        int boxMaxY = h - 1;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool inOuter = IsInsideRoundedRect(x, y, boxMinX, boxMinY, boxMaxX, boxMaxY, radius)
                               || IsInsideTail(x, y, tailOnLeft, w, h, tailW, 0);

                bool inInner = IsInsideRoundedRect(x, y, boxMinX + stroke, boxMinY + stroke, boxMaxX - stroke, boxMaxY - stroke, Mathf.Max(2, radius - stroke))
                               || IsInsideTail(x, y, tailOnLeft, w, h, tailW, stroke);

                if (inInner) tex.SetPixel(x, y, fill);
                else if (inOuter) tex.SetPixel(x, y, border);
                else tex.SetPixel(x, y, clear);
            }
        }
        tex.Apply();

        Vector4 sliceBorder = new Vector4(tailOnLeft ? 28 : 18, 18, tailOnLeft ? 18 : 28, 32);
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, sliceBorder);
    }

    static bool IsInsideRoundedRect(int x, int y, int minX, int minY, int maxX, int maxY, int r)
    {
        if (x < minX || x > maxX || y < minY || y > maxY) return false;
        int cx = Mathf.Clamp(x, minX + r, maxX - r);
        int cy = Mathf.Clamp(y, minY + r, maxY - r);
        int dx = x - cx;
        int dy = y - cy;
        return (dx * dx + dy * dy) <= (r * r);
    }

    static bool IsInsideTail(int x, int y, bool tailOnLeft, int w, int h, int tailW, int inset)
    {
        // 상단 아바타 옆을 향하는 삼각형 말풍선 꼬리 (y: 위쪽 부근)
        int topY = h - 14 - inset;
        int botY = h - 30 + inset;
        if (y > topY || y < botY) return false;

        float t = (float)(topY - y) / Mathf.Max(1, (topY - botY));
        if (tailOnLeft)
        {
            int tipX = inset;
            int baseX = tailW + 4;
            int minX = Mathf.RoundToInt(Mathf.Lerp(tipX, baseX, t));
            return x >= minX && x <= baseX;
        }
        else
        {
            int tipX = w - 1 - inset;
            int baseX = w - 1 - tailW - 4;
            int maxX = Mathf.RoundToInt(Mathf.Lerp(tipX, baseX, t));
            return x <= maxX && x >= baseX;
        }
    }

    static void CreateAvatarIcon(string name, Transform parent, string fileName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, float size)
    {
        GameObject avatarGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        avatarGo.transform.SetParent(parent, false);
        RectTransform avRt = avatarGo.GetComponent<RectTransform>();
        avRt.anchorMin = anchorMin;
        avRt.anchorMax = anchorMax;
        avRt.pivot = pivot;
        avRt.sizeDelta = new Vector2(size, size);
        avRt.anchoredPosition = pos;

        Image avImg = avatarGo.GetComponent<Image>();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StarGlam/" + fileName + ".png");
        if (sprite != null)
        {
            avImg.sprite = sprite;
            avImg.preserveAspect = true;
        }
    }

    static void CreateWindowBtn(string name, Transform parent, string label, Vector2 pos, Color bg, Color txtCol, Font font)
    {
        GameObject btn = CreatePanel(name, parent, bg);
        btn.AddComponent<Button>();
        AddBevel(btn, new Color(0.45f, 0.02f, 0.28f, 1f), Color.white);
        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 0.5f);
        rt.anchorMax = new Vector2(1, 0.5f);
        rt.pivot = new Vector2(1, 0.5f);
        rt.sizeDelta = new Vector2(38, 38);
        rt.anchoredPosition = pos;
        CreateText("Txt", btn.transform, label, 22, txtCol, FontStyle.Normal, TextAnchor.MiddleCenter, font, Vector2.zero, Vector2.zero, false);
    }

    static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static void AddY2KWindowFrame(GameObject target)
    {
        Outline outer = target.AddComponent<Outline>();
        outer.effectColor = new Color(1f, 0.08f, 0.58f, 1f);
        outer.effectDistance = new Vector2(4, -4);

        Outline inner = target.AddComponent<Outline>();
        inner.effectColor = new Color(0.75f, 0.55f, 1f, 1f);
        inner.effectDistance = new Vector2(-3, 3);
    }

    static void AddBevel(GameObject target, Color darkShadow, Color lightHighlight)
    {
        Outline shadow = target.AddComponent<Outline>();
        shadow.effectColor = darkShadow;
        shadow.effectDistance = new Vector2(2.5f, -2.5f);

        Outline highlight = target.AddComponent<Outline>();
        highlight.effectColor = lightHighlight;
        highlight.effectDistance = new Vector2(-1.5f, 1.5f);
    }

    static void CreateText(string name, Transform parent, string content, int fontSize, Color color, FontStyle style, TextAnchor align, Font font, Vector2 offsetMin, Vector2 offsetMax, bool dropShadow)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        Text txt = go.GetComponent<Text>();
        txt.text = content;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.fontStyle = style;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        if (font != null) txt.font = font;

        if (dropShadow)
        {
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0.35f, 0.02f, 0.20f, 0.8f);
            sh.effectDistance = new Vector2(2, -2);
        }
    }
}
#endif