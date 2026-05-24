using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
        // ══════════════════════════════════════════════
    //  SINGLETON
    // ══════════════════════════════════════════════
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ══════════════════════════════════════════════
    //  STATE
    // ══════════════════════════════════════════════
    public event System.Action<GameState> OnStateChanged;

    private GameState _currentState;
    public GameState CurrentState
    {
        get => _currentState;
        private set
        {
            _currentState = value;
            OnStateChanged?.Invoke(_currentState);
        }
    }

    // ══════════════════════════════════════════════
    //  HP
    // ══════════════════════════════════════════════
    public int PlayerHP    { get; private set; } = 100;
    public int PlayerMaxHP { get; private set; } = 100;
    public int BossHP      { get; private set; } = 200;
    public int BossMaxHP   { get; private set; } = 200;

    public event System.Action<int, int> OnPlayerHPChanged;
    public event System.Action<int, int> OnBossHPChanged;

    public void SetPlayerHP(int current, int max)
    {
        PlayerHP    = Mathf.Clamp(current, 0, max);
        PlayerMaxHP = max;
        OnPlayerHPChanged?.Invoke(PlayerHP, PlayerMaxHP);
    }

    public void SetBossHP(int current, int max)
    {
        BossHP    = Mathf.Clamp(current, 0, max);
        BossMaxHP = max;
        OnBossHPChanged?.Invoke(BossHP, BossMaxHP);
    }

    public void DamagePlayer(int amount)
    {
        SetPlayerHP(PlayerHP - amount, PlayerMaxHP);
        if (PlayerHP <= 0) CurrentState = GameState.GameOver;
    }

    public void DamageBoss(int amount)
    {
        SetBossHP(BossHP - amount, BossMaxHP);
        if (BossHP <= 0) CurrentState = GameState.Victory;
    }

    // ══════════════════════════════════════════════
    //  MAJOR
    // ══════════════════════════════════════════════
    public string SelectedMajor { get; private set; } = "Computer Science";

    public void ChooseMajor(string major)
    {
        SelectedMajor = major;
        CurrentState  = GameState.Cinematic;
    }

    // ══════════════════════════════════════════════
    //  STATS
    // ══════════════════════════════════════════════
    public int questionsAnswered { get; private set; }
    private int correctAnswers;
    private float fightStartTime;

    public float Accuracy      => questionsAnswered > 0 ? (float)correctAnswers / questionsAnswered * 100f : 0f;
    public float FightDuration => Time.time - fightStartTime;

    public void AnswerCorrect()
    {
        questionsAnswered++;
        correctAnswers++;
        int dmg = 20;
        DamageBoss(dmg);
        CurrentState = GameState.BossAttack;
    }

    public void AnswerWrong()
    {
        questionsAnswered++;
        CurrentState = GameState.BossAttack;
    }

    // ══════════════════════════════════════════════
    //  FLOW
    // ══════════════════════════════════════════════
    public void StartGame()
    {
        CurrentState = GameState.SelectMajor;
    }

    public void BeginBattle()
    {
        fightStartTime = Time.time;
        SetPlayerHP(100, 100);
        SetBossHP(200, 200);
        questionsAnswered = 0;
        correctAnswers    = 0;
        CurrentState      = GameState.PlayerTurn;
    }

    public void BossAttackDone()
    {
        if (PlayerHP > 0 && BossHP > 0)
            CurrentState = GameState.PlayerTurn;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        CurrentState = GameState.MainMenu;
    }

    private void Start()
    {
        CurrentState = GameState.MainMenu;
    }
}
