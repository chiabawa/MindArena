using UnityEngine;
using System.IO;
using System.Collections;

/// <summary>
/// Attach to GameManager. Auto-captures Game View screenshots at each state change.
/// Press F12 for manual capture.
/// </summary>
public class ThesisCapture : MonoBehaviour
{
    private int shotIndex = 0;
    private bool ready = false;

    private void Awake()
    {
        string fullDir = Path.Combine(Application.dataPath, "Screenshots", "Thesis");
        if (!Directory.Exists(fullDir)) Directory.CreateDirectory(fullDir);
    }

    private IEnumerator Start()
    {
        // Wait a frame for GameManager.Instance to be set
        yield return null;

        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += OnStateChanged;

        ready = true;
        Debug.Log("[ThesisCapture] Ready. F12 = manual capture. Auto-capture on state change.");

        // Capture initial Main Menu
        yield return new WaitForSeconds(0.5f);
        yield return CaptureEndOfFrame("MainMenu");
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

private void Update()
    {
        if (!ready) return;
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;

        // F12 — manual screenshot
        if (kb.f12Key.wasPressedThisFrame)
            StartCoroutine(CaptureEndOfFrame("Manual"));

        // V — skip to Victory screen (debug)
        if (kb.vKey.wasPressedThisFrame && GameManager.Instance != null)
            GameManager.Instance.DamageBoss(GameManager.Instance.BossHP);

        // G — skip to Game Over screen (debug)
        if (kb.gKey.wasPressedThisFrame && GameManager.Instance != null)
            GameManager.Instance.DamagePlayer(GameManager.Instance.PlayerHP);
    }

    private void OnStateChanged(GameState state)
    {
        StartCoroutine(CaptureAfterDelay(state.ToString(), 0.5f));
    }

    private IEnumerator CaptureAfterDelay(string label, float delay)
    {
        yield return new WaitForSeconds(delay);
        yield return CaptureEndOfFrame(label);
    }

    private IEnumerator CaptureEndOfFrame(string label)
    {
        yield return new WaitForEndOfFrame();

        shotIndex++;
        string filename = string.Format("GameView_{0:D2}_{1}.png", shotIndex, label);
        // ScreenCapture path is relative to project root
        ScreenCapture.CaptureScreenshot("Assets/Screenshots/Thesis/" + filename, 2);
        Debug.Log("[ThesisCapture] Saved: " + filename);
    }
}
