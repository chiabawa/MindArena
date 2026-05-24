using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Magical tome-style question UI. Two pages — question on left, answers on right.
/// Dark grimoire aesthetic with gold ornaments and warm parchment text.
/// </summary>
public class BookQuestionUI : MonoBehaviour
{
    public static BookQuestionUI Instance { get; private set; }

    [Header("Tome References — set by BuildBattleUI")]
    public GameObject bookPanel;
    public CanvasGroup bookCanvasGroup;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI difficultyText;
    public Button[] answerButtons = new Button[4];
    public TextMeshProUGUI[] answerTexts = new TextMeshProUGUI[4];
    public Image[] answerUnderlines = new Image[4];
    public TextMeshProUGUI feedbackText;
    public Image feedbackBackdrop;
    public TextMeshProUGUI correctAnswerReveal;

    private TriviaController trivia;
    private bool initialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable() { Init(); }

    private void Init()
    {
        if (initialized) return;
        trivia = FindFirstObjectByType<TriviaController>();
        if (trivia == null) return;

        if (bookPanel == null)
        {
            var bp = transform.Find("BookPanel");
            if (bp != null) bookPanel = bp.gameObject;
        }
        if (bookCanvasGroup == null && bookPanel != null)
            bookCanvasGroup = bookPanel.GetComponent<CanvasGroup>();

        trivia.onQuestionLoaded.RemoveListener(DisplayQuestion);
        trivia.onQuestionLoaded.AddListener(DisplayQuestion);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int idx = i;
            if (answerButtons[i] != null)
            {
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => OnAnswerClicked(idx));
            }
        }

        HideBook();
        initialized = true;
    }

    private void OnDestroy()
    {
        if (trivia != null)
            trivia.onQuestionLoaded.RemoveListener(DisplayQuestion);
    }

    public void ShowBook()
    {
        if (bookPanel != null)
        {
            bookPanel.SetActive(true);
            StartCoroutine(FadeIn());
        }
    }

    public void HideBook()
    {
        if (bookPanel != null)
            bookPanel.SetActive(false);
    }

    private IEnumerator FadeIn()
    {
        if (bookCanvasGroup == null) yield break;
        var rt = bookPanel.GetComponent<RectTransform>();
        float elapsed = 0f, dur = 0.4f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / dur);
            bookCanvasGroup.alpha = t;
            rt.localScale = Vector3.Lerp(Vector3.one * 0.97f, Vector3.one, t);
            yield return null;
        }
        bookCanvasGroup.alpha = 1;
        rt.localScale = Vector3.one;
    }

    private IEnumerator FadeOut(System.Action onComplete)
    {
        if (bookCanvasGroup == null) { onComplete?.Invoke(); yield break; }
        float elapsed = 0f, dur = 0.25f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            bookCanvasGroup.alpha = 1f - (elapsed / dur);
            yield return null;
        }
        HideBook();
        onComplete?.Invoke();
    }

    private void DisplayQuestion()
    {
        if (trivia == null || trivia.currentQuestion == null) return;
        var q = trivia.currentQuestion;

        if (questionText != null)
            questionText.text = q.questionText;

        if (difficultyText != null)
        {
            difficultyText.text = q.difficulty switch
            {
                1 => "EASY",
                2 => "MEDIUM",
                3 => "HARD",
                _ => ""
            };
        }

        for (int i = 0; i < 4; i++)
        {
            if (answerTexts[i] != null && i < q.options.Length)
                answerTexts[i].text = q.options[i];
        }

        ShowBook();
    }

    private void OnAnswerClicked(int index)
    {
        StartCoroutine(ShowFeedbackAndSubmit(index));
    }

    private IEnumerator ShowFeedbackAndSubmit(int index)
    {
        foreach (var btn in answerButtons)
            if (btn != null) btn.interactable = false;

        bool correct = trivia != null && trivia.currentQuestion != null
                    && index == trivia.currentQuestion.correctIndex;

        // Flash the selected answer's underline
        if (index < answerUnderlines.Length && answerUnderlines[index] != null)
        {
            answerUnderlines[index].color = correct
                ? new Color(0.2f, 0.85f, 0.3f, 1f)
                : new Color(0.9f, 0.15f, 0.1f, 1f);
        }

        // Show full-screen feedback overlay
        if (feedbackBackdrop != null)
        {
            feedbackBackdrop.gameObject.SetActive(true);
            feedbackBackdrop.color = new Color(0, 0, 0, 0.5f);
        }
        if (feedbackText != null)
        {
            feedbackText.text = correct ? "CORRECT!" : "WRONG!";
            feedbackText.color = correct
                ? new Color(0.2f, 0.85f, 0.3f, 1f)
                : new Color(0.9f, 0.15f, 0.1f, 1f);
            feedbackText.gameObject.SetActive(true);
        }

        // Show correct answer on left page when wrong
        if (correctAnswerReveal != null)
        {
            if (!correct && trivia?.currentQuestion != null)
            {
                int ci = trivia.currentQuestion.correctIndex;
                if (ci >= 0 && ci < trivia.currentQuestion.options.Length)
                    correctAnswerReveal.text = "<color=#D4A840><size=14>CORRECT ANSWER:</size></color>\n" + trivia.currentQuestion.options[ci];
                correctAnswerReveal.gameObject.SetActive(true);
            }
            else
            {
                correctAnswerReveal.gameObject.SetActive(false);
            }
        }

        if (correct) SFXManager.Instance?.PlayCorrect();
        else SFXManager.Instance?.PlayWrong();

        yield return new WaitForSeconds(1.2f);

        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
        if (feedbackBackdrop != null) feedbackBackdrop.gameObject.SetActive(false);
        if (correctAnswerReveal != null) correctAnswerReveal.gameObject.SetActive(false);

        // Reset underline colors
        foreach (var ul in answerUnderlines)
            if (ul != null) ul.color = new Color(0.55f, 0.4f, 0.15f, 0.3f);

        foreach (var btn in answerButtons)
            if (btn != null) btn.interactable = true;

                if (correct)
        {
            // Book fades, then shoot sequence fires before submitting
            yield return FadeOut(() => { });
            yield return PlayShootSequence(index);
        }
        else
        {
            yield return FadeOut(() =>
            {
                if (trivia != null) trivia.SubmitAnswer(index);
            });
        }
    }

    // ── Shooting sequence for correct answers ──────────────────────
    private IEnumerator PlayShootSequence(int index)
    {
        var cam = CameraController.Instance;

        // Shift to glove/attack view
        if (cam != null) cam.LookAtGlove();
        yield return new WaitForSeconds(0.35f);

        // Find boss to aim at
        var boss = FindFirstObjectByType<BossController>();
        if (boss == null) { if (trivia != null) trivia.SubmitAnswer(index); yield break; }

        // Spawn projectile from camera toward boss
        Vector3 spawnPos = Camera.main != null
            ? Camera.main.transform.position + Camera.main.transform.forward * 1.2f
            : boss.transform.position + Vector3.back * 5f + Vector3.up;
        Vector3 targetPos = boss.transform.position + Vector3.up * 1.5f;

        var proj = MagicProjectile.Spawn(spawnPos, targetPos, true, 15f);
        SFXManager.Instance?.PlayFire();

        // Camera tracks the projectile
        if (cam != null && proj != null) cam.TrackProjectile(proj.transform);

        // Wait for hit or timeout
        bool hit = false;
        if (proj != null) proj.OnReachedTarget += () => hit = true;
        float elapsed = 0f;
        while (!hit && elapsed < 4f)
        {
            if (proj == null) break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Impact feedback
        cam?.PlayScreenShake(0.2f, 1.5f);

        // Submit — triggers DamageBoss(20) → popup + ReceiveHit + state change
        if (trivia != null) trivia.SubmitAnswer(index);
    }
}
