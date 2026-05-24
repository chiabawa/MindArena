using UnityEngine;

[System.Serializable]
public class QuestionData
{
    [TextArea(2, 5)]
    public string questionText;

    public string[] options = new string[4];

    public int correctIndex;

    public string majorCategory;

    [Range(1, 3)]
    public int difficulty = 1;

    public int damageOnCorrect = 25;
}
