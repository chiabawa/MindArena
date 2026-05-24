const fs = require("fs");
const { Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell,
        AlignmentType, HeadingLevel, BorderStyle, WidthType, ShadingType,
        PageBreak, Footer, PageNumber } = require("docx");

const F = "Arial";
const DXA_CM = 567;
const border = { style: BorderStyle.SINGLE, size: 1, color: "999999" };
const borders = { top: border, bottom: border, left: border, right: border };
const cm = { top: 60, bottom: 60, left: 100, right: 100 };
const TH_BG = "D5E8F0";
const CW = 8787;

function b(text) { return new Paragraph({ spacing: { line: 360, after: 120 }, children: [new TextRun({ text, font: F, size: 24 })] }); }
function bl() { return new Paragraph({ spacing: { line: 360 }, children: [] }); }
function sh(text) { return new Paragraph({ spacing: { before: 240, after: 120, line: 360 }, children: [new TextRun({ text, font: F, size: 28, bold: true })] }); }
function ssh(text) { return new Paragraph({ spacing: { before: 180, after: 100, line: 360 }, children: [new TextRun({ text, font: F, size: 24, bold: true })] }); }
function fig(caption) { return [
  new Paragraph({ spacing: { before: 200, after: 80 }, alignment: AlignmentType.CENTER, shading: { fill: "FFF2CC", type: ShadingType.CLEAR }, children: [new TextRun({ text: "[INSERT SCREENSHOT HERE]", font: F, size: 24, italics: true, color: "996600" })] }),
  new Paragraph({ spacing: { after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: caption, font: F, size: 20, italics: true })] }),
];}
function code(lines) { return lines.map(l => new Paragraph({ spacing: { line: 276 }, indent: { left: 720 }, children: [new TextRun({ text: l, font: "Consolas", size: 20 })] })); }
function hc(t, w) { return new TableCell({ borders, width: { size: w, type: WidthType.DXA }, shading: { fill: TH_BG, type: ShadingType.CLEAR }, margins: cm, children: [new Paragraph({ children: [new TextRun({ text: t, font: F, size: 20, bold: true })] })] }); }
function dc(t, w, s) { return new TableCell({ borders, width: { size: w, type: WidthType.DXA }, shading: s ? { fill: "F2F7FA", type: ShadingType.CLEAR } : undefined, margins: cm, children: [new Paragraph({ children: [new TextRun({ text: t, font: F, size: 20 })] })] }); }
function tc(t) { return new Paragraph({ spacing: { before: 80, after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: t, font: F, size: 20, italics: true })] }); }

// Script table data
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
  ["MenuCameraOrbit.cs", "Slow orbit camera for main menu (disabled in current build)", "68"],
  ["NeonPulse.cs", "Slow intensity pulse on arena neon ring materials", "42"],
  ["PulsingGlow.cs", "Alpha-pulsing glow effect for UI title backgrounds", "29"],
  ["Others (13 scripts)", "UIManager, MainMenuUI, MajorSelectUI, AnimatedMenuBG, etc.", "~500"],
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

function makeTable(headers, rows, widths) {
  return new Table({ width: { size: CW, type: WidthType.DXA }, columnWidths: widths, rows: [
    new TableRow({ children: headers.map((h, i) => hc(h, widths[i])) }),
    ...rows.map((r, ri) => new TableRow({ children: r.map((c, ci) => dc(c, widths[ci], ri % 2 === 1)) })),
  ]});
}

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

      // ═══ 5.1 DEVELOPMENT TOOLS ═══
      sh("5.1 Development Tools and Environment"),
      b("The game was developed using Unity 6000.2.9f1 (Unity Technologies, 2024) with the Universal Render Pipeline (URP), which provides a balance between visual quality and performance suitable for the target platform. All game logic was written in C# and edited in Visual Studio. The project was developed and tested on Windows 11 with an NVIDIA RTX-class GPU."),
      b("Three-dimensional assets were sourced from existing asset packs imported into Unity, including the Sci-Fi Robots Bundle for the boss character model, iPoly3D Server Room assets for environmental props, and Cosmic Retro Computer assets for decorative elements. No custom 3D modelling was performed; instead, existing assets were modified through material assignment and procedural arrangement to achieve the desired visual style."),
      b("The user interface was built entirely with Unity\u2019s Canvas system in Screen Space Overlay mode, using TextMesh Pro (TMP) for all text rendering. TMP provides superior text quality through signed distance field rendering and supports advanced typographic features such as character spacing, underlay glow, and inline size tags, all of which were used extensively in the final interface."),
      b("Sound effects were generated procedurally at runtime using Unity\u2019s AudioClip.Create API with sine wave synthesis. This approach eliminated the need for external audio file assets and ensured that all sounds were self-contained within the codebase. A custom HLSL shader was written for the animated main menu background, using layered fractal Brownian motion noise to create a flowing warm-gold atmospheric effect."),
      b("The question database is stored as a JSON file in the StreamingAssets directory, containing 502 multiple-choice questions across three difficulty tiers. A ScriptableObject-based QuestionBank serves as a fallback source in the event that the JSON file cannot be loaded at runtime."),
      ...fig("Figure 5.1 \u2014 Unity Editor development environment showing the MindArena project"),
      ...fig("Figure 5.2 \u2014 Assets folder structure in the Unity Project window"),

      // ═══ 5.2 GAME ARCHITECTURE ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.2 Game Architecture"),
      b("The game follows a centralised state machine architecture controlled by a singleton GameManager component. The GameManager maintains the current game state and exposes C# events that other components subscribe to in order to react to state transitions. This event-driven architecture ensures that individual systems remain decoupled from one another; the UIManager, CameraController, BattleHUD, and BookQuestionUI each listen to the OnStateChanged event independently and update their own behaviour accordingly."),
      b("The game defines seven discrete states, enumerated in the GameState type:"),
      b("1. MainMenu \u2014 the player views the title screen with Start, Settings, and Quit options."),
      b("2. SelectMajor \u2014 the player chooses an academic major (only Computer Science is available in this prototype)."),
      b("3. Cinematic \u2014 an introductory camera sweep into the arena followed by the boss entrance."),
      b("4. PlayerTurn \u2014 a trivia question is presented and the player selects an answer."),
      b("5. BossAttack \u2014 the boss dodges and counter-attacks after an incorrect answer."),
      b("6. Victory \u2014 the boss\u2019s health points have been depleted."),
      b("7. GameOver \u2014 the player\u2019s health points have been depleted."),
      b("The project comprises 30 C# scripts totalling approximately 3,260 lines of code. Table 5.1 presents the principal scripts and their responsibilities."),
      bl(),
      makeTable(["Script", "Purpose", "Lines"], scripts, [2200, 5387, 1200]),
      tc("Table 5.1 \u2014 Overview of principal project scripts and their responsibilities"),
      ...fig("Figure 5.3 \u2014 Game state machine flow diagram"),
      ...fig("Figure 5.4 \u2014 GameManager component in the Unity Inspector"),

      // ═══ 5.3 ARENA CONSTRUCTION ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.3 Arena Construction"),
      b("The arena environment was constructed procedurally through an Editor script (BuildArena.cs) that generates all geometry at design time using Unity primitive shapes. This approach was chosen over manual scene composition because it allowed rapid iteration and guaranteed reproducibility. The arena is assembled in eight sequential stages, each adding a layer of visual complexity."),
      b("The first stage creates the arena floor as a large cylinder with a radius of 18 units, rendered with a dark metallic URP Lit material. The second stage arranges 32 cube segments in a circle at radius 19 to form a continuous barrier wall. The third stage places five concentric rings of small cubes on the floor using unlit emissive materials in cyan and red, together with neon strips mounted on the inner wall face. These neon elements establish the futuristic digital theme associated with the Computer Science major."),
      b("The fourth stage constructs three tiers of spectator seating at increasing radii (23, 28, and 33 units) and heights, built from repeated cube segments. The fifth stage adds a roof structure comprising a ring of panels at height 14 and four crossing trusses. The sixth stage places a cylinder platform at coordinates (0, 0, 14) to serve as the boss\u2019s standing position. The seventh stage instantiates the robot character prefab from the Sci-Fi Robots Bundle on the platform, scaled to 1.5 times its original size and rotated to face the player. The eighth and final stage configures lighting: eight stadium spotlights arranged in a circle, a dedicated boss spotlight, and dark ambient lighting with exponential squared fog."),
      b("All materials are created programmatically at build time using URP Lit and Unlit shaders, with colour, metallic, and smoothness values set via script. This eliminates manual material configuration and ensures consistency across rebuilds."),
      ...fig("Figure 5.5 \u2014 Arena construction stages: empty scene, floor, walls, neon rings"),
      ...fig("Figure 5.6 \u2014 Arena construction stages: seating tiers, roof, boss, lighting"),
      ...fig("Figure 5.7 \u2014 Complete arena viewed from the cinematic camera angle"),

      ssh("5.3.1 Arena Lighting and Atmosphere"),
      b("The arena\u2019s atmospheric quality was enhanced through the URP Volume system. A Global Volume component applies post-processing effects including Bloom (intensity 0.8, threshold 0.9, scatter 0.65), Vignette (intensity 0.35, smoothness 0.4), and Tonemapping. Exponential squared fog with a density of 0.035 and a dark blue-black colour adds depth to the far reaches of the arena, causing the seating tiers and roof to recede into shadow while the boss platform remains clearly lit."),
      b("A point light positioned beneath the boss platform provides an upward blue-cyan glow (intensity 15, range 6 units), visually anchoring the boss to its stage. Additionally, a NeonPulse script attached to the arena root slowly oscillates the intensity of all neon ring materials between 60 and 130 percent of their base colour, creating a gentle breathing effect that prevents the arena from appearing static during gameplay."),

      // ═══ 5.4 PLAYER VIEW ═══
      sh("5.4 Player Hands and First-Person View"),
      b("The player\u2019s perspective is rendered through a first-person camera positioned at a height of 1.6 units. Two hand models are visible at the bottom of the screen: the left hand holds a trivia book constructed from cube primitives with BookCover and BookPages materials, and the right hand wears a glove with emissive accents. A GloveFirePoint transform on the right hand marks the spawn position for magic projectiles."),
      b("The CameraController singleton manages three predefined camera orientations. Boss View is the default forward-facing view of the arena. Book View tilts the camera downward while the left hand raises the book to fill the lower portion of the screen, at which point the question UI overlay appears. Attack View shifts the camera to focus on the right glove before a projectile is fired. Transitions between views use smooth quaternion interpolation with a smoothstep easing function, producing natural deceleration at the end of each movement."),
      ...fig("Figure 5.8 \u2014 First-person player view showing book and glove hands"),

      // ═══ 5.5 QUESTION SYSTEM ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.5 Question System and Difficulty Engineering"),
      b("The question system is one of the most extensively engineered subsystems in MindArena. It encompasses not only the runtime loading and presentation of questions, but also a rigorous offline content pipeline that was developed to ensure fair, well-calibrated trivia content."),

      ssh("5.5.1 Question Storage and Loading"),
      b("The primary question source is a JSON file (questions.json) located in the StreamingAssets directory. Each question record contains the question text, an array of four answer options, the index of the correct answer, a difficulty level (1, 2, or 3), and a major category string. The QuestionLoader class reads this file at the start of each game session, deserialises it into QuestionData objects, and caches the result. A ScriptableObject-based QuestionBank asset serves as a fallback data source in the event that the JSON file is missing or corrupt."),

      ssh("5.5.2 Content Audit and Answer Bias Correction"),
      b("During testing, two significant content quality issues were discovered in the question bank. First, all 502 questions had the correct answer stored at option index 0, meaning that option A was always correct. This was resolved by writing a Python script that shuffled the four answer options for each question while updating the correct answer index accordingly. After the fix, the correct answer position was distributed approximately evenly: A appeared 132 times, B appeared 137 times, C appeared 125 times, and D appeared 108 times."),
      b("Second, an analysis revealed that at difficulty levels 2 and 3, the correct answer was the longest of the four options 85 and 93 percent of the time respectively. A player could exploit this by always selecting the longest answer without engaging with the question content. This was addressed through a combination of contextual suffix expansion on short wrong answers and manual rewriting of distractors to achieve comparable answer lengths. After the fix, the longest answer was the correct answer approximately 20 to 22 percent of the time across all difficulty levels, which is consistent with random chance for a four-option multiple-choice format."),

      ssh("5.5.3 Difficulty Tier Calibration"),
      b("The 502 questions were classified into three difficulty tiers through multiple audit passes, with each pass applying stricter criteria based on play-testing feedback:"),
      b("Difficulty 1 (General Literacy): 144 questions (28.7 percent). These cover topics that a school graduate or non-CS major would be expected to know, such as common technology acronyms (CPU, RAM, USB, WiFi), basic computer components (motherboard, hard drive, mouse), famous technology companies and figures, and general internet concepts."),
      b("Difficulty 2 (Introductory CS): 122 questions (24.3 percent). These cover topics taught in a first programming course or encountered during casual technology use, such as what a variable, loop, or function is, common development acronyms (HTML, CSS, SQL, OOP, IDE), basic object-oriented concepts, and surface-level web and database terminology."),
      b("Difficulty 3 (Advanced CS): 236 questions (47.0 percent). These require genuine computer science knowledge at the university level, including algorithm complexity analysis, data structures (linked lists, trees, hash tables, graphs), operating system internals (threading, scheduling, virtual memory), networking protocols (TCP, UDP, OSI model), design patterns, and distributed systems concepts."),

      ssh("5.5.4 Progressive Difficulty System"),
      b("The TriviaController implements a strict three-phase difficulty system tied directly to the boss\u2019s remaining health points. Unlike a gradient or random-mixing approach, each phase exclusively draws questions from a single difficulty tier, creating a clear and predictable difficulty curve. Table 5.2 summarises the phase structure."),
      bl(),
      makeTable(["Phase", "Boss HP Range", "Question Tier", "Damage per Wrong", "Description"], phases, [1400, 1400, 1200, 1400, 3387]),
      tc("Table 5.2 \u2014 Three-phase progressive difficulty system"),
      b("This design ensures that the player begins the fight with accessible general-knowledge questions, transitions to introductory CS questions as the boss weakens, and faces challenging advanced questions only in the final phase. The escalating wrong-answer damage in Phase 3 (20 points versus 10 in earlier phases) further increases the stakes in the final stretch of the fight, creating a sense of urgency and rewarding players who have retained health throughout the earlier phases."),
      ...code([
        "// TriviaController.cs \u2014 Phase-to-difficulty mapping",
        "private int GetDifficultyFromBossHP() {",
        "    int bossHP = GameManager.Instance.BossHP;",
        "    if (bossHP > 100) return 1;  // Phase 1: D1 only",
        "    if (bossHP > 40)  return 2;  // Phase 2: D2 only",
        "    return 3;                    // Phase 3: D3 only",
        "}",
      ]),

      // ═══ 5.6 COMBAT ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.6 Combat System"),
      b("Combat in MindArena follows a turn-based flow in which the outcome of each turn is determined by whether the player answers the current trivia question correctly or incorrectly. The player\u2019s maximum health is 100 points and the boss\u2019s maximum health is 200 points. Each correct answer deals 20 damage to the boss, meaning that a perfect game requires exactly 10 correct answers to achieve victory."),

      ssh("5.6.1 Correct Answer Sequence"),
      b("When the player selects the correct answer, the BookQuestionUI displays a green \u201CCORRECT!\u201D feedback overlay for 1.2 seconds before fading out the question panel. The GameManager then initiates the CorrectFlow coroutine: the camera transitions to the Attack View, a blue magic projectile spawns from the GloveFirePoint and flies toward the boss, and the camera rotates to track the projectile in flight. Upon impact, the boss receives a scale-punch hit animation (a brief 15 percent enlargement followed by a 10 percent shrink and return to normal), a burst of gold spark particles is spawned at the impact point, the boss\u2019s HP decreases by 20 points, and the BattleHUD updates the gold HP fill bar with a smooth draining animation."),

      ssh("5.6.2 Wrong Answer Sequence"),
      b("When the player selects an incorrect answer, a red \u201CWRONG!\u201D feedback overlay appears along with the text of the correct answer displayed on the left page of the tome. The GameManager initiates the WrongFlow coroutine: the player\u2019s projectile fires but the boss dodges sideways in a random direction, then throws a red counter-projectile back toward the player. Upon the counter-projectile\u2019s arrival, the player takes 10 damage (or 20 in Phase 3), the screen edges flash red, a burst of red spark particles appears near the camera, and the camera shakes briefly. The BattleHUD updates the player\u2019s red HP fill bar accordingly."),

      ssh("5.6.3 Boss Death Sequence"),
      b("When the boss\u2019s HP reaches zero, a death sequence plays before the Victory screen appears. The boss flashes white for 0.15 seconds, then scales down from its original size to zero over 1.5 seconds. During the shrinking animation, bursts of gold spark particles are spawned at four intervals, creating a visual disintegration effect. Once the sequence completes, the Victory screen fades in."),

      ssh("5.6.4 Boss Behaviour"),
      b("The BossController component manages the boss\u2019s runtime behaviour. In its idle state, the boss gently bobs up and down by 0.08 units at a frequency of 1.2 Hz and sways its rotation by two degrees at 0.5 Hz, preventing the character from appearing static during the question phase. The dodge mechanic moves the boss laterally by a configurable distance (default 3 units) at a speed of 8 units per second, holds the dodge position for 0.3 seconds, and returns to the original position. The counter-attack spawns a red MagicProjectile aimed at the camera\u2019s position."),
      ...fig("Figure 5.9 \u2014 Correct answer feedback with green overlay"),
      ...fig("Figure 5.10 \u2014 Wrong answer feedback showing the correct answer"),
      ...fig("Figure 5.11 \u2014 Magic projectile in flight toward the boss"),
      ...fig("Figure 5.12 \u2014 Boss taking damage with gold spark particles"),

      // ═══ 5.7 AUDIO ═══
      sh("5.7 Audio System"),
      b("All sound effects in MindArena are generated procedurally at runtime using Unity\u2019s AudioClip.Create API. The SFXManager singleton creates seven audio clips during its Awake phase by computing arrays of floating-point samples representing waveforms. Each clip uses a sample rate of 44,100 Hz and mono channel configuration. Table 5.3 details the generated sounds."),
      bl(),
      makeTable(["Sound", "Waveform Description", "Trigger Context"], audio, [1400, 4187, 3200]),
      tc("Table 5.3 \u2014 Procedurally generated audio clips and their trigger contexts"),
      b("This approach was chosen to eliminate external audio file dependencies and simplify the deployment pipeline. The sounds are played through a single AudioSource component using the PlayOneShot method, which permits overlapping playback without interrupting currently playing clips."),

      // ═══ 5.8 USER INTERFACE ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.8 User Interface Design"),
      b("The user interface underwent multiple design iterations during development, evolving from a basic programmer-style layout into a cohesive warm-gold aesthetic that is consistent across all game screens. A central design principle was established: no UI element should appear as a form widget or dialog box. Instead, all interactive elements use a game-style visual language consisting of transparent backgrounds, thin gold accent bars on the left edge of interactive items, hover effects that widen the accent bar and shift the text, and brief gold flash effects on click. This pattern is implemented by the MenuButton component, which is reused across the main menu, settings panel, major selection screen, end screens, and question answer entries."),

      ssh("5.8.1 Main Menu"),
      b("The main menu presents the game title \u201CMIND ARENA\u201D in 110-point bold gold text positioned in the upper-left region of the screen, with a \u201CKNOWLEDGE IS POWER\u201D tagline in letter-spaced text beneath it. The background is rendered by a custom HLSL shader (MenuBG.shader) that generates layered fractal Brownian motion noise in warm gold and dark brown tones, animated at a slow speed to create a flowing atmospheric effect. A strong vignette is built into the shader to darken the screen edges. One hundred golden dust-mote particles drift slowly upward across the screen, with 15 percent rendered at higher opacity to create distinct bright motes. The Start Game, Settings, and Quit buttons are positioned in the lower-left corner using the MenuButton interaction pattern."),
      ...fig("Figure 5.13 \u2014 Main menu with warm gold atmospheric background"),

      ssh("5.8.2 Settings Panel"),
      b("The settings panel opens as a full-screen overlay with the same animated gold background and a 50-percent dark overlay for readability. It provides four configurable options: a volume slider with a gold track and bright gold handle, a resolution dropdown filtered to show only 16:9 resolutions at or above 1280 by 720, a quality dropdown offering six standard presets (Very Low through Ultra) mapped to specific combinations of shadow distance, anti-aliasing level, and texture quality, and a pill-shaped fullscreen toggle with a sliding circular handle that animates between gold (on) and dark grey (off) states. Apply and Back buttons at the bottom use the same game-style accent-bar pattern as the main menu."),
      ...fig("Figure 5.14 \u2014 Settings panel with gold-themed controls"),

      ssh("5.8.3 Major Selection"),
      b("The major selection screen presents four academic disciplines in a vertical stack: Computer Science (unlocked), Business, Medicine, and Law (locked). The unlocked Computer Science card features a bright gold accent bar, a pulsing background glow, and the MenuButton hover interaction. The three locked cards display \u201CLOCKED\u201D in letter-spaced gold text, dimmed colours, and a subtle dark overlay. The design communicates the prototype\u2019s scope while indicating that additional majors are planned for future development."),
      ...fig("Figure 5.15 \u2014 Major selection screen with locked and unlocked majors"),

      ssh("5.8.4 Battle HUD"),
      b("The in-game heads-up display (HUD) is managed by the BattleHUD component and provides continuous feedback during combat. The player\u2019s HP is displayed as a red fill bar in the top-left corner with a numeric readout. The boss\u2019s HP is displayed as a gold fill bar across the top-centre of the screen, labelled \u201CCS BOSS\u201D. Both bars use RectTransform anchor scaling with smooth linear interpolation to animate the fill drain over approximately 0.3 seconds following each HP change, creating a visually satisfying response to damage."),
      b("When the boss\u2019s HP drops below 30 percent, the player\u2019s HP bar overlay pulses red at 3 Hz to signal danger. A streak counter in the top-right corner displays \u201CSTREAK: N\u201D after two or more consecutive correct answers, resetting with a brief shake animation on the first wrong answer. Phase transition announcements (\u201CPHASE 2\u201D in gold, \u201CPHASE 3\u201D in red) appear at screen centre and fade out over two seconds when the boss\u2019s HP crosses the 100 and 40 thresholds respectively."),
      ...fig("Figure 5.16 \u2014 Battle HUD showing HP bars, boss name, and streak counter"),
      ...fig("Figure 5.17 \u2014 Phase transition announcement"),

      ssh("5.8.5 Tome-Style Question Interface"),
      b("The question interface presents trivia questions in a two-page open book format, styled as a dark magical tome. Two rectangular panels represent the left and right pages, separated by a thin glowing gold spine seam. Each page has a dark grimoire-coloured background (approximately RGB 26, 18, 10 at 97 percent opacity) with a subtle inner vignette darkening at the edges for depth. Gold border lines and L-shaped corner ornaments on each page reinforce the ancient codex aesthetic."),
      b("The left page displays the current difficulty label (\u201CEASY\u201D, \u201CMEDIUM\u201D, or \u201CHARD\u201D) in 14-point gold letter-spaced text at the top, a \u201CQUESTION\u201D section header, and the question text in 34-point cream-coloured text centred in the page body. A gold decorative divider separates the question area from a reserved space at the bottom where, upon a wrong answer, the correct answer is revealed in red text beneath a gold \u201CCORRECT ANSWER:\u201D label."),
      b("The right page presents four answer entries in a vertical stack. Each entry consists of a dark transparent background with a gold letter prefix (A, B, C, or D), cream-coloured answer text, and a thin gold ruled underline. The MenuButton component provides hover feedback: the underline brightens and the text shifts slightly to the right. On click, a gold flash briefly illuminates the entry before the correct or wrong feedback appears."),
      b("The entire tome panel fades in when a new question loads, scaling from 0.97 to 1.0 over 0.4 seconds with smoothstep easing. After an answer is selected and feedback is displayed, the panel fades out over 0.25 seconds before the combat animation begins. A CanvasGroup component on the panel root controls the alpha for these transitions."),
      ...fig("Figure 5.18 \u2014 Tome-style question interface with difficulty label and gold ornaments"),

      ssh("5.8.6 End Screens"),
      b("The Victory and Game Over screens share the same warm-gold animated background and golden particle system as the main menu. The Victory screen displays \u201CVICTORY\u201D in 90-point gold text with a TextMesh Pro underlay glow, while the Game Over screen displays \u201CDEFEATED\u201D in 90-point deep red with a corresponding red glow. A subtle red tint overlay is applied to the Game Over background to reinforce the defeat atmosphere."),
      b("Both screens display three live session statistics computed from values tracked by the GameManager: the number of questions answered, the accuracy percentage (correct answers divided by total answers), and the elapsed fight time in minutes and seconds. Play Again and Main Menu buttons provide navigation using the game-style accent-bar pattern. The entire screen fades in over 0.4 seconds with the title text scaling from 0.9 to 1.0 for visual impact."),
      ...fig("Figure 5.19 \u2014 Victory screen with session statistics"),
      ...fig("Figure 5.20 \u2014 Game Over screen with session statistics"),

      // ═══ 5.9 CINEMATIC ═══
      sh("5.9 Cinematic System"),
      b("When the player selects a major, an introductory cinematic sequence establishes the arena setting before gameplay begins. The ArenaCinematic component controls a three-second camera sweep from an elevated position at coordinates (0, 20, \u221230) down to the player\u2019s eye-level position at (0, 1.6, \u22123), using smoothstep interpolation for natural deceleration. Following the camera\u2019s arrival, the boss character rises from below the platform over 1.5 seconds with the same easing function. Player hands are hidden and the cursor is locked during the cinematic. Upon completion, the game transitions to the PlayerTurn state and the first question loads automatically. When the player uses the Restart button after a completed fight, the cinematic is bypassed and gameplay begins immediately."),

      // ═══ 5.10 TECHNICAL CHALLENGES ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("5.10 Technical Challenges and Bug Resolution"),
      b("The development process involved identifying and resolving several technical issues through systematic play-testing and code analysis. The following subsections document the most significant bugs encountered and the approaches taken to resolve them."),

      ssh("5.10.1 Answer Position Bias"),
      b("All 502 questions in the original JSON database had the correct answer stored at index 0, meaning that option A was always correct. This was identified during gameplay testing when the pattern became obvious. A Python script was written to shuffle the answer options for each question while updating the correct answer index, resulting in an approximately even distribution across all four positions."),

      ssh("5.10.2 Answer Length Bias"),
      b("At difficulty levels 2 and 3, the correct answer was the longest of the four options 85.4 and 93.3 percent of the time respectively. A player could achieve high accuracy by always selecting the longest answer without reading the question. This was addressed by expanding short wrong answers with contextually appropriate detail (matched to the question\u2019s topic domain) and, where necessary, manually rewriting distractors. After correction, the longest-is-correct rate dropped to approximately 20 to 22 percent across all tiers."),

      ssh("5.10.3 UI Overlay Blocking Input"),
      b("After implementing the BattleHUD system, answer buttons became unresponsive. Investigation revealed that full-screen Image components (ScreenDamageFlash, PhaseFlash) had their raycastTarget property set to true by default, causing them to intercept all pointer events even when visually transparent. Setting raycastTarget to false on all overlay-only Image components resolved the issue."),

      ssh("5.10.4 HP Bar Visual Fill Not Updating"),
      b("The HP bar fill Images were configured as Image.Type.Filled with horizontal fill, but the fill amount did not visually change when HP decreased. This occurred because Image.Type.Filled requires a sprite asset to function; the bars were using Unity\u2019s default white texture, which ignores fill amount. The solution replaced the fill approach with RectTransform anchor scaling: the fill rectangle\u2019s anchorMax.x is set to the current HP ratio (for example, 0.5 at half health), and a smooth linear interpolation in Update drives the transition over approximately 0.3 seconds."),

      ssh("5.10.5 Hard Mode Damage Not Applying"),
      b("In Phase 3, the boss was intended to deal 20 damage per wrong answer instead of 10, but testing revealed that the damage remained at 10 regardless of the boss\u2019s HP. Two issues were identified. First, the GameManager was using a fixed BossAttackDamage field rather than calling BossController.GetAttackDamage(), which checks the hard mode condition. Second, BossController\u2019s internal HP tracker was never synchronised with GameManager\u2019s BossHP variable, so the hard mode condition was never triggered. The fix was to have GetAttackDamage() check GameManager.Instance.BossHP directly against the Phase 3 threshold of 40, bypassing the internal tracker entirely."),

      ssh("5.10.6 Build Compilation Failures"),
      b("The first attempt to compile a standalone Windows build failed due to two third-party scripts (a welcome card from the Dzeruza asset pack and a material assigner from an imported book model) that used UnityEditor API calls outside of an Editor assembly definition. These scripts compiled correctly in the Editor but failed in player builds because UnityEditor is stripped from standalone builds. The resolution was to move the offending scripts into Editor subdirectories, which excludes them from the player build. The scripting backend was also switched from IL2CPP (which was not installed) to Mono."),
      ...fig("Figure 5.21 \u2014 Standalone Windows build output folder"),
      ...fig("Figure 5.22 \u2014 GameManager state machine code in Visual Studio"),
      ...fig("Figure 5.23 \u2014 TriviaController difficulty phase selection code"),
      ...fig("Figure 5.24 \u2014 Unity Editor scene hierarchy"),

      // ═══ REFERENCES PLACEHOLDER ═══
      new Paragraph({ children: [new PageBreak()] }),
      sh("References"),
      b("Unity Technologies (2024) Unity 6000.2 Documentation. Available at: https://docs.unity3d.com/ (Accessed: April 2026)."),
      b("Unity Technologies (2024) Universal Render Pipeline Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/ (Accessed: April 2026)."),
      b("Unity Technologies (2024) TextMesh Pro Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.textmeshpro@latest/ (Accessed: April 2026)."),
      b("[Additional references to be added as needed for cited tools, assets, and academic sources.]"),
    ],
  }],
});

Packer.toBuffer(doc).then(buffer => {
  fs.writeFileSync("Chapter5_Implementation_v2.docx", buffer);
  console.log("Done! Created Chapter5_Implementation_v2.docx");

  // Count words roughly
  const text = doc.sections[0].children
    .filter(c => c instanceof Paragraph)
    .map(p => p.root ? "" : "")
    .join(" ");
  console.log("File saved. Please check word count in Word.");
});
