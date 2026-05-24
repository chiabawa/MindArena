using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class StagedBuild
{
    static int currentStage = 0;

    [MenuItem("MindArena/Staged Build/Reset (Empty Scene) #F1")]
    public static void Stage0_Reset()
    {
        ClearArena();
        currentStage = 0;
        Debug.Log("[StagedBuild] Stage 0: Empty scene. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 1 - Floor Only #F2")]
    public static void Stage1_Floor()
    {
        ClearArena();
        var root = new GameObject("ArenaRoot");

        // Just the floor
        var floorMat = GetMat("ArenaFloor", new Color(0.35f, 0.35f, 0.4f), 0.05f, 0.15f);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        floor.name = "ArenaFloor";
        floor.transform.SetParent(root.transform);
        floor.transform.localScale = new Vector3(36, 0.1f, 36);
        floor.GetComponent<Renderer>().sharedMaterial = floorMat;

        SetupCam();
        Debug.Log("[StagedBuild] Stage 1: Floor only. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 2 - Floor + Walls #F3")]
    public static void Stage2_Walls()
    {
        Stage1_Floor();
        var root = GameObject.Find("ArenaRoot");

        // Add walls
        var wallMat = GetMat("ArenaWall", new Color(0.3f, 0.3f, 0.35f), 0.1f, 0.15f);
        int segs = 24;
        float wallR = 20f, wallH = 8f;
        for (int i = 0; i < segs; i++)
        {
            float a = (360f / segs) * i;
            float r = a * Mathf.Deg2Rad;
            float w = 2f * Mathf.PI * wallR / segs * 1.02f;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall_" + i;
            wall.transform.SetParent(root.transform);
            wall.transform.localPosition = new Vector3(Mathf.Sin(r) * wallR, wallH / 2, Mathf.Cos(r) * wallR);
            wall.transform.localRotation = Quaternion.Euler(0, a, 0);
            wall.transform.localScale = new Vector3(w, wallH, 0.4f);
            wall.GetComponent<Renderer>().sharedMaterial = wallMat;
        }

        Debug.Log("[StagedBuild] Stage 2: Floor + Walls. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 3 - Add Neon Rings #F4")]
    public static void Stage3_Neon()
    {
        Stage2_Walls();
        var root = GameObject.Find("ArenaRoot");

        // Neon rings
        var nBlue = GetUnlit("NeonRingBlue", new Color(0.1f, 0.6f, 0.8f) * 1.2f);
        var nRed = GetUnlit("NeonRingRed", new Color(0.8f, 0.1f, 0.1f));
        var nStrip = GetUnlit("NeonStrip", new Color(0.1f, 0.4f, 1f) * 0.8f);

        float[] radii = { 3f, 6.5f, 10f, 14f, 17f };
        int[] segCounts = { 20, 32, 44, 56, 64 };
        for (int ri = 0; ri < radii.Length; ri++)
        {
            float radius = radii[ri];
            int segs = segCounts[ri];
            bool isRed = (ri == 2 || ri == 4);
            float segLen = 2f * Mathf.PI * radius / segs * 1.05f;
            for (int s = 0; s < segs; s++)
            {
                float a = (360f / segs) * s;
                float r = a * Mathf.Deg2Rad;
                var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seg.name = "RS";
                seg.transform.SetParent(root.transform);
                seg.transform.localPosition = new Vector3(Mathf.Sin(r) * radius, 0.07f, Mathf.Cos(r) * radius);
                seg.transform.localRotation = Quaternion.Euler(0, a, 0);
                seg.transform.localScale = new Vector3(segLen, 0.1f, 0.06f);
                seg.GetComponent<Renderer>().sharedMaterial = isRed ? nRed : nBlue;
                Object.DestroyImmediate(seg.GetComponent<BoxCollider>());
            }
        }

        // Wall neon strips
        int wallSegs = 24;
        float wallR = 20f;
        for (int i = 0; i < wallSegs; i++)
        {
            float a = (360f / wallSegs) * i;
            float r = a * Mathf.Deg2Rad;
            float w = 2f * Mathf.PI * wallR / wallSegs * 1.01f;
            var strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strip.name = "NS";
            strip.transform.SetParent(root.transform);
            strip.transform.localPosition = new Vector3(Mathf.Sin(r) * wallR, 2f, Mathf.Cos(r) * wallR);
            strip.transform.localRotation = Quaternion.Euler(0, a, 0);
            strip.transform.localScale = new Vector3(w * 0.9f, 0.1f, 0.5f);
            strip.GetComponent<Renderer>().sharedMaterial = nStrip;
            Object.DestroyImmediate(strip.GetComponent<BoxCollider>());
        }

        Debug.Log("[StagedBuild] Stage 3: + Neon Rings & Strips. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 4 - Add Seating Tiers #F5")]
    public static void Stage4_Tiers()
    {
        Stage3_Neon();
        var root = GameObject.Find("ArenaRoot");

        var tierMat = GetMat("StandMat", new Color(0.3f, 0.3f, 0.35f), 0.05f, 0.1f);
        float[] tierR = { 23f, 28f, 33f };
        float[] tierH = { 3f, 3.5f, 4f };
        float[] baseH = { 0f, 3f, 6.5f };
        int segs = 24;

        for (int t = 0; t < 3; t++)
        {
            float depth = 4f;
            float midR = tierR[t];
            for (int i = 0; i < segs; i++)
            {
                float a = (360f / segs) * i;
                float r = a * Mathf.Deg2Rad;
                float w = 2f * Mathf.PI * midR / segs * 1.02f;
                var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seat.name = "T" + t;
                seat.transform.SetParent(root.transform);
                seat.transform.localPosition = new Vector3(Mathf.Sin(r) * midR, baseH[t] + tierH[t] / 2, Mathf.Cos(r) * midR);
                seat.transform.localRotation = Quaternion.Euler(0, a, 0);
                seat.transform.localScale = new Vector3(w, tierH[t], depth);
                seat.GetComponent<Renderer>().sharedMaterial = tierMat;
                Object.DestroyImmediate(seat.GetComponent<BoxCollider>());
            }
        }

        Debug.Log("[StagedBuild] Stage 4: + Seating Tiers. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 5 - Add Roof #F6")]
    public static void Stage5_Roof()
    {
        Stage4_Tiers();
        var root = GameObject.Find("ArenaRoot");

        var roofMat = GetMat("RoofMat", new Color(0.3f, 0.3f, 0.35f), 0.1f, 0.1f);
        var trussMat = GetMat("TrussMat", new Color(0.5f, 0.5f, 0.55f), 0.15f, 0.15f);

        int segs = 32;
        float outerR = 30.5f;
        for (int i = 0; i < segs; i++)
        {
            float a = (360f / segs) * i;
            float r = a * Mathf.Deg2Rad;
            float w = 2f * Mathf.PI * outerR / segs * 1.02f;
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.SetParent(root.transform);
            roof.transform.localPosition = new Vector3(Mathf.Sin(r) * outerR, 14, Mathf.Cos(r) * outerR);
            roof.transform.localRotation = Quaternion.Euler(0, a, 0);
            roof.transform.localScale = new Vector3(w, 0.5f, 5f);
            roof.GetComponent<Renderer>().sharedMaterial = roofMat;
            Object.DestroyImmediate(roof.GetComponent<BoxCollider>());
        }

        for (int i = 0; i < 4; i++)
        {
            float a = 45f + 90f * i;
            var truss = GameObject.CreatePrimitive(PrimitiveType.Cube);
            truss.name = "Truss";
            truss.transform.SetParent(root.transform);
            truss.transform.localPosition = new Vector3(0, 14.5f, 0);
            truss.transform.localRotation = Quaternion.Euler(0, a, 0);
            truss.transform.localScale = new Vector3(60f, 0.4f, 0.6f);
            truss.GetComponent<Renderer>().sharedMaterial = trussMat;
            Object.DestroyImmediate(truss.GetComponent<BoxCollider>());
        }

        Debug.Log("[StagedBuild] Stage 5: + Roof Structure. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 6 - Add Boss #F7")]
    public static void Stage6_Boss()
    {
        Stage5_Roof();
        var root = GameObject.Find("ArenaRoot");

        string robotPath = "Assets/Prefabs/Same Gev Dudios/Sci-Fi Robots Bundle/Prefabs/Robert.prefab";
        var bossGroup = new GameObject("BossCharacter");
        bossGroup.transform.SetParent(root.transform);
        bossGroup.transform.localPosition = new Vector3(0, 0.2f, 14);
        bossGroup.transform.localRotation = Quaternion.Euler(0, 180, 0);
        bossGroup.transform.localScale = Vector3.one * 1.5f;

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(robotPath);
        if (prefab != null)
        {
            var robot = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            robot.transform.SetParent(bossGroup.transform);
            robot.transform.localPosition = Vector3.zero;
            robot.transform.localRotation = Quaternion.identity;
            robot.transform.localScale = Vector3.one;
        }

        // Boss platform
        var platMat = GetMat("BossPlatform", new Color(0.4f, 0.4f, 0.45f), 0.1f, 0.15f);
        var plat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        plat.name = "BossPlatform";
        plat.transform.SetParent(root.transform);
        plat.transform.localPosition = new Vector3(0, 0.08f, 14);
        plat.transform.localScale = new Vector3(5, 0.06f, 5);
        plat.GetComponent<Renderer>().sharedMaterial = platMat;

        Debug.Log("[StagedBuild] Stage 6: + Boss on Platform. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 7 - Add Lighting #F8")]
    public static void Stage7_Lighting()
    {
        Stage6_Boss();
        var root = GameObject.Find("ArenaRoot");
        var lp = new GameObject("Lights");
        lp.transform.SetParent(root.transform);

        // Stadium spots
        for (int i = 0; i < 8; i++)
        {
            float a = (360f / 8) * i;
            float r = a * Mathf.Deg2Rad;
            var obj = new GameObject("Spot_" + i);
            obj.transform.SetParent(lp.transform);
            obj.transform.localPosition = new Vector3(Mathf.Sin(r) * 16, 12, Mathf.Cos(r) * 16);
            obj.transform.LookAt(new Vector3(0, 0, 7));
            var l = obj.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = new Color(0.9f, 0.92f, 1);
            l.intensity = 50;
            l.range = 60;
            l.spotAngle = 80;
            l.shadows = LightShadows.Soft;
        }

        // Boss spotlight
        var bs = new GameObject("BossSpot");
        bs.transform.SetParent(lp.transform);
        bs.transform.localPosition = new Vector3(0, 12, 14);
        bs.transform.LookAt(new Vector3(0, 0, 14));
        var bsl = bs.AddComponent<Light>();
        bsl.type = LightType.Spot;
        bsl.color = new Color(0.95f, 0.95f, 1);
        bsl.intensity = 60;
        bsl.range = 35;
        bsl.spotAngle = 50;
        bsl.shadows = LightShadows.Soft;

        // Ambient
        RenderSettings.ambientLight = new Color(0.25f, 0.27f, 0.35f);

        Debug.Log("[StagedBuild] Stage 7: + Lighting. Take screenshot now.");
    }

    [MenuItem("MindArena/Staged Build/Stage 8 - Full Arena (Restore) #F9")]
    public static void Stage8_Full()
    {
        // Just run the real build
        BuildArena.Build();
        Debug.Log("[StagedBuild] Stage 8: Full arena restored. Take screenshot now.");
    }

    // === Helpers ===
    static void ClearArena()
    {
        while (true) { var o = GameObject.Find("ArenaRoot"); if (o == null) break; Object.DestroyImmediate(o); }
    }

    static void SetupCam()
    {
        var cam = Camera.main;
        if (cam == null) return;
        cam.transform.position = new Vector3(0, 1.6f, -6);
        cam.transform.rotation = Quaternion.Euler(3, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.025f, 0.04f);
        cam.fieldOfView = 70;
        cam.farClipPlane = 120;
    }

    static Material GetMat(string name, Color col, float met, float sm)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", col);
        m.SetFloat("_Metallic", met);
        m.SetFloat("_Smoothness", sm);
        m.DisableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", Color.black);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material GetUnlit(string name, Color col)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.shader = Shader.Find("Universal Render Pipeline/Unlit");
        m.SetColor("_BaseColor", col);
        EditorUtility.SetDirty(m);
        return m;
    }
}
