using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// iOS/Android style pill toggle switch.
/// Track: horizontal capsule (wide rectangle).
/// Handle: circle that slides left (off) / right (on).
/// </summary>
public class PillToggle : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    public Image background;
    public RectTransform handle;

    [Header("Colors")]
    public Color onColor = new Color(0.85f, 0.65f, 0.25f, 1f);
    public Color offColor = new Color(0.15f, 0.12f, 0.08f, 1f);
    public Color handleOnColor = new Color(1f, 0.9f, 0.5f, 1f);
    public Color handleOffColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    [Header("State")]
    public bool isOn = true;

    public event System.Action<bool> onValueChanged;

    private float currentT;
    private float targetT;
    private Image handleImg;

    private void Start()
    {
        if (handle != null) handleImg = handle.GetComponent<Image>();
        SetImmediate(isOn);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isOn = !isOn;
        targetT = isOn ? 1f : 0f;
        UpdateColors();
        onValueChanged?.Invoke(isOn);
        SFXManager.Instance?.PlayClick();
    }

    private void Update()
    {
        if (handle == null || handle.parent == null) return;

        currentT = Mathf.Lerp(currentT, targetT, Time.unscaledDeltaTime * 12f);

        // Calculate slide range: handle slides within the track
        var trackRT = handle.parent.GetComponent<RectTransform>();
        if (trackRT == null) return;
        float trackWidth = trackRT.rect.width;
        float handleWidth = handle.rect.width;
        float travel = (trackWidth - handleWidth) * 0.5f;

        handle.anchoredPosition = new Vector2(Mathf.Lerp(-travel, travel, currentT), 0);
    }

    public void SetImmediate(bool value)
    {
        isOn = value;
        targetT = isOn ? 1f : 0f;
        currentT = targetT;
        UpdateColors();
    }

    private void UpdateColors()
    {
        if (background != null)
            background.color = isOn ? onColor : offColor;
        if (handleImg != null)
            handleImg.color = isOn ? handleOnColor : handleOffColor;
    }
}
