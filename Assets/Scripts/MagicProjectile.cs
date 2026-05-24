using UnityEngine;
using System;

public class MagicProjectile : MonoBehaviour
{
    public float speed = 15f;
    public Vector3 targetPos;
    public bool isPlayerProjectile = true;
    public Color trailColor = new Color(0.1f, 0.6f, 1f);

    public event Action OnReachedTarget;

    private TrailRenderer trail;
    private Light glow;
    private bool alive = true;
    private float lifetime = 0f;
    private const float MAX_LIFETIME = 4f;

    public static MagicProjectile Spawn(Vector3 start, Vector3 target, bool isPlayer, float speed = 15f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = isPlayer ? "PlayerProjectile" : "BossProjectile";
        go.transform.position = start;
        go.transform.localScale = Vector3.one * (isPlayer ? 0.3f : 0.5f);

        // Remove collider (we handle hit detection manually)
        var col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);

        // Material
        var rend = go.GetComponent<Renderer>();
        var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        Color c = isPlayer ? new Color(0.2f, 0.6f, 1f) : new Color(1f, 0.2f, 0.1f);
        mat.SetColor("_BaseColor", c * 2f);
        rend.material = mat;

        // Trail
        var trail = go.AddComponent<TrailRenderer>();
        trail.startWidth = isPlayer ? 0.2f : 0.35f;
        trail.endWidth = 0.02f;
        trail.time = 0.5f;
        trail.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        trail.material.SetColor("_BaseColor", c * 1.5f);
        trail.startColor = c;
        trail.endColor = new Color(c.r, c.g, c.b, 0f);

        // Glow light
        var glowObj = new GameObject("Glow");
        glowObj.transform.SetParent(go.transform);
        glowObj.transform.localPosition = Vector3.zero;
        var light = glowObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = c;
        light.intensity = isPlayer ? 8f : 15f;
        light.range = isPlayer ? 5f : 8f;

        // Component
        var proj = go.AddComponent<MagicProjectile>();
        proj.targetPos = target;
        proj.isPlayerProjectile = isPlayer;
        proj.speed = speed;
        proj.trailColor = c;
        proj.trail = trail;
        proj.glow = light;

        return proj;
    }

    private void Update()
    {
        if (!alive) return;

        lifetime += Time.deltaTime;
        if (lifetime > MAX_LIFETIME)
        {
            alive = false;
            OnReachedTarget?.Invoke();
            Destroy(gameObject, 0.1f);
            return;
        }

        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

        float dist = Vector3.Distance(transform.position, targetPos);
        if (dist < 0.5f)
        {
            alive = false;
            OnReachedTarget?.Invoke();
            Destroy(gameObject, 0.5f);
        }
    }
}
