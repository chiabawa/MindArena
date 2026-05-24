using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class BookMaterialAssigner : MonoBehaviour
{
    public void AssignMaterials()
    {
        // Load all materials
        Material matLeather = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_leather.mat");
        Material matPaper = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_paper.mat");
        Material matGlow = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_arcane_glow.mat");
        Material matGold = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_gold.mat");
        Material matStrap = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_strap.mat");
        Material matBuckle = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_buckle.mat");
        Material matRibbon = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_ribbon.mat");
        Material matPageEdge = AssetDatabase.LoadAssetAtPath<Material>("Assets/ArcaneTome/Materials/mat_page_edge.mat");

        // Enable emission on glow material
        if (matGlow != null)
        {
            matGlow.EnableKeyword("_EMISSION");
            matGlow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            // Set HDR emission color: cyan glow
            matGlow.SetColor("_EmissionColor", new Color(0f, 3.5f, 4f, 1f));
        }

        // Iterate all children and assign materials
        int assigned = 0;
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
        {
            string objName = renderer.gameObject.name.ToLower();
            Material mat = null;

            if (objName.Contains("cover") || objName.Contains("spine") && !objName.Contains("rib"))
                mat = matLeather;
            else if (objName.Contains("pagesurf") && (objName.Contains("_4") || objName.Contains("_5")))
                mat = matGlow;  // Top page surfaces get glow
            else if (objName.Contains("pagesurf"))
                mat = matPaper;
            else if (objName.Contains("pageblock") || objName.Contains("pagetier"))
                mat = matPageEdge;
            else if (objName.Contains("spinerib"))
                mat = matGold;
            else if (objName.Contains("buckle"))
                mat = matBuckle;
            else if (objName.Contains("strap"))
                mat = matStrap;
            else if (objName.Contains("bookmark"))
                mat = matRibbon;
            else if (objName.Contains("spine"))
                mat = matLeather;
            else
                mat = matPaper; // Default

            if (mat != null)
            {
                renderer.sharedMaterial = mat;
                assigned++;
                Debug.Log($"Assigned {mat.name} to {renderer.gameObject.name}");
            }
        }
        Debug.Log($"Total: {assigned} renderers assigned materials");
    }
}
