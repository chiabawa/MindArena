using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class TriviaController : MonoBehaviour
{
    [Header("Fallback (if JSON not found)")]
    public QuestionBank questionBank;

    [Header("Current Question")]
    public QuestionData currentQuestion;

    [Header("Events")]
    public UnityEvent onQuestionLoaded;
    public UnityEvent onCorrectAnswer;
    public UnityEvent onWrongAnswer;

    private List<QuestionData> askedQuestions = new List<QuestionData>();

    public void ResetTrivia()
    {
        askedQuestions.Clear();
        currentQuestion = null;
    }

    public void LoadNextQuestion()
    {
        string major = GameManager.Instance.SelectedMajor;

        // Try JSON first, fallback to ScriptableObject
        var pool = QuestionLoader.GetByMajor(major);

        if (pool.Count == 0 && questionBank != null)
        {
            pool = questionBank.GetByMajor(major);
            Debug.Log("[TriviaController] Using ScriptableObject fallback.");
        }

        if (pool.Count == 0)
        {
            Debug.LogWarning("[TriviaController] No questions for major: " + major);
            return;
        }

        // Pick difficulty based on boss HP percentage
        int targetDifficulty = GetDifficultyFromBossHP();

        // Filter by difficulty + not already asked
        var available = new List<QuestionData>();
        foreach (var q in pool)
            if (!askedQuestions.Contains(q) && q.difficulty == targetDifficulty)
                available.Add(q);

        // If no questions at that difficulty, try any difficulty not asked
        if (available.Count == 0)
        {
            foreach (var q in pool)
                if (!askedQuestions.Contains(q))
                    available.Add(q);
        }

        // If all asked, reset
        if (available.Count == 0)
        {
            askedQuestions.Clear();
            available = pool;
        }

        currentQuestion = available[Random.Range(0, available.Count)];
        askedQuestions.Add(currentQuestion);

        Debug.Log("[TriviaController] Question: " + currentQuestion.questionText);
        onQuestionLoaded.Invoke();
    }

    public void SubmitAnswer(int chosenIndex)
    {
        if (currentQuestion == null)
        {
            Debug.LogWarning("[TriviaController] No current question!");
            return;
        }

        if (chosenIndex == currentQuestion.correctIndex)
        {
            Debug.Log("[TriviaController] Correct!");
            onCorrectAnswer.Invoke();
            GameManager.Instance.AnswerCorrect();
        }
        else
        {
            Debug.Log("[TriviaController] Wrong! Correct was: " + currentQuestion.correctIndex);
            onWrongAnswer.Invoke();
            GameManager.Instance.AnswerWrong();
        }

        currentQuestion = null;
    }

    private int GetDifficultyFromBossHP()
    {
        if (GameManager.Instance == null) return 1;
        int bossHP = GameManager.Instance.BossHP;

        // Strict 3-phase system — no mixing
        // Phase 1 (Easy):   Boss HP 200-101 → D1 only (5 questions)
        // Phase 2 (Medium): Boss HP 100-41  → D2 only (3 questions)
        // Phase 3 (Hard):   Boss HP 40-0    → D3 only (2 questions)
        if (bossHP > 100) return 1;
        if (bossHP > 40)  return 2;
        return 3;
    }
}
