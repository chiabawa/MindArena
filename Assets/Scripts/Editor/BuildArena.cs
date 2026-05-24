using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.Rendering;

public static class BuildArena
{
    // Colors — BRIGHT stadium palette, everything must be visible
    static readonly Color NeonBlue = new Color(0.1f, 0.4f, 1f);
    static readonly Color NeonCyan = new Color(0.1f, 0.6f, 0.8f);
    static readonly Color NeonRed = new Color(0.8f, 0.1f, 0.1f);
    static readonly Color FloorColor = new Color(0.35f, 0.35f, 0.4f);
    static readonly Color WallColor = new Color(0.3f, 0.3f, 0.35f);
    static readonly Color MidGrey = new Color(0.4f, 0.4f, 0.45f);
    static readonly Color LightGrey = new Color(0.5f, 0.5f, 0.55f);

    // Dimensions — larger arena, boss pushed far back
    const float PIT_RADIUS = 18f;
    const float BARRIER_RADIUS = 19f;
    const float TIER1_INNER = 20f;
    const float TIER2_INNER = 26f;
    const float TIER3_INNER = 32f;
    const float OUTER_WALL_R = 38f;
    const float BOSS_Z = 14f;

    [MenuItem("MindArena/Build Arena")]
    public static void Build()
    {
        while (true) { var o = GameObject.Find("ArenaRoot"); if (o == null) break; Object.DestroyImmediate(o); }

        var root = new GameObject("ArenaRoot");
        Undo.RegisterCreatedObjectUndo(root, "Build Arena");

        BuildFightingPit(root.transform);
        BuildBarrier(root.transform);
        BuildSeatingTiers(root.transform);
        BuildOuterWalls(root.transform);
        BuildRoofStructure(root.transform);
        BuildNeonAccents(root.transform);
        BuildBoss(root.transform);
        BuildPlayerHands();
        BuildLighting(root.transform);
        SetupCamera();
        SetupEnvironment();

        EditorUtility.SetDirty(root);
        Debug.Log("[MindArena] Arena built.");
    }

    // ==================== FIGHTING PIT ====================
    static void BuildFightingPit(Transform p)
    {
        var pit = new GameObject("FightingPit"); pit.transform.SetParent(p);

        // Main floor
        Material floorMat = Lit("ArenaFloor", FloorColor, Color.black, 0.05f, 0.15f);
        Cyl("Floor", pit.transform, V3(0, -0.2f, 0), V3(PIT_RADIUS * 2, 0.2f, PIT_RADIUS * 2), floorMat);

        // Center marking circle (recessed)
        Material markMat = Lit("FloorMark", new Color(0.08f, 0.08f, 0.1f), Color.black, 0.05f, 0.1f);
        Cyl("CenterMark", pit.transform, V3(0, -0.08f, 0), V3(6f, 0.02f, 6f), markMat);

        // Boss platform (raised hexagonal-ish using cylinder)
        Material platMat = Lit("BossPlatform", MidGrey, Color.black, 0.1f, 0.15f);
        Cyl("BossPlatform", pit.transform, V3(0, 0, BOSS_Z), V3(4f, 0.15f, 4f), platMat);

        // Player standing area
        Cyl("PlayerArea", pit.transform, V3(0, -0.05f, -3f), V3(2.5f, 0.05f, 2.5f), platMat);
    }

    // ==================== BARRIER WALL ====================
    static void BuildBarrier(Transform p)
    {
        var barrier = new GameObject("Barrier"); barrier.transform.SetParent(p);
        Material barrierMat = Lit("BarrierMat", MidGrey, Color.black, 0.15f, 0.2f);
        Material barrierTopMat = Lit("BarrierTop", LightGrey, Color.black, 0.2f, 0.25f);

        int segs = 32;
        float h = 1.2f;
        for (int i = 0; i < segs; i++)
        {
            float a = (360f / segs) * i;
            float r = a * Mathf.Deg2Rad;
            float x = Mathf.Sin(r) * BARRIER_RADIUS;
            float z = Mathf.Cos(r) * BARRIER_RADIUS;
            float w = 2f * Mathf.PI * BARRIER_RADIUS / segs * 1.02f;

            // Wall segment
            Box("BW_" + i, barrier.transform, V3(x, h / 2f, z), V3(0, a, 0), V3(w, h, 0.3f), barrierMat);
            // Top rail
            Box("BR_" + i, barrier.transform, V3(x, h + 0.05f, z), V3(0, a, 0), V3(w * 1.02f, 0.1f, 0.4f), barrierTopMat);
        }
    }

    // ==================== SEATING TIERS (3 levels) ====================
    static void BuildSeatingTiers(Transform p)
    {
        var stands = new GameObject("Stands"); stands.transform.SetParent(p);

        Material[] tierMats = {
            Lit("Tier1Mat", new Color(0.3f, 0.3f, 0.35f), Color.black, 0.05f, 0.1f),
            Lit("Tier2Mat", new Color(0.28f, 0.28f, 0.33f), Color.black, 0.05f, 0.1f),
            Lit("Tier3Mat", new Color(0.25f, 0.25f, 0.3f), Color.black, 0.05f, 0.1f)
        };
        Material seatMat = Lit("SeatMat", new Color(0.35f, 0.35f, 0.4f), Color.black, 0.05f, 0.1f);

        float[] innerR = { TIER1_INNER, TIER2_INNER, TIER3_INNER };
        float[] outerR = { TIER2_INNER - 0.5f, TIER3_INNER - 0.5f, OUTER_WALL_R - 1f };
        float[] baseH = { 0f, 3f, 6.5f };
        float[] tierH = { 3f, 3.5f, 4f };
        int segs = 32;

        for (int t = 0; t < 3; t++)
        {
            float depth = outerR[t] - innerR[t];
            float midR = (innerR[t] + outerR[t]) / 2f;

            for (int i = 0; i < segs; i++)
            {
                float a = (360f / segs) * i;
                float r = a * Mathf.Deg2Rad;
                float x = Mathf.Sin(r) * midR;
                float z = Mathf.Cos(r) * midR;
                float w = 2f * Mathf.PI * midR / segs * 1.02f;

                // Tier slab (the stepped platform)
                Box("T" + t + "_" + i, stands.transform,
                    V3(x, baseH[t] + tierH[t] / 2f, z), V3(0, a, 0),
                    V3(w, tierH[t], depth), tierMats[t]);

                // Seat rows (3 rows per tier)
                for (int row = 0; row < 3; row++)
                {
                    float rowR = innerR[t] + 1f + row * (depth / 3.5f);
                    float seatX = Mathf.Sin(r) * rowR;
                    float seatZ = Mathf.Cos(r) * rowR;
                    float seatY = baseH[t] + tierH[t] + 0.15f + row * 0.3f;

                    Box("S" + t + "_" + i + "_" + row, stands.transform,
                        V3(seatX, seatY, seatZ), V3(0, a, 0),
                        V3(w * 0.9f, 0.3f, depth / 4.5f), seatMat);
                }
            }

            // Railing at front of each tier
            Material railMat = Lit("RailMat", LightGrey, Color.black, 0.15f, 0.2f);
            for (int i = 0; i < segs; i++)
            {
                float a = (360f / segs) * i;
                float r = a * Mathf.Deg2Rad;
                float x = Mathf.Sin(r) * innerR[t];
                float z = Mathf.Cos(r) * innerR[t];
                float w = 2f * Mathf.PI * innerR[t] / segs * 1.01f;
                float railY = baseH[t] + tierH[t] + 0.6f;

                // Railing post
                Box("RP" + t + "_" + i, stands.transform,
                    V3(x, railY, z), V3(0, a, 0), V3(w, 0.08f, 0.08f), railMat);
            }
        }

        // Stairways/aisles between sections (vertical gaps every 8 segments)
        // These are implied by the segmented construction
    }

    // ==================== OUTER WALLS ====================
    static void BuildOuterWalls(Transform p)
    {
        var walls = new GameObject("OuterWalls"); walls.transform.SetParent(p);
        Material wallMat = Lit("OuterWall", WallColor, Color.black, 0.1f, 0.15f);
        float wallH = 14f;
        int segs = 32;

        for (int i = 0; i < segs; i++)
        {
            float a = (360f / segs) * i;
            float r = a * Mathf.Deg2Rad;
            float x = Mathf.Sin(r) * OUTER_WALL_R;
            float z = Mathf.Cos(r) * OUTER_WALL_R;
            float w = 2f * Mathf.PI * OUTER_WALL_R / segs * 1.02f;

            Box("OW_" + i, walls.transform, V3(x, wallH / 2f, z), V3(0, a, 0), V3(w, wallH, 0.6f), wallMat);
        }
    }

    // ==================== ROOF STRUCTURE ====================
    static void BuildRoofStructure(Transform p)
    {
        var roof = new GameObject("RoofStructure"); roof.transform.SetParent(p);
        Material roofMat = Lit("RoofMat", WallColor, Color.black, 0.1f, 0.1f);
        Material trussMat = Lit("TrussMat", LightGrey, Color.black, 0.15f, 0.15f);
        float roofH = 14f;

        // Outer roof ring
        int segs = 32;
        for (int i = 0; i < segs; i++)
        {
            float a = (360f / segs) * i;
            float r = a * Mathf.Deg2Rad;
            float outerR = OUTER_WALL_R + 0.5f;
            float w = 2f * Mathf.PI * outerR / segs * 1.02f;

            Box("Roof_" + i, roof.transform,
                V3(Mathf.Sin(r) * outerR, roofH, Mathf.Cos(r) * outerR),
                V3(0, a, 0), V3(w, 0.5f, 5f), roofMat);
        }

        // Truss beams spanning across (4 main beams)
        for (int i = 0; i < 4; i++)
        {
            float a = 45f + 90f * i;
            float r = a * Mathf.Deg2Rad;
            Box("Truss_" + i, roof.transform,
                V3(0, roofH + 0.5f, 0), V3(0, a, 0),
                V3(OUTER_WALL_R * 2f, 0.4f, 0.6f), trussMat);
        }

        // Center ring (lighting rig)
        Cyl("LightRig", roof.transform, V3(0, roofH - 0.3f, 0), V3(16f, 0.15f, 16f), trussMat);
    }

    // ==================== NEON ACCENTS ====================
    static void BuildNeonAccents(Transform p)
    {
        var neon = new GameObject("NeonAccents"); neon.transform.SetParent(p);
        Material nBlue = Unlit("NeonRingBlue", NeonCyan * 1.2f);
        Material nRed = Unlit("NeonRingRed", NeonRed * 1f);
        Material nStrip = Unlit("NeonStrip", NeonBlue * 0.8f);

        // Floor rings
        float[] ringR = { 3f, 6f, 9f, 11.5f };
        int[] ringSegs = { 20, 32, 44, 56 };
        for (int r = 0; r < ringR.Length; r++)
        {
            float radius = ringR[r];
            int segs = ringSegs[r];
            Material mat = (r == 2) ? nRed : nBlue;
            float segLen = 2f * Mathf.PI * radius / segs * 1.05f;

            for (int s = 0; s < segs; s++)
            {
                float a = (360f / segs) * s;
                float rad = a * Mathf.Deg2Rad;
                Box("FR_" + r + "_" + s, neon.transform,
                    V3(Mathf.Sin(rad) * radius, 0.01f, Mathf.Cos(rad) * radius),
                    V3(0, a, 0), V3(segLen, 0.08f, 0.04f), mat);
            }
        }

        // Barrier neon strip (around the barrier top)
        int bSegs = 48;
        for (int i = 0; i < bSegs; i++)
        {
            float a = (360f / bSegs) * i;
            float rad = a * Mathf.Deg2Rad;
            float w = 2f * Mathf.PI * BARRIER_RADIUS / bSegs * 1.02f;
            Box("BN_" + i, neon.transform,
                V3(Mathf.Sin(rad) * BARRIER_RADIUS, 1.35f, Mathf.Cos(rad) * BARRIER_RADIUS),
                V3(0, a, 0), V3(w, 0.04f, 0.35f), nBlue);
        }

        // Tier front neon strips
        float[] tierFrontR = { TIER1_INNER, TIER2_INNER, TIER3_INNER };
        float[] tierFrontH = { 3.3f, 6.8f, 10.8f };
        for (int t = 0; t < 3; t++)
        {
            int segs = 32;
            for (int i = 0; i < segs; i++)
            {
                float a = (360f / segs) * i;
                float rad = a * Mathf.Deg2Rad;
                float w = 2f * Mathf.PI * tierFrontR[t] / segs * 1.01f;
                Box("TN_" + t + "_" + i, neon.transform,
                    V3(Mathf.Sin(rad) * tierFrontR[t], tierFrontH[t], Mathf.Cos(rad) * tierFrontR[t]),
                    V3(0, a, 0), V3(w, 0.05f, 0.12f), (t == 1) ? nRed : nStrip);
            }
        }

        // Outer wall neon strips (2 horizontal lines)
        float[] wallNeonH = { 3f, 10f };
        for (int h = 0; h < wallNeonH.Length; h++)
        {
            int segs = 40;
            for (int i = 0; i < segs; i++)
            {
                float a = (360f / segs) * i;
                float rad = a * Mathf.Deg2Rad;
                float w = 2f * Mathf.PI * OUTER_WALL_R / segs * 1.01f;
                Box("WN_" + h + "_" + i, neon.transform,
                    V3(Mathf.Sin(rad) * (OUTER_WALL_R - 0.25f), wallNeonH[h], Mathf.Cos(rad) * (OUTER_WALL_R - 0.25f)),
                    V3(0, a, 0), V3(w, 0.06f, 0.12f), nBlue);
            }
        }
    }

    // ==================== BOSS ====================
    static void BuildBoss(Transform p)
    {
        string robotPath = "Assets/Prefabs/Same Gev Dudios/Sci-Fi Robots Bundle/Prefabs/Robert.prefab";
        var bossGroup = new GameObject("BossCharacter"); bossGroup.transform.SetParent(p);
        bossGroup.transform.localPosition = V3(0, 0.2f, BOSS_Z);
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

        Light(bossGroup.transform, "BossGlow", LightType.Point, V3(0, 1.5f, 0), new Color(0.6f, 0.2f, 0.1f), 5f, 6f);
    }

    // ==================== PLAYER HANDS ====================
    static void BuildPlayerHands()
    {
        var cam = Camera.main;
        if (cam == null) return;
        var old = cam.transform.Find("PlayerHands");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        var hands = new GameObject("PlayerHands");
        hands.transform.SetParent(cam.transform);
        hands.transform.localPosition = Vector3.zero;
        hands.transform.localRotation = Quaternion.identity;

        Material skin = Lit("SkinColor", new Color(0.45f, 0.35f, 0.28f), Color.black, 0, 0.2f);
        // Darker base so it looks correct under bright stadium lights
        Material cover = Lit("BookCover", new Color(0.2f, 0.12f, 0.05f), Color.black, 0, 0.15f);
        Material pages = Lit("BookPages", new Color(0.45f, 0.42f, 0.35f), Color.black, 0, 0.08f);
        Material glove = Lit("GloveMat", new Color(0.06f, 0.06f, 0.1f), Color.black, 0.5f, 0.6f);
        Material gGlow = Lit("GloveGlowMat", new Color(0.08f, 0.25f, 0.5f), NeonBlue * 2f, 0.3f, 0.7f);
        Material gloveAccent = Lit("GloveAccent", new Color(0.15f, 0.15f, 0.2f), Color.black, 0.6f, 0.5f);

        // ===== LEFT HAND + BOOK =====
        var lh = new GameObject("LeftHand"); lh.transform.SetParent(hands.transform);
        lh.transform.localPosition = V3(-0.2f, -0.35f, 0.42f);
        lh.transform.localRotation = Quaternion.Euler(5, 15, -5);

        // Hand under the book (palm up, holding it)
        Box("Palm", lh.transform, V3(-0.08f, -0.03f, 0), Vector3.zero, V3(0.1f, 0.04f, 0.14f), skin);
        Box("Thumb", lh.transform, V3(-0.14f, 0, 0.02f), V3(0, 10, 20), V3(0.025f, 0.025f, 0.07f), skin);
        for (int i = 0; i < 4; i++)
            Box("F" + i, lh.transform, V3(-0.1f + i * 0.03f, -0.015f, 0.08f), V3(-15, 0, 0), V3(0.02f, 0.02f, 0.06f), skin);

        // Book — open flat, no overlapping. Spine at center, covers hinge outward
        float bookOpenAngle = 10f; // subtle open angle, mostly flat

        // Spine (the hinge line)
        Box("Spine", lh.transform, V3(0, 0, 0), Vector3.zero, V3(0.02f, 0.02f, 0.24f), cover);

        // Left cover — hinged from spine, angled slightly down-left
        Box("CoverL", lh.transform, V3(-0.1f, -0.008f, 0), V3(0, 0, bookOpenAngle), V3(0.18f, 0.015f, 0.26f), cover);

        // Right cover — hinged from spine, angled slightly down-right
        Box("CoverR", lh.transform, V3(0.1f, -0.008f, 0), V3(0, 0, -bookOpenAngle), V3(0.18f, 0.015f, 0.26f), cover);

        // Left page — sits on top of left cover
        Box("PageL", lh.transform, V3(-0.09f, 0.008f, 0), V3(0, 0, bookOpenAngle * 0.5f), V3(0.15f, 0.003f, 0.22f), pages);

        // Right page — sits on top of right cover
        Box("PageR", lh.transform, V3(0.09f, 0.008f, 0), V3(0, 0, -bookOpenAngle * 0.5f), V3(0.15f, 0.003f, 0.22f), pages);

        // Very dim page light — just enough to read, no beam
        Light(lh.transform, "BookGlow", LightType.Point, V3(0, 0.03f, 0), new Color(0.6f, 0.6f, 0.5f), 0.3f, 0.4f);

        Light(lh.transform, "BookGlow", LightType.Point, V3(0, 0.08f, 0), new Color(0.4f, 0.6f, 1f), 3, 1.2f);

        // Questions are handled by screen-space BookPanel in BattleScreen UI

        // ===== RIGHT HAND + GLOVE (BIG — fills lower-right, cybernetic look) =====
        var rh = new GameObject("RightHand"); rh.transform.SetParent(hands.transform);
        rh.transform.localPosition = V3(0.3f, -0.3f, 0.38f);
        rh.transform.localRotation = Quaternion.Euler(-5, -20, 8);

        // Forearm (dark, armored)
        Box("Forearm", rh.transform, V3(0.02f, -0.02f, -0.2f), V3(5, 0, -5), V3(0.1f, 0.08f, 0.25f), glove);
        // Forearm glow strips
        Box("FAGlow1", rh.transform, V3(0.02f, 0.02f, -0.2f), V3(5, 0, -5), V3(0.04f, 0.005f, 0.22f), gGlow);
        Box("FAGlow2", rh.transform, V3(0.06f, 0, -0.2f), V3(5, 0, -5), V3(0.005f, 0.06f, 0.2f), gGlow);
        Box("FAGlow3", rh.transform, V3(-0.02f, 0, -0.2f), V3(5, 0, -5), V3(0.005f, 0.06f, 0.2f), gGlow);

        // Glove palm (large)
        Box("GPalm", rh.transform, Vector3.zero, Vector3.zero, V3(0.16f, 0.05f, 0.18f), glove);
        // Palm glow circuit pattern
        Box("PalmGlow", rh.transform, V3(0, 0.028f, 0), Vector3.zero, V3(0.1f, 0.005f, 0.12f), gGlow);
        // Palm accent plates
        Box("PlateL", rh.transform, V3(-0.06f, 0.025f, 0), Vector3.zero, V3(0.03f, 0.008f, 0.14f), gloveAccent);
        Box("PlateR", rh.transform, V3(0.06f, 0.025f, 0), Vector3.zero, V3(0.03f, 0.008f, 0.14f), gloveAccent);

        // Fingers (4 large armored fingers)
        float[] fx = { -0.05f, -0.02f, 0.02f, 0.05f };
        float[] fl = { 0.1f, 0.12f, 0.11f, 0.09f };
        for (int i = 0; i < 4; i++)
        {
            // Finger segments (2 per finger for articulation look)
            Box("GF" + i + "a", rh.transform, V3(fx[i], 0, 0.1f + fl[i] * 0.3f), V3(-8, 0, 0), V3(0.03f, 0.035f, fl[i] * 0.55f), glove);
            Box("GF" + i + "b", rh.transform, V3(fx[i], -0.005f, 0.1f + fl[i] * 0.75f), V3(-15, 0, 0), V3(0.028f, 0.03f, fl[i] * 0.4f), glove);
            // Glow line on each finger
            Box("GL" + i, rh.transform, V3(fx[i], 0.02f, 0.1f + fl[i] * 0.4f), V3(-10, 0, 0), V3(0.01f, 0.005f, fl[i] * 0.8f), gGlow);
            // Knuckle joint accent
            Box("GK" + i, rh.transform, V3(fx[i], 0.02f, 0.09f), Vector3.zero, V3(0.032f, 0.01f, 0.015f), gloveAccent);
        }

        // Thumb (armored)
        Box("GThumb1", rh.transform, V3(0.085f, 0, 0.04f), V3(0, -35, 25), V3(0.03f, 0.03f, 0.06f), glove);
        Box("GThumb2", rh.transform, V3(0.11f, 0.01f, 0.07f), V3(0, -35, 20), V3(0.025f, 0.025f, 0.04f), glove);
        Box("GThumbGlow", rh.transform, V3(0.09f, 0.018f, 0.05f), V3(0, -35, 25), V3(0.008f, 0.005f, 0.05f), gGlow);

        // Glove glow light
        Light(rh.transform, "GGlow", LightType.Point, V3(0, 0.06f, 0.05f), new Color(0.2f, 0.4f, 0.9f), 3f, 1.5f);

        // Energy orb in palm (visible during attack — like reference)
        var palmOrb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        palmOrb.name = "PalmOrb"; palmOrb.transform.SetParent(rh.transform);
        palmOrb.transform.localPosition = V3(0, 0.05f, 0.08f);
        palmOrb.transform.localScale = V3(0.06f, 0.06f, 0.06f);
        palmOrb.GetComponent<Renderer>().sharedMaterial = Lit("PalmOrb", new Color(0.3f, 0.6f, 1f), NeonBlue * 3f, 0, 0.9f);
        Object.DestroyImmediate(palmOrb.GetComponent<Collider>());
        Light(rh.transform, "OrbGlow", LightType.Point, V3(0, 0.06f, 0.08f), new Color(0.3f, 0.5f, 1f), 5f, 1f);

        // Fire point for projectile spawning (at palm center)
        var firePoint = new GameObject("GloveFirePoint");
        firePoint.transform.SetParent(rh.transform);
        firePoint.transform.localPosition = V3(0, 0.05f, 0.15f);

        // Wire up references
        var cc = cam.GetComponent<CameraController>();
        if (cc != null)
        {
            var so = new SerializedObject(cc);
            so.FindProperty("playerHands").objectReferenceValue = hands;
            so.FindProperty("leftHandGroup").objectReferenceValue = lh.transform;
            so.ApplyModifiedProperties();
        }

        // Wire up GameManager references
        var gm = GameManager.Instance;
        if (gm != null)
        {
            var gmSO = new SerializedObject(gm);
            gmSO.FindProperty("gloveFirePoint").objectReferenceValue = firePoint.transform;
            var bossChar = GameObject.Find("BossCharacter");
            if (bossChar != null)
                gmSO.FindProperty("bossCharacterTransform").objectReferenceValue = bossChar.transform;
            gmSO.ApplyModifiedProperties();
        }
    }

    // ==================== LIGHTING ====================
    static void BuildLighting(Transform p)
    {
        var lp = new GameObject("Lights"); lp.transform.SetParent(p);

        // Overhead stadium spots (8 around the lighting rig)
        for (int i = 0; i < 8; i++)
        {
            float a = (360f / 8) * i;
            float r = a * Mathf.Deg2Rad;
            var obj = new GameObject("StadSpot_" + i);
            obj.transform.SetParent(lp.transform);
            obj.transform.localPosition = V3(Mathf.Sin(r) * 8f, 13f, Mathf.Cos(r) * 8f);
            obj.transform.LookAt(V3(0, 0, BOSS_Z / 2f));
            var l = obj.AddComponent<UnityEngine.Light>();
            l.type = LightType.Spot; l.color = new Color(0.9f, 0.92f, 1f); l.intensity = 50f; l.range = 60f; l.spotAngle = 80f; l.shadows = LightShadows.Soft;
        }

        // Boss spotlight (dramatic from directly above)
        var bs = new GameObject("BossSpot"); bs.transform.SetParent(lp.transform);
        bs.transform.localPosition = V3(0, 13, BOSS_Z); bs.transform.LookAt(V3(0, 0, BOSS_Z));
        var bsl = bs.AddComponent<UnityEngine.Light>();
        bsl.type = LightType.Spot; bsl.color = new Color(0.95f, 0.95f, 1f); bsl.intensity = 60f; bsl.range = 35f; bsl.spotAngle = 50f; bsl.shadows = LightShadows.Soft;

        // Boss front fill
        Light(lp.transform, "BossFront", LightType.Point, V3(0, 4, BOSS_Z - 6), new Color(0.8f, 0.82f, 0.9f), 25, 20);
        // Boss back accent
        Light(lp.transform, "BossBack", LightType.Point, V3(0, 3, BOSS_Z + 3), new Color(0.6f, 0.2f, 0.1f), 10, 10);
        // Player fill
        Light(lp.transform, "PlayerFill", LightType.Point, V3(0, 4, -5), new Color(0.8f, 0.82f, 0.9f), 20, 15);
        // Ambient fill — massive, lights the whole arena
        Light(lp.transform, "AmbFill", LightType.Point, V3(0, 14, 4), new Color(0.7f, 0.72f, 0.8f), 30, 70);
        // Stand fill lights — 6 around the arena to light the seating
        Light(lp.transform, "StandFill1", LightType.Point, V3(22, 10, 0), new Color(0.6f, 0.62f, 0.7f), 20, 35);
        Light(lp.transform, "StandFill2", LightType.Point, V3(-22, 10, 0), new Color(0.6f, 0.62f, 0.7f), 20, 35);
        Light(lp.transform, "StandFill3", LightType.Point, V3(0, 10, 22), new Color(0.6f, 0.62f, 0.7f), 20, 35);
        Light(lp.transform, "StandFill4", LightType.Point, V3(0, 10, -18), new Color(0.6f, 0.62f, 0.7f), 20, 35);
        Light(lp.transform, "StandFill5", LightType.Point, V3(16, 10, 16), new Color(0.6f, 0.62f, 0.7f), 15, 30);
        Light(lp.transform, "StandFill6", LightType.Point, V3(-16, 10, 16), new Color(0.6f, 0.62f, 0.7f), 15, 30);
    }

    // ==================== CAMERA ====================
    static void SetupCamera()
    {
        var cam = Camera.main;
        if (cam == null) return;
        cam.transform.position = V3(0, 1.6f, -6f);
        cam.transform.rotation = Quaternion.Euler(3, 0, 0);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.025f, 0.04f);
        cam.nearClipPlane = 0.05f;
        cam.fieldOfView = 70f;
        cam.farClipPlane = 120f;
    }

    // ==================== ENVIRONMENT ====================
    static void SetupEnvironment()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0, 0.008f, 0.025f);
        RenderSettings.fogDensity = 0.002f;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.25f, 0.27f, 0.35f);

        var dl = Object.FindFirstObjectByType<UnityEngine.Light>();
        if (dl != null && dl.type == LightType.Directional)
        {
            dl.intensity = 2.5f;
            dl.color = new Color(0.7f, 0.72f, 0.85f);
            dl.transform.rotation = Quaternion.Euler(40, -30, 0);
            dl.shadows = LightShadows.Soft;
        }
    }

    // Book canvas removed — using screen-space overlay instead
    // Old BuildBookCanvas method deleted
    /*
        // Canvas on top of book pages — must match page geometry exactly
        // Pages: PageL at (-0.09, 0.008, 0) scale (0.15, 0.003, 0.22)
        //         PageR at (0.09, 0.008, 0) scale (0.15, 0.003, 0.22)
        // Total book width: ~0.33, height: ~0.22
        var canvasGO = new GameObject("BookCanvas");
        canvasGO.transform.SetParent(bookParent);
        canvasGO.transform.localPosition = V3(0, 0.015f, 0);
        canvasGO.transform.localRotation = Quaternion.Euler(90, 0, 0);
        // Scale: canvas sizeDelta is 330x220 pixels, book is 0.33x0.22 units
        // So scale = 0.33/330 = 0.001 per pixel
        canvasGO.transform.localScale = V3(0.001f, 0.001f, 0.001f);
        canvasGO.layer = LayerMask.NameToLayer("UI");

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;
        canvasGO.AddComponent<GraphicRaycaster>();

        var canvasRT = canvasGO.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(330, 220);
        canvasRT.pivot = new Vector2(0.5f, 0.5f);

        // === LEFT PAGE: Question text ===
        var leftPage = MakeUIPanel("LeftPage", canvasGO.transform,
            V2(0.02f, 0.05f), V2(0.48f, 0.95f), new Color(0, 0, 0, 0));

        var qtGO = MakeUIText("QuestionText", leftPage.transform,
            V2(0.05f, 0.05f), V2(0.95f, 0.95f),
            "Question goes here?", 24, new Color(0.1f, 0.05f, 0.02f),
            TMPro.TextAlignmentOptions.Center);

        // === RIGHT PAGE: 4 Answer buttons stacked vertically ===
        var rightPage = MakeUIPanel("RightPage", canvasGO.transform,
            V2(0.52f, 0.05f), V2(0.98f, 0.95f), new Color(0, 0, 0, 0));

        string[] btnNames = { "AnswerButton_A", "AnswerButton_B", "AnswerButton_C", "AnswerButton_D" };
        // Stack 4 buttons vertically on right page
        Vector2[] bMins = { V2(0.03f, 0.76f), V2(0.03f, 0.51f), V2(0.03f, 0.26f), V2(0.03f, 0.01f) };
        Vector2[] bMaxs = { V2(0.97f, 0.97f), V2(0.97f, 0.72f), V2(0.97f, 0.47f), V2(0.97f, 0.22f) };

        var bookUI = canvasGO.AddComponent<BookQuestionUI>();
        bookUI.bookCanvas = canvas;
        bookUI.questionText = qtGO;
        bookUI.answerButtons = new Button[4];
        bookUI.answerTexts = new TMPro.TextMeshProUGUI[4];

        for (int i = 0; i < 4; i++)
        {
            var btnGO = new GameObject(btnNames[i], typeof(RectTransform), typeof(CanvasRenderer),
                typeof(Image), typeof(Button));
            btnGO.transform.SetParent(rightPage.transform, false);
            btnGO.layer = LayerMask.NameToLayer("UI");
            var bRT = btnGO.GetComponent<RectTransform>();
            bRT.anchorMin = bMins[i]; bRT.anchorMax = bMaxs[i]; bRT.sizeDelta = Vector2.zero;
            btnGO.GetComponent<Image>().color = new Color(0.12f, 0.1f, 0.06f, 0.85f);

            var btn = btnGO.GetComponent<Button>();
            var cols = btn.colors;
            cols.normalColor = new Color(0.12f, 0.1f, 0.06f, 0.85f);
            cols.highlightedColor = new Color(0.15f, 0.25f, 0.4f, 0.95f);
            cols.pressedColor = new Color(0.1f, 0.35f, 0.7f, 1f);
            btn.colors = cols;

            var tTMP = MakeUIText("Text", btnGO.transform,
                V2(0.05f, 0.05f), V2(0.95f, 0.95f),
                ((char)('A' + i)) + ": Answer", 18, new Color(0.85f, 0.8f, 0.65f),
                TMPro.TextAlignmentOptions.Left);

            bookUI.answerButtons[i] = btn;
            bookUI.answerTexts[i] = tTMP;
        }
    }

    static GameObject MakeUIPanel(string name, Transform parent, Vector2 ancMin, Vector2 ancMax, Color col)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        go.layer = LayerMask.NameToLayer("UI");
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancMin; rt.anchorMax = ancMax; rt.sizeDelta = Vector2.zero;
        go.GetComponent<Image>().color = col;
        return go;
    }

    static TMPro.TextMeshProUGUI MakeUIText(string name, Transform parent, Vector2 ancMin, Vector2 ancMax,
        string text, int size, Color col, TMPro.TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TMPro.TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        go.layer = LayerMask.NameToLayer("UI");
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancMin; rt.anchorMax = ancMax; rt.sizeDelta = Vector2.zero;
        var tmp = go.GetComponent<TMPro.TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size; tmp.color = col;
        tmp.alignment = align; tmp.enableWordWrapping = true;
        return tmp;
    }

    */

    static Vector2 V2(float x, float y) { return new Vector2(x, y); }

    // ==================== HELPERS ====================
    static Vector3 V3(float x, float y, float z) { return new Vector3(x, y, z); }

    static void Box(string n, Transform p, Vector3 pos, Vector3 rot, Vector3 scl, Material m)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = n; c.transform.SetParent(p);
        c.transform.localPosition = pos; c.transform.localRotation = Quaternion.Euler(rot); c.transform.localScale = scl;
        c.GetComponent<Renderer>().sharedMaterial = m;
        Object.DestroyImmediate(c.GetComponent<BoxCollider>());
    }

    static void Cyl(string n, Transform p, Vector3 pos, Vector3 scl, Material m)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = n; c.transform.SetParent(p);
        c.transform.localPosition = pos; c.transform.localScale = scl;
        c.GetComponent<Renderer>().sharedMaterial = m;
        Object.DestroyImmediate(c.GetComponent<CapsuleCollider>());
    }

    static void Light(Transform p, string n, LightType t, Vector3 pos, Color c, float i, float r)
    {
        var o = new GameObject(n); o.transform.SetParent(p); o.transform.localPosition = pos;
        var l = o.AddComponent<UnityEngine.Light>(); l.type = t; l.color = c; l.intensity = i; l.range = r;
    }

    static Material Lit(string n, Color bc, Color em, float met, float sm)
    {
        string path = "Assets/Materials/" + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", bc); m.SetFloat("_Metallic", met); m.SetFloat("_Smoothness", sm);
        if (em != Color.black) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", em); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        else { m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); }
        EditorUtility.SetDirty(m); return m;
    }

    static Material Unlit(string n, Color c)
    {
        string path = "Assets/Materials/" + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.shader = Shader.Find("Universal Render Pipeline/Unlit"); m.SetColor("_BaseColor", c);
        EditorUtility.SetDirty(m); return m;
    }
}
