using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class BuildEndScreenUI
{
    static readonly Color colGold       = new Color(0.85f, 0.65f, 0.25f, 1f);
    static readonly Color colGoldBright = new Color(1f, 0.85f, 0.4f, 1f);
    static readonly Color colGoldDim    = new Color(0.55f, 0.40f, 0.15f, 0.6f);
    static readonly Color colCream      = new Color(0.93f, 0.89f, 0.82f, 1f);
    static readonly Color colCreamDim   = new Color(0.65f, 0.58f, 0.48f, 0.7f);
    static readonly Color colDark       = new Color(0.02f, 0.015f, 0.008f, 1f);
    static readonly Color colDefeatRed  = new Color(0.75f, 0.12f, 0.08f, 1f);

    [MenuItem("MindArena/Rebuild End Screens")]
    public static void Build()
    {
        BuildScreen("VictoryScreen", "VICTORY", true);
        BuildScreen("GameOverScreen", "DEFEATED", false);
        Debug.Log("[MindArena] End screens rebuilt — warm gold theme with stats.");
    }

    static void BuildScreen(string screenName, string title, bool isVictory)
    {
        var screen = FindInScene(screenName);
        if (screen == null) { Debug.LogError(screenName + " not found!"); return; }
        screen.SetActive(true);

        for (int i = screen.transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(screen.transform.GetChild(i).gameObject);

        var rt = screen.GetComponent<RectTransform>();
        rt.anchorMin = V2(0, 0); rt.anchorMax = V2(1, 1);
        rt.anchoredPosition = Vector2.zero; rt.sizeDelta = Vector2.zero;
        var sImg = screen.GetComponent<Image>();
        if (sImg) sImg.color = new Color(0, 0, 0, 0);
        screen.layer = LayerMask.NameToLayer("UI");

        // Add CanvasGroup for fade-in
        var cg = screen.GetComponent<CanvasGroup>();
        if (cg == null) cg = screen.AddComponent<CanvasGroup>();

        // ── Background: solid dark + animated shader ──
        Img(screen.transform, "BgSolid", V2(0, 0), V2(1, 1), colDark);
        var bgShader = new GameObject("BgShader", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        bgShader.transform.SetParent(screen.transform, false);
        bgShader.layer = LayerMask.NameToLayer("UI"); StretchFull(bgShader);
        bgShader.GetComponent<RawImage>().color = Color.white;
        AddRT(bgShader, "AnimatedMenuBG");

        // Defeat red tint overlay
        if (!isVictory)
        {
            var redTint = Img(screen.transform, "DefeatTint", V2(0, 0), V2(1, 1),
                new Color(0.3f, 0.02f, 0.01f, 0.25f));
            redTint.GetComponent<Image>().raycastTarget = false;
        }

        // Particles
        var pLayer = new GameObject("ParticleLayer", typeof(RectTransform));
        pLayer.transform.SetParent(screen.transform, false);
        pLayer.layer = LayerMask.NameToLayer("UI"); StretchFull(pLayer);
        AddRT(pLayer, "MenuParticles");

        // ═══ TITLE with glow ═══
        Color titleColor = isVictory ? colGoldBright : colDefeatRed;

        // Title shadow
        var titleShadow = TMP(screen.transform, "TitleShadow", V2(0.12f, 0.627f), V2(0.88f, 0.847f),
            title, 90, new Color(0, 0, 0, 0.5f), TextAlignmentOptions.Center, FontStyles.Bold);

        // Title main
        var titleGO = TMP(screen.transform, "Title", V2(0.1f, 0.63f), V2(0.9f, 0.85f),
            title, 90, titleColor, TextAlignmentOptions.Center, FontStyles.Bold);
        var titleTMP = titleGO.GetComponent<TextMeshProUGUI>();
        titleTMP.characterSpacing = 10;
        // Glow via TMP underlay
        titleTMP.fontMaterial.EnableKeyword("UNDERLAY_ON");
        titleTMP.fontMaterial.SetColor("_UnderlayColor", new Color(titleColor.r, titleColor.g, titleColor.b, 0.35f));
        titleTMP.fontMaterial.SetFloat("_UnderlayOffsetX", 0);
        titleTMP.fontMaterial.SetFloat("_UnderlayOffsetY", 0);
        titleTMP.fontMaterial.SetFloat("_UnderlaySoftness", 0.5f);
        titleTMP.fontMaterial.SetFloat("_UnderlayDilate", 0.25f);

        // Decorative line under title
        Img(screen.transform, "TitleUnderline", V2(0.3f, 0.62f), V2(0.7f, 0.625f), colGoldDim);

        // ═══ STATS ═══
        float statsY = 0.52f;
        float lineH = 0.06f;

        var questionsT = TMP(screen.transform, "QuestionsText", V2(0.2f, statsY), V2(0.8f, statsY + lineH),
            "Questions Answered:  0", 22, colCream, TextAlignmentOptions.Center, FontStyles.Normal);
        statsY -= lineH + 0.01f;

        var accuracyT = TMP(screen.transform, "AccuracyText", V2(0.2f, statsY), V2(0.8f, statsY + lineH),
            "Accuracy:  0%", 22, colCream, TextAlignmentOptions.Center, FontStyles.Normal);
        statsY -= lineH + 0.01f;

        var timeT = TMP(screen.transform, "TimeText", V2(0.2f, statsY), V2(0.8f, statsY + lineH),
            "Time:  0m 0s", 22, colCreamDim, TextAlignmentOptions.Center, FontStyles.Normal);

        // ═══ BUTTONS (game-style, gold accent bars) ═══
        var restartBtn = GameBtn(screen.transform, "RestartButton", 0.25f, 0.12f, 0.45f, 0.2f, "PLAY AGAIN", true);
        var menuBtn = GameBtn(screen.transform, "MainMenuButton", 0.55f, 0.12f, 0.75f, 0.2f, "MAIN MENU", false);

        // Version text
        TMP(screen.transform, "Version", V2(0.75f, 0.02f), V2(0.98f, 0.06f),
            "v0.9", 12, new Color(0.4f, 0.35f, 0.25f, 0.3f),
            TextAlignmentOptions.BottomRight, FontStyles.Normal);

        // ═══ WIRE EndScreenUI ═══
        var endUI = screen.GetComponent<EndScreenUI>();
        if (endUI == null) endUI = screen.AddComponent<EndScreenUI>();
        endUI.titleText = titleTMP;
        endUI.questionsText = questionsT.GetComponent<TextMeshProUGUI>();
        endUI.accuracyText = accuracyT.GetComponent<TextMeshProUGUI>();
        endUI.timeText = timeT.GetComponent<TextMeshProUGUI>();
        endUI.restartButton = restartBtn.GetComponent<Button>();
        endUI.mainMenuButton = menuBtn.GetComponent<Button>();
        endUI.canvasGroup = cg;
        endUI.titleRT = titleGO.GetComponent<RectTransform>();

        screen.SetActive(false);
        EditorUtility.SetDirty(screen);
        EditorUtility.SetDirty(endUI);
    }

    // ═══ GAME-STYLE BUTTON ═══
    static GameObject GameBtn(Transform parent, string name,
        float xMin, float yMin, float xMax, float yMax, string text, bool isPrimary)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false); go.layer = LayerMask.NameToLayer("UI");
        Anc(go, xMin, yMin, xMax, yMax);
        go.GetComponent<Image>().color = new Color(0.08f, 0.06f, 0.03f, 0.15f);

        var btn = go.GetComponent<Button>();
        var c = btn.colors;
        c.normalColor = Color.white; c.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
        c.pressedColor = new Color(0.9f, 0.9f, 0.9f); c.selectedColor = Color.white;
        btn.colors = c;

        var accent = new GameObject("AccentBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        accent.transform.SetParent(go.transform, false); accent.layer = LayerMask.NameToLayer("UI");
        var aRT = accent.GetComponent<RectTransform>();
        aRT.anchorMin = V2(0, 0); aRT.anchorMax = V2(0, 1);
        aRT.pivot = V2(0, 0.5f); aRT.anchoredPosition = Vector2.zero;
        aRT.sizeDelta = new Vector2(4, 0);
        accent.GetComponent<Image>().color = isPrimary ? colGold : colGoldDim;

        var flash = Img(go.transform, "Flash", V2(0, 0), V2(1, 1),
            new Color(colGold.r, colGold.g, colGold.b, 0f));
        flash.GetComponent<Image>().raycastTarget = false;

        var labelGO = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(go.transform, false); labelGO.layer = LayerMask.NameToLayer("UI");
        var lRT = labelGO.GetComponent<RectTransform>();
        lRT.anchorMin = V2(0, 0); lRT.anchorMax = V2(1, 1);
        lRT.anchoredPosition = new Vector2(16, 0); lRT.sizeDelta = new Vector2(-20, 0);
        var tmp = labelGO.GetComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = isPrimary ? 22 : 18;
        tmp.color = isPrimary ? colGoldBright : new Color(0.75f, 0.65f, 0.45f, 0.85f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.fontStyle = isPrimary ? FontStyles.Bold : FontStyles.Normal;
        tmp.characterSpacing = 4;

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

    // ═══ HELPERS ═══
    static Vector2 V2(float x, float y) => new Vector2(x, y);

    static void AddRT(GameObject go, string tn)
    {
        var t = System.Type.GetType(tn + ", Assembly-CSharp");
        if (t != null) go.AddComponent(t);
    }

    static GameObject Img(Transform p, string n, Vector2 mn, Vector2 mx, Color c)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(p, false); go.layer = LayerMask.NameToLayer("UI");
        Anc(go, mn.x, mn.y, mx.x, mx.y); go.GetComponent<Image>().color = c; return go;
    }

    static GameObject TMP(Transform p, string n, Vector2 mn, Vector2 mx,
        string text, int fs, Color c, TextAlignmentOptions a, FontStyles st)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(p, false); go.layer = LayerMask.NameToLayer("UI");
        Anc(go, mn.x, mn.y, mx.x, mx.y);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = fs; tmp.color = c; tmp.alignment = a; tmp.fontStyle = st; return go;
    }

    static void Anc(GameObject go, float x0, float y0, float x1, float y1)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = V2(x0, y0); r.anchorMax = V2(x1, y1);
        r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero;
    }

    static void StretchFull(GameObject go)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = V2(0, 0); r.anchorMax = V2(1, 1);
        r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero;
    }

    static GameObject FindInScene(string n)
    {
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.name == n && go.scene.IsValid()) return go;
        return null;
    }
}
