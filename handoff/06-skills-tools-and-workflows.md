# 06 - Skills, Tools, and Workflows

**Purpose:** How to use the tools, rebuild systems, and continue development.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## MCP for Unity

### What It Is
MCP (Model Context Protocol) for Unity allows Claude to directly manipulate the Unity Editor - creating GameObjects, modifying components, executing menu items, reading console logs, etc.

### Version
v9.6.7-beta.1 (local file package)

### Installation Path (MACHINE-SPECIFIC)
```
Packages/manifest.json entry:
"com.coplaydev.unity-mcp": "file:C:/Users/MyTech/Desktop/unity-mcp-beta (2)/unity-mcp-beta/MCPForUnity"
```
**WARNING:** This path will need updating on a new machine. Download the latest version from:
https://github.com/CoplayDev/unity-mcp

### Key MCP Tools Used
- `manage_gameobject` - Create/modify/delete GameObjects
- `manage_components` - Add/modify components and their properties
- `execute_menu_item` - Run editor menu items (including custom rebuild scripts)
- `find_gameobjects` - Search for objects in scene
- `read_console` - Check for errors
- `refresh_unity` - Force asset refresh / recompilation
- `manage_script` - Create/read scripts
- `manage_material` - Create/modify materials
- `manage_shader` - Create/modify shaders

### Known MCP Limitations
1. **Cannot find inactive GameObjects by name** - Use `Resources.FindObjectsOfTypeAll<Transform>()` in editor scripts instead
2. **Instance IDs change after domain reload** - Don't cache IDs across script compilations
3. **Complex UI hierarchies are fragile via MCP** - Use editor rebuild scripts for reliable results

---

## UI Rebuild Workflow

### How UI Is Built
UI is NOT manually arranged in the scene editor. It's built programmatically via Editor scripts.

### Rebuild Commands (Unity Menu)
- `MindArena > Rebuild Main Menu UI` - Nukes and rebuilds MainMenuScreen and all children
- `MindArena > Rebuild Major Select UI` - Nukes and rebuilds SelectMajorScreen and all children

### When to Rebuild
- After any change to BuildMainMenuUI.cs or BuildMajorSelectUI.cs
- After script compilation errors are fixed
- When UI looks broken or references are lost
- The rebuild is non-destructive (deletes all children, rebuilds from scratch)

### How Rebuild Scripts Work
1. Find the screen GameObject using `Resources.FindObjectsOfTypeAll<Transform>()`
2. Activate it (needed to work with it)
3. Delete all children via `Undo.DestroyObjectImmediate`
4. Rebuild entire hierarchy programmatically
5. Wire component references (buttons, sliders, etc.)
6. Deactivate screen (UIManager controls visibility at runtime)
7. Mark dirty for save

---

## Development Workflow with AI

### AI_INSTRUCTIONS.md
The master control file. Located at project root. Defines:
- Execution mode (DO, don't explain)
- Phase-by-phase development plan
- Game design specification
- Visual requirements

### Phase Protocol
1. AI executes one phase at a time
2. Reports: Progress Summary, Current Phase, Next Phase
3. Waits for "Next Phase" approval before continuing
4. Never skips phases

### Script Creation Pattern
1. Write the .cs file to Assets/Scripts/ (or Assets/Scripts/Editor/)
2. Call `refresh_unity` with `compile=request` to trigger compilation
3. Wait for compilation to complete
4. Then use the new types in MCP operations or editor scripts

---

## Key File Locations

| Purpose | Path |
|---------|------|
| All game scripts | `Assets/Scripts/` |
| Editor-only scripts | `Assets/Scripts/Editor/` |
| Materials & shader | `Assets/Materials/` |
| Question data | `Assets/Questions/QuestionBank.asset` |
| Scene file | `Assets/Scenes/SampleScene.unity` |
| Audio (empty) | `Assets/Audio/` |
| URP settings | `Assets/Settings/` |
| Package manifest | `Packages/manifest.json` |
| AI instructions | `AI_INSTRUCTIONS.md` (project root) |

---

## Unity Version

**Unity 6 (6000.2.9f1)** - Make sure to open with this exact version to avoid upgrade issues.
