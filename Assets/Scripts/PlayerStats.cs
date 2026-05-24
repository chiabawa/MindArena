using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Identity")]
    public string playerName = "Student";
    public string selectedMajor = "";

    [Header("Health")]
    public int maxHP = 100;
    public int currentHP = 100;

    [Header("Attack")]
    public int baseAttackDamage = 25;
    public int majorBonusDamage = 10;

    [Header("Score")]
    public int correctAnswers = 0;
    public int wrongAnswers = 0;
    public int totalScore = 0;
    public int pointsPerCorrectAnswer = 100;

    public bool IsAlive => currentHP > 0;

    public int GetAttackDamage()
    {
        return baseAttackDamage + majorBonusDamage;
    }

    public void TakeDamage(int amount)
    {
        currentHP = Mathf.Max(0, currentHP - amount);
        Debug.Log("[PlayerStats] HP: " + currentHP + "/" + maxHP);
    }

    public void OnCorrectAnswer(int damage)
    {
        correctAnswers++;
        totalScore += pointsPerCorrectAnswer;
        Debug.Log("[PlayerStats] Correct! Score: " + totalScore);
    }

    public void OnWrongAnswer()
    {
        wrongAnswers++;
        Debug.Log("[PlayerStats] Wrong. Total wrong: " + wrongAnswers);
    }

    public void ResetStats()
    {
        currentHP = maxHP;
        correctAnswers = 0;
        wrongAnswers = 0;
        totalScore = 0;
        selectedMajor = "";
    }
}
