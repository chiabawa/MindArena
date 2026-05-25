using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── STATE ──────────────────────────────────────
    public event System.Action<GameState> OnStateChanged;

    private GameState _currentState;
    public GameState CurrentState
    {
        get => _currentState;
        private set { _currentState = value; OnStateChanged?.Invoke(_currentState); }
    }

    // ── HP ─────────────────────────────────────────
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
        // Visual feedback on the boss
        var boss = FindFirstObjectByType<BossController>();
        if (boss != null)
        {
            boss.ReceiveHit();
            DamagePopup.Create(
                boss.transform.position + Vector3.up * 2.5f,
                amount,
                new Color(1f, 0.9f, 0.2f));
        }
        if (BossHP <= 0) CurrentState = GameState.Victory;
    }

    // ── MAJOR ──────────────────────────────────────
    public string SelectedMajor { get; private set; } = "Computer Science";

    public void ChooseMajor(string major)
    {
        SelectedMajor = major;
        CurrentState  = GameState.Cinematic;
    }

    // ── STATS ──────────────────────────────────────
    public int questionsAnswered { get; private set; }
    private int correctAnswers;
    private float fightStartTime;

    public float Accuracy      => questionsAnswered > 0 ? (float)correctAnswers / questionsAnswered * 100f : 0f;
    public float FightDuration => Time.time - fightStartTime;

    public void AnswerCorrect()
    {
        questionsAnswered++;
        correctAnswers++;
        DamageBoss(20);
        // No boss retaliation on correct answers — go to next question
        StartCoroutine(DelayedNextTurn(0.8f));
    }

    private System.Collections.IEnumerator DelayedNextTurn(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (PlayerHP > 0 && BossHP > 0)
            CurrentState = GameState.PlayerTurn;
    }

    public void AnswerWrong()
    {
        questionsAnswered++;
        CurrentState = GameState.BossAttack;
    }

    // ── FLOW ───────────────────────────────────────
    public void StartGame()    => CurrentState = GameState.SelectMajor;
    public void GoToMainMenu() => CurrentState = GameState.MainMenu;
public void RestartGame()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0)
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.name);
    }

    public void BeginBattle()
    {
        fightStartTime    = Time.time;
        questionsAnswered = 0;
        correctAnswers    = 0;
        SetPlayerHP(100, 100);
        SetBossHP(200, 200);
        CurrentState = GameState.PlayerTurn;
    }

    public void BossAttackDone()
    {
        if (PlayerHP > 0 && BossHP > 0)
            CurrentState = GameState.PlayerTurn;
    }

    // ── STARTUP ────────────────────────────────────
    private void Start()
    {
        OnStateChanged += OnGameStateChanged;
        CurrentState = GameState.MainMenu;
    }

private void OnGameStateChanged(GameState state)
    {
        if (state == GameState.Cinematic)
        {
            var ac = ArenaCinematic.Instance;
            if (ac != null) ac.PlayIntroCinematic();
            else CurrentState = GameState.PlayerTurn;
        }
        else if (state == GameState.PlayerTurn)
        {
            // Wait one frame so UIManager can activate BattleScreen
            // and BookQuestionUI can subscribe before the question fires
            StartCoroutine(LoadQuestionNextFrame());
        }
        else if (state == GameState.BossAttack)
        {
            StartCoroutine(DoBossAttack());
        }
    }

private System.Collections.IEnumerator DoBossAttack()
    {
        var boss   = FindFirstObjectByType<BossController>();
        var player = FindFirstObjectByType<PlayerStats>();
        var cam    = CameraController.Instance;

        // ── STEP 1: Player shoots first (same as correct-answer flow) ──
        if (boss != null)
        {
            // Shift to glove/attack view so the hand is visible
            if (cam != null) cam.LookAtGlove();
            yield return new WaitForSeconds(0.35f);

            // Spawn from camera forward (matches BookQuestionUI.PlayShootSequence)
            Vector3 playerSpawnPos = Camera.main != null
                ? Camera.main.transform.position + Camera.main.transform.forward * 1.2f
                : boss.transform.position + Vector3.back * 5f + Vector3.up;
            Vector3 bossTargetPos = boss.transform.position + Vector3.up * 2f;

            MagicProjectile playerProj = MagicProjectile.Spawn(playerSpawnPos, bossTargetPos, true, 15f);
            SFXManager.Instance?.PlayFire();

            // Camera tracks the projectile
            if (cam != null && playerProj != null) cam.TrackProjectile(playerProj.transform);

            // Wait for it to reach the boss
            bool playerProjHit = false;
            if (playerProj != null) playerProj.OnReachedTarget += () => playerProjHit = true;
            float elapsed = 0f;
            while (!playerProjHit && elapsed < 5f)
            {
                if (playerProj == null) break;
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        // ── STEP 2: Boss reacts and fires back ──
        if (cam != null) cam.LookAtBoss();
        yield return new WaitForSeconds(0.4f);

        MagicProjectile proj = null;
        if (boss != null && player != null)
            proj = boss.ThrowCounterAttack(player.transform.position);

        SFXManager.Instance?.PlayFire();

        // Wait for the boss projectile to reach the player
        if (proj != null)
        {
            bool hit = false;
            proj.OnReachedTarget += () => hit = true;
            float elapsed = 0f;
            while (!hit && elapsed < 5f)
            {
                if (proj == null) break;
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(1.5f);
        }

        // ── STEP 3: Impact on player ──
        SFXManager.Instance?.PlayHit();
        int dmg = (boss != null) ? boss.GetAttackDamage() : 10;
        DamagePlayer(dmg);

        cam?.PlayScreenShake(0.3f, 2f);

        if (player != null)
        {
            DamagePopup.Create(
                player.transform.position + Vector3.up * 2f,
                dmg,
                new Color(1f, 0.2f, 0.2f));
            BossController.SpawnSparks(
                player.transform.position + Vector3.up * 1f,
                6,
                new Color(1f, 0.15f, 0.15f));
        }

        var hud = FindFirstObjectByType<BattleHUD>();
        if (hud != null) hud.ShowPlayerDamageFlash();

        yield return new WaitForSeconds(0.6f);

        if (_currentState == GameState.BossAttack && PlayerHP > 0 && BossHP > 0)
            CurrentState = GameState.PlayerTurn;
    }

private System.Collections.IEnumerator LoadQuestionNextFrame()
    {
        yield return null;
        var trivia = GetComponent<TriviaController>();
        if (trivia != null)
            trivia.LoadNextQuestion();
        else
            Debug.LogWarning("[GameManager] TriviaController not found on this GameObject!");
    }


}
