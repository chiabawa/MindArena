using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MajorSelectUI : MonoBehaviour
{
    [Header("Buttons (wired by BuildMajorSelectUI editor tool)")]
    public Button csButton;
    public Button businessButton;
    public Button medicineButton;
    public Button lawButton;
    public Button backButton;

    [Header("Lock Overlays")]
    public GameObject businessLock;
    public GameObject medicineLock;
    public GameObject lawLock;

    private void Start()
    {
        // Use serialized references if available, otherwise find by name
        SetupButton(csButton, "MajorButton_CS", "Computer Science", true);
        SetupButton(businessButton, "MajorButton_Business", "Business", false);
        SetupButton(medicineButton, "MajorButton_Medicine", "Medicine", false);
        SetupButton(lawButton, "MajorButton_Law", "Law", false);

        if (backButton != null)
            backButton.onClick.AddListener(() => GameManager.Instance?.GoToMainMenu());
    }

    private void SetupButton(Button btn, string fallbackName, string major, bool unlocked)
    {
        if (btn == null)
        {
            var go = transform.Find(fallbackName);
            if (!go) return;
            btn = go.GetComponent<Button>();
        }
        if (btn == null) return;

        var lbl = btn.GetComponentInChildren<TextMeshProUGUI>();
        var img = btn.GetComponent<Image>();

        if (unlocked)
        {
            btn.interactable = true;
            if (lbl) lbl.color = Color.black;
            string m = major;
            btn.onClick.AddListener(() => GameManager.Instance.ChooseMajor(m));
        }
        else
        {
            btn.interactable = false;
            if (lbl) { lbl.text = "\ud83d\udd12 " + major; lbl.color = new Color(0.45f, 0.45f, 0.45f, 1f); }
            if (img)  img.color = new Color(0.25f, 0.25f, 0.25f, 0.7f);
        }
    }
}
