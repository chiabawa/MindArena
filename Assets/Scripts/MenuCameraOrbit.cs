using UnityEngine;

/// <summary>
/// Slow orbiting camera for the main menu. Looks at the boss platform
/// while gently circling. Disables itself when game leaves MainMenu state.
/// </summary>
public class MenuCameraOrbit : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Vector3 target = new Vector3(0, 2f, 14f);  // Boss platform center
    public float radius = 12f;
    public float height = 3.5f;
    public float orbitSpeed = 0.03f;  // Very slow — full rotation in ~200s
    public float startAngle = 200f;   // Start behind-left of boss

    private float angle;
    private bool active = true;
    private Vector3 savedPos;
    private Quaternion savedRot;

    private void Start()
    {
        angle = startAngle;
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.MainMenu)
        {
            active = true;
            angle = startAngle;
        }
        else
        {
            if (active)
            {
                // Restore camera to gameplay position
                active = false;
            }
        }
    }

    private void LateUpdate()
    {
        if (!active) return;
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.MainMenu) return;

        angle += orbitSpeed * Time.deltaTime * 360f;
        float rad = angle * Mathf.Deg2Rad;

        Vector3 pos = target + new Vector3(
            Mathf.Sin(rad) * radius,
            height,
            Mathf.Cos(rad) * radius
        );

        transform.position = pos;
        transform.LookAt(target + Vector3.up * 1f);
    }
}
