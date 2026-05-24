using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Game-style menu button with cyan accent bar on the left.
/// On hover: accent bar widens, text shifts right, glow intensifies.
/// On click: brief cyan flash.
/// </summary>
public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("References — set by builder")]
    public Image accentBar;
    public Image background;
    public TMPro.TextMeshProUGUI label;
    public Image flashOverlay;

    [Header("Settings")]
    public float accentWidthNormal = 4f;
    public float accentWidthHover = 16f;
    public float textShiftHover = 8f;

    private bool hovered;
    private float currentAccent;
    private float currentShift;
    private float flashAlpha;
    private Vector2 labelBasePos;
    private bool initialized;

    private void LateUpdate()
    {
        if (!initialized && label != null)
        {
            labelBasePos = label.rectTransform.anchoredPosition;
            currentAccent = accentWidthNormal;
            initialized = true;
        }
        if (!initialized) return;

        // Lerp accent bar width
        float targetAccent = hovered ? accentWidthHover : accentWidthNormal;
        currentAccent = Mathf.Lerp(currentAccent, targetAccent, Time.unscaledDeltaTime * 10f);
        if (accentBar != null)
            accentBar.rectTransform.sizeDelta = new Vector2(currentAccent, accentBar.rectTransform.sizeDelta.y);

        // Lerp text shift
        float targetShift = hovered ? textShiftHover : 0f;
        currentShift = Mathf.Lerp(currentShift, targetShift, Time.unscaledDeltaTime * 10f);
        if (label != null)
            label.rectTransform.anchoredPosition = labelBasePos + Vector2.right * currentShift;

        // Lerp background alpha
        if (background != null)
        {
            float targetAlpha = hovered ? 0.25f : 0.1f;
            var c = background.color;
            c.a = Mathf.Lerp(c.a, targetAlpha, Time.unscaledDeltaTime * 8f);
            background.color = c;
        }

        // Flash fade
        if (flashOverlay != null && flashAlpha > 0)
        {
            flashAlpha = Mathf.Max(0, flashAlpha - Time.unscaledDeltaTime * 4f);
            var fc = flashOverlay.color;
            fc.a = flashAlpha;
            flashOverlay.color = fc;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        flashAlpha = 0.5f;
        SFXManager.Instance?.PlayClick();
    }

    public void OnPointerUp(PointerEventData eventData) { }
}
