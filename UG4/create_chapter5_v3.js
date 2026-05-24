const fs = require("fs");
const { Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell,
        AlignmentType, HeadingLevel, BorderStyle, WidthType, ShadingType,
        PageBreak, Footer, PageNumber } = require("docx");

const F = "Arial";
const border = { style: BorderStyle.SINGLE, size: 1, color: "999999" };
const borders = { top: border, bottom: border, left: border, right: border };
const cm = { top: 60, bottom: 60, left: 100, right: 100 };
const TH = "D5E8F0";
const CW = 8787;

function b(text) { return new Paragraph({ spacing: { line: 360, after: 120 }, children: [new TextRun({ text, font: F, size: 24 })] }); }
function bl() { return new Paragraph({ spacing: { line: 360 }, children: [] }); }
function sh(text) { return new Paragraph({ spacing: { before: 240, after: 120, line: 360 }, children: [new TextRun({ text, font: F, size: 28, bold: true })] }); }
function ssh(text) { return new Paragraph({ spacing: { before: 180, after: 100, line: 360 }, children: [new TextRun({ text, font: F, size: 24, bold: true })] }); }
function fig(cap) { return [
  new Paragraph({ spacing: { before: 200, after: 80 }, alignment: AlignmentType.CENTER, shading: { fill: "FFF2CC", type: ShadingType.CLEAR }, children: [new TextRun({ text: "[INSERT SCREENSHOT HERE]", font: F, size: 24, italics: true, color: "996600" })] }),
  new Paragraph({ spacing: { after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: cap, font: F, size: 20, italics: true })] }),
];}
function listing(cap) { return new Paragraph({ spacing: { before: 80, after: 120 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: cap, font: F, size: 20, italics: true })] }); }
function cd(lines) { return lines.map(l => new Paragraph({ spacing: { line: 276 }, indent: { left: 720 }, children: [new TextRun({ text: l, font: "Consolas", size: 20 })] })); }
function hc(t, w) { return new TableCell({ borders, width: { size: w, type: WidthType.DXA }, shading: { fill: TH, type: ShadingType.CLEAR }, margins: cm, children: [new Paragraph({ children: [new TextRun({ text: t, font: F, size: 20, bold: true })] })] }); }
function dc(t, w, s) { return new TableCell({ borders, width: { size: w, type: WidthType.DXA }, shading: s ? { fill: "F2F7FA", type: ShadingType.CLEAR } : undefined, margins: cm, children: [new Paragraph({ children: [new TextRun({ text: t, font: F, size: 20 })] })] }); }
function tc(t) { return new Paragraph({ spacing: { before: 80, after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: t, font: F, size: 20, italics: true })] }); }

const scripts = [
  ["GameManager.cs", "Central state machine, combat flow, HP tracking, session stats", "340"],
  ["BattleHUD.cs", "In-game HUD: HP bars, phase indicators, damage popups, streak counter", "296"],
  ["CameraController.cs", "Three camera views, transitions, projectile tracking, screen shake", "254"],
  ["SettingsUI.cs", "Settings panel: volume, resolution filter, quality presets, pill toggle", "251"],
  ["BossController.cs", "Boss health, dodge, counter-attack, idle bob, death sequence, sparks", "228"],
  ["BookQuestionUI.cs", "Tome-style question display, answer handling, fade animations, feedback", "221"],
  ["SFXManager.cs", "Procedural audio generation and playback (7 synthesised clips)", "206"],
  ["ArenaCinematic.cs", "Intro camera sweep and boss entrance animation", "114"],
  ["TriviaController.cs", "Question loading, 3-phase difficulty system, answer validation", "113"],
  ["MagicProjectile.cs", "Projectile spawning with trails and glow lights", "93"],
  ["MenuButton.cs", "Game-style button: gold accent bar, hover shift, click flash", "88"],
  ["MenuParticles.cs", "Floating golden dust mote particle system for menus", "86"],
  ["PillToggle.cs", "iOS-style sliding toggle for fullscreen setting", "77"],
  ["EndScreenUI.cs", "Victory and Game Over screens with live session statistics", "70"],
  ["NeonPulse.cs", "Slow intensity pulse on arena neon ring materials", "42"],
  ["Others (15 scripts)", "UIManager, MainMenuUI, MajorSelectUI, AnimatedMenuBG, etc.", "~600"],
];
const audio = [
  ["Click", "Short 800 Hz tick (50 ms)", "UI button interactions"],
  ["Correct", "Rising two-note tone C5 to E5 (350 ms)", "Correct answer selected"],
  ["Wrong", "Descending two-note tone E4 to A3 (400 ms)", "Wrong answer selected"],
  ["Fire", "Rising frequency sweep with noise (300 ms)", "Projectile launched"],
  ["Hit", "Low-frequency burst with noise (200 ms)", "Projectile impact on target"],
  ["Victory", "Ascending three-note chord C5-E5-G5 (600 ms)", "Boss defeated"],
  ["Defeat", "Descending two-note chord G3-D3 (600 ms)", "Player defeated"],
];
const phases = [
  ["Phase 1 (Easy)", "200 to 101", "D1 only", "10", "General literacy questions"],
  ["Phase 2 (Medium)", "100 to 41", "D2 only", "10", "Introductory CS questions"],
  ["Phase 3 (Hard)", "40 to 0", "D3 only", "20", "Advanced CS questions"],
];
function mt(h, r, w) { return new Table({ width: { size: CW, type: WidthType.DXA }, columnWidths: w, rows: [
  new TableRow({ children: h.map((x,i) => hc(x, w[i])) }),
  ...r.map((row,ri) => new TableRow({ children: row.map((c,ci) => dc(c, w[ci], ri%2===1)) })),
]}); }

const doc = new Document({
  styles: { default: { document: { run: { font: F, size: 24 } } }, paragraphStyles: [
    { id: "Heading1", name: "Heading 1", basedOn: "Normal", next: "Normal", quickFormat: true, run: { size: 32, bold: true, font: F }, paragraph: { spacing: { before: 360, after: 240 }, outlineLevel: 0 } },
  ]},
  sections: [{
    properties: { page: { size: { width: 11906, height: 16838 }, margin: { top: 1418, bottom: 1418, left: 1701, right: 1418 } } },
    footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: [PageNumber.CURRENT], font: F, size: 20 })] })] }) },
    children: [

      // ═══ CHAPTER HEADING ═══
      new Paragraph({ heading: HeadingLevel.HEADING_1, children: [new TextRun({ text: "Chapter 5: System Creation and Implementation", font: F, size: 32, bold: true })] }),

      // ═══ 5.1 ═══
      sh("5.1 Development Tools and Environment"),
      b("The game was developed using Unity 6000.2.9f1 (Unity Technologies, 2024) with the Universal Render Pipeline (URP), which provides a balance between visual quality and performance suitable for the target platform. All game logic was written in C# (Microsoft, 2024) and edited in Visual Studio. The project was developed and tested on Windows 11 with an NVIDIA RTX-class GPU."),
      b("Three-dimensional character and environmental assets were sourced from pre-existing asset packs that had been imported into the Unity project prior to the implementation phase. These include the Sci-Fi Robots Bundle (used for the boss character model), the iPoly3D Server Room pack, the Dzeruza Minimal Sci-Fi Pack, and the Cosmic Retro Computer pack. No custom 3D modelling was performed; instead, the arena environment was constructed procedurally through Editor scripts that arrange Unity primitive shapes (cylinders and cubes) and assign programmatically generated materials. This procedural approach allowed rapid iteration and guaranteed reproducible results."),
      b("The user interface was built with Unity\u2019s Canvas system in Screen Space Overlay mode, using TextMesh Pro (TMP) for text rendering. TMP provides superior text quality through signed distance field rendering and supports advanced typographic features such as character spacing, underlay glow, and inline size tags (Unity Technologies, 2024). Sound effects were generated procedurally at runtime using Unity\u2019s AudioClip.Create API with sine wave synthesis, eliminating external audio file dependencies. A custom HLSL shader was written for the animated menu background using layered fractal Brownian motion noise. The question database is stored as a JSON file (Bray, 2017) in StreamingAssets containing 502 multiple-choice questions, with a ScriptableObject fallback."),
      ...fig("Figure 5.1 \u2014 Unity Editor development environment showing the MindArena project"),
      ...fig("Figure 5.2 \u2014 Assets folder structure in the Unity Project window"),

      // ═══ 5.2 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.2 Game Architecture"),
      b("The game follows a centralised state machine architecture controlled by a singleton GameManager component. The GameManager maintains the current game state and exposes C# events that other components subscribe to in order to react to state transitions. This event-driven architecture ensures that individual systems remain decoupled; the UIManager, CameraController, BattleHUD, and BookQuestionUI each listen to the OnStateChanged event independently and update their own behaviour accordingly."),
      b("The game defines seven discrete states, enumerated in the GameState type. Listing 5.1 shows the complete enumeration and an example of how the GameManager transitions between states during gameplay."),
      bl(),
      ...cd([
        "// GameState.cs \u2014 All possible game states",
        "public enum GameState {",
        "    MainMenu, SelectMajor, Cinematic,",
        "    PlayerTurn, BossAttack,",
        "    Victory, GameOver",
        "}",
      ]),
      bl(),
      ...cd([
        "// GameManager.cs \u2014 State transition example",
        "public void ChooseMajor(string major) {",
        "    SelectedMajor = major;",
        "    CurrentState = GameState.Cinematic;",
        "    OnStateChanged?.Invoke(CurrentState);",
        "    ArenaCinematic.Instance.PlayIntroCinematic();",
        "}",
      ]),
      listing("Listing 5.1 \u2014 GameState enumeration and a state transition in GameManager.cs"),
      b("The project comprises 30 C# scripts totalling approximately 3,260 lines of code. Table 5.1 presents the principal scripts and their responsibilities."),
      bl(),
      mt(["Script", "Purpose", "Lines"], scripts, [2200, 5387, 1200]),
      tc("Table 5.1 \u2014 Overview of principal project scripts and their responsibilities"),
      ...fig("Figure 5.3 \u2014 Game state machine flow diagram"),
      ...fig("Figure 5.4 \u2014 GameManager component in the Unity Inspector"),

      // ═══ 5.3 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.3 Arena Construction"),
      b("The arena environment was constructed procedurally through an Editor script (BuildArena.cs) that generates all geometry at design time using Unity primitive shapes. This approach was chosen over manual scene composition because it allowed rapid iteration and guaranteed reproducibility. The arena is assembled in eight sequential stages, each adding a layer of visual complexity."),
      b("The first stage creates the arena floor as a large cylinder with a radius of 18 units, rendered with a dark metallic URP Lit material. The second stage arranges 32 cube segments in a circle at radius 19 to form a continuous barrier wall. The third stage places five concentric rings of small cubes on the floor using unlit emissive materials in cyan and red, together with neon strips mounted on the inner wall face. These neon elements establish the futuristic digital theme associated with the Computer Science major."),
      b("The fourth stage constructs three tiers of spectator seating at increasing radii (23, 28, and 33 units) and heights. The fifth stage adds a roof structure comprising a ring of panels at height 14 and four crossing trusses. The sixth stage places a cylinder platform at coordinates (0, 0, 14) for the boss. The seventh stage instantiates the robot character prefab from the Sci-Fi Robots Bundle on the platform, scaled to 1.5 times its original size and rotated to face the player. The eighth stage configures eight stadium spotlights, a dedicated boss spotlight, and dark ambient lighting with exponential squared fog."),
      ...fig("Figure 5.5 \u2014 Arena construction stages: empty scene, floor, walls, neon rings"),
      ...fig("Figure 5.6 \u2014 Arena construction stages: seating tiers, roof, boss, lighting"),
      ...fig("Figure 5.7 \u2014 Complete arena viewed from the cinematic camera angle"),

      ssh("5.3.1 Arena Lighting and Atmosphere"),
      b("The arena\u2019s atmospheric quality was enhanced through the URP Volume system. A Global Volume component applies Bloom (intensity 0.8, threshold 0.9, scatter 0.65), Vignette (intensity 0.35, smoothness 0.4), and Tonemapping. Exponential squared fog with a density of 0.035 and a dark blue-black colour adds depth, causing the seating tiers and roof to recede into shadow while the boss platform remains clearly lit. A point light beneath the boss platform provides an upward blue-cyan glow (intensity 15, range 6 units). A NeonPulse script on the arena root oscillates all neon ring material intensities between 60 and 130 percent at 0.8 Hz, creating a gentle breathing effect."),

      // ═══ 5.4 ═══
      sh("5.4 Player Hands and First-Person View"),
      b("The player\u2019s perspective is rendered through a first-person camera positioned at a height of 1.6 units. Two hand models are visible: the left hand holds a trivia book constructed from cube primitives, and the right hand wears a glove with emissive accents. A GloveFirePoint transform on the right hand marks the projectile spawn position."),
      b("The CameraController singleton manages three predefined orientations: Boss View (default forward), Book View (tilted downward with the book raised), and Attack View (focused on the glove before firing). Transitions use smooth quaternion interpolation with smoothstep easing for natural deceleration."),
      ...fig("Figure 5.8 \u2014 First-person player view showing book and glove hands"),

      // ═══ 5.5 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.5 Question System and Difficulty Engineering"),
      b("The question system encompasses runtime loading, presentation, and a rigorous offline content pipeline developed to ensure fair, well-calibrated trivia content."),

      ssh("5.5.1 Question Storage and Loading"),
      b("The primary source is a JSON file (questions.json) in StreamingAssets. Each record contains the question text, four answer options, the correct answer index, a difficulty level (1 to 3), and a major category. The QuestionLoader class reads and caches this file at session start, as shown in Listing 5.2. A ScriptableObject fallback is used if the JSON file is unavailable."),
      bl(),
      ...cd([
        "// QuestionLoader.cs \u2014 JSON loading and caching",
        "public static List<QuestionData> LoadAll() {",
        "    if (cachedQuestions != null) return cachedQuestions;",
        "    string path = Path.Combine(",
        "        Application.streamingAssetsPath, \"questions.json\");",
        "    string json = File.ReadAllText(path);",
        "    var wrapper = JsonUtility.FromJson",
        "        <QuestionListWrapper>(json);",
        "    // Deserialise into QuestionData objects...",
        "}",
      ]),
      listing("Listing 5.2 \u2014 Question loading and caching from JSON in QuestionLoader.cs"),

      ssh("5.5.2 Content Audit and Answer Bias Correction"),
      b("During testing, two content quality issues were identified. First, all 502 questions had the correct answer at index 0 (option A was always correct). A Python script shuffled the options while updating the correct index, producing an even distribution across all four positions."),
      b("Second, at difficulty levels 2 and 3, the correct answer was the longest option 85.4 and 93.3 percent of the time respectively. Players could exploit this by selecting the longest answer without reading the question. Contextual suffix expansion on short wrong answers and manual distractor rewriting reduced this to approximately 20 to 22 percent across all tiers, consistent with random chance for four-option multiple choice."),

      ssh("5.5.3 Difficulty Tier Calibration"),
      b("The 502 questions were classified into three difficulty tiers through multiple audit passes:"),
      b("Difficulty 1 (General Literacy): 144 questions (28.7 percent). Topics that a school graduate or non-CS major would know: common technology acronyms (CPU, RAM, USB, WiFi), basic computer components, famous companies and figures, and general internet concepts."),
      b("Difficulty 2 (Introductory CS): 122 questions (24.3 percent). Topics from a first programming course or casual technology use: variables, loops, functions, common development acronyms (HTML, CSS, SQL, OOP), basic object-oriented concepts, and surface-level web and database terminology."),
      b("Difficulty 3 (Advanced CS): 236 questions (47.0 percent). Topics requiring university-level CS knowledge: algorithm complexity, data structures, operating system internals, networking protocols, design patterns, and distributed systems."),
      b("The D3 tier intentionally contains a larger number of questions than the other tiers despite Phase 3 covering only the final 20 percent of the boss\u2019s health (HP 40 to 0). This over-provisioning ensures that repeated playthroughs encounter different D3 questions each time, maintaining variety and replayability in the most challenging phase of the fight. With only two to three D3 questions required per game, a pool of 236 provides substantial rotation."),

      ssh("5.5.4 Progressive Difficulty System"),
      b("The TriviaController implements a strict three-phase difficulty system tied to the boss\u2019s remaining health points. Each phase exclusively draws from a single difficulty tier, as shown in Listing 5.3 and summarised in Table 5.2."),
      bl(),
      ...cd([
        "// TriviaController.cs \u2014 Phase-to-difficulty mapping",
        "private int GetDifficultyFromBossHP() {",
        "    int bossHP = GameManager.Instance.BossHP;",
        "    if (bossHP > 100) return 1; // Phase 1",
        "    if (bossHP > 40)  return 2; // Phase 2",
        "    return 3;                   // Phase 3",
        "}",
      ]),
      listing("Listing 5.3 \u2014 Strict phase-to-difficulty mapping in TriviaController.cs"),
      bl(),
      mt(["Phase", "Boss HP Range", "Question Tier", "Wrong Damage", "Description"], phases, [1400, 1400, 1200, 1400, 3387]),
      tc("Table 5.2 \u2014 Three-phase progressive difficulty system"),
      b("This design eases the player in with accessible general-knowledge questions, transitions to introductory CS in the middle phase, and concludes with challenging advanced questions. The doubled wrong-answer damage in Phase 3 (20 versus 10) further increases the stakes, rewarding players who retained health through earlier phases."),

      // ═══ 5.6 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.6 Combat System"),
      b("Combat follows a turn-based flow. The player\u2019s maximum health is 100 and the boss\u2019s maximum health is 200. Each correct answer deals 20 damage, requiring exactly 10 correct answers for victory."),

      ssh("5.6.1 Correct Answer Sequence"),
      b("Upon a correct answer, the BookQuestionUI displays a green \u201CCORRECT!\u201D overlay for 1.2 seconds, then fades out. The GameManager\u2019s CorrectFlow coroutine transitions the camera to Attack View, spawns a blue projectile from the GloveFirePoint, tracks it in flight, applies a scale-punch hit animation on the boss, spawns gold spark particles, decreases boss HP by 20, and smoothly drains the gold HP bar."),

      ssh("5.6.2 Wrong Answer Sequence"),
      b("Upon a wrong answer, the correct answer is revealed on the left page of the tome. The WrongFlow coroutine fires the player\u2019s projectile, the boss dodges sideways, throws a red counter-projectile, the player takes 10 damage (20 in Phase 3), the screen edges flash red, red sparks appear, and the camera shakes."),

      ssh("5.6.3 Boss Death Sequence"),
      b("When boss HP reaches zero, a death sequence plays before the Victory screen. The boss flashes white, then scales to zero over 1.5 seconds with periodic gold spark bursts, as shown in Listing 5.4."),
      bl(),
      ...cd([
        "// BossController.cs \u2014 Death sequence",
        "public IEnumerator DeathSequence() {",
        "    isDead = true;",
        "    // Flash renderers white",
        "    foreach (var r in GetComponentsInChildren",
        "        <Renderer>())",
        "        r.material.SetColor(\"_BaseColor\",",
        "            Color.white);",
        "    yield return new WaitForSeconds(0.15f);",
        "    // Scale down with spark bursts over 1.5s",
        "    SpawnSparks(transform.position, 12, gold);",
        "    // ... lerp scale to zero ...",
        "}",
      ]),
      listing("Listing 5.4 \u2014 Boss death sequence coroutine in BossController.cs"),

      ssh("5.6.4 Boss Behaviour"),
      b("In idle state, the boss bobs vertically by 0.08 units at 1.2 Hz and sways its rotation by two degrees at 0.5 Hz. The dodge moves laterally by 3 units at 8 units per second, holds for 0.3 seconds, and returns. The counter-attack spawns a red MagicProjectile aimed at the camera."),
      ...fig("Figure 5.9 \u2014 Correct answer feedback with green overlay"),
      ...fig("Figure 5.10 \u2014 Wrong answer feedback showing correct answer on left page"),
      ...fig("Figure 5.11 \u2014 Magic projectile in flight toward the boss"),
      ...fig("Figure 5.12 \u2014 Boss taking damage with gold spark particles"),

      // ═══ 5.7 ═══
      sh("5.7 Audio System"),
      b("All sound effects are generated procedurally at runtime using AudioClip.Create with sine wave synthesis at 44,100 Hz mono. Table 5.3 details the seven generated clips. This approach eliminates external audio dependencies."),
      bl(),
      mt(["Sound", "Waveform Description", "Trigger Context"], audio, [1400, 4187, 3200]),
      tc("Table 5.3 \u2014 Procedurally generated audio clips and their trigger contexts"),

      // ═══ 5.8 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.8 User Interface Design"),
      b("The interface uses a warm-gold visual language: transparent backgrounds, thin gold accent bars on interactive elements, hover effects that widen the accent and shift text, and gold flash on click. The MenuButton component implements this pattern and is reused across all screens."),

      ssh("5.8.1 Main Menu"),
      b("The title \u201CMIND ARENA\u201D appears at 110-point bold gold in the upper-left, with \u201CKNOWLEDGE IS POWER\u201D beneath. A custom HLSL shader generates warm gold fractal noise as the background. One hundred golden particles drift upward, 15 percent at higher opacity. Buttons use the MenuButton accent-bar pattern."),
      ...fig("Figure 5.13 \u2014 Main menu with warm gold atmospheric background"),

      ssh("5.8.2 Settings Panel"),
      b("The settings panel provides a volume slider, a resolution dropdown filtered to 16:9 resolutions at or above 1280 by 720, a quality dropdown with six presets (Very Low through Ultra) mapped to runtime shadow, anti-aliasing, and texture settings, and a pill-shaped fullscreen toggle. Apply and Back buttons use accent-bar styling."),
      ...fig("Figure 5.14 \u2014 Settings panel with gold-themed controls"),

      ssh("5.8.3 Major Selection"),
      b("Computer Science is unlocked with a bright accent bar and pulsing glow. Business, Medicine, and Law display \u201CLOCKED\u201D in letter-spaced gold text, indicating planned future expansion."),
      ...fig("Figure 5.15 \u2014 Major selection screen"),

      ssh("5.8.4 Battle HUD"),
      b("The BattleHUD provides a red player HP bar (top-left) and gold boss HP bar (top-centre, labelled \u201CCS BOSS\u201D). Both use RectTransform anchor scaling with smooth interpolation, as shown in Listing 5.5. A streak counter, phase announcements, damage popups, and screen flashes complete the feedback."),
      bl(),
      ...cd([
        "// BattleHUD.cs \u2014 HP bar fill via anchor scaling",
        "private void ApplyFill(Image fill, float ratio) {",
        "    if (fill == null) return;",
        "    var rt = fill.rectTransform;",
        "    rt.anchorMax = new Vector2(",
        "        Mathf.Clamp01(ratio), rt.anchorMax.y);",
        "}",
      ]),
      listing("Listing 5.5 \u2014 HP bar anchor scaling in BattleHUD.cs, replacing Image.Type.Filled"),
      b("This anchor-scaling approach was adopted after discovering that Image.Type.Filled does not function without an assigned sprite asset. By adjusting the anchorMax.x of the fill rectangle to the current HP ratio, the coloured bar visually shrinks without requiring any sprite, and the smooth interpolation in Update creates a satisfying drain effect."),
      ...fig("Figure 5.16 \u2014 Battle HUD showing HP bars and streak counter"),
      ...fig("Figure 5.17 \u2014 Phase transition announcement"),

      ssh("5.8.5 Tome-Style Question Interface"),
      b("The question interface presents a two-page open book styled as a dark magical tome. Two panels represent the left and right pages, separated by a glowing gold spine seam. Each page has a dark background (approximately RGB 26, 18, 10 at 97 percent opacity) with inner edge vignettes, gold border lines, and L-shaped gold corner ornaments."),
      b("The left page displays the difficulty label (\u201CEASY\u201D, \u201CMEDIUM\u201D, or \u201CHARD\u201D) and the question text at 34 points. The right page presents four answer entries with gold letter prefixes, cream text, and gold ruled underlines. A CanvasGroup drives fade-in (0.97 to 1.0 scale over 0.4 seconds) and fade-out (0.25 seconds) transitions."),
      ...fig("Figure 5.18 \u2014 Tome-style question interface with gold ornaments"),

      ssh("5.8.6 End Screens"),
      b("Victory displays \u201CVICTORY\u201D in 90-point gold with TMP underlay glow. Game Over displays \u201CDEFEATED\u201D in deep red with a red background tint. Both show live session statistics: questions answered, accuracy percentage, and elapsed time. The screens share the warm-gold animated background and particle system."),
      ...fig("Figure 5.19 \u2014 Victory screen with session statistics"),
      ...fig("Figure 5.20 \u2014 Game Over screen with session statistics"),

      // ═══ 5.9 ═══
      sh("5.9 Cinematic System"),
      b("When a major is selected, a three-second camera sweep from (0, 20, \u221230) to (0, 1.6, \u22123) establishes the arena, followed by the boss rising from below the platform over 1.5 seconds. Smoothstep interpolation provides natural easing. Player hands are hidden and the cursor is locked during the cinematic. On restart, the cinematic is bypassed."),

      // ═══ 5.10 ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.10 Technical Challenges and Bug Resolution"),

      ssh("5.10.1 Answer Position and Length Bias"),
      b("All 502 questions originally had the correct answer at index 0. A Python script shuffled options to achieve even distribution. Separately, correct answers at D2 and D3 were the longest option 85 to 93 percent of the time; contextual expansion of wrong answers reduced this to 20 to 22 percent."),

      ssh("5.10.2 UI Overlay Blocking Input"),
      b("Full-screen Image overlays (ScreenDamageFlash, PhaseFlash) had raycastTarget enabled by default, intercepting all pointer events even when transparent. Setting raycastTarget to false resolved the issue."),

      ssh("5.10.3 HP Bar Fill Not Updating"),
      b("Image.Type.Filled requires a sprite asset to function; the bars used Unity\u2019s default texture, which ignores fillAmount. RectTransform anchor scaling replaced the fill approach, as detailed in Section 5.8.4."),

      ssh("5.10.4 Hard Mode Damage Not Applying"),
      b("GameManager used a fixed BossAttackDamage field instead of BossController.GetAttackDamage(). Additionally, BossController\u2019s internal HP was never synchronised with GameManager. The fix reads GameManager.BossHP directly against the Phase 3 threshold."),

      ssh("5.10.5 Build Compilation Failures"),
      b("Two third-party scripts used UnityEditor API outside Editor assemblies. Moving them to Editor subdirectories resolved the build errors. The scripting backend was switched from IL2CPP (not installed) to Mono."),
      ...fig("Figure 5.21 \u2014 Standalone Windows build output folder"),
      ...fig("Figure 5.22 \u2014 GameManager state machine code in Visual Studio"),
      ...fig("Figure 5.23 \u2014 TriviaController difficulty phase code"),
      ...fig("Figure 5.24 \u2014 Unity Editor scene hierarchy"),

      // ═══ REFERENCES ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("References"),
      b("Bray, T. (2017) The JavaScript Object Notation (JSON) Data Interchange Format. RFC 8259. Internet Engineering Task Force. Available at: https://datatracker.ietf.org/doc/html/rfc8259 (Accessed: April 2026)."),
      b("Microsoft (2024) C# Documentation. Available at: https://learn.microsoft.com/en-us/dotnet/csharp/ (Accessed: April 2026)."),
      b("Unity Technologies (2024) Unity 6000.2 Documentation. Available at: https://docs.unity3d.com/ (Accessed: April 2026)."),
      b("Unity Technologies (2024) Universal Render Pipeline Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/ (Accessed: April 2026)."),
      b("Unity Technologies (2024) TextMesh Pro Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.textmeshpro@latest/ (Accessed: April 2026)."),
      b("[Additional references for specific Unity forum solutions, Stack Overflow answers, and asset pack documentation to be added during final review.]"),
    ],
  }],
});

Packer.toBuffer(doc).then(buf => {
  fs.writeFileSync("Chapter5_Implementation_v3.docx", buf);
  console.log("Created Chapter5_Implementation_v3.docx");
});
