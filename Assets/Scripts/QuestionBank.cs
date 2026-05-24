using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "QuestionBank", menuName = "MindArena/QuestionBank")]
public class QuestionBank : ScriptableObject
{
    public List<QuestionData> questions = new List<QuestionData>();

    public List<QuestionData> GetByMajor(string major)
    {
        var result = new List<QuestionData>();
        foreach (var q in questions)
            if (q.majorCategory == major)
                result.Add(q);
        return result;
    }

    public QuestionData GetRandom(string major)
    {
        var pool = GetByMajor(major);
        if (pool.Count == 0) return null;
        return pool[UnityEngine.Random.Range(0, pool.Count)];
    }
}
