using UnityEngine;
using UnityEditor;

public static class MaterialSetup
{
    [MenuItem("MindArena/Setup Arena Materials")]
    public static void SetupMaterials()
    {
        string[] emissivePaths = new string[]
        {
            "Assets/Materials/GloveGlowMat.mat",
            "Assets/Materials/BookCover.mat",
            "Assets/Materials/HologramMat.mat",
            "Assets/Materials/NeonRingBlue.mat",
            "Assets/Materials/NeonRingRed.mat"
        };

        for (int i = 0; i < emissivePaths.Length; i++)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(emissivePaths[i]);
            if (mat != null)
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                EditorUtility.SetDirty(mat);
            }
        }

        Material holoMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/HologramMat.mat");
        if (holoMat != null)
        {
            holoMat.SetFloat("_Surface", 1);
            holoMat.SetFloat("_Blend", 0);
            holoMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            holoMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            holoMat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            holoMat.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            holoMat.SetFloat("_ZWrite", 0);
            holoMat.renderQueue = 3000;
            holoMat.SetOverrideTag("RenderType", "Transparent");
            EditorUtility.SetDirty(holoMat);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[MindArena] Arena materials configured with emission.");
    }
}
