# 09 - Open Questions

**Purpose:** Unresolved issues, known discrepancies, and ambiguities requiring decisions.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Critical

### 1. Damage Value Discrepancy
- **AI_INSTRUCTIONS.md** says: Correct = Boss HP -10, Wrong = Player HP -10
- **GameManager.cs** has: PlayerAttackDamage = 25, BossAttackDamage = 20
- **PlayerStats.cs** has: baseAttackDamage = 25, majorBonusDamage = 10
- **QuestionData.cs** has: damageOnCorrect = 25 (default)
- **Impact:** With current values (25 damage), Boss (200 HP) dies in 8 hits. With AI_INSTRUCTIONS values (10), Boss dies in 20 hits.
- **Decision needed:** Which values to use? This affects game pacing significantly.

### 2. Question Content Volume
- **QuestionBank.asset** exists at `Assets/Questions/` but content quantity is unknown
- **Risk:** If fewer than ~20 CS questions exist, players will see repeats quickly
- **Decision needed:** How many questions are needed for demo? Who creates them?

---

## Important

### 3. Audio Is Completely Missing
- `Assets/Audio/` is empty
- No sound effects, no music, no audio system
- **Minimum needed for sellable game:** Menu click, correct answer, wrong answer, boss hit, boss hard mode, victory, game over, background music
- **Decision needed:** Source audio (free assets, purchase, generate?) and when to integrate

### 4. BattleUIController Discovery Pattern
- Auto-discovers UI elements by GameObject name (e.g., "QuestionText", "AnswerButton_A")
- When Battle UI is rebuilt with new design language, element names MUST match exactly
- **Risk:** Name mismatch = broken gameplay UI
- **Alternative:** Wire references via editor script like MainMenu/MajorSelect

### 5. MCP Package Path Is Machine-Specific
- `manifest.json` references: `"file:C:/Users/MyTech/Desktop/unity-mcp-beta (2)/unity-mcp-beta/MCPForUnity"`
- This path will NOT exist on a new machine
- **Fix:** Download latest MCP for Unity and update the path, or install via proper package registry if available

### 6. PlayerStats vs GameManager Redundancy
- `PlayerStats.cs` tracks HP, attack damage, score independently
- `GameManager.cs` also tracks PlayerHP, PlayerAttackDamage
- Both systems exist but may not be properly synced
- **Decision needed:** Consolidate into one system or define clear ownership

---

## Minor

### 7. Boss Hard Mode Not Connected to Visuals
- `BossController.cs` tracks `isInHardMode` (triggers at 50% HP)
- Attack increases from 20 to 35
- No visual indicator, no UI feedback, no VFX change
- **Phase 9 should address this**

### 8. EndScreenUI Is a Stub
- Only binds a single restart button
- No score display, no stats, no visual design
- **Phase 10 should address this**

### 9. Fullscreen Toggle Default
- Defaults to current screen state via `Screen.fullScreen`
- If game starts windowed, toggle shows unchecked
- May want to default to fullscreen for published game

### 10. Version Text Hardcoded
- MainMenu shows "v0.1 ALPHA" - hardcoded in BuildMainMenuUI.cs
- Should be updated as project progresses or pulled from a config

---

## Questions for Project Owner

1. What damage values should be used? (10/10 per instructions, or 25/20 per code?)
2. How many trivia questions exist currently in QuestionBank.asset?
3. Is audio a priority for the next phase, or later?
4. Are there 3D models in the scene already, or do they need to be created/imported?
5. Is the sci-fi asset pack (`Assets/Data/Sci-fi_assets/`) being used for the arena?
6. Target demo length: how many questions should one game session last?
