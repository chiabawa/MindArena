using UnityEngine;
using UnityEngine.UI;

public class AnimatedMenuBG : MonoBehaviour
{
    [SerializeField] private Material menuBGMaterial;
    private Material mat;

    private void Start()
    {
        // Try serialized material first (works in builds), fall back to Shader.Find (editor only)
        Material sourceMat = menuBGMaterial;
        if (sourceMat == null)
        {
            var shader = Shader.Find("MindArena/MenuBackground");
            if (shader != null)
                sourceMat = new Material(shader);
        }

        if (sourceMat == null)
        {
            Debug.LogWarning("MenuBackground material/shader not found.");
            var rawImg = GetComponent<RawImage>();
            if (rawImg) rawImg.color = new Color(0.03f, 0.02f, 0.01f);
            return;
        }

        mat = new Material(sourceMat);
        var img = GetComponent<RawImage>();
        if (img) img.material = mat;
    }

    private void OnDestroy()
    {
        if (mat != null) Destroy(mat);
    }
}
