# MindArena Screenshot Guide for Thesis

## How to take screenshots
In Unity: Play the game, at each moment press **Windows + Print Screen** or use **Snipping Tool** to capture the game view.

---

## Screenshots You Need to Capture (Play Mode)

### Phase 1 - Core Structure
Already documented in code. Show the hierarchy in Unity Editor:
- [ ] Screenshot of Unity hierarchy showing GameManager, Player, Boss, UI, EventSystem, ArenaRoot

### Phase 2 - Main Menu
- [ ] Main Menu screen (Start Game + Settings buttons visible)
- [ ] Settings panel (Volume, Resolution, Quality, Fullscreen options)

### Phase 3 - Major Selection
- [ ] Major Selection screen (Computer Science unlocked, 3 locked majors)

### Phase 4 - Arena + Player View (CAPTURED - in Documentation/Phase4_Arena/)
- [x] arena_player_pov.png — First-person view of arena with hands
- [x] arena_overhead.png — Top-down view showing full arena structure
- [x] arena_side_angle.png — Side view showing tiers and scale
- [x] boss_closeup.png — Close-up of the boss robot on platform
- [ ] Book hand close-up (look at book during gameplay)
- [ ] Glove hand close-up (during attack phase)

### Phase 5 - Cinematic (CAPTURED - in Documentation/Phase5_Cinematic/)
- [x] cinematic_start_position.png — Camera start position (high above)
- [ ] Cinematic mid-point (camera swooping down)
- [ ] Boss rising from platform

### Phase 6-9 - Combat Loop
- [ ] Book overlay showing question on left page, answers on right
- [ ] Player answering a question (clicking an answer button)
- [ ] Projectile firing from glove toward boss
- [ ] Camera tracking projectile in flight
- [ ] Boss getting hit (correct answer)
- [ ] Boss dodging (wrong answer)
- [ ] Boss counter-attack projectile coming back
- [ ] Screen shake effect after being hit
- [ ] HP bars showing damage (Player HP and Boss HP)

### Phase 10 - End System
- [ ] Victory screen (press V during combat to trigger)
- [ ] Game Over screen (press G during combat to trigger)

### Additional Thesis Screenshots
- [ ] Unity Editor showing the project structure
- [ ] Script files open in VS Code / editor
- [ ] questions.json file showing question data
- [ ] Console output showing game flow logs

---

## Quick Capture Steps

1. **Play** the game in Unity
2. **Main Menu** → screenshot
3. **Settings** → screenshot → Back
4. **Start Game** → Major Selection → screenshot
5. **Select Computer Science** → wait for cinematic → screenshot during swoop
6. **Book view** with question → screenshot
7. **Answer correctly** → watch projectile → screenshot mid-flight
8. **Answer wrong** → watch dodge + counter → screenshot
9. **Press V** → Victory screen → screenshot
10. **Press G** → Game Over screen → screenshot

All screenshots save to: Assets/Documentation/[PhaseFolder]/
