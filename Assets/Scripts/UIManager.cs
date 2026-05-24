using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject mainMenuScreen;
    public GameObject selectMajorScreen;
    public GameObject battleScreen;
    public GameObject victoryScreen;
    public GameObject gameOverScreen;

private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += OnStateChanged;
            // Sync to whatever state GameManager already set before we subscribed
            OnStateChanged(GameManager.Instance.CurrentState);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState newState)
    {
        if (mainMenuScreen)    mainMenuScreen.SetActive(false);
        if (selectMajorScreen) selectMajorScreen.SetActive(false);
        if (battleScreen)      battleScreen.SetActive(false);
        if (victoryScreen)     victoryScreen.SetActive(false);
        if (gameOverScreen)    gameOverScreen.SetActive(false);

        if (newState == GameState.MainMenu && mainMenuScreen)           mainMenuScreen.SetActive(true);
        else if (newState == GameState.SelectMajor && selectMajorScreen) selectMajorScreen.SetActive(true);
        else if (newState == GameState.PlayerTurn && battleScreen)       battleScreen.SetActive(true);
        else if (newState == GameState.BossAttack && battleScreen)       battleScreen.SetActive(true);
        else if (newState == GameState.Victory && victoryScreen)         victoryScreen.SetActive(true);
        else if (newState == GameState.GameOver && gameOverScreen)       gameOverScreen.SetActive(true);
    }
}
