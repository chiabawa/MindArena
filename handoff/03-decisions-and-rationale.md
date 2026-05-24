# 03 - Decisions and Rationale

**Purpose:** Record of every significant design and technical decision with reasoning.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Architecture Decisions

### 1. Single Scene with Panel Toggling
**Decision:** All game states live in one scene (`SampleScene.unity`). Screens are GameObjects toggled on/off.
**Rationale:** Simplest possible architecture for a beginner-friendly project. No scene loading complexity. All references stay intact. GameManager singleton with DontDestroyOnLoad manages state.

### 2. Editor Scripts for UI Building
**Decision:** UI is built programmatically via `[MenuItem]` editor scripts rather than manual scene editing.
**Rationale:**
- Reproducible - run menu item to rebuild from scratch
- Version-controllable - the code IS the UI definition
- Fixes MCP limitations with inactive GameObjects (MCP can't find inactive objects by name)
- Allows nuking and rebuilding when structural changes are needed
- Consistent results across rebuilds

### 3. Settings as Full-Screen Panel Swap (NOT Popup)
**Decision:** MainMenuUI has `mainPanel` and `settingsPanel` as siblings. Opening settings hides the main panel entirely.
**Rationale:** User explicitly rejected popup/overlay approach. Settings should feel like a full screen replacement, not a dialog box layered on top.

### 4. Custom HLSL Shader for Background
**Decision:** Created a URP-compatible HLSL shader with FBM noise instead of a CPU-rendered texture.
**Rationale:** User rejected CPU-generated grid/pattern textures ("pajama pattern"). Required organic, flowing, abstract animated background. FBM noise with layered warping produces professional-quality visuals. GPU-rendered means zero CPU overhead.

### 5. RawImage for Shader Background (Not Image)
**Decision:** Background uses `RawImage` component, not `Image`.
**Rationale:** Unity's `Image` component uses sprites and doesn't easily support custom material rendering. `RawImage` accepts a material directly and renders the shader output. Required adding `_MainTex` property to shader for compatibility.

---

## Design Decisions

### 6. Blue Neon Cyber Aesthetic (Clean, Not Heavy)
**Decision:** Clean modern blue palette with subtle transparency and glow effects.
**Rationale:** User specified: "blue glossy modern neon videogame design" but "not too bold, not too cyber, not so heavy weight design, keep it clean." The palette uses muted blues with high-contrast accents rather than full neon saturation.

### 7. Consistent Color Palette Across All Screens
**Decision:** Same static readonly Color fields used in both BuildMainMenuUI.cs and BuildMajorSelectUI.cs.
**Rationale:** Professional games have visual consistency. The shared palette ensures main menu, settings, and major selection all feel like the same game.

### 8. Locked Majors Show "Locked in Demo" (Not Icons)
**Decision:** Locked major buttons show a status badge reading "Locked in Demo" with a subtle dark overlay.
**Rationale:** User explicitly requested removal of dollar sign icons and center LOCKED text. "Locked in Demo" communicates that the content exists but isn't available in this version, implying a full release will unlock them.

### 9. Left Accent Bar on Major Buttons
**Decision:** Each major button has a thin vertical accent bar on the left edge - blue for unlocked, dim for locked.
**Rationale:** Common UI pattern in modern game menus. Provides visual hierarchy and selection indication without being heavy.

---

## Technical Decisions

### 10. PlayerPrefs for Settings Persistence
**Decision:** Volume, resolution, quality, and fullscreen settings saved via PlayerPrefs.
**Rationale:** Simplest persistence mechanism in Unity. No file I/O needed. Works on all platforms. Appropriate for a beginner-friendly project. Can be upgraded to JSON file later if needed.

### 11. GetComponentInParent for Settings Back Navigation
**Decision:** SettingsUI.GoBack() calls `GetComponentInParent<MainMenuUI>().ShowMain()`.
**Rationale:** Avoids hard references or FindObjectOfType calls. Since SettingsPanel is a child of MainMenuScreen (which has MainMenuUI), GetComponentInParent naturally finds it. Clean dependency direction.

### 12. Event-Driven HP Updates
**Decision:** GameManager fires `OnPlayerHPChanged` and `OnBossHPChanged` events. BattleUIController subscribes.
**Rationale:** Decouples game logic from UI. Any number of systems can react to HP changes (UI, VFX, audio) without GameManager knowing about them.

### 13. Coroutine-Based Combat Sequencing
**Decision:** CorrectFlow() and WrongFlow() are coroutines with WaitForSeconds.
**Rationale:** Allows camera transitions, damage application, and state changes to happen in timed sequence. Simple to read and modify. The `busy` flag prevents double-submissions during animations.

### 14. MCP for Unity (Local File Package)
**Decision:** MCP for Unity installed as local file reference in manifest.json rather than from a registry.
**Rationale:** Beta software (v9.6.7-beta.1) not available on Unity Package Manager registry. Local file reference from `C:/Users/MyTech/Desktop/unity-mcp-beta (2)/unity-mcp-beta/MCPForUnity`. Note: This path is machine-specific and will need updating on new workspace.
