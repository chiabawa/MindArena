using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class AmbientLightFixer
{
    static AmbientLightFixer()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.02f, 0.02f, 0.05f, 1f);
        RenderSettings.ambientIntensity = 0f;
        RenderSettings.fogColor = new Color(0.02f, 0.02f, 0.08f, 1f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.03f;
        Debug.Log("[AmbientFixer] Ambient light set to near-black, fog enabled.");
    }
}
