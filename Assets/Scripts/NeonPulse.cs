using UnityEngine;

/// <summary>
/// Slowly pulses the emission intensity of all child renderers.
/// Attach to ArenaRoot or a neon ring parent.
/// </summary>
public class NeonPulse : MonoBehaviour
{
    public float speed = 0.8f;
    public float minIntensity = 0.6f;
    public float maxIntensity = 1.3f;

    private Renderer[] renderers;
    private Color[] baseColors;

    private void Start()
    {
        // Find all renderers with unlit materials (neon rings)
        renderers = GetComponentsInChildren<Renderer>();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].sharedMaterial != null && renderers[i].sharedMaterial.HasProperty("_BaseColor"))
                baseColors[i] = renderers[i].sharedMaterial.GetColor("_BaseColor");
            else
                baseColors[i] = Color.white;
        }
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, t);

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || renderers[i].material == null) continue;
            if (!renderers[i].material.HasProperty("_BaseColor")) continue;
            renderers[i].material.SetColor("_BaseColor", baseColors[i] * intensity);
        }
    }
}
