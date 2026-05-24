"""
Generate Chapter5_Implementation_v4.docx
UKH formatting: Arial 12pt body, 1.5 spacing, 16pt bold chapter heading,
14pt bold section, 12pt bold subsection, A4, 3cm left margin, 2.5cm others.
Target: 5500-6500 words.
"""
from docx import Document
from docx.shared import Pt, Cm, Emu, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
import sys, io

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

doc = Document()

# ── Page setup ──
section = doc.sections[0]
section.page_width = Cm(21)
section.page_height = Cm(29.7)
section.left_margin = Cm(3)
section.right_margin = Cm(2.5)
section.top_margin = Cm(2.5)
section.bottom_margin = Cm(2.5)

# ── Styles ──
style = doc.styles["Normal"]
style.font.name = "Arial"
style.font.size = Pt(12)
style.paragraph_format.line_spacing = 1.5
style.paragraph_format.space_after = Pt(6)

def body(text):
    p = doc.add_paragraph(text)
    p.style = doc.styles["Normal"]
    return p

def chapter_heading(text):
    p = doc.add_paragraph(text)
    p.style = doc.styles["Normal"]
    run = p.runs[0]
    run.bold = True
    run.font.size = Pt(16)
    p.paragraph_format.space_before = Pt(18)
    p.paragraph_format.space_after = Pt(12)
    return p

def section_heading(text):
    p = doc.add_paragraph(text)
    run = p.runs[0]
    run.bold = True
    run.font.size = Pt(14)
    run.font.name = "Arial"
    p.paragraph_format.space_before = Pt(12)
    p.paragraph_format.space_after = Pt(6)
    return p

def subsection_heading(text):
    p = doc.add_paragraph(text)
    run = p.runs[0]
    run.bold = True
    run.font.size = Pt(12)
    run.font.name = "Arial"
    p.paragraph_format.space_before = Pt(10)
    p.paragraph_format.space_after = Pt(4)
    return p

def figure_placeholder(caption):
    p = doc.add_paragraph("[INSERT SCREENSHOT HERE]")
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.runs[0]
    run.italic = True
    run.font.size = Pt(12)
    run.font.color.rgb = RGBColor(0x99, 0x66, 0x00)
    c = doc.add_paragraph(caption)
    c.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run2 = c.runs[0]
    run2.italic = True
    run2.font.size = Pt(10)
    run2.font.name = "Arial"
    c.paragraph_format.space_after = Pt(10)

def listing_caption(text):
    p = doc.add_paragraph(text)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.runs[0]
    run.italic = True
    run.font.size = Pt(10)
    run.font.name = "Arial"
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(8)

def code_block(lines):
    for line in lines:
        p = doc.add_paragraph()
        p.paragraph_format.left_indent = Cm(1.5)
        p.paragraph_format.line_spacing = 1.15
        p.paragraph_format.space_after = Pt(0)
        run = p.add_run(line)
        run.font.name = "Consolas"
        run.font.size = Pt(10)

def add_table(headers, rows):
    table = doc.add_table(rows=1 + len(rows), cols=len(headers))
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    for i, h in enumerate(headers):
        cell = table.rows[0].cells[i]
        cell.text = h
        for p in cell.paragraphs:
            for r in p.runs:
                r.bold = True
                r.font.size = Pt(10)
                r.font.name = "Arial"
    for ri, row in enumerate(rows):
        for ci, val in enumerate(row):
            cell = table.rows[ri + 1].cells[ci]
            cell.text = val
            for p in cell.paragraphs:
                for r in p.runs:
                    r.font.size = Pt(10)
                    r.font.name = "Arial"

def table_caption(text):
    p = doc.add_paragraph(text)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.runs[0]
    run.italic = True
    run.font.size = Pt(10)
    run.font.name = "Arial"
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(10)

def page_break():
    doc.add_page_break()

# ═══════════════════════════════════════════════════════════════
#  CHAPTER 5
# ═══════════════════════════════════════════════════════════════

chapter_heading("Chapter 5: System Creation and Implementation")

# ═══ 5.1 ═══
section_heading("5.1 Development Tools and Environment")

body("The game was developed using Unity 6000.2.9f1 (Unity Technologies, 2024) with the Universal Render Pipeline (URP), which provides a balance between visual quality and performance suitable for the target Windows desktop platform. All game logic was written in C# (Microsoft, 2024), a statically-typed, object-oriented language that is the standard scripting language for Unity development. Scripts were edited in Visual Studio, which provides IntelliSense auto-completion, integrated debugging, and direct integration with the Unity Editor. The project was developed and tested on Windows 11 with an NVIDIA RTX-class graphics card, though the game\u2019s use of basic primitives and procedural geometry means it has modest hardware requirements.")

body("Three-dimensional character and environmental assets were sourced from pre-existing asset packs that had been imported into the Unity project prior to the implementation phase. These include the Sci-Fi Robots Bundle (from which the boss character model \u201CRobert\u201D was used), the iPoly3D Server Room pack, the Dzeruza Minimal Sci-Fi Pack, and the Cosmic Retro Computer pack. No custom 3D modelling was performed; instead, the arena environment was constructed entirely through procedural generation in Editor scripts that arrange Unity primitive shapes (cylinders and cubes) and assign programmatically generated materials. This procedural approach allowed the arena to be rebuilt from scratch in seconds during iterative design, and guaranteed that the result was fully reproducible without manual scene editing.")

body("The user interface was built with Unity\u2019s Canvas system in Screen Space Overlay mode, using TextMesh Pro (TMP) for all text rendering. TMP provides superior text quality through signed distance field rendering and supports advanced typographic features such as character spacing, underlay glow, and inline size tags, all of which were used extensively in the final interface (Unity Technologies, 2024). Sound effects were generated procedurally at runtime using Unity\u2019s AudioClip.Create API with sine wave synthesis, eliminating the need for external audio files and simplifying the deployment pipeline. A custom HLSL shader was written for the animated menu background, using layered fractal Brownian motion (fBm) noise to create a flowing warm-gold atmospheric effect. The question database is stored as a JSON file (Bray, 2017) in the StreamingAssets directory, containing 502 multiple-choice questions across three difficulty tiers, with a ScriptableObject-based fallback system.")

figure_placeholder("Figure 5.1 \u2014 Unity Editor development environment showing the MindArena project")
figure_placeholder("Figure 5.2 \u2014 Assets folder structure in the Unity Project window")

# ═══ 5.2 ═══
page_break()
section_heading("5.2 Game Architecture")

body("The game follows a centralised state machine architecture controlled by a singleton GameManager component. A state machine was chosen over alternative architectures because it provides a clear, linear model of game flow that is easy to reason about and debug. Each state corresponds to a distinct phase of gameplay with well-defined entry and exit conditions, and the GameManager serves as the single source of truth for the current game phase. This centralised approach trades some flexibility for simplicity: adding a new state requires modifying the GameManager, but the benefit is that the entire game flow can be understood by reading a single class, which is valuable for a project of this scope and team size.")

body("The alternative considered was a fully distributed event-driven architecture in which each subsystem would independently determine its own state based on a stream of events. While this approach offers greater decoupling, it introduces complexity in ensuring that all systems remain synchronised and makes debugging state-related issues significantly harder, as the current state must be inferred from the combined states of multiple independent components. For a prototype with seven well-defined states and a single developer, the centralised approach was the pragmatic choice.")

body("The GameManager exposes C# events (OnStateChanged, OnPlayerHPChanged, OnBossHPChanged) that other components subscribe to. This provides a measure of decoupling despite the centralised control: the UIManager, CameraController, BattleHUD, and BookQuestionUI each listen to OnStateChanged independently and update their own behaviour without the GameManager needing to know about them. State transitions are triggered by calling public methods on the GameManager (StartGame, ChooseMajor, AnswerCorrect, AnswerWrong, RestartGame, GoToMainMenu), each of which validates the current state before proceeding, preventing invalid transitions such as answering a question while the boss attack animation is playing.")

body("The game defines seven discrete states, enumerated in the GameState type. Listing 5.1 shows the complete enumeration and an example of how the GameManager transitions between states.")

code_block([
    "// GameState.cs \u2014 All possible game states",
    "public enum GameState {",
    "    MainMenu, SelectMajor, Cinematic,",
    "    PlayerTurn, BossAttack,",
    "    Victory, GameOver",
    "}",
    "",
    "// GameManager.cs \u2014 State transition example",
    "public void ChooseMajor(string major) {",
    "    SelectedMajor = major;",
    "    CurrentState = GameState.Cinematic;",
    "    OnStateChanged?.Invoke(CurrentState);",
    "    ArenaCinematic.Instance.PlayIntroCinematic();",
    "}",
])
listing_caption("Listing 5.1 \u2014 GameState enumeration and a state transition in GameManager.cs")

body("The project comprises 30 C# scripts totalling approximately 3,260 lines of code. Table 5.1 presents the principal scripts and their responsibilities. The largest scripts are GameManager (340 lines), BattleHUD (296 lines), and CameraController (254 lines), reflecting their roles as the primary orchestrators of game logic, visual feedback, and camera behaviour respectively.")

add_table(
    ["Script", "Purpose", "Lines"],
    [
        ["GameManager.cs", "Central state machine, combat flow, HP tracking, session stats", "340"],
        ["BattleHUD.cs", "In-game HUD: HP bars, phase indicators, damage popups, streak", "296"],
        ["CameraController.cs", "Three camera views, transitions, projectile tracking, shake", "254"],
        ["SettingsUI.cs", "Settings: volume, resolution filter, quality presets, toggle", "251"],
        ["BossController.cs", "Boss health, dodge, counter-attack, idle bob, death sequence", "228"],
        ["BookQuestionUI.cs", "Tome question display, answer handling, fade animations", "221"],
        ["SFXManager.cs", "Procedural audio generation and playback (7 clips)", "206"],
        ["TriviaController.cs", "Question loading, 3-phase difficulty, answer validation", "113"],
        ["MagicProjectile.cs", "Projectile spawning with trails and glow lights", "93"],
        ["MenuButton.cs", "Game-style button: gold accent bar, hover shift, flash", "88"],
        ["Others (20 scripts)", "UI, particles, toggles, neon pulse, cinematic, etc.", "~1,170"],
    ]
)
table_caption("Table 5.1 \u2014 Overview of principal project scripts and their responsibilities")

figure_placeholder("Figure 5.3 \u2014 Game state machine flow diagram")
figure_placeholder("Figure 5.4 \u2014 GameManager component in the Unity Inspector")

# ═══ 5.3 ═══
page_break()
section_heading("5.3 Arena Construction")

body("The arena environment was constructed procedurally through an Editor script (BuildArena.cs) that generates all geometry at design time using Unity primitive shapes. This approach was chosen over manual scene composition because it allowed the entire arena to be regenerated in seconds during iterative design, and guaranteed that the result was fully reproducible without relying on manually positioned scene objects that could drift between editing sessions.")

body("The arena is assembled in eight sequential stages, each adding a layer of visual complexity. The first stage creates the arena floor as a large cylinder with a radius of 18 units, rendered with a dark metallic URP Lit material. The second stage arranges 32 cube segments in a circle at radius 19 to form a continuous barrier wall. The third stage places five concentric rings of small cubes on the floor using unlit emissive materials in cyan and red, together with neon strips mounted on the inner wall face. These neon elements establish the futuristic digital theme associated with the Computer Science major.")

body("The fourth stage constructs three tiers of spectator seating at increasing radii (23, 28, and 33 units) and heights, built from repeated cube segments. The fifth stage adds a roof structure comprising a ring of panels at height 14 and four crossing trusses. The sixth stage places a cylinder platform at coordinates (0, 0, 14) for the boss. The seventh stage instantiates the robot character prefab from the Sci-Fi Robots Bundle on the platform, scaled to 1.5 times its original size and rotated to face the player. The eighth stage configures eight stadium spotlights arranged in a circle, a dedicated boss spotlight, and dark ambient lighting with exponential squared fog.")

body("All materials are created programmatically at build time using URP Lit and Unlit shaders, with colour, metallic, and smoothness values set via code. This eliminates manual material configuration and ensures consistency across rebuilds.")

figure_placeholder("Figure 5.5 \u2014 Arena construction stages: empty scene, floor, walls, neon rings")
figure_placeholder("Figure 5.6 \u2014 Arena construction stages: seating tiers, roof, boss, lighting")
figure_placeholder("Figure 5.7 \u2014 Complete arena viewed from the cinematic camera angle")

subsection_heading("5.3.1 Arena Lighting and Atmosphere")

body("The arena\u2019s atmospheric quality was enhanced through the URP Volume system. A Global Volume component applies post-processing effects including Bloom (intensity 0.8, threshold 0.9, scatter 0.65), Vignette (intensity 0.35, smoothness 0.4), and Tonemapping. Exponential squared fog with a density of 0.035 and a dark blue-black colour adds depth to the far reaches of the arena, causing the seating tiers and roof to recede into shadow while the boss platform remains clearly lit in the foreground. A point light positioned beneath the boss platform provides an upward blue-cyan glow (intensity 15, range 6 units), visually anchoring the boss to its stage. Additionally, a NeonPulse script attached to the arena root slowly oscillates the intensity of all neon ring materials between 60 and 130 percent of their base colour at 0.8 Hz, creating a gentle breathing effect that prevents the arena from appearing static.")

# ═══ 5.4 ═══
section_heading("5.4 Player Hands and First-Person View")

body("The player\u2019s perspective is rendered through a first-person camera positioned at a height of 1.6 units. Two hand models are visible at the bottom of the screen: the left hand holds a trivia book constructed from cube primitives with BookCover and BookPages materials, and the right hand wears a glove with emissive accents and a GloveFirePoint transform marking the projectile spawn position.")

body("The CameraController singleton manages three predefined camera orientations. Boss View is the default forward-facing view of the arena. Book View tilts the camera downward while the left hand raises the book to fill the lower portion of the screen, at which point the question UI overlay appears. Attack View shifts the camera to focus on the right glove before a projectile is fired. Transitions between views use smooth quaternion interpolation with a smoothstep easing function, producing natural deceleration at the end of each movement. The smoothstep function was chosen over linear interpolation because it eliminates the abrupt start and stop that linear motion produces, making camera movements feel cinematic rather than mechanical.")

figure_placeholder("Figure 5.8 \u2014 First-person player view showing book and glove hands")

# ═══ 5.5 ═══
page_break()
section_heading("5.5 Question System and Difficulty Engineering")

body("The question system is the most extensively engineered subsystem in MindArena. It encompasses not only the runtime loading and presentation of questions, but also a rigorous offline content pipeline that was developed through multiple iterative passes to ensure fair, well-calibrated trivia content. The design of this pipeline and the issues it resolved are discussed in detail because they illustrate important principles of content quality assurance in educational game development.")

subsection_heading("5.5.1 Question Storage and Loading")

body("The primary question source is a JSON file (questions.json) located in the StreamingAssets directory. JSON was chosen over a relational database for several reasons. First, the dataset of 502 questions is small enough that the entire file can be loaded into memory in a single read operation without performance concern. Second, JSON is human-readable and can be edited in any text editor, which was important during the iterative content audit process described in Section 5.5.2. Third, Unity\u2019s built-in JsonUtility class provides zero-dependency deserialisation without requiring additional database drivers or ORM libraries. A relational database (such as SQLite) would have been appropriate for a larger dataset or one that required runtime querying, but for this scale, JSON offered the simplest and most maintainable solution.")

body("Each question record contains five fields: the question text, an array of four answer options, the index of the correct answer (0 to 3), a difficulty level (1, 2, or 3), and a major category string. The QuestionLoader class reads and caches the file on first access using a static cache pattern, as shown in Listing 5.2. Subsequent calls return the cached list without re-reading the file. A ScriptableObject-based QuestionBank asset serves as a fallback data source in the event that the JSON file is missing or corrupt, ensuring that the game can still function during development even if the StreamingAssets directory is incomplete.")

code_block([
    "// QuestionLoader.cs \u2014 JSON loading with caching",
    "public static List<QuestionData> LoadAll() {",
    "    if (cachedQuestions != null) return cachedQuestions;",
    "    string path = Path.Combine(",
    "        Application.streamingAssetsPath, \"questions.json\");",
    "    string json = File.ReadAllText(path);",
    "    var wrapper = JsonUtility.FromJson",
    "        <QuestionListWrapper>(json);",
    "    // Deserialise each entry into QuestionData...",
    "    return cachedQuestions;",
    "}",
])
listing_caption("Listing 5.2 \u2014 Question loading and caching from JSON in QuestionLoader.cs")

body("The TriviaController manages question selection at runtime. It maintains a list of previously asked questions to prevent repetition within a single game session. When a question is requested, the controller first filters the cached pool by the required difficulty tier and excludes any questions already in the asked list. If no unseen questions remain at the target difficulty, it falls back to any unseen question regardless of difficulty. If all questions in the pool have been exhausted (which would require over 100 consecutive turns), the asked list is cleared and the cycle restarts. This layered fallback ensures that the game never stalls due to an empty question pool, even in unusually long play sessions.")

subsection_heading("5.5.2 Content Audit and Answer Bias Correction")

body("The question bank was initially generated with a consistent structural flaw: all 502 questions had their correct answer stored at option index 0, meaning that option A was always the correct choice. This issue was discovered during the first gameplay test when the tester noticed that selecting A consistently resulted in a correct answer. The fix was straightforward: a Python script iterated through every question, shuffled the four answer options into a random order, and updated the correct answer index to match the new position. After the fix, the correct answer was distributed approximately evenly across the four positions: A appeared 132 times (26.3 percent), B appeared 137 times (27.3 percent), C appeared 125 times (24.9 percent), and D appeared 108 times (21.5 percent), which is consistent with random chance.")

body("A more subtle and more serious issue was identified through statistical analysis of answer lengths. An audit script was written that, for each question, measured the character length of the correct answer and compared it to the average length of the three wrong answers. The results revealed severe length bias: at difficulty level 2, the correct answer was the longest of the four options 85.4 percent of the time, and at difficulty level 3, the figure was 93.3 percent. In a fair four-option multiple-choice format, the longest answer should be correct approximately 25 percent of the time. The observed bias meant that a player could achieve very high accuracy by always selecting the longest answer without reading the question content, completely undermining the educational purpose of the game.")

body("The root cause was that the original question generation process produced detailed, explanatory correct answers (for example, \u201CA synchronization primitive for mutual exclusion\u201D) alongside short, generic wrong answers (for example, \u201CA network device\u201D, \u201CA sorting algorithm\u201D). The correct answer was inherently more specific and therefore longer. The fix was implemented in three iterative passes. In the first pass, a Python script classified each question by topic (database, networking, algorithms, programming, operating systems, security) and appended contextually appropriate detail to short wrong answers, drawing from a pool of domain-specific qualifiers. For example, a wrong answer for a networking question might be expanded from \u201CA type of memory\u201D to \u201CA type of memory used for network packet buffering.\u201D In the second pass, questions where the expansion produced nonsensical text (such as answers beginning with \u201CA structure that ftp and translates\u201D) were identified by pattern matching and manually rewritten with plausible distractors. In the third pass, any remaining answers with truncated trailing phrases were stripped and cleaned.")

body("After correction, the longest-is-correct rate dropped to 20.5 percent at D1, 22.2 percent at D2, and 19.4 percent at D3, all within the expected range for random chance. This experience highlighted an important lesson about content generated by language models: structural patterns in the generation process can introduce exploitable biases that are invisible when reviewing individual questions but become obvious through statistical analysis of the full corpus.")

subsection_heading("5.5.3 Difficulty Tier Calibration")

body("The 502 questions were classified into three difficulty tiers through multiple audit passes, with each pass applying stricter criteria based on play-testing feedback. The initial automated classification used keyword matching against lists of CS-specific terms, but play-testing revealed that approximately 40 percent of D1 (Easy) questions were too difficult for the intended non-CS audience, and a similar proportion of D2 (Medium) questions belonged in D3 (Hard). Subsequent manual audit passes applied strict acceptance criteria:")

body("Difficulty 1 (General Literacy): 144 questions (28.7 percent). Topics that a school graduate or non-CS major would be expected to know, such as common technology acronyms (CPU, RAM, USB, WiFi), basic computer components (motherboard, hard drive, mouse), famous technology companies and figures (Apple, Bill Gates, Tim Berners-Lee), and general internet concepts (WiFi, cloud, email, browsing).")

body("Difficulty 2 (Introductory CS): 122 questions (24.3 percent). Topics from a first programming course or casual technology exposure: what a variable, loop, or function is, common development acronyms (HTML, CSS, SQL, OOP, IDE), basic object-oriented concepts (class, object, method, inheritance at the conceptual level), and surface-level web and database terminology.")

body("Difficulty 3 (Advanced CS): 236 questions (47.0 percent). Topics requiring university-level computer science knowledge: algorithm complexity analysis, specific data structures (linked lists, trees, hash tables, graphs), operating system internals (threading, scheduling, virtual memory), networking protocols (TCP, UDP, OSI model), design patterns (Singleton, Factory, Observer), and distributed systems concepts (consensus, eventual consistency, CAP theorem).")

body("The D3 tier contains a disproportionately large number of questions relative to the phase HP window it serves (Phase 3 covers only boss HP 40 to 0, which is 20 percent of the fight). This imbalance is a deliberate consequence of the iterative re-tiering process: when borderline questions were encountered during the audit, the consistent policy was to move them to the higher tier to ensure that questions remaining in D1 and D2 were strictly within their target audience\u2019s knowledge level. This conservative approach prioritised the integrity of the easier tiers over a balanced distribution, with the side effect of an oversized D3 pool. In practice, this provides the benefit of greater question variety in Phase 3 across repeated playthroughs, since only two to three D3 questions are needed per game.")

subsection_heading("5.5.4 Progressive Difficulty System")

body("The TriviaController implements a strict three-phase difficulty system tied directly to the boss\u2019s remaining health points. Unlike a gradient or random-mixing approach where questions of different difficulties might appear at any point, each phase exclusively draws from a single difficulty tier, creating a clean and predictable difficulty curve that the player can feel. The phase boundaries were chosen to produce a fight structure where the easy phase is the longest (five questions), the medium phase is moderate (three questions), and the hard phase is short and intense (two questions). Table 5.2 summarises the structure.")

code_block([
    "// TriviaController.cs \u2014 Phase-to-difficulty mapping",
    "private int GetDifficultyFromBossHP() {",
    "    int bossHP = GameManager.Instance.BossHP;",
    "    if (bossHP > 100) return 1; // Phase 1: D1 only",
    "    if (bossHP > 40)  return 2; // Phase 2: D2 only",
    "    return 3;                   // Phase 3: D3 only",
    "}",
])
listing_caption("Listing 5.3 \u2014 Strict phase-to-difficulty mapping in TriviaController.cs")

add_table(
    ["Phase", "Boss HP Range", "Question Tier", "Wrong Damage", "Description"],
    [
        ["Phase 1 (Easy)", "200 to 101", "D1 only", "10", "General literacy questions"],
        ["Phase 2 (Medium)", "100 to 41", "D2 only", "10", "Introductory CS questions"],
        ["Phase 3 (Hard)", "40 to 0", "D3 only", "20", "Advanced CS questions"],
    ]
)
table_caption("Table 5.2 \u2014 Three-phase progressive difficulty system")

body("The escalating wrong-answer damage in Phase 3 (20 points versus 10 in earlier phases) further increases the stakes in the final stretch, creating urgency and rewarding players who retained health through earlier phases. A player with full health entering Phase 3 can survive five wrong answers, while a player who took significant damage in Phase 2 may only survive two or three, making Phase 3 a genuine test of both CS knowledge and earlier-phase performance.")

# ═══ 5.6 ═══
page_break()
section_heading("5.6 Combat System")

body("Combat follows a turn-based flow in which the outcome of each turn depends on whether the player answers correctly or incorrectly. The player\u2019s maximum health is 100 points and the boss\u2019s maximum health is 200 points. Each correct answer deals 20 damage to the boss, meaning that a perfect game requires exactly 10 correct answers to achieve victory.")

subsection_heading("5.6.1 Correct Answer Sequence")

body("When the player selects the correct answer, the BookQuestionUI displays a green \u201CCORRECT!\u201D feedback overlay for 1.2 seconds before fading out the question panel. The GameManager then initiates the CorrectFlow coroutine: the camera transitions to the Attack View, a blue magic projectile spawns from the GloveFirePoint and flies toward the boss, and the camera rotates to track the projectile in flight. Upon impact, the boss receives a scale-punch hit animation, a burst of gold spark particles is spawned at the impact point, the boss\u2019s HP decreases by 20 points, and the BattleHUD updates the gold HP fill bar with a smooth draining animation. A short positive audio tone plays at the moment of impact.")

subsection_heading("5.6.2 Wrong Answer Sequence")

body("When the player selects an incorrect answer, a red \u201CWRONG!\u201D feedback overlay appears along with the correct answer displayed on the left page of the tome. The GameManager initiates the WrongFlow coroutine: the player\u2019s projectile fires but the boss dodges sideways, then throws a red counter-projectile back toward the player. The player takes 10 damage (or 20 in Phase 3), the screen edges flash red, red spark particles appear near the camera, and the camera shakes briefly.")

subsection_heading("5.6.3 Boss Death Sequence")

body("When the boss\u2019s HP reaches zero, a death sequence plays before the Victory screen appears. Listing 5.4 shows the coroutine that controls this sequence: the boss flashes white for 0.15 seconds, then scales from its original size to zero over 1.5 seconds while periodic gold spark particle bursts are spawned at four intervals, creating a visual disintegration effect.")

code_block([
    "// BossController.cs \u2014 Death sequence (simplified)",
    "public IEnumerator DeathSequence() {",
    "    isDead = true;",
    "    // Flash all renderers white briefly",
    "    foreach (var r in GetComponentsInChildren<Renderer>())",
    "        r.material.SetColor(\"_BaseColor\", Color.white);",
    "    yield return new WaitForSeconds(0.15f);",
    "    SpawnSparks(transform.position, 12, goldColor);",
    "    // Lerp scale to zero over 1.5 seconds...",
    "}",
])
listing_caption("Listing 5.4 \u2014 Boss death sequence coroutine in BossController.cs")

subsection_heading("5.6.4 Boss Behaviour")

body("The BossController component manages the boss\u2019s runtime behaviour. In its idle state, the boss gently bobs up and down by 0.08 units at a frequency of 1.2 Hz and sways its rotation by two degrees at 0.5 Hz, preventing the character from appearing static during the question phase. The dodge mechanic moves the boss laterally by 3 units at 8 units per second, holds the dodge position for 0.3 seconds, and returns to the original position. The counter-attack spawns a red MagicProjectile aimed at the camera\u2019s position.")

figure_placeholder("Figure 5.9 \u2014 Correct answer feedback with green overlay")
figure_placeholder("Figure 5.10 \u2014 Wrong answer feedback showing correct answer on left page")
figure_placeholder("Figure 5.11 \u2014 Magic projectile in flight toward the boss")
figure_placeholder("Figure 5.12 \u2014 Boss taking damage with gold spark particles")

# ═══ 5.7 ═══
section_heading("5.7 Audio System")

body("All sound effects in MindArena are generated procedurally at runtime using Unity\u2019s AudioClip.Create API. The SFXManager singleton creates seven audio clips during its Awake phase by computing arrays of floating-point samples representing waveforms at a sample rate of 44,100 Hz in mono. Table 5.3 details the generated sounds. This approach eliminates external audio file dependencies and simplifies deployment.")

add_table(
    ["Sound", "Waveform Description", "Trigger Context"],
    [
        ["Click", "Short 800 Hz tick (50 ms)", "UI button interactions"],
        ["Correct", "Rising tone C5 to E5 (350 ms)", "Correct answer selected"],
        ["Wrong", "Descending tone E4 to A3 (400 ms)", "Wrong answer selected"],
        ["Fire", "Rising frequency sweep (300 ms)", "Projectile launched"],
        ["Hit", "Low-frequency burst (200 ms)", "Projectile impact"],
        ["Victory", "Ascending chord C5-E5-G5 (600 ms)", "Boss defeated"],
        ["Defeat", "Descending chord G3-D3 (600 ms)", "Player defeated"],
    ]
)
table_caption("Table 5.3 \u2014 Procedurally generated audio clips and their trigger contexts")

# ═══ 5.8 ═══
page_break()
section_heading("5.8 User Interface Design")

body("The user interface underwent multiple design iterations during development, evolving from a basic programmer-style layout with centred panels and solid-coloured buttons into a cohesive warm-gold atmospheric aesthetic. The original interface used a cyan-neon colour scheme that matched the Computer Science arena theme, but this was changed to warm gold tones during the polish phase to ensure visual neutrality across all academic majors. The game\u2019s design calls for future expansion to Business, Medicine, and Law majors, each with its own themed arena; the main menu and shared interface screens needed to avoid being visually tied to any single discipline. Warm gold was chosen because it conveys knowledge and academia without being discipline-specific.")

body("A central design principle was established during the iterative rebuild process: no UI element should appear as a form widget, dialog box, or contained panel. Early iterations placed buttons inside rectangular card containers with visible borders \u2014 a pattern common in web applications but alien to game interfaces. The final design removes all container panels and instead floats interactive elements directly over atmospheric backgrounds. Each interactive element uses a consistent visual language: a thin gold accent bar on the left edge that widens on hover, text that shifts slightly to the right on hover, and a brief gold flash on click. This pattern is implemented by the MenuButton component and is reused across the main menu, settings panel, major selection screen, end screens, and question answer entries, providing visual consistency throughout the experience.")

subsection_heading("5.8.1 Main Menu")

body("The main menu presents the game title \u201CMIND ARENA\u201D in 110-point bold gold text positioned in the upper-left region of the screen, with a \u201CKNOWLEDGE IS POWER\u201D tagline in letter-spaced text beneath it. The background is rendered by a custom HLSL shader that generates layered fractal Brownian motion noise in warm gold and dark brown tones, animated at a slow speed. A strong vignette built into the shader darkens the screen edges. One hundred golden dust-mote particles drift upward, with 15 percent rendered at higher opacity to create distinct bright motes. Start Game, Settings, and Quit buttons use the MenuButton accent-bar pattern in the lower-left corner.")

figure_placeholder("Figure 5.13 \u2014 Main menu with warm gold atmospheric background")

subsection_heading("5.8.2 Settings Panel")

body("The settings panel provides a volume slider with a gold track and handle, a resolution dropdown filtered to 16:9 resolutions at or above 1280 by 720 (with deduplication by highest refresh rate), a quality dropdown offering six presets mapped to specific runtime shadow, anti-aliasing, and texture settings, and a pill-shaped fullscreen toggle with a sliding circular handle.")

figure_placeholder("Figure 5.14 \u2014 Settings panel with gold-themed controls")

subsection_heading("5.8.3 Major Selection")

body("Computer Science is unlocked with a bright accent bar and pulsing glow. Business, Medicine, and Law display \u201CLOCKED\u201D in letter-spaced gold text, indicating planned future expansion.")

figure_placeholder("Figure 5.15 \u2014 Major selection screen with locked and unlocked majors")

subsection_heading("5.8.4 Battle HUD")

body("The BattleHUD provides a red player HP bar (top-left) and gold boss HP bar (top-centre, labelled \u201CCS BOSS\u201D). Both bars use RectTransform anchor scaling with smooth linear interpolation to animate the fill drain, as shown in Listing 5.5. This approach was adopted after discovering that Unity\u2019s Image.Type.Filled mode does not function without an assigned sprite asset; anchor scaling achieves the same visual result using only the default white texture.")

code_block([
    "// BattleHUD.cs \u2014 HP bar fill via anchor scaling",
    "private void ApplyFill(Image fill, float ratio) {",
    "    if (fill == null) return;",
    "    var rt = fill.rectTransform;",
    "    rt.anchorMax = new Vector2(",
    "        Mathf.Clamp01(ratio), rt.anchorMax.y);",
    "}",
])
listing_caption("Listing 5.5 \u2014 HP bar anchor scaling in BattleHUD.cs")

body("A streak counter in the top-right displays \u201CSTREAK: N\u201D after two or more consecutive correct answers, resetting with a brief shake animation on the first wrong answer. Phase transition announcements (\u201CPHASE 2\u201D in gold, \u201CPHASE 3\u201D in red) appear at screen centre and fade out over two seconds when the boss\u2019s HP crosses the 100 and 40 thresholds.")

figure_placeholder("Figure 5.16 \u2014 Battle HUD showing HP bars, boss name, and streak counter")
figure_placeholder("Figure 5.17 \u2014 Phase transition announcement")

subsection_heading("5.8.5 Tome-Style Question Interface")

body("The question interface presents trivia questions in a two-page open book format, styled as a dark magical tome. Two rectangular panels represent the left and right pages, separated by a thin glowing gold spine seam. Each page has a dark grimoire-coloured background with inner edge vignettes, gold border lines, and L-shaped gold corner ornaments. The left page displays the difficulty label and 34-point question text. The right page presents four answer entries with gold letter prefixes, cream text, and gold ruled underlines. A CanvasGroup drives fade-in (0.97 to 1.0 scale over 0.4 seconds) and fade-out transitions.")

figure_placeholder("Figure 5.18 \u2014 Tome-style question interface with gold ornaments")

subsection_heading("5.8.6 End Screens")

body("Victory displays \u201CVICTORY\u201D in 90-point gold with TMP underlay glow; Game Over displays \u201CDEFEATED\u201D in deep red with a red background tint. Both show three live session statistics: questions answered, accuracy percentage, and elapsed time. The statistics are computed from values tracked by the GameManager (questionsAnswered, questionsCorrect, fightStartTime, fightEndTime) and formatted in the EndScreenUI.UpdateStats method.")

figure_placeholder("Figure 5.19 \u2014 Victory screen with session statistics")
figure_placeholder("Figure 5.20 \u2014 Game Over screen with session statistics")

# ═══ 5.9 ═══
section_heading("5.9 Cinematic System")

body("When the player selects a major, an introductory cinematic sequence establishes the arena setting. The ArenaCinematic component controls a three-second camera sweep from an elevated position at coordinates (0, 20, \u221230) to the player\u2019s eye-level at (0, 1.6, \u22123), using smoothstep interpolation. The boss then rises from below the platform over 1.5 seconds. Player hands are hidden and the cursor is locked during the cinematic. On restart, the cinematic is bypassed.")

# ═══ 5.10 ═══
page_break()
section_heading("5.10 Technical Challenges and Bug Resolution")

body("The development process involved identifying and resolving several technical issues through systematic play-testing and code analysis. The following subsections document the most significant bugs encountered, the diagnostic process, and the solutions implemented.")

subsection_heading("5.10.1 Answer Position Bias")

body("During the first gameplay test, it was observed that selecting option A consistently resulted in a correct answer. Analysis of the question bank revealed that all 502 questions had the correct answer stored at index 0. The cause was traced to the content generation process, which always placed the correct answer first. A Python script was written to load the JSON file, shuffle each question\u2019s four options using a seeded random permutation, update the correct answer index to match the new position, and save the file. Verification confirmed an approximately even distribution across all four positions (A: 26.3 percent, B: 27.3 percent, C: 24.9 percent, D: 21.5 percent).")

subsection_heading("5.10.2 Answer Length Bias")

body("Statistical analysis of answer character lengths revealed that correct answers were the longest option 85.4 percent of the time at D2 and 93.3 percent at D3, far exceeding the expected 25 percent for random chance. The initial fix attempt used a generic expansion approach that appended context-free phrases such as \u201Cthroughout the processing pipeline\u201D to short wrong answers, but this produced nonsensical text. A second attempt used topic-classified contextual suffixes (for example, database-related qualifiers for database questions) with a generic fallback, which resolved most cases but left approximately 60 questions with truncated or incoherent expansions. A third pass identified and manually rewrote these remaining cases. The final longest-is-correct rates were 20.5 percent (D1), 22.2 percent (D2), and 19.4 percent (D3).")

subsection_heading("5.10.3 UI Overlay Blocking Input")

body("After implementing the BattleHUD system with full-screen overlay Images for screen damage flash and phase transition effects, all answer buttons became completely unresponsive. The symptom was that clicking any answer button produced no log output, suggesting the click event was not reaching the buttons at all. Initial investigation focused on the button wiring and BookQuestionUI initialisation, but all references were confirmed valid. The actual cause was that Unity\u2019s Image component sets raycastTarget to true by default, meaning the full-screen ScreenDamageFlash and PhaseFlash Images were intercepting all pointer events even when their alpha was zero. Setting raycastTarget to false on all overlay-only Image components immediately resolved the issue. This bug required approximately two hours to diagnose because the symptom (buttons not responding) gave no indication that the cause was an invisible overlay, and the default-true behaviour of raycastTarget is not prominently documented.")

subsection_heading("5.10.4 HP Bar Visual Fill Not Updating")

body("The HP bar fill Images were configured as Image.Type.Filled with horizontal fill, and the code correctly set fillAmount to the current HP ratio on every HP change event. However, the bars never visually changed \u2014 they remained fully filled regardless of the numeric HP text showing reduced values. Investigation revealed that Image.Type.Filled requires the Image to have an assigned sprite asset with proper border settings; the bars were using Unity\u2019s default white texture, which renders as a solid rectangle that ignores fillAmount. The attempted fix of assigning Unity\u2019s built-in UISprite was considered but rejected because the built-in sprites may not be available in all URP configurations. The final solution replaced the fill approach entirely with RectTransform anchor scaling: the fill rectangle\u2019s anchorMax.x is set to the HP ratio (for example, 0.5 at half health), causing the rectangle to occupy only half of its parent\u2019s width. A smooth lerp in the Update method drives the transition over approximately 0.3 seconds, creating a visually satisfying drain effect.")

subsection_heading("5.10.5 Hard Mode Damage Not Applying")

body("In Phase 3, the boss was intended to deal 20 damage per wrong answer instead of 10, but play-testing revealed that the damage remained at 10 regardless of the boss\u2019s HP. Two independent issues were identified. First, the GameManager was reading its own flat BossAttackDamage field (always 10) rather than calling BossController.GetAttackDamage(), which checks the hard mode condition and returns either 10 or 20. This was a simple oversight in the WrongFlow coroutine. Second, even after fixing the call, the hard mode condition was never triggered because BossController maintained its own internal currentHP variable that was never synchronised with GameManager\u2019s BossHP variable \u2014 GameManager manages HP directly and never calls BossController.TakeDamage(). The final solution bypassed the internal HP tracker entirely: BossController.GetAttackDamage() now reads GameManager.Instance.BossHP directly and compares it against the Phase 3 threshold of 40.")

subsection_heading("5.10.6 Build Compilation Failures")

body("The first attempt to compile a standalone Windows build failed with eight errors, all originating from two third-party scripts: a welcome card from the Dzeruza asset pack and a material assigner from an imported book model. Both scripts used UnityEditor API calls (AssetDatabase, EditorWindow) but were not located inside Editor assembly directories, meaning they compiled in the Editor but failed in player builds where UnityEditor is stripped. The resolution was to create Editor subdirectories within the respective asset folders and move the offending scripts into them. Additionally, the scripting backend was switched from IL2CPP (which was not installed on the development machine) to Mono, which is included with the Unity installation by default.")

figure_placeholder("Figure 5.21 \u2014 Standalone Windows build output folder")
figure_placeholder("Figure 5.22 \u2014 GameManager state machine code in Visual Studio")
figure_placeholder("Figure 5.23 \u2014 TriviaController difficulty phase code")
figure_placeholder("Figure 5.24 \u2014 Unity Editor scene hierarchy")

# ═══ REFERENCES ═══
page_break()
section_heading("References")

body("Bray, T. (2017) The JavaScript Object Notation (JSON) Data Interchange Format. RFC 8259. Internet Engineering Task Force. Available at: https://datatracker.ietf.org/doc/html/rfc8259 (Accessed: April 2026).")
body("Microsoft (2024) C# Documentation. Microsoft Learn. Available at: https://learn.microsoft.com/en-us/dotnet/csharp/ (Accessed: April 2026).")
body("Microsoft (2024) .NET API Reference: System.Collections.Generic. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic (Accessed: April 2026).")
body("Unity Technologies (2024) Unity 6000.2 Documentation. Available at: https://docs.unity3d.com/ (Accessed: April 2026).")
body("Unity Technologies (2024) Universal Render Pipeline Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/ (Accessed: April 2026).")
body("Unity Technologies (2024) TextMesh Pro Documentation. Available at: https://docs.unity3d.com/Packages/com.unity.textmeshpro@latest/ (Accessed: April 2026).")
body("Unity Technologies (2024) Unity UI: Canvas, Image, Button. Available at: https://docs.unity3d.com/Packages/com.unity.ugui@latest/ (Accessed: April 2026).")
body("[Additional references for specific Unity forum solutions, Stack Overflow answers, and asset pack documentation to be completed during final review.]")

# ═══ SAVE ═══
doc.save("Chapter5_Implementation_v4.docx")
print("Created Chapter5_Implementation_v4.docx")

# Word count
total = 0
for p in doc.paragraphs:
    t = p.text.strip()
    if t:
        total += len(t.split())
print(f"Word count: ~{total}")
