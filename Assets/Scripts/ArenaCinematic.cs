using UnityEngine;
using System.Collections;

public class ArenaCinematic : MonoBehaviour
{
    public static ArenaCinematic Instance { get; private set; }

    [Header("Camera Path")]
    public Vector3 startPosition = new Vector3(0f, 20f, -30f);
    public Vector3 startRotation = new Vector3(30f, 0f, 0f);
    public float cameraMoveDuration = 3f;

    [Header("Boss Entrance")]
    public GameObject bossCharacter;
    public float bossRiseHeight = 3f;
    public float bossRiseDuration = 1.5f;

    [Header("Timing")]
    public float pauseBeforeBoss = 0.5f;
    public float pauseAfterBoss = 1f;

    private Vector3 finalCamPos;
    private Quaternion finalCamRot;

    public event System.Action OnCinematicComplete;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public void PlayIntroCinematic()
    {
        if (bossCharacter == null)
        {
            var boss = GameObject.Find("BossCharacter");
            if (boss != null) bossCharacter = boss;
        }
        StartCoroutine(IntroCinematicRoutine());
    }

    private IEnumerator IntroCinematicRoutine()
    {
        var cam = Camera.main;
        if (cam == null) yield break;

        // Store where the camera should end up (gameplay position)
        finalCamPos = cam.transform.position;
        finalCamRot = cam.transform.rotation;

        // Hide player hands during cinematic
        var cc = CameraController.Instance;
        if (cc != null && cc.playerHands != null)
            cc.playerHands.SetActive(false);

        // Hide boss initially
        Vector3 bossStartPos = Vector3.zero;
        if (bossCharacter != null)
        {
            bossStartPos = bossCharacter.transform.position;
            bossCharacter.transform.position = bossStartPos + Vector3.down * bossRiseHeight;
            bossCharacter.SetActive(false);
        }

        // Move camera to start position (high above, looking down)
        cam.transform.position = startPosition;
        cam.transform.rotation = Quaternion.Euler(startRotation);

        // Phase 1: Camera swoops into the arena
        float elapsed = 0f;
        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / cameraMoveDuration;
            float smooth = t * t * (3f - 2f * t); // smoothstep

            cam.transform.position = Vector3.Lerp(startPosition, finalCamPos, smooth);
            cam.transform.rotation = Quaternion.Slerp(
                Quaternion.Euler(startRotation), finalCamRot, smooth);

            yield return null;
        }

        cam.transform.position = finalCamPos;
        cam.transform.rotation = finalCamRot;

        yield return new WaitForSeconds(pauseBeforeBoss);

        // Phase 2: Boss rises from below the platform
        if (bossCharacter != null)
        {
            bossCharacter.SetActive(true);
            Vector3 hiddenPos = bossStartPos + Vector3.down * bossRiseHeight;
            elapsed = 0f;

            while (elapsed < bossRiseDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / bossRiseDuration;
                float smooth = t * t * (3f - 2f * t);

                bossCharacter.transform.position = Vector3.Lerp(hiddenPos, bossStartPos, smooth);
                yield return null;
            }

            bossCharacter.transform.position = bossStartPos;
        }

        yield return new WaitForSeconds(pauseAfterBoss);

        OnCinematicComplete?.Invoke();
    }
}
