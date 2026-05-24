# 04 - Current State

**Purpose:** Exact state of every system as of this handoff.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Phase Completion Status

| Phase | Name | Status |
|-------|------|--------|
| 1 | Core Structure | COMPLETE (verified) |
| 2 | Main Menu | COMPLETE |
| 3 | Major Selection | COMPLETE |
| 4 | Arena + Player View | NOT STARTED |
| 5 | Cinematic | NOT STARTED |
| 6 | Question System | NOT STARTED (backend exists, UI in book not built) |
| 7 | Camera System | NOT STARTED (controller exists, integration not done) |
| 8 | Combat | NOT STARTED (logic exists, visual flow not done) |
| 9 | Effects | NOT STARTED |
| 10 | End System | NOT STARTED (stub exists) |

---

## System-by-System State

### GameManager
- **Status:** Functional
- **HP Values:** Player 100/100, Boss 200/200
- **Damage:** PlayerAttackDamage=25, BossAttackDamage=20
- **DISCREPANCY:** AI_INSTRUCTIONS.md specifies -10/-10 damage. GameManager has 25/20. Not yet reconciled.
- **State flow works:** MainMenu -> SelectMajor -> PlayerTurn <-> BossAttack -> Victory/GameOver

### Main Menu UI
- **Status:** Fully built and functional
- **Components:** Animated BG, MainPanel (title/buttons), SettingsPanel (volume/resolution/quality/fullscreen)
- **Panel swap:** Works correctly - Settings replaces main panel, not overlay
- **Rebuild:** Menu Item `MindArena > Rebuild Main Menu UI`

### Settings
- **Status:** Fully functional
- **Volume:** Slider with percentage display, saves to PlayerPrefs, controls AudioListener.volume
- **Resolution:** Dropdown auto-populates from Screen.resolutions
- **Quality:** Dropdown from QualitySettings.names
- **Fullscreen:** Toggle with PlayerPrefs persistence
- **Apply:** Saves all settings
- **Back:** Returns to main menu panel

### Major Selection UI
- **Status:** Fully built and functional
- **CS Button:** Unlocked, blue accent, green "Available" badge, calls ChooseMajor("Computer Science")
- **Business/Medicine/Law:** Locked, dim styling, "Locked in Demo" badges, interactable=false
- **Back Button:** Returns to main menu
- **Rebuild:** Menu Item `MindArena > Rebuild Major Select UI`

### Animated Background Shader
- **Status:** Functional on both MainMenuScreen and SelectMajorScreen
- **Shader:** `MindArena/MenuBackground` at `Assets/Materials/MenuBG.shader`
- **Runtime:** AnimatedMenuBG.cs creates material instance, applies to RawImage

### Camera Controller
- **Status:** Code exists, not integrated with gameplay yet
- **Views:** Boss, Book, Attack with Slerp transitions
- **Shake:** Boss attack camera shake implemented
- **Integration:** Subscribes to OnStateChanged, resets to Boss view on non-gameplay states

### Trivia System
- **Status:** Backend code exists, not connected to gameplay UI
- **QuestionBank.asset:** Exists at `Assets/Questions/QuestionBank.asset` (content quantity unknown)
- **TriviaController:** Loads random questions by major, fires events
- **BattleUIController:** Auto-discovers UI elements by name (QuestionText, AnswerButton_A/B/C/D, etc.)

### Battle UI
- **Status:** BattleUIController code exists but BattleScreen UI not built with new design language
- **Needs:** Full UI rebuild matching the established blue neon aesthetic

### Boss Controller
- **Status:** Code exists
- **Hard mode:** At 50% HP (threshold=100), attack increases from 20 to 35

### Player Stats
- **Status:** Code exists
- **Base attack:** 25, Major bonus: 10
- **Score:** 100 points per correct answer

### End Screens
- **Status:** Stub only (`EndScreenUI.cs` just binds a restart button)
- **Needs:** Full Victory and GameOver screen design + build

### Audio
- **Status:** `Assets/Audio/` directory exists but is EMPTY
- **No audio files, no audio system implemented**

### 3D Assets
- **Materials exist:** BookCover, BookPages, GloveGlowMat, GloveMat, HologramMat, NeonRingBlue, NeonRingRed, SkinColor
- **Arena/Boss 3D models:** Status unknown from code alone - likely placeholders or ProBuilder geometry in scene
- **Sci-fi assets:** `Assets/Data/Sci-fi_assets/` subdirectory exists

---

## Known Working Flows

1. Launch game -> Main Menu appears with animated background
2. Click Settings -> Settings panel replaces main panel
3. Adjust volume/resolution/quality/fullscreen -> Apply -> Saved to PlayerPrefs
4. Click Back -> Returns to main panel
5. Click Start Game -> Major Selection screen appears with animated background
6. Click Computer Science -> Transitions to PlayerTurn state
7. Click Back (from Major Select) -> Returns to Main Menu
8. Locked majors are visually distinct and non-interactable
