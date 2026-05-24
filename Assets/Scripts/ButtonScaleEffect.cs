using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a UI Button. Scales down on click, brightens on hover.
/// </summary>
public class ButtonScaleEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 originalScale;
    private float targetScale = 1f;
    private float currentScale = 1f;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = 0.95f;
        SFXManager.Instance?.PlayClick();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = 1f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = 1.03f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = 1f;
    }

    private void Update()
    {
        currentScale = Mathf.Lerp(currentScale, targetScale, Time.unscaledDeltaTime * 12f);
        transform.localScale = originalScale * currentScale;
    }
}
