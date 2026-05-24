using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>Fallback panel-style question UI. Not active — kept as backup.</summary>
public class BookQuestionUI_Panel : MonoBehaviour
{
    public static BookQuestionUI_Panel Instance { get; private set; }

    [Header("UI References — set by BuildBattleUI")]
    public GameObject bookPanel;
    public CanvasGroup bookCanvasGroup;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI difficultyText;
    public Button[] answerButtons = new Button[4];
    public TextMeshProUGUI[] answerTexts = new TextMeshProUGUI[4];
    public TextMeshProUGUI feedbackText;

    private TriviaController trivia;
    private bool initialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        Init();
    }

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
        float elapsed = 0;
        float duration = 0.3f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float smooth = t * t * (3f - 2f * t); // smoothstep
            bookCanvasGroup.alpha = smooth;
            rt.localScale = Vector3.Lerp(Vector3.one * 0.95f, Vector3.one, smooth);
            yield return null;
        }
        bookCanvasGroup.alpha = 1;
        rt.localScale = Vector3.one;
    }

    private IEnumerator FadeOut(System.Action onComplete)
    {
        if (bookCanvasGroup == null) { onComplete?.Invoke(); yield break; }
        float elapsed = 0;
        float duration = 0.2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            bookCanvasGroup.alpha = 1f - t;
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

        // Difficulty stars
        if (difficultyText != null)
        {
            string stars = q.difficulty switch
            {
                1 => "\u2605\u2606\u2606",
                2 => "\u2605\u2605\u2606",
                3 => "\u2605\u2605\u2605",
                _ => "\u2606\u2606\u2606"
            };
            difficultyText.text = stars;
        }

        for (int i = 0; i < 4; i++)
        {
            if (answerTexts[i] != null && i < q.options.Length)
            {
                string prefix = ((char)('A' + i)) + ":  ";
                answerTexts[i].text = prefix + q.options[i];
            }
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

        if (feedbackText != null)
        {
            if (correct)
            {
                feedbackText.text = "CORRECT!";
                feedbackText.color = new Color(0.2f, 0.85f, 0.3f);
            }
            else
            {
                string correctAnswer = "";
                if (trivia?.currentQuestion != null)
                {
                    int ci = trivia.currentQuestion.correctIndex;
                    if (ci >= 0 && ci < trivia.currentQuestion.options.Length)
                        correctAnswer = trivia.currentQuestion.options[ci];
                }
                feedbackText.text = "WRONG!\n<size=24>Answer: " + correctAnswer + "</size>";
                feedbackText.color = new Color(0.9f, 0.15f, 0.1f);
            }
            feedbackText.gameObject.SetActive(true);
        }

        if (correct)
            SFXManager.Instance?.PlayCorrect();
        else
            SFXManager.Instance?.PlayWrong();

        yield return new WaitForSeconds(1.2f);

        if (feedbackText != null) feedbackText.gameObject.SetActive(false);

        foreach (var btn in answerButtons)
            if (btn != null) btn.interactable = true;

        // Fade out then submit
        yield return FadeOut(() =>
        {
            if (trivia != null) trivia.SubmitAnswer(index);
        });
    }
}
