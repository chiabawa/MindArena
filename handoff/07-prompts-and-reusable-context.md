# 07 - Prompts and Reusable Context

**Purpose:** Ready-to-use prompts and context blocks for bootstrapping new AI sessions.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Session Bootstrap Prompt

Use this to start a new Claude session with full project context:

```
Read the file 'AI_INSTRUCTIONS.md' in the project root. This file defines your full behavior and development workflow. You must:
- Follow it strictly
- Work in phases
- Never skip ahead
- Keep everything beginner-friendly

Then read these handoff files for full context:
- handoff/01-project-overview.md
- handoff/04-current-state.md
- handoff/05-roadmap-and-next-steps.md

Phases 1-3 are COMPLETE. Resume from Phase 4.
```

---

## Design Language Enforcement Prompt

Use this when starting any new UI work:

```
This project uses a consistent visual design language. Before building any UI:
1. Read Assets/Scripts/Editor/BuildMainMenuUI.cs for the color palette and patterns
2. All new screens must use:
   - AnimatedMenuBG shader background (RawImage + AnimatedMenuBG component)
   - The shared color palette (colAccent, colSurface, colText, etc.)
   - TMP text (TextMeshProUGUI), never legacy Text
   - Editor rebuild scripts with [MenuItem] for reproducibility
   - Dark card surfaces with subtle transparency
   - Blue accent interactive elements
3. User requirement: "clean modern blue neon cyber aesthetic - not too bold, not too cyber, keep it clean"
4. Settings must be full-screen panel swaps, NOT popup overlays
```

---

## Phase Continuation Prompt

When resuming mid-project:

```
Always follow AI_INSTRUCTIONS.md. Do not deviate.

Project status:
- Phases 1-3: COMPLETE
- Current: Phase [N]
- Design: Clean blue neon cyber, animated FBM shader backgrounds
- Architecture: Single scene, panel toggling, event-driven
- UI: Built via Editor scripts (MindArena menu), not manual scene editing

Execute the current phase directly. Do not explain. Do not ask.
```

---

## Key Context Facts (Copy Into Any Session)

```
MINDARENA QUICK CONTEXT:
- Unity 6 (6000.2.9f1) with URP 17.2.0
- Single scene architecture (SampleScene.unity)
- Singleton GameManager with DontDestroyOnLoad
- 6 game states: MainMenu, SelectMajor, PlayerTurn, BossAttack, Victory, GameOver
- UI screens toggled by UIManager subscribing to OnStateChanged
- UI built via Editor scripts: MindArena > Rebuild Main Menu UI / Rebuild Major Select UI
- Custom HLSL shader for animated backgrounds (FBM noise, organic flow)
- Color palette: accent (0.18,0.55,0.95), surface (0.06,0.08,0.16,0.85), text (0.85,0.92,1.0)
- Settings: volume slider, resolution dropdown, quality dropdown, fullscreen toggle, PlayerPrefs
- Major Select: CS unlocked, Business/Medicine/Law locked with "Locked in Demo"
- DAMAGE DISCREPANCY: AI_INSTRUCTIONS.md says -10/-10, GameManager has 25/20
- Audio folder is EMPTY
- MCP for Unity v9.6.7-beta.1 (local file package, path is machine-specific)
```

---

## Error Recovery Prompts

### If UI Looks Broken
```
The UI is broken. Run the rebuild:
1. Open Unity
2. Menu: MindArena > Rebuild Main Menu UI
3. Menu: MindArena > Rebuild Major Select UI
4. Save scene
```

### If MCP Can't Find GameObjects
```
MCP cannot find inactive GameObjects by name. Either:
1. Activate the parent screen first, then operate on children
2. Use editor scripts with Resources.FindObjectsOfTypeAll<Transform>()
```

### If Scripts Won't Compile
```
Check Unity console for errors. Common issues:
- Missing TMPro namespace: ensure TextMeshPro is imported (com.unity.ugui)
- Editor scripts must be in Assets/Scripts/Editor/ folder
- UnityEditor namespace only available in Editor scripts
```
