using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Spawns slow-moving cyan data particles across the screen as a UI overlay.
/// Attach to a RectTransform that covers the full screen.
/// </summary>
public class MenuParticles : MonoBehaviour
{
    [Header("Settings")]
    public int particleCount = 100;
    public Color particleColor = new Color(0.9f, 0.7f, 0.3f, 0.3f);
    public float minSpeed = 3f;
    public float maxSpeed = 15f;
    public float minSize = 1f;
    public float maxSize = 7f;

    private RectTransform rt;
    private RectTransform[] particles;
    private float[] speeds;
    private float[] driftX;

    private void Start()
    {
        rt = GetComponent<RectTransform>();
        particles = new RectTransform[particleCount];
        speeds = new float[particleCount];
        driftX = new float[particleCount];

        for (int i = 0; i < particleCount; i++)
        {
            var go = new GameObject("P", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            go.layer = gameObject.layer;

            var prt = go.GetComponent<RectTransform>();
            float size = Random.Range(minSize, maxSize);
            prt.sizeDelta = new Vector2(size, size);
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.zero;

            // Random start position — biased toward right side for composition
            float screenW = rt.rect.width > 0 ? rt.rect.width : 1920;
            float screenH = rt.rect.height > 0 ? rt.rect.height : 1080;
            // 60% of particles spawn in the right half, 40% in left
            float xBias = (Random.value < 0.6f) ? Random.Range(screenW * 0.4f, screenW) : Random.Range(0, screenW);
            prt.anchoredPosition = new Vector2(xBias, Random.Range(0, screenH));

            var img = go.GetComponent<Image>();
            // Most particles dim, some distinctly bright
            float alpha;
            if (Random.value > 0.85f)
                alpha = Random.Range(0.4f, 0.7f); // 15% are bright/glowing
            else
                alpha = Random.Range(0.08f, 0.3f); // 85% are subtle
            img.color = new Color(particleColor.r, particleColor.g, particleColor.b, alpha);

            particles[i] = prt;
            speeds[i] = Random.Range(minSpeed, maxSpeed);
            driftX[i] = Random.Range(-3f, 3f);
        }
    }

    private void Update()
    {
        float screenH = rt.rect.height > 0 ? rt.rect.height : 1080;
        float screenW = rt.rect.width > 0 ? rt.rect.width : 1920;

        for (int i = 0; i < particleCount; i++)
        {
            if (particles[i] == null) continue;
            var pos = particles[i].anchoredPosition;
            pos.y += speeds[i] * Time.deltaTime;
            pos.x += driftX[i] * Time.deltaTime;

            // Wrap around
            if (pos.y > screenH + 10)
            {
                pos.y = -10;
                pos.x = Random.Range(0, screenW);
            }

            particles[i].anchoredPosition = pos;
        }
    }
}
