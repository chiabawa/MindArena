using UnityEngine;
using System.Collections.Generic;
using System.IO;

public static class QuestionLoader
{
    private static List<QuestionData> cachedQuestions;

    public static List<QuestionData> LoadAll()
    {
        if (cachedQuestions != null) return cachedQuestions;

        string path = Path.Combine(Application.streamingAssetsPath, "questions.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            var wrapper = JsonUtility.FromJson<QuestionListWrapper>(json);
            if (wrapper != null && wrapper.questions != null)
            {
                cachedQuestions = new List<QuestionData>();
                foreach (var jq in wrapper.questions)
                {
                    var qd = new QuestionData();
                    qd.questionText = jq.question;
                    qd.options = jq.options;
                    qd.correctIndex = jq.correct;
                    qd.majorCategory = jq.major;
                    qd.difficulty = jq.difficulty;
                    qd.damageOnCorrect = jq.difficulty >= 2 ? 35 : 25;
                    cachedQuestions.Add(qd);
                }
                Debug.Log("[QuestionLoader] Loaded " + cachedQuestions.Count + " questions from JSON.");
                return cachedQuestions;
            }
        }

        Debug.LogWarning("[QuestionLoader] JSON not found at: " + path);
        return new List<QuestionData>();
    }

    public static List<QuestionData> GetByMajor(string major)
    {
        var all = LoadAll();
        var result = new List<QuestionData>();
        foreach (var q in all)
            if (q.majorCategory == major)
                result.Add(q);
        return result;
    }

    public static void ClearCache()
    {
        cachedQuestions = null;
    }

    [System.Serializable]
    private class QuestionListWrapper
    {
        public JsonQuestion[] questions;
    }

    [System.Serializable]
    private class JsonQuestion
    {
        public string question;
        public string[] options;
        public int correct;
        public string major;
        public int difficulty;
    }
}
