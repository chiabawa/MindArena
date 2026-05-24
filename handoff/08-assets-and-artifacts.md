# 08 - Assets and Artifacts

**Purpose:** Complete file inventory with paths, types, and descriptions.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Scripts - Runtime (`Assets/Scripts/`)

| File | Type | Description |
|------|------|-------------|
| `GameManager.cs` | Singleton MonoBehaviour | Central state machine. HP, damage, combat coroutines, events. DontDestroyOnLoad. |
| `GameState.cs` | Enum | MainMenu, SelectMajor, PlayerTurn, BossAttack, Victory, GameOver |
| `UIManager.cs` | MonoBehaviour | Subscribes to OnStateChanged, toggles 5 screen GameObjects |
| `MainMenuUI.cs` | MonoBehaviour | Panel swap between MainPanel and SettingsPanel. Start/Settings buttons. |
| `SettingsUI.cs` | MonoBehaviour | Volume slider, resolution/quality dropdowns, fullscreen toggle, PlayerPrefs |
| `MajorSelectUI.cs` | MonoBehaviour | 4 major buttons, 3 lock overlays, back button. Only CS selectable. |
| `AnimatedMenuBG.cs` | MonoBehaviour | Creates material from MenuBackground shader, applies to RawImage |
| `PlayerStats.cs` | MonoBehaviour | HP, attack damage, score tracking, major bonus |
| `BossController.cs` | MonoBehaviour | HP, attack damage, hard mode at 50% HP |
| `CameraController.cs` | Singleton MonoBehaviour | Three views (Boss/Book/Attack), Slerp transitions, shake effect |
| `TriviaController.cs` | MonoBehaviour | Loads random questions from QuestionBank, fires correct/wrong events |
| `BattleUIController.cs` | MonoBehaviour | Auto-discovers UI by name, binds answer buttons, displays HP |
| `EndScreenUI.cs` | MonoBehaviour | Stub - binds restart button |
| `QuestionBank.cs` | ScriptableObject | List of QuestionData, filter by major |
| `QuestionData.cs` | Serializable class | questionText, options[4], correctIndex, majorCategory, difficulty, damageOnCorrect |

## Scripts - Editor Only (`Assets/Scripts/Editor/`)

| File | Type | Description |
|------|------|-------------|
| `BuildMainMenuUI.cs` | Editor utility | [MenuItem] Rebuilds MainMenuScreen: BG, MainPanel, SettingsPanel, all wiring. 462 lines. |
| `BuildMajorSelectUI.cs` | Editor utility | [MenuItem] Rebuilds SelectMajorScreen: BG, card, 4 major buttons, all wiring. 268 lines. |
| `MindArenaLighting.cs` | InitializeOnLoad | Sets ambient light, fog settings on editor load |

## Materials (`Assets/Materials/`)

| File | Type | Description |
|------|------|-------------|
| `MenuBG.shader` | HLSL Shader | URP-compatible animated background. FBM noise, 3-color gradient, vignette. |
| `BookCover.mat` | Material | For book model (left hand) |
| `BookPages.mat` | Material | For book pages |
| `GloveMat.mat` | Material | For glove model (right hand) |
| `GloveGlowMat.mat` | Material | Glow effect on glove |
| `HologramMat.mat` | Material | Hologram effect material |
| `NeonRingBlue.mat` | Material | Blue neon ring (arena decoration) |
| `NeonRingRed.mat` | Material | Red neon ring (arena decoration) |
| `SkinColor.mat` | Material | Skin tone for hand/arm |

## Data Assets

| File | Type | Description |
|------|------|-------------|
| `Assets/Questions/QuestionBank.asset` | ScriptableObject | Question database (content quantity unknown) |

## Scene

| File | Description |
|------|-------------|
| `Assets/Scenes/SampleScene.unity` | The one and only scene. Contains Canvas with all UI screens, GameManager, camera. |

## Configuration

| File | Description |
|------|-------------|
| `AI_INSTRUCTIONS.md` | Master AI behavior/workflow document. 10 phases, game design, visual requirements. |
| `Packages/manifest.json` | Unity package dependencies including MCP for Unity (local file ref) |
| `Assets/Settings/` | URP pipeline assets (PC_PipelineAsset, Mobile_PipelineAsset, DefaultVolumeProfile) |

## Empty / Placeholder

| Path | Status |
|------|--------|
| `Assets/Audio/` | Directory exists, NO files |
| `Assets/Prefabs/` | May contain prefabs (not inventoried in detail) |
| `Assets/Data/Sci-fi_assets/` | Sci-fi asset subdirectory (contents not inventoried) |

---

## Dependency Map

```
GameManager
  <- UIManager (subscribes to OnStateChanged)
  <- CameraController (subscribes to OnStateChanged)
  <- BattleUIController (subscribes to OnPlayerHPChanged, OnBossHPChanged)
  -> TriviaController (calls LoadNextQuestion)

MainMenuUI
  -> GameManager.StartGame()
  -> SettingsUI (panel swap)

SettingsUI
  -> MainMenuUI.ShowMain() (via GetComponentInParent)
  -> PlayerPrefs (persistence)

MajorSelectUI
  -> GameManager.ChooseMajor()
  -> GameManager.GoToMainMenu()

TriviaController
  -> QuestionBank (loads questions)
  -> GameManager.AnswerCorrect() / AnswerWrong()

BattleUIController
  -> TriviaController (submits answers)

AnimatedMenuBG
  -> MenuBG.shader (creates material at runtime)

BuildMainMenuUI (Editor)
  -> MainMenuUI (wires references)
  -> SettingsUI (adds component, wires references)

BuildMajorSelectUI (Editor)
  -> MajorSelectUI (wires references)
```
