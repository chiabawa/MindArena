# 01 - Project Overview

**Purpose:** Complete technical and conceptual description of MindArena.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## What Is MindArena?

MindArena is a first-person, turn-based trivia boss fight game built in Unity. The player selects an academic major, enters a futuristic arena, and fights a boss ("The Examiner") by answering trivia questions. Correct answers deal damage to the boss; wrong answers cause the boss to attack the player.

## Tech Stack

| Component | Version/Detail |
|-----------|---------------|
| Engine | Unity 6 (6000.2.9f1) |
| Render Pipeline | Universal Render Pipeline (URP) 17.2.0 |
| UI System | Unity Legacy UI (UnityEngine.UI) + TextMeshPro |
| Shader Language | HLSL (URP-compatible) |
| AI Integration | MCP for Unity v9.6.7-beta.1 (local file package) |
| Input | Unity Input System 1.14.2 |
| IDE Support | Rider 3.0.38, Visual Studio 2.0.25 |
| Target Platform | PC (Windows) |

## Architecture

### Single Scene Design
Everything runs in `SampleScene.unity`. No scene loading. UI screens are GameObjects toggled on/off by game state.

### Singleton GameManager
`GameManager.cs` is the central state machine. Uses `DontDestroyOnLoad`. All systems subscribe to its events.

### Game States (enum `GameState`)
```
MainMenu -> SelectMajor -> PlayerTurn <-> BossAttack -> Victory / GameOver
```

### Event-Driven UI
- `OnStateChanged` - UIManager toggles screen visibility
- `OnPlayerHPChanged` / `OnBossHPChanged` - BattleUIController updates HP displays

### Screen Structure (under Canvas)
```
Canvas
  MainMenuScreen      (MainMenuUI component)
    Background        (AnimatedMenuBG + RawImage)
    MainPanel         (title, buttons)
    SettingsPanel     (volume, resolution, quality, fullscreen)
  SelectMajorScreen   (MajorSelectUI component)
    Background        (AnimatedMenuBG + RawImage)
    Card, Buttons...
  BattleScreen        (BattleUIController component)
  VictoryScreen       (EndScreenUI component)
  GameOverScreen      (EndScreenUI component)
```

### Question System
- `QuestionData` - Serializable class (question text, 4 options, correct index, major category, difficulty, damage)
- `QuestionBank` - ScriptableObject holding a List<QuestionData>, filters by major
- `TriviaController` - Loads random question from bank, fires events on correct/wrong
- Asset: `Assets/Questions/QuestionBank.asset`

### Combat Flow
1. Player is in `PlayerTurn` state, question displayed
2. Player selects answer
3. If correct: `CorrectFlow()` coroutine - camera attack sequence, boss takes damage
4. If wrong: `WrongFlow()` coroutine - boss attack state, camera shake, player takes damage
5. Check win/loss conditions, loop or end

### Camera System
`CameraController.cs` - Singleton with three views (Boss/Book/Attack). Smooth Slerp transitions. Shake effect for boss attacks.

### Visual Design
Clean modern blue neon cyber aesthetic. Not heavy/bold - clean and professional.
- Animated FBM noise shader background (organic flowing abstract)
- Blue accent color palette throughout
- Dark surfaces with subtle transparency
- Consistent design language across all screens

## Color Palette (shared across all UI)
```
Accent:     (0.18, 0.55, 0.95) - clean blue
AccentDim:  (0.10, 0.30, 0.60)
Surface:    (0.06, 0.08, 0.16, 0.85)
Text:       (0.85, 0.92, 1.0)
TextDim:    (0.5, 0.6, 0.75)
BtnMain:    (0.12, 0.45, 0.85)
BtnSec:     (0.08, 0.12, 0.25, 0.9)
Locked:     (0.12, 0.13, 0.18, 0.9)
LockedTxt:  (0.35, 0.38, 0.45)
```
