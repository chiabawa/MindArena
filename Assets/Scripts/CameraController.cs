using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [Header("View Rotations (Local Euler Angles)")]
    public Vector3 bossViewRotation = new Vector3(0f, 0f, 0f);
    public Vector3 bookViewRotation = new Vector3(50f, -15f, 0f);   // look down at raised book
    public Vector3 attackViewRotation = new Vector3(0f, 20f, 0f);   // look at glove/right side

    [Header("Player Hands")]
    public GameObject playerHands;

    [Header("Transition Settings")]
    public float transitionSpeed = 4f;

    public enum CameraView { Boss, Book, Attack }
    public CameraView CurrentView { get; private set; } = CameraView.Boss;

    private Quaternion targetRotation;
    private Quaternion defaultRotation;
    private bool isTransitioning = false;
    private bool isTracking = false;

    public event System.Action OnTransitionComplete;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void Start()
    {
        defaultRotation = transform.localRotation;
        targetRotation = defaultRotation;

        // Auto-find leftHandGroup if not set
        if (leftHandGroup == null && playerHands != null)
        {
            var lh = playerHands.transform.Find("LeftHand");
            if (lh != null) leftHandGroup = lh;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void Update()
    {
        // Don't fight with TrackProjectile coroutine
        if (isTracking) return;

        float angle = Quaternion.Angle(transform.localRotation, targetRotation);
        if (angle > 0.1f)
        {
            isTransitioning = true;
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation, targetRotation, Time.deltaTime * transitionSpeed);
        }
        else if (isTransitioning)
        {
            transform.localRotation = targetRotation;
            isTransitioning = false;
            OnTransitionComplete?.Invoke();
        }
    }

    private void ApplyView(CameraView view)
    {
        CurrentView = view;
        Vector3 euler = bossViewRotation;
        if (view == CameraView.Book) euler = bookViewRotation;
        else if (view == CameraView.Attack) euler = attackViewRotation;
        targetRotation = defaultRotation * Quaternion.Euler(euler);
    }

    [Header("Book Raise Settings")]
    public Transform leftHandGroup;
    private Vector3 leftHandDefaultPos;
    private Quaternion leftHandDefaultRot;
    private bool handRaised = false;
    private Coroutine handRoutine;

    // Raised position: book comes up to fill the screen, tilted toward camera
    private Vector3 bookRaisedOffset = new Vector3(0.15f, 0.3f, 0.15f);
    private Vector3 bookRaisedRotAdd = new Vector3(-20f, -10f, 5f);

    public void LookAtBoss()  { LowerHand(); ApplyView(CameraView.Boss); }
    public void LookAtBook()  { RaiseHand(); ApplyView(CameraView.Book); }
    public void LookAtGlove() { LowerHand(); ApplyView(CameraView.Attack); }

    private void RaiseHand()
    {
        if (leftHandGroup == null) return;
        if (!handRaised)
        {
            leftHandDefaultPos = leftHandGroup.localPosition;
            leftHandDefaultRot = leftHandGroup.localRotation;
        }
        handRaised = true;
        if (handRoutine != null) StopCoroutine(handRoutine);

        Vector3 targetPos = leftHandDefaultPos + bookRaisedOffset;
        Quaternion targetRot = leftHandDefaultRot * Quaternion.Euler(bookRaisedRotAdd);
        handRoutine = StartCoroutine(AnimateHand(targetPos, targetRot, 0.6f));
    }

    private void LowerHand()
    {
        if (leftHandGroup == null || !handRaised) return;
        handRaised = false;
        if (handRoutine != null) StopCoroutine(handRoutine);
        handRoutine = StartCoroutine(AnimateHand(leftHandDefaultPos, leftHandDefaultRot, 0.4f));
    }

    private IEnumerator AnimateHand(Vector3 targetPos, Quaternion targetRot, float dur)
    {
        Vector3 startPos = leftHandGroup.localPosition;
        Quaternion startRot = leftHandGroup.localRotation;
        float elapsed = 0f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dur;
            float smooth = t * t * (3f - 2f * t);
            leftHandGroup.localPosition = Vector3.Lerp(startPos, targetPos, smooth);
            leftHandGroup.localRotation = Quaternion.Slerp(startRot, targetRot, smooth);
            yield return null;
        }
        leftHandGroup.localPosition = targetPos;
        leftHandGroup.localRotation = targetRot;
    }

    public void PlayAttackSequence(float attackHoldTime = 1.2f)
    {
        StartCoroutine(AttackRoutine(attackHoldTime));
    }

    private IEnumerator AttackRoutine(float holdTime)
    {
        ApplyView(CameraView.Attack);
        yield return new WaitForSeconds(0.5f + holdTime);
        ApplyView(CameraView.Book);
    }

    // Track a projectile — camera STAYS in place, only ROTATES to look at it
    private Quaternion savedRotation;

    public void TrackProjectile(Transform projectile, System.Action onDone = null)
    {
        StartCoroutine(TrackProjectileRoutine(projectile, onDone));
    }

    private IEnumerator TrackProjectileRoutine(Transform projectile, System.Action onDone)
    {
        savedRotation = transform.rotation;
        isTracking = true;

        while (projectile != null)
        {
            // Stay in place, just rotate to look at the projectile
            Vector3 dir = projectile.position - transform.position;
            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion lookRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 10f);
            }
            yield return null;
        }

        // Projectile gone — smoothly return to saved rotation
        isTracking = false;
        yield return SmoothReturnRotation();
        onDone?.Invoke();
    }

    public void ReturnToDefaultView(System.Action onDone = null)
    {
        StartCoroutine(ReturnDefaultRoutine(onDone));
    }

    private IEnumerator ReturnDefaultRoutine(System.Action onDone)
    {
        yield return SmoothReturnRotation();
        onDone?.Invoke();
    }

    private IEnumerator SmoothReturnRotation()
    {
        float duration = 0.6f;
        float elapsed = 0f;
        Quaternion startRot = transform.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float smooth = t * t * (3f - 2f * t);
            transform.rotation = Quaternion.Slerp(startRot, savedRotation, smooth);
            yield return null;
        }

        transform.rotation = savedRotation;
    }

    public void PlayScreenShake(float duration = 0.3f, float magnitude = 2f)
    {
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        Quaternion original = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float rx = Random.Range(-magnitude, magnitude);
            float ry = Random.Range(-magnitude, magnitude);
            transform.localRotation = original * Quaternion.Euler(rx, ry, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localRotation = original;
    }

    private void HandleStateChanged(GameState state)
    {
        bool inCombat = state == GameState.PlayerTurn || state == GameState.BossAttack;

        if (playerHands != null)
            playerHands.SetActive(inCombat);

        // During cinematic, camera is controlled by ArenaCinematic
        if (state == GameState.Cinematic)
            return;

        if (!inCombat)
        {
            ApplyView(CameraView.Boss);
            if (BookQuestionUI.Instance != null)
                BookQuestionUI.Instance.HideBook();
        }
        else if (state == GameState.PlayerTurn)
        {
            ApplyView(CameraView.Book);
            // BookQuestionUI.ShowBook() is called by TriviaController event
        }
    }
}
