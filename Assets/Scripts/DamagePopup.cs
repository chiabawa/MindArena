using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Self-contained floating damage number. No prefab needed — spawned fully in code.
/// Call DamagePopup.Create(...) to spawn one at a world position.
/// </summary>
public class DamagePopup : MonoBehaviour
{
    private TextMeshPro _tmp;
    private const float Duration = 1.2f;

    /// <summary>Spawn a floating damage number at worldPos.</summary>
    public static void Create(Vector3 worldPos, int amount, Color color)
    {
        var go = new GameObject("DamagePopup");
        go.transform.position = worldPos;
        var popup = go.AddComponent<DamagePopup>();
        popup.Init(amount, color);
    }

    private void Init(int amount, Color color)
    {
        _tmp                  = gameObject.AddComponent<TextMeshPro>();
        _tmp.text             = "-" + amount;
        _tmp.fontSize         = 5f;
        _tmp.color            = color;
        _tmp.alignment        = TextAlignmentOptions.Center;
        _tmp.fontStyle        = FontStyles.Bold;
        _tmp.sortingOrder     = 10;
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        float elapsed = 0f;
        Vector3 startPos   = transform.position;
        Color   startColor = _tmp.color;

        while (elapsed < Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / Duration;

            // Float upward
            transform.position = startPos + Vector3.up * (2.5f * t);

            // Always face the camera
            if (Camera.main != null)
                transform.forward = Camera.main.transform.forward;

            // Stay solid for first half, fade out in second half
            float alpha = t < 0.5f ? 1f : 1f - ((t - 0.5f) / 0.5f);
            _tmp.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}
