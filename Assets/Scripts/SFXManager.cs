using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    private AudioSource audioSource;
    private AudioSource ambientSource; // Separate source for looping ambient

    // Generated clips
    private AudioClip clipClick;
    private AudioClip clipCorrect;
    private AudioClip clipWrong;
    private AudioClip clipFire;
    private AudioClip clipHit;
    private AudioClip clipVictory;
    private AudioClip clipDefeat;
    private AudioClip clipAmbientHum;

    private const int SAMPLE_RATE = 44100;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.playOnAwake = false;
        ambientSource.loop = true;
        ambientSource.volume = 0.05f;

        GenerateClips();

        // Subscribe to state changes for ambient audio
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    private void GenerateClips()
    {
        clipClick   = MakeClick();
        clipCorrect = MakeCorrect();
        clipWrong   = MakeWrong();
        clipFire    = MakeFire();
        clipHit     = MakeHit();
        clipVictory = MakeVictory();
        clipDefeat  = MakeDefeat();
        clipAmbientHum = MakeAmbientHum();
    }

    private void OnStateChanged(GameState state)
    {
        // Ambient hum disabled — silence is better
    }

    public void PlayClick()   { if (clipClick != null)   audioSource.PlayOneShot(clipClick, 0.5f); }
    public void PlayCorrect() { if (clipCorrect != null) audioSource.PlayOneShot(clipCorrect, 0.6f); }
    public void PlayWrong()   { if (clipWrong != null)   audioSource.PlayOneShot(clipWrong, 0.6f); }
    public void PlayFire()    { if (clipFire != null)     audioSource.PlayOneShot(clipFire, 0.5f); }
    public void PlayHit()     { if (clipHit != null)      audioSource.PlayOneShot(clipHit, 0.7f); }
    public void PlayVictory() { if (clipVictory != null)  audioSource.PlayOneShot(clipVictory, 0.7f); }
    public void PlayDefeat()  { if (clipDefeat != null)   audioSource.PlayOneShot(clipDefeat, 0.7f); }

    // === Procedural Audio Generation ===

    private AudioClip MakeClick()
    {
        int len = (int)(SAMPLE_RATE * 0.05f);
        var data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float env = 1f - (float)i / len;
            data[i] = Mathf.Sin(2f * Mathf.PI * 800f * t) * env * env;
        }
        return MakeClip("Click", data);
    }

    private AudioClip MakeCorrect()
    {
        // Rising two-note positive tone
        int len = (int)(SAMPLE_RATE * 0.35f);
        var data = new float[len];
        int half = len / 2;
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float freq = (i < half) ? 523f : 659f; // C5 then E5
            float env = Mathf.Clamp01(1f - Mathf.Abs((float)(i % half) / half - 0.3f) * 1.5f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.8f;
        }
        return MakeClip("Correct", data);
    }

    private AudioClip MakeWrong()
    {
        // Descending two-note negative tone
        int len = (int)(SAMPLE_RATE * 0.4f);
        var data = new float[len];
        int half = len / 2;
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float freq = (i < half) ? 330f : 220f; // E4 then A3
            float env = Mathf.Clamp01(1f - (float)i / len);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.7f;
        }
        return MakeClip("Wrong", data);
    }

    private AudioClip MakeFire()
    {
        // Whoosh sweep — rising frequency noise
        int len = (int)(SAMPLE_RATE * 0.3f);
        var data = new float[len];
        float phase = 0f;
        for (int i = 0; i < len; i++)
        {
            float progress = (float)i / len;
            float freq = Mathf.Lerp(200f, 1200f, progress);
            float env = Mathf.Sin(progress * Mathf.PI); // bell curve
            phase += freq / SAMPLE_RATE;
            data[i] = (Mathf.Sin(2f * Mathf.PI * phase) * 0.6f
                     + (Random.value * 2f - 1f) * 0.2f) * env;
        }
        return MakeClip("Fire", data);
    }

    private AudioClip MakeHit()
    {
        // Impact thud — low frequency burst with noise
        int len = (int)(SAMPLE_RATE * 0.2f);
        var data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float progress = (float)i / len;
            float env = Mathf.Pow(1f - progress, 3f);
            float freq = Mathf.Lerp(150f, 60f, progress);
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.8f
                     + (Random.value * 2f - 1f) * 0.3f) * env;
        }
        return MakeClip("Hit", data);
    }

    private AudioClip MakeVictory()
    {
        // Ascending three-note chord
        int len = (int)(SAMPLE_RATE * 0.6f);
        var data = new float[len];
        int third = len / 3;
        float[] freqs = { 523f, 659f, 784f }; // C5, E5, G5
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            int note = Mathf.Min(i / third, 2);
            float env = Mathf.Clamp01(1f - (float)(i - note * third) / third * 0.5f);
            // Layer current note with previous notes for chord buildup
            float sample = 0f;
            for (int n = 0; n <= note; n++)
                sample += Mathf.Sin(2f * Mathf.PI * freqs[n] * t) * (n == note ? 0.5f : 0.25f);
            data[i] = sample * env;
        }
        return MakeClip("Victory", data);
    }

    private AudioClip MakeDefeat()
    {
        // Low descending two-note
        int len = (int)(SAMPLE_RATE * 0.6f);
        var data = new float[len];
        int half = len / 2;
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float freq = (i < half) ? 196f : 147f; // G3 then D3
            float env = Mathf.Clamp01(1f - (float)i / len);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.7f;
        }
        return MakeClip("Defeat", data);
    }

    private AudioClip MakeAmbientHum()
    {
        // Single quiet 55Hz sine — subtle background presence
        int len = SAMPLE_RATE * 4;
        var data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            data[i] = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.3f;
        }
        return MakeClip("AmbientHum", data);
    }

    private AudioClip MakeClip(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, SAMPLE_RATE, false);
        clip.SetData(data, 0);
        return clip;
    }
}
