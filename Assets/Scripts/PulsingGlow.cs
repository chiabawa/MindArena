using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Slowly pulses the alpha of an Image component for a breathing glow effect.
/// </summary>
public class PulsingGlow : MonoBehaviour
{
    public float minAlpha = 0.15f;
    public float maxAlpha = 0.4f;
    public float speed = 1.5f;

    private Image img;
    private Color baseColor;

    private void Start()
    {
        img = GetComponent<Image>();
        if (img != null) baseColor = img.color;
    }

    private void Update()
    {
        if (img == null) return;
        float t = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
        img.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
    }
}
