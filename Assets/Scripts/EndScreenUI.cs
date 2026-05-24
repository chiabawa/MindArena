using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EndScreenUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI questionsText;
    public TextMeshProUGUI accuracyText;
    public TextMeshProUGUI timeText;
    public Button restartButton;
    public Button mainMenuButton;
    public CanvasGroup canvasGroup;
    public RectTransform titleRT;

    private void OnEnable()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        }
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(() => GameManager.Instance.GoToMainMenu());
        }
        UpdateStats();
        StartCoroutine(FadeIn());
    }

    private void UpdateStats()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (questionsText != null)
            questionsText.text = "Questions Answered:  " + gm.questionsAnswered;

        if (accuracyText != null)
            accuracyText.text = "Accuracy:  " + Mathf.RoundToInt(gm.Accuracy) + "%";

        if (timeText != null)
        {
            float dur = gm.FightDuration;
            int mins = Mathf.FloorToInt(dur / 60f);
            int secs = Mathf.FloorToInt(dur % 60f);
            timeText.text = "Time:  " + mins + "m " + secs + "s";
        }
    }

    private IEnumerator FadeIn()
    {
        if (canvasGroup == null) yield break;
        float elapsed = 0, dur = 0.4f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / dur);
            canvasGroup.alpha = t;
            if (titleRT != null)
                titleRT.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, t);
            yield return null;
        }
        canvasGroup.alpha = 1;
        if (titleRT != null) titleRT.localScale = Vector3.one;
    }
}
