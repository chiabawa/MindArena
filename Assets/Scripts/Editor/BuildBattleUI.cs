using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class BuildBattleUI
{
    // ── Tome colors ──
    static readonly Color colPage       = new Color(0.10f, 0.07f, 0.04f, 0.97f); // Dark grimoire page — nearly opaque
    static readonly Color colSpine      = new Color(0.65f, 0.45f, 0.15f, 0.7f);  // Gold spine seam
    static readonly Color colGold       = new Color(0.85f, 0.65f, 0.25f, 1f);
    static readonly Color colGoldDim    = new Color(0.55f, 0.40f, 0.15f, 0.3f);
    static readonly Color colGoldBright = new Color(1f, 0.85f, 0.4f, 1f);
    static readonly Color colCream      = new Color(0.93f, 0.89f, 0.82f, 1f);
    static readonly Color colCreamDim   = new Color(0.65f, 0.58f, 0.48f, 0.6f);
    static readonly Color colBtnBg      = new Color(0.08f, 0.06f, 0.04f, 0.4f);
    static readonly Color colUnderline  = new Color(0.55f, 0.40f, 0.15f, 0.3f);

    [MenuItem("MindArena/Rebuild Battle UI")]
    public static void Build()
    {
        var battleScreen = FindInScene("BattleScreen");
        if (battleScreen == null) { Debug.LogError("BattleScreen not found!"); return; }

        for (int i = battleScreen.transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(battleScreen.transform.GetChild(i).gameObject);

        var rt = battleScreen.GetComponent<RectTransform>();
        rt.anchorMin = V2(0,0); rt.anchorMax = V2(1,1);
        rt.anchoredPosition = Vector2.zero; rt.sizeDelta = Vector2.zero;
        var img = battleScreen.GetComponent<Image>();
        if (img) img.color = new Color(0, 0, 0, 0);
        battleScreen.layer = LayerMask.NameToLayer("UI");

        // ════════════════════════════════════════════
        //  MAGICAL TOME — open book, two pages
        // ════════════════════════════════════════════
        var bookPanel = new GameObject("BookPanel", typeof(RectTransform), typeof(CanvasGroup));
        bookPanel.transform.SetParent(battleScreen.transform, false);
        bookPanel.layer = LayerMask.NameToLayer("UI");
        Anc(bookPanel, 0.12f, 0.08f, 0.88f, 0.88f);

        // ── LEFT PAGE (question) ──
        var leftPage = Img(bookPanel.transform, "LeftPage", V2(0, 0), V2(0.49f, 1), colPage);
        // Page vignette (subtle inner darkening at edges)
        var lpVigL = Img(leftPage.transform, "VigL", V2(0, 0), V2(0.04f, 1), new Color(0, 0, 0, 0.3f));
        lpVigL.GetComponent<Image>().raycastTarget = false;
        var lpVigT = Img(leftPage.transform, "VigT", V2(0, 0.96f), V2(1, 1), new Color(0, 0, 0, 0.2f));
        lpVigT.GetComponent<Image>().raycastTarget = false;
        var lpVigB = Img(leftPage.transform, "VigB", V2(0, 0), V2(1, 0.04f), new Color(0, 0, 0, 0.2f));
        lpVigB.GetComponent<Image>().raycastTarget = false;

        // Left page gold border
        Img(leftPage.transform, "BdrT", V2(0.03f, 0.96f), V2(0.97f, 0.965f), colGoldDim);
        Img(leftPage.transform, "BdrB", V2(0.03f, 0.035f), V2(0.97f, 0.04f), colGoldDim);
        Img(leftPage.transform, "BdrL", V2(0.03f, 0.035f), V2(0.035f, 0.96f), colGoldDim);
        Img(leftPage.transform, "BdrR", V2(0.965f, 0.035f), V2(0.97f, 0.96f), colGoldDim);

        // Left page corner ornaments
        CornerOrnaments(leftPage.transform, 0.03f, 0.035f, 0.97f, 0.96f, colGold);

        // Difficulty label (text, not glyphs — font lacks star characters)
        var diffLabel = TMP(leftPage.transform, "DifficultyLabel", V2(0.06f, 0.9f), V2(0.94f, 0.95f),
            "MEDIUM", 14, colGold, TextAlignmentOptions.Center, FontStyles.Bold);
        diffLabel.GetComponent<TextMeshProUGUI>().characterSpacing = 8;

        // QUESTION section label
        TMP(leftPage.transform, "QuestionLabel", V2(0.06f, 0.82f), V2(0.94f, 0.88f),
            "QUESTION", 14, colGoldDim, TextAlignmentOptions.Center, FontStyles.Bold);

        // Question text (centered, larger)
        var questionText = TMP(leftPage.transform, "QuestionText", V2(0.08f, 0.2f), V2(0.92f, 0.8f),
            "Question goes here?", 34, colCream, TextAlignmentOptions.Center, FontStyles.Normal);
        questionText.GetComponent<TextMeshProUGUI>().lineSpacing = 8;

        // Correct answer reveal (shown on wrong answer — below question text)
        var correctReveal = TMP(leftPage.transform, "CorrectAnswerReveal", V2(0.08f, 0.06f), V2(0.92f, 0.2f),
            "", 16, new Color(0.9f, 0.15f, 0.1f, 1f), TextAlignmentOptions.Center, FontStyles.Normal);
        correctReveal.SetActive(false);

        // Decorative divider
        Img(leftPage.transform, "Flourish", V2(0.15f, 0.18f), V2(0.85f, 0.185f), colGoldDim);

        // ── SPINE (gold glowing seam) ──
        Img(bookPanel.transform, "SpineGlow", V2(0.485f, 0), V2(0.515f, 1), new Color(0.65f, 0.45f, 0.15f, 0.15f));
        Img(bookPanel.transform, "SpineLine", V2(0.496f, 0.02f), V2(0.504f, 0.98f), colSpine);

        // ── RIGHT PAGE (answers) ──
        var rightPage = Img(bookPanel.transform, "RightPage", V2(0.51f, 0), V2(1, 1), colPage);
        // Right page vignette
        var rpVigR = Img(rightPage.transform, "VigR", V2(0.96f, 0), V2(1, 1), new Color(0, 0, 0, 0.3f));
        rpVigR.GetComponent<Image>().raycastTarget = false;
        var rpVigT = Img(rightPage.transform, "VigT", V2(0, 0.96f), V2(1, 1), new Color(0, 0, 0, 0.2f));
        rpVigT.GetComponent<Image>().raycastTarget = false;
        var rpVigB = Img(rightPage.transform, "VigB", V2(0, 0), V2(1, 0.04f), new Color(0, 0, 0, 0.2f));
        rpVigB.GetComponent<Image>().raycastTarget = false;

        // Right page gold border
        Img(rightPage.transform, "BdrT", V2(0.03f, 0.96f), V2(0.97f, 0.965f), colGoldDim);
        Img(rightPage.transform, "BdrB", V2(0.03f, 0.035f), V2(0.97f, 0.04f), colGoldDim);
        Img(rightPage.transform, "BdrL", V2(0.03f, 0.035f), V2(0.035f, 0.96f), colGoldDim);
        Img(rightPage.transform, "BdrR", V2(0.965f, 0.035f), V2(0.97f, 0.96f), colGoldDim);

        // Right page corner ornaments
        CornerOrnaments(rightPage.transform, 0.03f, 0.035f, 0.97f, 0.96f, colGold);

        // ── ANSWER ENTRIES (4 rows on right page, ruled-line style) ──
        var bookUI = battleScreen.GetComponent<BookQuestionUI>();
        if (bookUI == null) bookUI = battleScreen.AddComponent<BookQuestionUI>();
        bookUI.bookPanel = bookPanel;
        bookUI.bookCanvasGroup = bookPanel.GetComponent<CanvasGroup>();
        bookUI.questionText = questionText.GetComponent<TextMeshProUGUI>();
        bookUI.difficultyText = diffLabel.GetComponent<TextMeshProUGUI>();
        bookUI.answerButtons = new Button[4];
        bookUI.answerTexts = new TextMeshProUGUI[4];
        bookUI.answerUnderlines = new Image[4];

        float entryH = 0.17f;
        float entryGap = 0.04f;
        float entryStartY = 0.88f;
        string[] letters = { "A.", "B.", "C.", "D." };

        for (int i = 0; i < 4; i++)
        {
            float top = entryStartY - i * (entryH + entryGap);
            float bot = top - entryH;

            // Answer button container
            var entryGO = new GameObject("AnswerButton_" + letters[i][0],
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            entryGO.transform.SetParent(rightPage.transform, false);
            entryGO.layer = LayerMask.NameToLayer("UI");
            Anc(entryGO, 0.06f, bot, 0.94f, top);
            entryGO.GetComponent<Image>().color = colBtnBg;

            var btn = entryGO.GetComponent<Button>();
            var cols = btn.colors;
            cols.normalColor = Color.white;
            cols.highlightedColor = new Color(1.5f, 1.5f, 1.5f);
            cols.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            cols.selectedColor = Color.white;
            btn.colors = cols;

            // Gold letter prefix
            TMP(entryGO.transform, "Letter", V2(0, 0), V2(0.1f, 1),
                letters[i], 22, colGold, TextAlignmentOptions.Center, FontStyles.Bold);

            // Answer text
            var ansText = TMP(entryGO.transform, "Text", V2(0.12f, 0.05f), V2(0.98f, 0.95f),
                "Answer text", 19, colCream, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);

            // Gold ruled underline beneath entry
            var underline = Img(entryGO.transform, "Underline", V2(0.02f, 0), V2(0.98f, 0.02f), colUnderline);

            // Flash overlay for click feedback
            var flash = Img(entryGO.transform, "Flash", V2(0, 0), V2(1, 1),
                new Color(colGold.r, colGold.g, colGold.b, 0f));
            flash.GetComponent<Image>().raycastTarget = false;

            // MenuButton hover effect
            var mbType = System.Type.GetType("MenuButton, Assembly-CSharp");
            if (mbType != null)
            {
                // Use underline as the "accent bar" — it widens/glows on hover
                var mb = entryGO.AddComponent(mbType);
                var so = new SerializedObject(mb);
                so.FindProperty("accentBar").objectReferenceValue = underline.GetComponent<Image>();
                so.FindProperty("background").objectReferenceValue = entryGO.GetComponent<Image>();
                so.FindProperty("label").objectReferenceValue = ansText.GetComponent<TextMeshProUGUI>();
                so.FindProperty("flashOverlay").objectReferenceValue = flash.GetComponent<Image>();
                so.FindProperty("accentWidthNormal").floatValue = 1;
                so.FindProperty("accentWidthHover").floatValue = 3;
                so.FindProperty("textShiftHover").floatValue = 4;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            bookUI.answerButtons[i] = btn;
            bookUI.answerTexts[i] = ansText.GetComponent<TextMeshProUGUI>();
            bookUI.answerUnderlines[i] = underline.GetComponent<Image>();
        }

        // Feedback: full-screen darkening backdrop + large centered text (ABOVE book panel)
        var feedbackBackdrop = Img(battleScreen.transform, "FeedbackBackdrop", V2(0, 0), V2(1, 1),
            new Color(0, 0, 0, 0));
        feedbackBackdrop.GetComponent<Image>().raycastTarget = false;
        feedbackBackdrop.SetActive(false);

        var feedbackTMP = TMP(battleScreen.transform, "FeedbackText", V2(0.15f, 0.35f), V2(0.85f, 0.65f),
            "", 80, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        feedbackTMP.GetComponent<TextMeshProUGUI>().raycastTarget = false;
        feedbackTMP.SetActive(false);

        bookUI.feedbackText = feedbackTMP.GetComponent<TextMeshProUGUI>();
        bookUI.feedbackBackdrop = feedbackBackdrop.GetComponent<Image>();
        bookUI.correctAnswerReveal = correctReveal.GetComponent<TextMeshProUGUI>();

        // Start hidden
        bookPanel.SetActive(false);

        // ════════════════════════════════════════════
        //  PLAYER HP BAR (top-left, 0-25% width)
        // ════════════════════════════════════════════
        var playerHPPanel = new GameObject("PlayerHPPanel", typeof(RectTransform));
        playerHPPanel.transform.SetParent(battleScreen.transform, false);
        playerHPPanel.layer = LayerMask.NameToLayer("UI");
        Anc(playerHPPanel, 0.01f, 0.92f, 0.24f, 0.99f);

        TMP(playerHPPanel.transform, "Label", V2(0, 0.35f), V2(0.14f, 1),
            "HP", 18, new Color(0.85f, 0.25f, 0.15f, 0.9f), TextAlignmentOptions.Center, FontStyles.Bold);

        var pBarBorder = Img(playerHPPanel.transform, "BarBorder", V2(0.14f, 0.25f), V2(0.72f, 0.85f),
            new Color(0.55f, 0.40f, 0.15f, 0.6f)); // Stronger gold border — always visible
        var pBarBg = Img(pBarBorder.transform, "BarBg", V2(0.02f, 0.06f), V2(0.98f, 0.94f),
            new Color(0.12f, 0.04f, 0.03f, 0.8f));

        var pFillGO = new GameObject("PlayerHPFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pFillGO.transform.SetParent(pBarBg.transform, false); pFillGO.layer = LayerMask.NameToLayer("UI");
        Stretch(pFillGO);
        var pFillImg = pFillGO.GetComponent<Image>();
        pFillImg.color = new Color(0.85f, 0.2f, 0.15f, 1f);
        // Fill uses anchor scaling (anchorMax.x adjusted by BattleHUD) — not Image.Type.Filled

        var pPulseGO = new GameObject("PlayerHPPulse", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pPulseGO.transform.SetParent(pBarBg.transform, false); pPulseGO.layer = LayerMask.NameToLayer("UI");
        Stretch(pPulseGO);
        var pPulseImg = pPulseGO.GetComponent<Image>();
        pPulseImg.color = new Color(1, 0.1f, 0.05f, 0); pPulseImg.raycastTarget = false;

        var playerHPText = TMP(playerHPPanel.transform, "PlayerHPText", V2(0.73f, 0.3f), V2(1, 0.9f),
            "100 / 100", 16, colCream, TextAlignmentOptions.Left, FontStyles.Normal);

        // ════════════════════════════════════════════
        //  BOSS HP BAR (top-center, 25-75% width)
        // ════════════════════════════════════════════
        var bossHPPanel = new GameObject("BossHPPanel", typeof(RectTransform));
        bossHPPanel.transform.SetParent(battleScreen.transform, false);
        bossHPPanel.layer = LayerMask.NameToLayer("UI");
        Anc(bossHPPanel, 0.26f, 0.91f, 0.74f, 0.99f);

        // Boss name ABOVE the bar
        var bossNameTMP = TMP(bossHPPanel.transform, "BossName", V2(0.05f, 0.6f), V2(0.5f, 1),
            "CIPHER", 22, colGoldBright, TextAlignmentOptions.Left, FontStyles.Bold);

        // Boss bar with gold border
        var bBarBorder = Img(bossHPPanel.transform, "BarBorder", V2(0.02f, 0.05f), V2(0.82f, 0.55f), colGoldDim);
        // Gold ornaments on ends
        Img(bossHPPanel.transform, "OrnL", V2(0.01f, 0.1f), V2(0.02f, 0.5f), colGold);
        Img(bossHPPanel.transform, "OrnR", V2(0.82f, 0.1f), V2(0.83f, 0.5f), colGold);

        var bBarBg = Img(bBarBorder.transform, "BarBg", V2(0.01f, 0.06f), V2(0.99f, 0.94f),
            new Color(0.08f, 0.04f, 0.02f, 0.8f));

        var bFillGO = new GameObject("BossHPFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bFillGO.transform.SetParent(bBarBg.transform, false); bFillGO.layer = LayerMask.NameToLayer("UI");
        Stretch(bFillGO);
        var bFillImg = bFillGO.GetComponent<Image>();
        bFillImg.color = colGold;
        // Fill uses anchor scaling (anchorMax.x adjusted by BattleHUD) — not Image.Type.Filled

        var bossHPText = TMP(bossHPPanel.transform, "BossHPText", V2(0.84f, 0.05f), V2(1, 0.55f),
            "200 / 200", 16, colCream, TextAlignmentOptions.Right, FontStyles.Normal);

        // ════════════════════════════════════════════
        //  PHASE / DAMAGE / FLASH / STREAK
        // ════════════════════════════════════════════
        var phaseTMP = TMP(battleScreen.transform, "PhaseText", V2(0.3f, 0.4f), V2(0.7f, 0.6f),
            "PHASE 2", 60, new Color(1, 0.3f, 0.1f, 1), TextAlignmentOptions.Center, FontStyles.Bold);
        phaseTMP.SetActive(false);

        var phaseFlash = Img(battleScreen.transform, "PhaseFlash", V2(0,0), V2(1,1), new Color(0.8f, 0.1f, 0.05f, 0));
        phaseFlash.GetComponent<Image>().raycastTarget = false;
        phaseFlash.SetActive(false);

        var crosshair = new GameObject("Crosshair", typeof(RectTransform));
        crosshair.transform.SetParent(battleScreen.transform, false);
        crosshair.layer = LayerMask.NameToLayer("UI"); crosshair.SetActive(false);

        var dmgPopup = TMP(battleScreen.transform, "DamagePopup", V2(0.42f, 0.55f), V2(0.58f, 0.68f),
            "-25", 40, colGoldBright, TextAlignmentOptions.Center, FontStyles.Bold);
        dmgPopup.GetComponent<TextMeshProUGUI>().raycastTarget = false;
        dmgPopup.SetActive(false);

        var screenFlash = Img(battleScreen.transform, "ScreenDamageFlash", V2(0,0), V2(1,1),
            new Color(0.8f, 0.05f, 0.02f, 0));
        screenFlash.GetComponent<Image>().raycastTarget = false;

        var streakTMP = TMP(battleScreen.transform, "StreakText", V2(0.78f, 0.92f), V2(0.98f, 0.98f),
            "", 20, colGoldBright, TextAlignmentOptions.Right, FontStyles.Bold);

        // ════════════════════════════════════════════
        //  WIRE BattleHUD
        // ════════════════════════════════════════════
        var hudType = System.Type.GetType("BattleHUD, Assembly-CSharp");
        if (hudType != null)
        {
            var old = battleScreen.GetComponent(hudType);
            if (old != null) Undo.DestroyObjectImmediate(old);
            var hud = battleScreen.AddComponent(hudType);
            var so = new SerializedObject(hud);
            so.FindProperty("playerHPFill").objectReferenceValue = pFillImg;
            so.FindProperty("playerHPText").objectReferenceValue = playerHPText.GetComponent<TextMeshProUGUI>();
            so.FindProperty("playerHPPulse").objectReferenceValue = pPulseImg;
            so.FindProperty("bossHPFill").objectReferenceValue = bFillImg;
            so.FindProperty("bossHPText").objectReferenceValue = bossHPText.GetComponent<TextMeshProUGUI>();
            so.FindProperty("bossNameText").objectReferenceValue = bossNameTMP.GetComponent<TextMeshProUGUI>();
            so.FindProperty("phaseText").objectReferenceValue = phaseTMP.GetComponent<TextMeshProUGUI>();
            so.FindProperty("phaseFlash").objectReferenceValue = phaseFlash.GetComponent<Image>();
            so.FindProperty("crosshairGroup").objectReferenceValue = crosshair;
            so.FindProperty("damagePopupText").objectReferenceValue = dmgPopup.GetComponent<TextMeshProUGUI>();
            so.FindProperty("screenDamageFlash").objectReferenceValue = screenFlash.GetComponent<Image>();
            so.FindProperty("streakText").objectReferenceValue = streakTMP.GetComponent<TextMeshProUGUI>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorUtility.SetDirty(battleScreen);
        Debug.Log("[MindArena] Battle UI rebuilt — magical tome + fixed HP bars.");
    }

    // ════════════════════════════════════════════
    //  CORNER ORNAMENTS (L-shapes at each corner of a rect)
    // ════════════════════════════════════════════
    static void CornerOrnaments(Transform parent, float l, float b, float r, float t, Color c)
    {
        float sz = 0.05f; // ornament arm length
        float th = 0.005f; // ornament thickness
        // Top-left
        Img(parent, "OrnTL_H", V2(l, t - th), V2(l + sz, t), c);
        Img(parent, "OrnTL_V", V2(l, t - sz), V2(l + th, t), c);
        // Top-right
        Img(parent, "OrnTR_H", V2(r - sz, t - th), V2(r, t), c);
        Img(parent, "OrnTR_V", V2(r - th, t - sz), V2(r, t), c);
        // Bottom-left
        Img(parent, "OrnBL_H", V2(l, b), V2(l + sz, b + th), c);
        Img(parent, "OrnBL_V", V2(l, b), V2(l + th, b + sz), c);
        // Bottom-right
        Img(parent, "OrnBR_H", V2(r - sz, b), V2(r, b + th), c);
        Img(parent, "OrnBR_V", V2(r - th, b), V2(r, b + sz), c);
    }

    // ════════════════════════════════════════════
    //  HELPERS
    // ════════════════════════════════════════════
    static Vector2 V2(float x, float y) => new Vector2(x, y);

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
        tmp.text = text; tmp.fontSize = fs; tmp.color = c; tmp.alignment = a; tmp.fontStyle = st;
        tmp.enableWordWrapping = true; return go;
    }

    static void Anc(GameObject go, float x0, float y0, float x1, float y1)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = V2(x0, y0); r.anchorMax = V2(x1, y1);
        r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero;
    }

    static void Stretch(GameObject go)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = V2(0,0); r.anchorMax = V2(1,1);
        r.anchoredPosition = Vector2.zero; r.sizeDelta = Vector2.zero;
    }

    static GameObject FindInScene(string n)
    {
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.name == n && go.scene.IsValid()) return go;
        return null;
    }
}
