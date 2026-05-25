using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Identity")]
    public string bossName = "The Examiner";

    [Header("Health")]
    public int maxHP = 200;
    public int currentHP = 200;

    [Header("Attack")]
    public int attackDamage = 10;
    public int hardModeAttackDamage = 20;

    [Header("Phase")]
    public int phaseThreshold = 40;  // Phase 3 hard mode at HP 40
    public bool isInHardMode = false;

    [Header("Dodge Settings")]
    public float dodgeDistance = 3f;
    public float dodgeSpeed = 8f;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private bool isDodging = false;
    private bool isDead = false;

    public bool IsAlive => currentHP > 0;

    private void Start()
    {
        originalPosition = transform.position;
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (isDodging || isDead) return;
        // Gentle idle bob — boss slowly floats up and down
        float bob = Mathf.Sin(Time.time * 1.2f) * 0.08f;
        transform.position = originalPosition + Vector3.up * bob;
        // Subtle rotation
        float rot = Mathf.Sin(Time.time * 0.5f) * 2f;
        transform.rotation = Quaternion.Euler(0, 180 + rot, 0);
    }

    public void TakeDamage(int amount)
    {
        currentHP = Mathf.Max(0, currentHP - amount);
        CheckPhase();
    }

    private void CheckPhase()
    {
        if (!isInHardMode && currentHP <= phaseThreshold)
        {
            isInHardMode = true;
        }
    }

    public int GetAttackDamage()
    {
        // Check GameManager's BossHP directly — it's the source of truth
        if (GameManager.Instance != null && GameManager.Instance.BossHP <= 40)
            return hardModeAttackDamage;
        return attackDamage;
    }

    public void ResetBoss()
    {
        currentHP = maxHP;
        isInHardMode = false;
        isDead = false;
        transform.position = originalPosition;
        transform.localScale = originalScale;
        // Reset renderer visibility
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = true;
    }

    /// <summary>
    /// Death sequence: flash white, scale down, spawn sparks, over 1.5s.
    /// Call this instead of immediately transitioning to Victory.
    /// </summary>
    public IEnumerator DeathSequence()
    {
        isDead = true;
        SFXManager.Instance?.PlayHit();

        // Flash all renderers white
        var renderers = GetComponentsInChildren<Renderer>();
        var originalColors = new System.Collections.Generic.Dictionary<Renderer, Color>();
        foreach (var r in renderers)
        {
            if (r.material.HasProperty("_BaseColor"))
            {
                originalColors[r] = r.material.GetColor("_BaseColor");
                r.material.SetColor("_BaseColor", Color.white);
            }
        }

        yield return new WaitForSeconds(0.15f);

        // Restore colors then scale down with spark bursts
        foreach (var r in renderers)
        {
            if (originalColors.ContainsKey(r))
                r.material.SetColor("_BaseColor", originalColors[r]);
        }

        // Spawn sparks burst
        SpawnSparks(transform.position + Vector3.up * 2f, 12, new Color(0.9f, 0.7f, 0.2f));

        // Scale down over 1.5s
        float elapsed = 0;
        while (elapsed < 1.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 1.5f;
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            // Periodic spark bursts
            if (Mathf.FloorToInt(t * 4) > Mathf.FloorToInt((t - Time.deltaTime / 1.5f) * 4))
                SpawnSparks(transform.position + Vector3.up * 1.5f, 6, new Color(0.9f, 0.7f, 0.2f));
            yield return null;
        }

        transform.localScale = Vector3.zero;
    }

    // Boss receives a hit — flash effect
    public void ReceiveHit()
    {
        StartCoroutine(HitFlashRoutine());
        // Spawn gold hit sparks at boss position
        SpawnSparks(transform.position + Vector3.up * 2f, 8, new Color(0.9f, 0.7f, 0.2f));
    }

    private IEnumerator HitFlashRoutine()
    {
        if (isDead) yield break;
        Vector3 orig = transform.localScale;
        transform.localScale = orig * 1.15f;
        yield return new WaitForSeconds(0.1f);
        transform.localScale = orig * 0.9f;
        yield return new WaitForSeconds(0.08f);
        transform.localScale = orig;
    }

    /// <summary>Spawn simple spark particles at a world position.</summary>
    public static void SpawnSparks(Vector3 position, int count, Color color)
    {
        for (int i = 0; i < count; i++)
        {
            var spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "Spark";
            spark.transform.position = position;
            spark.transform.localScale = Vector3.one * Random.Range(0.05f, 0.15f);
            Object.Destroy(spark.GetComponent<Collider>());

            var r = spark.GetComponent<Renderer>();
            r.material.SetColor("_BaseColor", color);
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", color * 2f);

            var rb = spark.AddComponent<Rigidbody>();
            rb.useGravity = true;
            rb.mass = 0.01f;
            rb.linearVelocity = new Vector3(
                Random.Range(-3f, 3f),
                Random.Range(2f, 6f),
                Random.Range(-3f, 3f)
            );

            Object.Destroy(spark, 1.5f);
        }
    }

    // Boss dodges sideways
    public void DodgeAttack()
    {
        if (!isDodging)
            StartCoroutine(DodgeRoutine());
    }

    private IEnumerator DodgeRoutine()
    {
        isDodging = true;
        // Pick random direction (left or right)
        float dir = (Random.value > 0.5f) ? 1f : -1f;
        Vector3 dodgeTarget = originalPosition + Vector3.right * dodgeDistance * dir;

        // Move to dodge position
        float elapsed = 0f;
        Vector3 start = transform.position;
        float dodgeDur = dodgeDistance / dodgeSpeed;

        while (elapsed < dodgeDur)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, dodgeTarget, elapsed / dodgeDur);
            yield return null;
        }

        // Hold dodge position briefly
        yield return new WaitForSeconds(0.3f);

        // Return to original
        elapsed = 0f;
        start = transform.position;
        while (elapsed < dodgeDur)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, originalPosition, elapsed / dodgeDur);
            yield return null;
        }

        transform.position = originalPosition;
        isDodging = false;
    }

    // Boss spawns a counter projectile toward the player
    public MagicProjectile ThrowCounterAttack(Vector3 playerPos)
    {
        Vector3 dirToPlayer = (playerPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + Vector3.up * 1.5f + dirToPlayer * 1f;
        return MagicProjectile.Spawn(spawnPos, playerPos, false, 20f);
    }
}
