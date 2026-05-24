using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BattleHUD : MonoBehaviour
{
    [Header("Player HP")]
    public Image playerHPFill;
    public TextMeshProUGUI playerHPText;
    public Image playerHPPulse;

    [Header("Boss HP")]
    public Image bossHPFill;
    public TextMeshProUGUI bossHPText;
    public TextMeshProUGUI bossNameText;

    [Header("Phase Indicator")]
    public TextMeshProUGUI phaseText;
    public Image phaseFlash;

    [Header("Crosshair")]
    public GameObject crosshairGroup;

    [Header("Damage Popup")]
    public TextMeshProUGUI damagePopupText;

    [Header("Screen Damage Flash")]
    public Image screenDamageFlash;

    [Header("Streak Counter")]
    public TextMeshProUGUI streakText;

    // Internal
    private int currentStreak = 0;
    private bool phase2Shown = false;
    private bool phase3Shown = false;
    private Coroutine pulseRoutine;
    private Coroutine damagePopupRoutine;

    // Smooth HP bar lerp targets
    private float playerFillTarget = 1f;
    private float bossFillTarget = 1f;
    private float playerFillCurrent = 1f;
    private float bossFillCurrent = 1f;

    private void OnEnable()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        gm.OnPlayerHPChanged += OnPlayerHP;
        gm.OnBossHPChanged += OnBossHP;
        gm.OnStateChanged += OnStateChanged;

        OnPlayerHP(gm.PlayerHP, gm.PlayerMaxHP);
        OnBossHP(gm.BossHP, gm.BossMaxHP);

        if (bossNameText) bossNameText.text = "CS BOSS";
        if (phaseText) phaseText.gameObject.SetActive(false);
        if (phaseFlash) phaseFlash.gameObject.SetActive(false);
        if (crosshairGroup) crosshairGroup.SetActive(false);
        if (damagePopupText) damagePopupText.gameObject.SetActive(false);
        if (screenDamageFlash)
        {
            var c = screenDamageFlash.color; c.a = 0; screenDamageFlash.color = c;
        }
        if (streakText) streakText.text = "";

        currentStreak = 0;
        phase2Shown = false;
        phase3Shown = false;

        var trivia = FindFirstObjectByType<TriviaController>();
        if (trivia != null)
        {
            trivia.onCorrectAnswer.AddListener(OnCorrectAnswer);
            trivia.onWrongAnswer.AddListener(OnWrongAnswer);
        }
    }

    private void OnDisable()
    {
        var gm = GameManager.Instance;
        if (gm != null)
        {
            gm.OnPlayerHPChanged -= OnPlayerHP;
            gm.OnBossHPChanged -= OnBossHP;
            gm.OnStateChanged -= OnStateChanged;
        }
        var trivia = FindFirstObjectByType<TriviaController>();
        if (trivia != null)
        {
            trivia.onCorrectAnswer.RemoveListener(OnCorrectAnswer);
            trivia.onWrongAnswer.RemoveListener(OnWrongAnswer);
        }
    }

    private void Update()
    {
        // Smooth HP bar lerp
        playerFillCurrent = Mathf.Lerp(playerFillCurrent, playerFillTarget, Time.deltaTime * 5f);
        bossFillCurrent = Mathf.Lerp(bossFillCurrent, bossFillTarget, Time.deltaTime * 5f);

        ApplyFill(playerHPFill, playerFillCurrent);
        ApplyFill(bossHPFill, bossFillCurrent);
    }

    private void ApplyFill(Image fill, float ratio)
    {
        if (fill == null) return;
        // Scale the RectTransform anchorMax.x to represent fill amount
        // This works without a sprite — just shrinks the colored rectangle
        var rt = fill.rectTransform;
        rt.anchorMax = new Vector2(Mathf.Clamp01(ratio), rt.anchorMax.y);
    }

    // ═══ HP BARS ═══

    private void OnPlayerHP(int current, int max)
    {
        float ratio = max > 0 ? (float)current / max : 0;
        playerFillTarget = ratio;
        if (playerHPText) playerHPText.text = current + " / " + max;

        bool isLow = ratio < 0.3f && ratio > 0;
        if (playerHPPulse)
        {
            if (isLow && pulseRoutine == null)
                pulseRoutine = StartCoroutine(PulseLoop(playerHPPulse));
            else if (!isLow && pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
                pulseRoutine = null;
                var c = playerHPPulse.color; c.a = 0; playerHPPulse.color = c;
            }
        }
    }

    private void OnBossHP(int current, int max)
    {
        float ratio = max > 0 ? (float)current / max : 0;
        bossFillTarget = ratio;
        if (bossHPText) bossHPText.text = current + " / " + max;

        // Phase 2 at HP 100
        if (!phase2Shown && current <= 100 && current > 0)
        {
            phase2Shown = true;
            StartCoroutine(ShowPhaseIndicator("PHASE 2", new Color(1f, 0.7f, 0.2f, 1f)));
        }
        // Phase 3 at HP 40
        if (!phase3Shown && current <= 40 && current > 0)
        {
            phase3Shown = true;
            StartCoroutine(ShowPhaseIndicator("PHASE 3", new Color(1f, 0.2f, 0.05f, 1f)));
        }
    }

    // ═══ PHASE INDICATOR ═══

    private IEnumerator ShowPhaseIndicator(string text, Color color)
    {
        SFXManager.Instance?.PlayHit();
        if (phaseFlash)
        {
            phaseFlash.gameObject.SetActive(true);
            phaseFlash.color = new Color(color.r, color.g, color.b, 0.4f);
        }
        if (phaseText)
        {
            phaseText.gameObject.SetActive(true);
            phaseText.text = text;
            phaseText.color = color;
        }

        float elapsed = 0;
        while (elapsed < 2f)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / 2f);
            if (phaseText) { var c = phaseText.color; c.a = alpha; phaseText.color = c; }
            if (phaseFlash) { var c = phaseFlash.color; c.a = alpha * 0.4f; phaseFlash.color = c; }
            yield return null;
        }

        if (phaseText) phaseText.gameObject.SetActive(false);
        if (phaseFlash) phaseFlash.gameObject.SetActive(false);
    }

    // ═══ STATE ═══

    private void OnStateChanged(GameState state)
    {
        if (crosshairGroup) crosshairGroup.SetActive(false);
    }

    // ═══ DAMAGE POPUPS ═══

    public void ShowBossDamagePopup(int damage)
    {
        if (damagePopupRoutine != null) StopCoroutine(damagePopupRoutine);
        damagePopupRoutine = StartCoroutine(DamagePopupAnim(damage));
    }

    private IEnumerator DamagePopupAnim(int damage)
    {
        if (damagePopupText == null) yield break;
        damagePopupText.gameObject.SetActive(true);
        damagePopupText.text = "-" + damage;
        damagePopupText.color = new Color(1f, 0.85f, 0.3f, 1f);

        var rt = damagePopupText.rectTransform;
        Vector2 startPos = rt.anchoredPosition;
        float elapsed = 0, duration = 1.2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rt.anchoredPosition = startPos + Vector2.up * (t * 60f);
            var c = damagePopupText.color; c.a = Mathf.Lerp(1f, 0f, t); damagePopupText.color = c;
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
            rt.localScale = Vector3.one * scale;
            yield return null;
        }
        damagePopupText.gameObject.SetActive(false);
        rt.anchoredPosition = startPos;
    }

    // ═══ SCREEN DAMAGE FLASH ═══

    public void ShowPlayerDamageFlash()
    {
        StartCoroutine(PlayerDamageFlashAnim());
    }

    private IEnumerator PlayerDamageFlashAnim()
    {
        if (screenDamageFlash == null) yield break;
        screenDamageFlash.color = new Color(0.8f, 0.05f, 0.02f, 0.35f);
        float elapsed = 0;
        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            var c = screenDamageFlash.color; c.a = Mathf.Lerp(0.35f, 0f, elapsed / 0.5f);
            screenDamageFlash.color = c;
            yield return null;
        }
    }

    // ═══ STREAK ═══

    private void OnCorrectAnswer() { currentStreak++; UpdateStreakDisplay(); }

    private void OnWrongAnswer()
    {
        if (currentStreak > 0)
        {
            currentStreak = 0;
            UpdateStreakDisplay();
            if (streakText) StartCoroutine(ShakeText(streakText.rectTransform));
        }
    }

    private void UpdateStreakDisplay()
    {
        if (streakText == null) return;
        streakText.text = currentStreak >= 2 ? "STREAK: " + currentStreak : "";
    }

    private IEnumerator ShakeText(RectTransform rt)
    {
        Vector2 orig = rt.anchoredPosition;
        float elapsed = 0;
        while (elapsed < 0.3f)
        {
            elapsed += Time.deltaTime;
            float x = Random.Range(-4f, 4f) * (1f - elapsed / 0.3f);
            rt.anchoredPosition = orig + new Vector2(x, 0);
            yield return null;
        }
        rt.anchoredPosition = orig;
    }

    // ═══ LOW HP PULSE ═══

    private IEnumerator PulseLoop(Image img)
    {
        while (true)
        {
            float t = (Mathf.Sin(Time.time * 3f) + 1f) * 0.5f;
            var c = img.color; c.a = Mathf.Lerp(0f, 0.2f, t); img.color = c;
            yield return null;
        }
    }
}
