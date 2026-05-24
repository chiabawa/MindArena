using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class BuildMajorSelectUI
{
    // Warm gold theme (matches main menu)
    static readonly Color colGold       = new Color(0.85f, 0.65f, 0.25f, 1f);
    static readonly Color colGoldDim    = new Color(0.55f, 0.40f, 0.15f, 1f);
    static readonly Color colGoldBright = new Color(1f, 0.85f, 0.4f, 1f);
    static readonly Color colText       = new Color(0.95f, 0.92f, 0.85f, 1f);
    static readonly Color colTextDim    = new Color(0.6f, 0.55f, 0.45f, 0.7f);
    static readonly Color colDark       = new Color(0.02f, 0.015f, 0.008f, 1f);
    static readonly Color colLocked     = new Color(0.08f, 0.07f, 0.05f, 0.7f);
    static readonly Color colLockedTxt  = new Color(0.35f, 0.32f, 0.25f, 0.7f);
    static readonly Color colUnlocked   = new Color(0.08f, 0.06f, 0.03f, 0.3f);
    static readonly Color colAvailable  = new Color(0.25f, 0.55f, 0.2f, 1f);

    [MenuItem("MindArena/Rebuild Major Select UI")]
    public static void Build()
    {
        GameObject screen = FindInScene("SelectMajorScreen");
        if (screen == null) { Debug.LogError("SelectMajorScreen not found!"); return; }
        screen.SetActive(true);

        for (int i = screen.transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(screen.transform.GetChild(i).gameObject);

        var sRT = screen.GetComponent<RectTransform>();
        sRT.anchorMin = Vector2.zero; sRT.anchorMax = Vector2.one;
        sRT.anchoredPosition = Vector2.zero; sRT.sizeDelta = Vector2.zero;
        var sImg = screen.GetComponent<Image>();
        if (sImg) sImg.color = new Color(0, 0, 0, 0);
        screen.layer = LayerMask.NameToLayer("UI");

        // ── Background: solid dark + animated shader (same as main menu) ──
        Img(screen.transform, "BgSolid", V2(0,0), V2(1,1), colDark);
        var bgShader = new GameObject("BgShader", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        bgShader.transform.SetParent(screen.transform, false);
        bgShader.layer = LayerMask.NameToLayer("UI"); StretchFull(bgShader);
        bgShader.GetComponent<RawImage>().color = Color.white;
        AddRT(bgShader, "AnimatedMenuBG");

        // Particles
        var pLayer = new GameObject("ParticleLayer", typeof(RectTransform));
        pLayer.transform.SetParent(screen.transform, false);
        pLayer.layer = LayerMask.NameToLayer("UI"); StretchFull(pLayer);
        AddRT(pLayer, "MenuParticles");

        // ══════════════════════════════════════
        //  TITLE — upper-left, floating (no panel)
        // ══════════════════════════════════════
        TMP(screen.transform, "TitleShadow", V2(0.052f, 0.842f), V2(0.62f, 0.952f),
            "CHOOSE YOUR\nMAJOR", 52, new Color(0,0,0,0.5f), TextAlignmentOptions.BottomLeft, FontStyles.Bold);
        var title = TMP(screen.transform, "Title", V2(0.05f, 0.845f), V2(0.62f, 0.955f),
            "CHOOSE YOUR\nMAJOR", 52, colGoldBright, TextAlignmentOptions.BottomLeft, FontStyles.Bold);
        title.GetComponent<TextMeshProUGUI>().characterSpacing = 6;
        title.GetComponent<TextMeshProUGUI>().lineSpacing = -10;

        TMP(screen.transform, "Subtitle", V2(0.05f, 0.79f), V2(0.5f, 0.84f),
            "Select a field of study to enter the arena", 16, colTextDim,
            TextAlignmentOptions.BottomLeft, FontStyles.Italic);

        Img(screen.transform, "SubUnderline", V2(0.05f, 0.785f), V2(0.35f, 0.788f), colGoldDim);

        // ══════════════════════════════════════
        //  MAJOR CARDS — left-aligned, stacked
        // ══════════════════════════════════════
        float cardL = 0.05f, cardR = 0.45f;
        float cardH = 0.1f, cardGap = 0.018f;
        float startY = 0.7f;

        // Computer Science — UNLOCKED (with pulse glow)
        var csBtn = MajorCard(screen.transform, "MajorButton_CS", cardL, startY - cardH, cardR, startY,
            "COMPUTER SCIENCE", "Available", false);
        startY -= cardH + cardGap;

        // Business — LOCKED
        var bizBtn = MajorCard(screen.transform, "MajorButton_Business", cardL, startY - cardH, cardR, startY,
            "BUSINESS", "Coming Soon", true);
        startY -= cardH + cardGap;

        // Medicine — LOCKED
        var medBtn = MajorCard(screen.transform, "MajorButton_Medicine", cardL, startY - cardH, cardR, startY,
            "MEDICINE", "Coming Soon", true);
        startY -= cardH + cardGap;

        // Law — LOCKED
        var lawBtn = MajorCard(screen.transform, "MajorButton_Law", cardL, startY - cardH, cardR, startY,
            "LAW", "Coming Soon", true);

        // ── Back button (game-style, lower-left) ──
        var backBtn = GameBtn(screen.transform, "BackButton", 0.05f, 0.04f, 0.18f, 0.09f, "BACK");

        // ══════════════════════════════════════
        //  WIRE REFERENCES
        // ══════════════════════════════════════
        var selectUI = screen.GetComponent<MajorSelectUI>();
        if (selectUI != null)
        {
            selectUI.csButton = csBtn.GetComponent<Button>();
            selectUI.businessButton = bizBtn.GetComponent<Button>();
            selectUI.medicineButton = medBtn.GetComponent<Button>();
            selectUI.lawButton = lawBtn.GetComponent<Button>();
            selectUI.businessLock = bizBtn.transform.Find("LockOverlay")?.gameObject;
            selectUI.medicineLock = medBtn.transform.Find("LockOverlay")?.gameObject;
            selectUI.lawLock = lawBtn.transform.Find("LockOverlay")?.gameObject;
            selectUI.backButton = backBtn.GetComponent<Button>();
            EditorUtility.SetDirty(selectUI);
        }

        screen.SetActive(false);
        EditorUtility.SetDirty(screen);
        Debug.Log("[MindArena] Major Select UI rebuilt — warm gold atmospheric theme.");
    }

    // ══════════════════════════════════════
    //  MAJOR CARD BUILDER
    // ══════════════════════════════════════
    static GameObject MajorCard(Transform parent, string name,
        float xMin, float yMin, float xMax, float yMax,
        string majorName, string status, bool locked)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Anc(go, xMin, yMin, xMax, yMax);
        go.GetComponent<Image>().color = locked ? colLocked : colUnlocked;

        var btn = go.GetComponent<Button>();
        if (!locked)
        {
            var c = btn.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1.3f, 1.3f, 1.3f);
            c.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            btn.colors = c;
        }

        // Gold accent bar on left (bright for unlocked, dim for locked)
        var accent = UIObj(go.transform, "AccentBar", typeof(CanvasRenderer), typeof(Image));
        var aRT = accent.GetComponent<RectTransform>();
        aRT.anchorMin = V2(0,0); aRT.anchorMax = V2(0,1);
        aRT.pivot = V2(0, 0.5f); aRT.anchoredPosition = Vector2.zero;
        aRT.sizeDelta = new Vector2(locked ? 3 : 5, 0);
        accent.GetComponent<Image>().color = locked ? colGoldDim : colGold;

        // Major name
        TMP(go.transform, "MajorName", V2(0.06f, 0.15f), V2(0.6f, 0.85f),
            majorName, 24, locked ? colLockedTxt : colText,
            TextAlignmentOptions.MidlineLeft, locked ? FontStyles.Normal : FontStyles.Bold);

        // Locked: plain "LOCKED" text, letter-spaced, no badge rectangle
        // Unlocked: no badge at all — accent bar + glow signal it
        if (locked)
        {
            var lockedLabel = TMP(go.transform, "LockedText", V2(0.65f, 0.2f), V2(0.96f, 0.8f),
                "LOCKED", 13, colLockedTxt, TextAlignmentOptions.Center, FontStyles.Bold);
            lockedLabel.GetComponent<TextMeshProUGUI>().characterSpacing = 6;

            // Lock overlay (subtle darkening)
            var lockOverlay = Img(go.transform, "LockOverlay", V2(0,0), V2(1,1), new Color(0, 0, 0, 0.15f));
        }

        // Pulse glow for unlocked CS card
        if (!locked)
        {
            // Add MenuButton hover effect
            var mbType = System.Type.GetType("MenuButton, Assembly-CSharp");
            if (mbType != null)
            {
                var mb = go.AddComponent(mbType);
                var flashImg = Img(go.transform, "Flash", V2(0,0), V2(1,1),
                    new Color(colGold.r, colGold.g, colGold.b, 0f));
                var so = new SerializedObject(mb);
                so.FindProperty("accentBar").objectReferenceValue = accent.GetComponent<Image>();
                so.FindProperty("background").objectReferenceValue = go.GetComponent<Image>();
                // Find label
                var labelTMP = go.transform.Find("MajorName")?.GetComponent<TextMeshProUGUI>();
                so.FindProperty("label").objectReferenceValue = labelTMP;
                so.FindProperty("flashOverlay").objectReferenceValue = flashImg.GetComponent<Image>();
                so.FindProperty("accentWidthNormal").floatValue = 5;
                so.FindProperty("accentWidthHover").floatValue = 14;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Subtle pulsing glow behind the CS card
            var glow = Img(go.transform, "PulseGlow", V2(-0.02f, -0.1f), V2(1.02f, 1.1f),
                new Color(colGold.r, colGold.g, colGold.b, 0.05f));
            glow.transform.SetAsFirstSibling();
            AddRT(glow, "PulsingGlow", new[]{"minAlpha","maxAlpha","speed"}, new[]{0.02f, 0.07f, 1.2f});
        }

        return go;
    }

    // ══════════════════════════════════════
    //  GAME-STYLE BACK BUTTON
    // ══════════════════════════════════════
    static GameObject GameBtn(Transform parent, string name,
        float xMin, float yMin, float xMax, float yMax, string text)
    {
        var go = UIObj(parent, name, typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Anc(go, xMin, yMin, xMax, yMax);
        go.GetComponent<Image>().color = new Color(0.08f, 0.06f, 0.03f, 0.15f);

        var btn = go.GetComponent<Button>();
        var c = btn.colors;
        c.normalColor = Color.white; c.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
        c.pressedColor = new Color(0.9f, 0.9f, 0.9f); c.selectedColor = Color.white;
        btn.colors = c;

        var accent = UIObj(go.transform, "AccentBar", typeof(CanvasRenderer), typeof(Image));
        var aRT = accent.GetComponent<RectTransform>();
        aRT.anchorMin = V2(0,0); aRT.anchorMax = V2(0,1);
        aRT.pivot = V2(0, 0.5f); aRT.anchoredPosition = Vector2.zero;
        aRT.sizeDelta = new Vector2(4, 0);
        accent.GetComponent<Image>().color = colGoldDim;

        var flash = Img(go.transform, "Flash", V2(0,0), V2(1,1), new Color(colGold.r, colGold.g, colGold.b, 0f));

        var labelGO = UIObj(go.transform, "Label", typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var lRT = labelGO.GetComponent<RectTransform>();
        lRT.anchorMin = V2(0,0); lRT.anchorMax = V2(1,1);
        lRT.anchoredPosition = new Vector2(16, 0); lRT.sizeDelta = new Vector2(-20, 0);
        var tmp = labelGO.GetComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = 18;
        tmp.color = new Color(0.75f, 0.65f, 0.45f, 0.85f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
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

    // ══════════════════════════════════════
    //  HELPERS
    // ══════════════════════════════════════
    static Vector2 V2(float x, float y) => new Vector2(x, y);

    static void AddRT(GameObject go, string tn, string[] fp = null, float[] fv = null)
    {
        var t = System.Type.GetType(tn + ", Assembly-CSharp"); if (t == null) return;
        var c = go.AddComponent(t);
        if (fp != null && fv != null && c != null)
        { var so = new SerializedObject(c); for (int i = 0; i < fp.Length && i < fv.Length; i++)
          { var p = so.FindProperty(fp[i]); if (p != null) p.floatValue = fv[i]; }
          so.ApplyModifiedPropertiesWithoutUndo(); }
    }

    static GameObject Img(Transform p, string n, Vector2 mn, Vector2 mx, Color c)
    { var go = UIObj(p, n, typeof(CanvasRenderer), typeof(Image)); Anc(go, mn.x, mn.y, mx.x, mx.y); go.GetComponent<Image>().color = c; return go; }

    static GameObject TMP(Transform p, string n, Vector2 mn, Vector2 mx, string t, int fs, Color c, TextAlignmentOptions a, FontStyles s)
    { var go = UIObj(p, n, typeof(CanvasRenderer), typeof(TextMeshProUGUI)); Anc(go, mn.x, mn.y, mx.x, mx.y);
      var tmp = go.GetComponent<TextMeshProUGUI>(); tmp.text = t; tmp.fontSize = fs; tmp.color = c; tmp.alignment = a; tmp.fontStyle = s; return go; }

    static GameObject FindInScene(string n)
    { foreach (var t in Resources.FindObjectsOfTypeAll<Transform>()) if (t.name == n && t.gameObject.scene.isLoaded) return t.gameObject; return null; }

    static GameObject UIObj(Transform p, string n, params System.Type[] cs)
    { var ts = new System.Type[cs.Length+1]; ts[0] = typeof(RectTransform); cs.CopyTo(ts, 1);
      var go = new GameObject(n, ts); go.transform.SetParent(p, false); go.layer = LayerMask.NameToLayer("UI"); return go; }

    static void StretchFull(GameObject go)
    { var r = go.GetComponent<RectTransform>(); r.anchorMin = V2(0,0); r.anchorMax = V2(1,1); r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero; }

    static void Anc(GameObject go, float x0, float y0, float x1, float y1)
    { var r = go.GetComponent<RectTransform>(); r.anchorMin = V2(x0,y0); r.anchorMax = V2(x1,y1); r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero; }
}
