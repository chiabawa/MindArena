using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class BuildMainMenuUI
{
    // ── Warm Gold Theme ──
    static readonly Color colGold       = new Color(0.85f, 0.65f, 0.25f, 1f);
    static readonly Color colGoldDim    = new Color(0.55f, 0.40f, 0.15f, 1f);
    static readonly Color colGoldBright = new Color(1f, 0.85f, 0.4f, 1f);
    static readonly Color colText       = new Color(0.95f, 0.92f, 0.85f, 1f);
    static readonly Color colTextDim    = new Color(0.6f, 0.55f, 0.45f, 0.7f);
    static readonly Color colBtnBg      = new Color(0.08f, 0.06f, 0.03f, 0.15f);
    static readonly Color colDark       = new Color(0.02f, 0.015f, 0.008f, 1f);
    static readonly Color colSurface    = new Color(0.06f, 0.05f, 0.03f, 0.92f);
    static readonly Color colSurfaceHi  = new Color(0.12f, 0.10f, 0.06f, 0.9f);
    static readonly Color colControlBg  = new Color(0.06f, 0.05f, 0.03f, 0.8f);

    [MenuItem("MindArena/Rebuild Main Menu UI")]
    public static void Build()
    {
        GameObject mainMenu = FindInScene("MainMenuScreen");
        if (mainMenu == null) { Debug.LogError("MainMenuScreen not found!"); return; }

        for (int i = mainMenu.transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(mainMenu.transform.GetChild(i).gameObject);

        var mmRT = mainMenu.GetComponent<RectTransform>();
        mmRT.anchorMin = Vector2.zero; mmRT.anchorMax = Vector2.one;
        mmRT.anchoredPosition = Vector2.zero; mmRT.sizeDelta = Vector2.zero;
        var mmImg = mainMenu.GetComponent<Image>();
        if (mmImg) mmImg.color = new Color(0, 0, 0, 0);
        mainMenu.layer = LayerMask.NameToLayer("UI");

        // Remove MenuCameraOrbit if present
        var cam = Camera.main;
        if (cam != null)
        {
            var orbitType = System.Type.GetType("MenuCameraOrbit, Assembly-CSharp");
            if (orbitType != null)
            {
                var existing = cam.GetComponent(orbitType);
                if (existing != null) Undo.DestroyObjectImmediate(existing);
            }
        }

        // ════════════════════════════════════════════
        //  MAIN PANEL
        // ════════════════════════════════════════════
        var mainPanel = CreatePanel(mainMenu.transform, "MainPanel");

        // -- Solid dark background (prevents arena bleed) --
        var bgBlack = Img(mainPanel.transform, "BgSolid", V2(0,0), V2(1,1), colDark);

        // -- Animated warm gold shader --
        var bgGO = new GameObject("BgShader", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        bgGO.transform.SetParent(mainPanel.transform, false);
        bgGO.layer = LayerMask.NameToLayer("UI");
        StretchFull(bgGO);
        bgGO.GetComponent<RawImage>().color = Color.white;
        AddRT(bgGO, "AnimatedMenuBG");

        // Vignette is handled by the shader's built-in radial darkening.
        // No UI rectangles needed — they create visible rectangular edges.

        // -- PARTICLES (100 golden dust motes, denser on right side) --
        var particleLayer = CreatePanel(mainPanel.transform, "ParticleLayer");
        AddRT(particleLayer, "MenuParticles");

        // ════════════════════════════════════════════
        //  TITLE — MIND ARENA (no background rectangle)
        // ════════════════════════════════════════════

        // Title shadow (offset)
        var titleShadow = TMP(mainPanel.transform, "TitleShadow", V2(0.052f, 0.747f), V2(0.62f, 0.937f),
            "MIND\nARENA", 110, new Color(0, 0, 0, 0.6f), TextAlignmentOptions.BottomLeft, FontStyles.Bold);
        var tsShadow = titleShadow.GetComponent<TextMeshProUGUI>();
        tsShadow.characterSpacing = 14; tsShadow.lineSpacing = -15;

        // Title main text — warm gold
        var title = TMP(mainPanel.transform, "Title", V2(0.05f, 0.75f), V2(0.62f, 0.94f),
            "MIND\nARENA", 110, colGoldBright, TextAlignmentOptions.BottomLeft, FontStyles.Bold);
        var titleTMP = title.GetComponent<TextMeshProUGUI>();
        titleTMP.characterSpacing = 14;
        titleTMP.lineSpacing = -15;
        // Enable glow on the title via material properties at runtime
        titleTMP.fontMaterial.EnableKeyword("UNDERLAY_ON");
        titleTMP.fontMaterial.SetColor("_UnderlayColor", new Color(0.7f, 0.5f, 0.15f, 0.4f));
        titleTMP.fontMaterial.SetFloat("_UnderlayOffsetX", 0);
        titleTMP.fontMaterial.SetFloat("_UnderlayOffsetY", 0);
        titleTMP.fontMaterial.SetFloat("_UnderlaySoftness", 0.6f);
        titleTMP.fontMaterial.SetFloat("_UnderlayDilate", 0.3f);

        // Tagline
        var tagline = TMP(mainPanel.transform, "Tagline", V2(0.05f, 0.68f), V2(0.5f, 0.74f),
            "KNOWLEDGE  IS  POWER", 18, colTextDim, TextAlignmentOptions.BottomLeft, FontStyles.Normal);
        tagline.GetComponent<TextMeshProUGUI>().characterSpacing = 10;

        // Thin gold underline
        Img(mainPanel.transform, "TagUnderline", V2(0.05f, 0.675f), V2(0.30f, 0.678f), colGoldDim);

        // ════════════════════════════════════════════
        //  BUTTONS — lower-left, gold accent bars
        // ════════════════════════════════════════════
        float bL = 0.05f, bR = 0.28f, bH = 0.055f, bG = 0.015f, bY = 0.38f;

        var startBtn = GameBtn(mainPanel.transform, "StartButton", bL, bY, bR, bY+bH, "START GAME", true);
        float y2 = bY - bH - bG;
        var settingsBtn = GameBtn(mainPanel.transform, "SettingsButton", bL, y2, bR, y2+bH, "SETTINGS", false);

        var quitBtn = GameBtn(mainPanel.transform, "QuitButton", 0.05f, 0.04f, 0.17f, 0.08f, "QUIT", false);

        TMP(mainPanel.transform, "Version", V2(0.75f, 0.02f), V2(0.98f, 0.06f),
            "v0.9 \u2014 Milestone 1", 13, new Color(0.4f, 0.35f, 0.25f, 0.35f),
            TextAlignmentOptions.BottomRight, FontStyles.Normal);

        // ════════════════════════════════════════════
        //  SETTINGS PANEL — matches main menu style
        // ════════════════════════════════════════════
        var settingsPanel = CreatePanel(mainMenu.transform, "SettingsPanel");

        // Same animated background as main menu
        var sBgBlack = Img(settingsPanel.transform, "BgSolid", V2(0,0), V2(1,1), colDark);
        var sBgShader = new GameObject("BgShader", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        sBgShader.transform.SetParent(settingsPanel.transform, false);
        sBgShader.layer = LayerMask.NameToLayer("UI"); StretchFull(sBgShader);
        sBgShader.GetComponent<RawImage>().color = Color.white;
        AddRT(sBgShader, "AnimatedMenuBG");

        // Darkening overlay so controls are readable
        Img(settingsPanel.transform, "DarkOverlay", V2(0,0), V2(1,1), new Color(0, 0, 0, 0.5f));

        // Particles visible through settings
        var sParticles = CreatePanel(settingsPanel.transform, "ParticleLayer");
        AddRT(sParticles, "MenuParticles");

        // Vignette handled by shader — no rectangular strips.

        // SETTINGS title
        TMP(settingsPanel.transform, "SettingsTitle", V2(0.05f, 0.85f), V2(0.5f, 0.95f),
            "SETTINGS", 60, colGoldBright, TextAlignmentOptions.BottomLeft, FontStyles.Bold);

        // Thin divider
        Img(settingsPanel.transform, "Divider", V2(0.05f, 0.845f), V2(0.4f, 0.848f), colGoldDim);

        // ── VOLUME ROW ──
        TMP(settingsPanel.transform, "VolLabel", V2(0.05f, 0.7f), V2(0.2f, 0.76f),
            "VOLUME", 22, colTextDim, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        var volSlider = CreateGoldSlider(settingsPanel.transform, "VolumeSlider", 0.22f, 0.715f, 0.58f, 0.745f);
        var volValue = TMP(settingsPanel.transform, "VolumeValue", V2(0.6f, 0.7f), V2(0.68f, 0.76f),
            "100%", 20, colText, TextAlignmentOptions.Center, FontStyles.Normal);

        // ── RESOLUTION ROW ──
        TMP(settingsPanel.transform, "ResLabel", V2(0.05f, 0.58f), V2(0.2f, 0.64f),
            "RESOLUTION", 22, colTextDim, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        var resDropdown = CreateGoldDropdown(settingsPanel.transform, "ResolutionDropdown", 0.22f, 0.59f, 0.68f, 0.635f);

        // ── QUALITY ROW ──
        TMP(settingsPanel.transform, "QualLabel", V2(0.05f, 0.46f), V2(0.2f, 0.52f),
            "QUALITY", 22, colTextDim, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        var qualDropdown = CreateGoldDropdown(settingsPanel.transform, "QualityDropdown", 0.22f, 0.47f, 0.68f, 0.515f);

        // ── FULLSCREEN ROW ──
        TMP(settingsPanel.transform, "FSLabel", V2(0.05f, 0.34f), V2(0.2f, 0.4f),
            "FULLSCREEN", 22, colTextDim, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        var fsToggle = CreateGoldToggle(settingsPanel.transform, "FullscreenToggle", 0.22f, 0.35f, 0.3f, 0.39f);

        // ── APPLY & BACK buttons (game-style) ──
        var applyBtn = GameBtn(settingsPanel.transform, "ApplyButton", 0.05f, 0.1f, 0.22f, 0.16f, "APPLY", true);
        var backBtn = GameBtn(settingsPanel.transform, "BackButton", 0.25f, 0.1f, 0.40f, 0.16f, "BACK", false);

        // Wire SettingsUI
        var settingsUI = settingsPanel.GetComponent<SettingsUI>();
        if (settingsUI == null) settingsUI = settingsPanel.AddComponent<SettingsUI>();
        settingsUI.volumeSlider = volSlider.GetComponent<Slider>();
        settingsUI.volumeValueText = volValue.GetComponent<TextMeshProUGUI>();
        settingsUI.resolutionDropdown = resDropdown.GetComponent<TMP_Dropdown>();
        settingsUI.qualityDropdown = qualDropdown.GetComponent<TMP_Dropdown>();
        settingsUI.fullscreenToggle = fsToggle.GetComponent<Toggle>();
        settingsUI.applyButton = applyBtn.GetComponent<Button>();
        settingsUI.backButton = backBtn.GetComponent<Button>();

        // Wire MainMenuUI
        var menuUI = mainMenu.GetComponent<MainMenuUI>();
        if (menuUI != null)
        {
            menuUI.mainPanel = mainPanel;
            menuUI.settingsPanel = settingsPanel;
            menuUI.startButton = startBtn.GetComponent<Button>();
            menuUI.settingsButton = settingsBtn.GetComponent<Button>();
            menuUI.quitButton = quitBtn.GetComponent<Button>();
        }

        settingsPanel.SetActive(false);

        EditorUtility.SetDirty(mainMenu);
        if (menuUI != null) EditorUtility.SetDirty(menuUI);
        EditorUtility.SetDirty(settingsUI);

        Debug.Log("[MindArena] Main Menu + Settings rebuilt — warm gold atmospheric theme v3.");
    }

    // ════════════════════════════════════════════
    //  GAME-STYLE BUTTON (gold accent bar)
    // ════════════════════════════════════════════
    static GameObject GameBtn(Transform parent, string name,
        float xMin, float yMin, float xMax, float yMax, string text, bool isPrimary)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Anc(go, xMin, yMin, xMax, yMax);
        go.GetComponent<Image>().color = colBtnBg;

        var btn = go.GetComponent<Button>();
        var c = btn.colors;
        c.normalColor = Color.white; c.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
        c.pressedColor = new Color(0.9f, 0.9f, 0.9f); c.selectedColor = Color.white;
        btn.colors = c;

        // Gold accent bar
        var accent = UIObj(go.transform, "AccentBar", typeof(CanvasRenderer), typeof(Image));
        var aRT = accent.GetComponent<RectTransform>();
        aRT.anchorMin = V2(0,0); aRT.anchorMax = V2(0,1); aRT.pivot = V2(0, 0.5f);
        aRT.anchoredPosition = Vector2.zero; aRT.sizeDelta = new Vector2(4, 0);
        accent.GetComponent<Image>().color = isPrimary ? colGold : colGoldDim;

        // Flash overlay
        var flash = Img(go.transform, "Flash", V2(0,0), V2(1,1), new Color(colGold.r, colGold.g, colGold.b, 0f));

        // Label
        var labelGO = UIObj(go.transform, "Label", typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var lRT = labelGO.GetComponent<RectTransform>();
        lRT.anchorMin = V2(0,0); lRT.anchorMax = V2(1,1);
        lRT.anchoredPosition = new Vector2(16, 0); lRT.sizeDelta = new Vector2(-20, 0);
        var tmp = labelGO.GetComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = isPrimary ? 22 : 18;
        tmp.color = isPrimary ? colGoldBright : new Color(0.75f, 0.65f, 0.45f, 0.85f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.fontStyle = isPrimary ? FontStyles.Bold : FontStyles.Normal;
        tmp.characterSpacing = 4;

        // Wire MenuButton
        var mbType = System.Type.GetType("MenuButton, Assembly-CSharp");
        if (mbType != null)
        {
            var mb = go.AddComponent(mbType);
            var so = new SerializedObject(mb);
            so.FindProperty("accentBar").objectReferenceValue = accent.GetComponent<Image>();
            so.FindProperty("background").objectReferenceValue = go.GetComponent<Image>();
            so.FindProperty("label").objectReferenceValue = tmp;
            so.FindProperty("flashOverlay").objectReferenceValue = flash.GetComponent<Image>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        return go;
    }

    // ════════════════════════════════════════════
    //  GOLD-THEMED SLIDER
    // ════════════════════════════════════════════
    static GameObject CreateGoldSlider(Transform parent, string name, float xMin, float yMin, float xMax, float yMax)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false); go.layer = LayerMask.NameToLayer("UI");
        Anc(go, xMin, yMin, xMax, yMax);

        // Track background
        var bg = Img(go.transform, "Background", V2(0,0.3f), V2(1,0.7f), new Color(0.1f, 0.08f, 0.04f, 0.8f));

        // Fill area
        var fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false); fillArea.layer = LayerMask.NameToLayer("UI");
        var faRT = fillArea.GetComponent<RectTransform>();
        faRT.anchorMin = V2(0, 0.3f); faRT.anchorMax = V2(1, 0.7f);
        faRT.anchoredPosition = Vector2.zero; faRT.sizeDelta = new Vector2(-10, 0);

        var fill = Img(fillArea.transform, "Fill", V2(0,0), V2(1,1), colGold);

        // Handle
        var hArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        hArea.transform.SetParent(go.transform, false); hArea.layer = LayerMask.NameToLayer("UI");
        var haRT = hArea.GetComponent<RectTransform>();
        haRT.anchorMin = V2(0,0); haRT.anchorMax = V2(1,1);
        haRT.anchoredPosition = Vector2.zero; haRT.sizeDelta = new Vector2(-10, 0);

        var handle = UIObj(hArea.transform, "Handle", typeof(CanvasRenderer), typeof(Image));
        var hRT = handle.GetComponent<RectTransform>();
        hRT.sizeDelta = new Vector2(14, 0);
        handle.GetComponent<Image>().color = colGoldBright;

        var slider = go.GetComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.value = 1f;
        return go;
    }

    // ════════════════════════════════════════════
    //  GOLD-THEMED DROPDOWN
    // ════════════════════════════════════════════
    static GameObject CreateGoldDropdown(Transform parent, string name, float xMin, float yMin, float xMax, float yMax)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(Image), typeof(TMP_Dropdown));
        Anc(go, xMin, yMin, xMax, yMax);
        go.GetComponent<Image>().color = colControlBg;

        // Left accent bar
        var accentBar = UIObj(go.transform, "Accent", typeof(CanvasRenderer), typeof(Image));
        var abRT = accentBar.GetComponent<RectTransform>();
        abRT.anchorMin = V2(0,0); abRT.anchorMax = V2(0,1); abRT.pivot = V2(0,0.5f);
        abRT.anchoredPosition = Vector2.zero; abRT.sizeDelta = new Vector2(3, 0);
        accentBar.GetComponent<Image>().color = colGoldDim;

        var label = UIObj(go.transform, "Label", typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var lRT = label.GetComponent<RectTransform>();
        lRT.anchorMin = V2(0,0); lRT.anchorMax = V2(1,1);
        lRT.anchoredPosition = new Vector2(10, 0); lRT.sizeDelta = new Vector2(-40, 0);
        var lTMP = label.GetComponent<TextMeshProUGUI>();
        lTMP.text = "Select..."; lTMP.fontSize = 18; lTMP.alignment = TextAlignmentOptions.MidlineLeft; lTMP.color = colText;

        // Arrow (downward chevron using TMP text)
        var arrow = TMP(go.transform, "Arrow", V2(0.88f, 0.1f), V2(0.98f, 0.9f),
            "\u25BC", 14, colGold, TextAlignmentOptions.Center, FontStyles.Normal);

        // Template
        var template = UIObj(go.transform, "Template", typeof(CanvasRenderer), typeof(Image), typeof(ScrollRect));
        var tRT = template.GetComponent<RectTransform>();
        tRT.anchorMin = V2(0,0); tRT.anchorMax = V2(1,0); tRT.pivot = new Vector2(0.5f, 1f);
        tRT.anchoredPosition = Vector2.zero; tRT.sizeDelta = new Vector2(0, 150);
        template.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.02f, 0.95f);

        var viewport = UIObj(template.transform, "Viewport", typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        StretchFull(viewport); viewport.GetComponent<Image>().color = new Color(1,1,1,0.003f);
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        var content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false); content.layer = LayerMask.NameToLayer("UI");
        var cRT = content.GetComponent<RectTransform>();
        cRT.anchorMin = V2(0,1); cRT.anchorMax = V2(1,1); cRT.pivot = new Vector2(0.5f, 1); cRT.sizeDelta = new Vector2(0, 28);

        var item = UIObj(content.transform, "Item", typeof(CanvasRenderer), typeof(Image), typeof(Toggle));
        var iRT = item.GetComponent<RectTransform>();
        iRT.anchorMin = V2(0,0.5f); iRT.anchorMax = V2(1,0.5f); iRT.sizeDelta = new Vector2(0, 28);
        item.GetComponent<Image>().color = colControlBg;

        var itemBg = Img(item.transform, "Item Background", V2(0,0), V2(1,1), colSurfaceHi);
        var itemCheck = UIObj(item.transform, "Item Checkmark", typeof(CanvasRenderer), typeof(Image));
        var icRT = itemCheck.GetComponent<RectTransform>();
        icRT.anchorMin = V2(0, 0.1f); icRT.anchorMax = V2(0, 0.9f);
        icRT.anchoredPosition = new Vector2(14, 0); icRT.sizeDelta = new Vector2(16, 0);
        itemCheck.GetComponent<Image>().color = colGold;

        var itemLabel = UIObj(item.transform, "Item Label", typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var ilRT = itemLabel.GetComponent<RectTransform>();
        ilRT.anchorMin = V2(0,0); ilRT.anchorMax = V2(1,1);
        ilRT.anchoredPosition = new Vector2(12, 0); ilRT.sizeDelta = new Vector2(-24, 0);
        var iTMP = itemLabel.GetComponent<TextMeshProUGUI>();
        iTMP.text = "Option"; iTMP.fontSize = 16; iTMP.alignment = TextAlignmentOptions.MidlineLeft; iTMP.color = colText;

        item.GetComponent<Toggle>().targetGraphic = itemBg.GetComponent<Image>();
        item.GetComponent<Toggle>().graphic = itemCheck.GetComponent<Image>();
        template.GetComponent<ScrollRect>().content = cRT;
        template.GetComponent<ScrollRect>().viewport = viewport.GetComponent<RectTransform>();
        template.GetComponent<ScrollRect>().horizontal = false;

        var dd = go.GetComponent<TMP_Dropdown>();
        dd.template = tRT; dd.captionText = lTMP; dd.itemText = iTMP;
        dd.targetGraphic = go.GetComponent<Image>();
        template.SetActive(false);
        return go;
    }

    // ════════════════════════════════════════════
    //  GOLD-THEMED PILL TOGGLE (capsule + circle)
    // ════════════════════════════════════════════
    static GameObject CreateGoldToggle(Transform parent, string name, float xMin, float yMin, float xMax, float yMax)
    {
        // Container — make it wide: width ~2.5x height for pill shape
        var go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
        go.transform.SetParent(parent, false); go.layer = LayerMask.NameToLayer("UI");
        // Override anchors: make it explicitly wider (pill proportions)
        var goRT = go.GetComponent<RectTransform>();
        goRT.anchorMin = V2(xMin, yMin); goRT.anchorMax = V2(xMin + (xMax - xMin) * 2f, yMax);
        goRT.anchoredPosition = Vector2.zero; goRT.sizeDelta = Vector2.zero;

        // Track (the pill body) — use built-in "Knob" sprite for rounded look
        var trackGO = UIObj(go.transform, "Track", typeof(CanvasRenderer), typeof(Image));
        StretchFull(trackGO);
        var trackImg = trackGO.GetComponent<Image>();
        // Use "Knob" sprite for rounded capsule — it's a circle that stretches into a pill
        var knobSprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        if (knobSprite != null)
        {
            trackImg.sprite = knobSprite;
            trackImg.type = Image.Type.Sliced;
        }
        trackImg.color = colGold;

        // Handle (circular knob that slides) — child of track so it stays inside
        var handleGO = UIObj(trackGO.transform, "Handle", typeof(CanvasRenderer), typeof(Image));
        var hRT = handleGO.GetComponent<RectTransform>();
        hRT.anchorMin = V2(0.5f, 0.5f); hRT.anchorMax = V2(0.5f, 0.5f);
        // Square dimensions to make it circular, sized to fit inside track
        hRT.sizeDelta = new Vector2(24, 24);
        hRT.anchoredPosition = Vector2.zero;
        var handleImg = handleGO.GetComponent<Image>();
        if (knobSprite != null) handleImg.sprite = knobSprite;
        handleImg.color = colGoldBright;

        // Wire Toggle component (SettingsUI needs this field)
        var toggle = go.GetComponent<Toggle>();
        toggle.targetGraphic = trackImg;
        toggle.graphic = trackImg;
        toggle.isOn = true;

        // Add PillToggle runtime component
        var ptType = System.Type.GetType("PillToggle, Assembly-CSharp");
        if (ptType != null)
        {
            var pt = go.AddComponent(ptType);
            var so = new SerializedObject(pt);
            so.FindProperty("background").objectReferenceValue = trackImg;
            so.FindProperty("handle").objectReferenceValue = hRT;
            so.FindProperty("isOn").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        return go;
    }

    // ════════════════════════════════════════════
    //  SHORT HELPERS
    // ════════════════════════════════════════════
    static Vector2 V2(float x, float y) => new Vector2(x, y);

    static void AddRT(GameObject go, string typeName, string[] fp = null, float[] fv = null)
    {
        var t = System.Type.GetType(typeName + ", Assembly-CSharp");
        if (t == null) return;
        var c = go.AddComponent(t);
        if (fp != null && fv != null && c != null)
        {
            var so = new SerializedObject(c);
            for (int i = 0; i < fp.Length && i < fv.Length; i++)
            { var p = so.FindProperty(fp[i]); if (p != null) p.floatValue = fv[i]; }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static GameObject Img(Transform parent, string name, Vector2 ancMin, Vector2 ancMax, Color color)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(Image));
        Anc(go, ancMin.x, ancMin.y, ancMax.x, ancMax.y);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static GameObject TMP(Transform parent, string name, Vector2 ancMin, Vector2 ancMax,
        string text, int fontSize, Color color, TextAlignmentOptions align, FontStyles style)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        Anc(go, ancMin.x, ancMin.y, ancMax.x, ancMax.y);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = fontSize; t.color = color; t.alignment = align; t.fontStyle = style;
        return go;
    }

    static GameObject FindInScene(string n)
    { foreach (var t in Resources.FindObjectsOfTypeAll<Transform>()) if (t.name == n && t.gameObject.scene.isLoaded) return t.gameObject; return null; }

    static GameObject CreatePanel(Transform parent, string name)
    { var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); go.layer = LayerMask.NameToLayer("UI"); StretchFull(go); return go; }

    static GameObject UIObj(Transform parent, string name, params System.Type[] comps)
    { var ts = new System.Type[comps.Length+1]; ts[0] = typeof(RectTransform); comps.CopyTo(ts, 1);
      var go = new GameObject(name, ts); go.transform.SetParent(parent, false); go.layer = LayerMask.NameToLayer("UI"); return go; }

    static void StretchFull(GameObject go)
    { var r = go.GetComponent<RectTransform>(); r.anchorMin = V2(0,0); r.anchorMax = V2(1,1); r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero; }

    static void Anc(GameObject go, float x0, float y0, float x1, float y1)
    { var r = go.GetComponent<RectTransform>(); r.anchorMin = V2(x0,y0); r.anchorMax = V2(x1,y1); r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero; }
}
