using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleUIController : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public Button answerButtonA;
    public Button answerButtonB;
    public Button answerButtonC;
    public Button answerButtonD;
    public TextMeshProUGUI playerHPText;
    public TextMeshProUGUI bossHPText;
    private TriviaController _trivia;

    private void OnEnable()
    {
        _trivia = FindFirstObjectByType<TriviaController>();
        if (_trivia != null)
        {
            _trivia.onQuestionLoaded.RemoveListener(Populate);
            _trivia.onQuestionLoaded.AddListener(Populate);
            if (_trivia.currentQuestion != null) Populate();
        }
        Wire(answerButtonA, 0);
        Wire(answerButtonB, 1);
        Wire(answerButtonC, 2);
        Wire(answerButtonD, 3);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerHPChanged += OnPHP;
            GameManager.Instance.OnBossHPChanged += OnBHP;
        }
    }

    private void OnDisable()
    {
        if (_trivia != null) _trivia.onQuestionLoaded.RemoveListener(Populate);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerHPChanged -= OnPHP;
            GameManager.Instance.OnBossHPChanged -= OnBHP;
        }
    }

    private void Wire(Button b, int i)
    {
        if (!b) return;
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(() => { if (_trivia) _trivia.SubmitAnswer(i); });
    }

    private void Populate()
    {
        if (_trivia == null || _trivia.currentQuestion == null) return;
        var q = _trivia.currentQuestion;
        if (questionText) questionText.text = q.questionText;
        Label(answerButtonA, "A: " + q.options[0]);
        Label(answerButtonB, "B: " + q.options[1]);
        Label(answerButtonC, "C: " + q.options[2]);
        Label(answerButtonD, "D: " + q.options[3]);
    }

    private void Label(Button b, string t)
    {
        if (!b) return;
        var x = b.GetComponentInChildren<TextMeshProUGUI>();
        if (x) x.text = t;
    }

    private void OnPHP(int c, int m) { if (playerHPText) playerHPText.text = "HP: " + c + " / " + m; }
    private void OnBHP(int c, int m) { if (bossHPText) bossHPText.text = "Boss HP: " + c + " / " + m; }
}
