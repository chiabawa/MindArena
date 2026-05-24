using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject settingsPanel;

    [Header("Main Panel Buttons")]
    public Button startButton;
    public Button settingsButton;
    public Button quitButton;

    private void Start()
    {
        if (startButton)
            startButton.onClick.AddListener(() => GameManager.Instance.StartGame());

        if (settingsButton)
            settingsButton.onClick.AddListener(ShowSettings);

        if (quitButton)
            quitButton.onClick.AddListener(() =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

        ShowMain();
    }

    public void ShowMain()
    {
        if (mainPanel) mainPanel.SetActive(true);
        if (settingsPanel) settingsPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        if (mainPanel) mainPanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(true);
    }
}
