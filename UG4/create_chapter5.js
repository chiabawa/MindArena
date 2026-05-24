const fs = require("fs");
const { Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell,
        AlignmentType, HeadingLevel, BorderStyle, WidthType, ShadingType,
        PageBreak, Footer, PageNumber } = require("docx");

const FONT = "Arial";
const DXA_CM = 567;
const PLACEHOLDER_BG = "FFF2CC";
const TABLE_HEADER_BG = "D5E8F0";
const TABLE_ALT_BG = "F2F7FA";
const border = { style: BorderStyle.SINGLE, size: 1, color: "999999" };
const borders = { top: border, bottom: border, left: border, right: border };
const cellMargins = { top: 60, bottom: 60, left: 100, right: 100 };
const CONTENT_W = 8787;

function bodyPara(text) {
  return new Paragraph({ spacing: { line: 360 }, children: [new TextRun({ text, font: FONT, size: 24 })] });
}
function emptyLine() {
  return new Paragraph({ spacing: { line: 360 }, children: [] });
}
function sectionHeading(text) {
  return new Paragraph({ spacing: { before: 240, after: 120, line: 360 }, children: [new TextRun({ text, font: FONT, size: 28, bold: true })] });
}
function screenshotPlaceholder(caption) {
  return [
    new Paragraph({ spacing: { before: 200, after: 80, line: 360 }, alignment: AlignmentType.CENTER, shading: { fill: PLACEHOLDER_BG, type: ShadingType.CLEAR }, children: [new TextRun({ text: "[INSERT SCREENSHOT HERE]", font: FONT, size: 24, italics: true, color: "996600" })] }),
    new Paragraph({ spacing: { after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text: caption, font: FONT, size: 20, italics: true })] }),
  ];
}
function makeHeaderCell(text, width) {
  return new TableCell({ borders, width: { size: width, type: WidthType.DXA }, shading: { fill: TABLE_HEADER_BG, type: ShadingType.CLEAR }, margins: cellMargins, children: [new Paragraph({ children: [new TextRun({ text, font: FONT, size: 20, bold: true })] })] });
}
function makeCell(text, width, shaded) {
  return new TableCell({ borders, width: { size: width, type: WidthType.DXA }, shading: shaded ? { fill: TABLE_ALT_BG, type: ShadingType.CLEAR } : undefined, margins: cellMargins, children: [new Paragraph({ children: [new TextRun({ text, font: FONT, size: 20 })] })] });
}
function tableCaption(text) {
  return new Paragraph({ spacing: { before: 80, after: 200 }, alignment: AlignmentType.CENTER, children: [new TextRun({ text, font: FONT, size: 20, italics: true })] });
}

const scriptRows = [
  ["GameManager.cs", "State machine, HP tracking, combat flow", "~290"],
  ["CameraController.cs", "3 camera views, transitions, projectile tracking, screen shake", "~254"],
  ["BossController.cs", "Boss health, dodge, counter-attack, phase transitions", "~127"],
  ["ArenaCinematic.cs", "Intro camera sweep and boss entrance animation", "~114"],
  ["TriviaController.cs", "Question loading, difficulty scaling, answer validation", "~110"],
  ["BookQuestionUI.cs", "Displays questions on book, answer feedback", "~150"],
  ["MagicProjectile.cs", "Spawns projectiles with trails and glow effects", "~93"],
  ["SFXManager.cs", "Procedural audio generation and playback", "~165"],
  ["SettingsUI.cs", "Volume, resolution, quality, fullscreen settings", "~132"],
  ["UIManager.cs", "Switches UI screens based on game state", "~36"],
];
const audioRows = [
  ["Click", "Short 800Hz tick sound", "UI button clicks"],
  ["Correct", "Rising two notes (C5 to E5)", "Correct answer selected"],
  ["Wrong", "Descending two notes (E4 to A3)", "Wrong answer selected"],
  ["Fire", "Rising frequency sweep with noise", "Projectile launched"],
  ["Hit", "Low frequency burst with noise", "Projectile impacts target"],
  ["Victory", "Ascending three-note chord (C5 to E5 to G5)", "Boss defeated"],
  ["Defeat", "Descending two notes (G3 to D3)", "Player defeated"],
];

const scriptTable = new Table({ width: { size: CONTENT_W, type: WidthType.DXA }, columnWidths: [2400, 5187, 1200], rows: [
  new TableRow({ children: [makeHeaderCell("Script", 2400), makeHeaderCell("Purpose", 5187), makeHeaderCell("Lines", 1200)] }),
  ...scriptRows.map((r, i) => new TableRow({ children: [makeCell(r[0], 2400, i%2===1), makeCell(r[1], 5187, i%2===1), makeCell(r[2], 1200, i%2===1)] })),
]});
const audioTable = new Table({ width: { size: CONTENT_W, type: WidthType.DXA }, columnWidths: [1800, 3987, 3000], rows: [
  new TableRow({ children: [makeHeaderCell("Sound", 1800), makeHeaderCell("Description", 3987), makeHeaderCell("When Played", 3000)] }),
  ...audioRows.map((r, i) => new TableRow({ children: [makeCell(r[0], 1800, i%2===1), makeCell(r[1], 3987, i%2===1), makeCell(r[2], 3000, i%2===1)] })),
]});

const doc = new Document({
  styles: { default: { document: { run: { font: FONT, size: 24 } } }, paragraphStyles: [
    { id: "Heading1", name: "Heading 1", basedOn: "Normal", next: "Normal", quickFormat: true, run: { size: 32, bold: true, font: FONT }, paragraph: { spacing: { before: 360, after: 240 }, outlineLevel: 0 } },
  ]},
  sections: [{
    properties: { page: { size: { width: 11906, height: 16838 }, margin: { top: 1418, bottom: 1418, left: 1701, right: 1418 } } },
    footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 20 })] })] }) },
    children: [
      new Paragraph({ heading: HeadingLevel.HEADING_1, children: [new TextRun({ text: "Chapter 5: System Creation / Implementation", font: FONT, size: 32, bold: true })] }),

      sectionHeading("5.1 Development Tools and Environment"),
      bodyPara("The game was developed using the following tools and technologies:"),
      emptyLine(),
      bodyPara("Game Engine: Unity 6000.2.9f1 (Unity 6) with Universal Render Pipeline (URP)"),
      bodyPara("Programming Language: C# for all game logic and scripting"),
      bodyPara("IDE: Visual Studio for script editing and debugging"),
      bodyPara("3D Assets: Sci-Fi Robots Bundle (boss character prefab), iPoly3D Server Room assets, Cosmic Retro Computer assets"),
      bodyPara("UI Framework: Unity Canvas system with TextMeshPro for text rendering"),
      bodyPara("Audio: Procedural audio generation using Unity\u2019s AudioClip.Create API \u2014 sound effects generated at runtime through sine wave synthesis without external audio files"),
      bodyPara("Question Storage: JSON file format stored in StreamingAssets for runtime loading, with a ScriptableObject fallback system"),
      bodyPara("Shader: Custom HLSL shader for the animated main menu background using layered fractal noise"),
      emptyLine(),
      bodyPara("The project runs on Windows 10/11 and was developed and tested within the Unity Editor."),
      ...screenshotPlaceholder("Figure 5.1 Unity Editor development environment"),

      sectionHeading("5.2 Game Architecture"),
      bodyPara("The game follows a state machine architecture controlled by a central GameManager singleton. The game has 7 states:"),
      emptyLine(),
      bodyPara("1. MainMenu \u2014 player sees Start and Settings buttons"),
      bodyPara("2. SelectMajor \u2014 player picks Computer Science (other majors locked)"),
      bodyPara("3. Cinematic \u2014 camera sweeps into arena, boss rises onto platform"),
      bodyPara("4. PlayerTurn \u2014 question appears on book, player selects answer"),
      bodyPara("5. BossAttack \u2014 boss dodges and counter-attacks after wrong answer"),
      bodyPara("6. Victory \u2014 boss HP reaches 0"),
      bodyPara("7. GameOver \u2014 player HP reaches 0"),
      emptyLine(),
      bodyPara("All scripts communicate through C# events. When the game state changes, GameManager fires an OnStateChanged event. The UIManager listens to this event and activates or deactivates the correct UI screen. The CameraController also listens and adjusts the camera position. This event-driven design keeps scripts independent from each other."),
      emptyLine(),
      bodyPara("The project contains 20 C# scripts totaling approximately 1,600 lines of code."),
      emptyLine(),
      scriptTable,
      tableCaption("Table 5.1 Overview of project scripts"),
      ...screenshotPlaceholder("Figure 5.2 Game state machine flow diagram"),

      new Paragraph({ children: [new PageBreak()] }),
      sectionHeading("5.3 Arena Construction"),
      bodyPara("The arena was built procedurally through an Editor script (BuildArena.cs) that generates all geometry using Unity primitives (cylinders, cubes). The construction follows a staged approach:"),
      emptyLine(),
      bodyPara("Stage 1 \u2014 Floor: A large cylinder with radius of 18 units was created with a dark metallic material to serve as the arena floor."),
      emptyLine(),
      bodyPara("Stage 2 \u2014 Barrier Wall: 32 cube segments were arranged in a circle at radius 19 to form the arena boundary wall."),
      emptyLine(),
      bodyPara("Stage 3 \u2014 Neon Rings: Five concentric rings of small cubes were placed on the floor using unlit emissive materials in blue and red. Additional neon strips were mounted on the walls. These neon elements give the arena its futuristic Computer Science theme."),
      emptyLine(),
      bodyPara("Stage 4 \u2014 Seating Tiers: Three levels of spectator stands were built at increasing radii (23, 28, and 33 units) and heights, constructed from repeated cube segments."),
      emptyLine(),
      bodyPara("Stage 5 \u2014 Roof Structure: A ring of roof panels was added at height 14 with four crossing trusses for structural detail."),
      emptyLine(),
      bodyPara("Stage 6 \u2014 Boss Platform: A cylinder platform was placed at position (0, 0, 14) where the boss character stands during combat."),
      emptyLine(),
      bodyPara("Stage 7 \u2014 Boss Character: The robot prefab from the Sci-Fi Robots Bundle was instantiated on the platform, scaled to 1.5 times its original size, and rotated to face the player."),
      emptyLine(),
      bodyPara("Stage 8 \u2014 Lighting: Eight stadium spotlights were arranged in a circle plus a dedicated boss spotlight. Dark ambient lighting and fog were configured to create a moody atmosphere."),
      emptyLine(),
      bodyPara("All materials were created programmatically using URP Lit and Unlit shaders. The arena uses a dark futuristic color scheme with cyan and red neon accents to match the Computer Science theme."),
      ...screenshotPlaceholder("Figure 5.3 Stage 0: Empty scene before arena construction"),
      ...screenshotPlaceholder("Figure 5.4 Stage 1: Arena floor"),
      ...screenshotPlaceholder("Figure 5.5 Stage 2: Floor with barrier walls"),
      ...screenshotPlaceholder("Figure 5.6 Stage 3: Neon rings and wall strips added"),
      ...screenshotPlaceholder("Figure 5.7 Stage 4: Spectator seating tiers"),
      ...screenshotPlaceholder("Figure 5.8 Stage 5: Roof structure"),
      ...screenshotPlaceholder("Figure 5.9 Stage 6: Boss character on platform"),
      ...screenshotPlaceholder("Figure 5.10 Stage 7: Stadium lighting applied"),
      ...screenshotPlaceholder("Figure 5.11 Stage 8: Complete arena with all elements"),

      new Paragraph({ children: [new PageBreak()] }),
      sectionHeading("5.4 Player Hands and First-Person View"),
      bodyPara("The player view consists of a first-person camera at height 1.6 units with two hand models:"),
      emptyLine(),
      bodyPara("Left Hand: The left hand holds a trivia question book. It was built from cubes with a BookCover material and BookPages material. A glowing orb floats above the book for visual effect."),
      emptyLine(),
      bodyPara("Right Hand: The right hand wears a glove with glowing accents. It was built from multiple cube segments representing fingers and palm. A GloveFirePoint transform marks where magic projectiles spawn during combat. A PalmOrb provides ambient glow on the palm."),
      emptyLine(),
      bodyPara("The CameraController manages three camera views. Boss View is the default view looking forward at the boss across the arena. Book View tilts the camera down while the left hand raises the book up to fill the screen, and the question UI appears overlaid on the book pages. Attack View shifts the camera to focus on the right glove hand before firing a projectile."),
      emptyLine(),
      bodyPara("Transitions between views use smooth quaternion interpolation with smoothstep easing for natural camera motion."),
      ...screenshotPlaceholder("Figure 5.12 First-person player view with hands visible"),

      sectionHeading("5.5 Question System"),
      bodyPara("The question system uses a two-layer loading approach for reliability."),
      emptyLine(),
      bodyPara("The primary source is a JSON file (questions.json) stored in StreamingAssets containing 502 Computer Science questions. Each question has four multiple-choice options, a correct answer index, a difficulty level from 1 to 3, and a major category field. The fallback source is a QuestionBank ScriptableObject asset containing sample questions, which is used if the JSON file fails to load."),
      emptyLine(),
      bodyPara("The TriviaController selects questions based on adaptive difficulty that is tied to the boss\u2019s remaining health points. When the boss HP is above 60 percent, easy questions (difficulty 1) are selected. When boss HP is between 30 and 60 percent, medium questions (difficulty 2) are selected. When boss HP drops below 30 percent, hard questions (difficulty 3) are presented."),
      emptyLine(),
      bodyPara("The system tracks previously asked questions in a list to prevent repetition. Once all available questions at the target difficulty have been asked, it falls back to any unasked question. If all questions have been exhausted, the tracking list resets and questions can repeat."),
      emptyLine(),
      bodyPara("Answer options are randomized so the correct answer appears at different positions (A, B, C, or D) each time, preventing the player from memorizing a pattern."),
      ...screenshotPlaceholder("Figure 5.13 Trivia question displayed on the book UI"),

      new Paragraph({ children: [new PageBreak()] }),
      sectionHeading("5.6 Combat System"),
      bodyPara("Combat follows a turn-based flow where the outcome depends on whether the player answers correctly or incorrectly."),
      emptyLine(),
      bodyPara("When the player answers correctly, the following sequence occurs. The camera transitions to the Attack View focusing on the glove hand. A blue magic projectile spawns from the GloveFirePoint and flies toward the boss. The camera rotates to track the projectile during flight. The boss receives a hit and a scale punch animation plays where the boss grows 15 percent then shrinks to 90 percent then returns to normal size. The boss HP decreases by 25 damage points. A green \u201CCORRECT!\u201D feedback text appears for 1.2 seconds with a positive audio tone. The camera then returns to the Book View and the next question loads."),
      emptyLine(),
      bodyPara("When the player answers incorrectly, the sequence differs. The camera transitions to the Attack View and a blue projectile fires toward the boss. However, the boss dodges sideways in a random direction, either left or right. The boss then throws a red counter-projectile back toward the player. The camera tracks the incoming counter-projectile. The player takes 20 damage and the screen shakes. A red \u201CWRONG!\u201D feedback text appears showing the correct answer, accompanied by a negative audio tone. The camera returns to the Book View and the next question loads."),
      emptyLine(),
      bodyPara("The boss has two phases. When the boss drops below 50 percent HP (100 out of 200), it enters hard mode where its counter-attack damage increases from 20 to 35 points."),
      emptyLine(),
      bodyPara("The win condition is reached when the boss HP reaches 0, which displays the Victory screen. The lose condition occurs when the player HP reaches 0, which displays the Game Over screen. Both end screens show the final score and offer a Restart button that returns to the same major without replaying the cinematic, and a Main Menu button."),
      ...screenshotPlaceholder("Figure 5.14 Correct answer feedback with green text"),
      ...screenshotPlaceholder("Figure 5.15 Wrong answer feedback showing the correct answer"),
      ...screenshotPlaceholder("Figure 5.16 Magic projectile during combat"),

      sectionHeading("5.7 Audio System"),
      bodyPara("Sound effects were generated procedurally at runtime using Unity\u2019s AudioClip.Create API with sine wave synthesis. This approach was chosen to avoid external audio file dependencies and simplify deployment. The SFXManager singleton generates seven audio clips when the game starts."),
      emptyLine(),
      audioTable,
      tableCaption("Table 5.2 Procedurally generated audio clips"),
      emptyLine(),
      bodyPara("Each sound clip is created by generating an array of float samples representing a waveform, then creating a Unity AudioClip from that data. The sounds are played through a single AudioSource component using PlayOneShot to allow overlapping audio."),

      new Paragraph({ children: [new PageBreak()] }),
      sectionHeading("5.8 User Interface"),
      bodyPara("The UI system uses Unity\u2019s Canvas in Screen Space Overlay mode with TextMeshPro for all text rendering. Five UI screens are managed by the UIManager which switches between them based on the current game state."),
      emptyLine(),
      bodyPara("The Main Menu screen displays the game title \u201CMindArena\u201D with a subtitle, a Start button, and a Settings button. The background uses a custom HLSL shader with layered fractal Brownian motion noise to create a flowing dark blue animated effect."),
      emptyLine(),
      bodyPara("The Settings Panel provides a volume slider that is saved to PlayerPrefs, a resolution dropdown populated from available screen resolutions, a quality level dropdown, a fullscreen toggle, and Apply and Back buttons."),
      emptyLine(),
      bodyPara("The Major Selection screen presents four vertical buttons for Computer Science, Business, Medicine, and Law. Only Computer Science is unlocked with a blue accent and an \u201CAvailable\u201D badge. The other three majors appear dimmed with a \u201CLocked in Demo\u201D overlay, indicating they are planned for future development."),
      emptyLine(),
      bodyPara("The Battle Screen contains a book overlay with the left page displaying the question text and the right page showing four answer buttons labeled A through D. HP bars are positioned at the bottom corners with green text for player health and red text for boss health. A round indicator panel sits at the top center. A feedback text overlay appears in the center of the book after answering."),
      emptyLine(),
      bodyPara("The End Screens come in two variants. The Victory screen uses a gold title and the Game Over screen uses a red title. Both display the final score, a Restart button on the left, and a Main Menu button on the right."),
      emptyLine(),
      bodyPara("All UI elements are built programmatically through Editor scripts to ensure consistent styling and allow easy regeneration when changes are needed."),
      ...screenshotPlaceholder("Figure 5.17 Main menu screen"),
      ...screenshotPlaceholder("Figure 5.18 Settings panel with volume and display options"),
      ...screenshotPlaceholder("Figure 5.19 Major selection screen with locked majors"),
      ...screenshotPlaceholder("Figure 5.20 Battle screen showing book question interface"),
      ...screenshotPlaceholder("Figure 5.21 Victory end screen"),
      ...screenshotPlaceholder("Figure 5.22 Game over end screen"),

      new Paragraph({ children: [new PageBreak()] }),
      sectionHeading("5.9 Cinematic System"),
      bodyPara("When the player selects a major, an introductory cinematic sequence plays to establish the arena setting."),
      emptyLine(),
      bodyPara("The camera starts at an elevated position at coordinates (0, 20, -30) looking down at the arena from above. Over a duration of 3 seconds, the camera smoothly sweeps down to the player\u2019s eye-level position at (0, 1.6, -3) using smoothstep interpolation for natural deceleration."),
      emptyLine(),
      bodyPara("The boss character starts hidden below the platform. After the camera settles into position, the boss rises up from below the platform over 1.5 seconds with the same smooth interpolation."),
      emptyLine(),
      bodyPara("During the cinematic, the player hands are hidden and the cursor is locked to prevent interaction. Once the cinematic completes, the game transitions to the PlayerTurn state and the first trivia question loads automatically."),
      emptyLine(),
      bodyPara("The cinematic only plays on the first entry into a fight. When the player uses the Restart button after winning or losing, the cinematic is skipped and the game goes directly to the first question."),

      sectionHeading("5.10 Technical Challenges"),
      bodyPara("During development, two bugs were discovered through play testing that required investigation and correction."),
      emptyLine(),
      bodyPara("Bug 1 \u2014 Answer Positions Not Randomized: All 502 questions in the JSON database had the correct answer stored at index 0, meaning option A was always the correct choice. This was discovered during gameplay testing when it became obvious that selecting A would always result in a correct answer. The fix involved writing a script to shuffle the answer options for each question while updating the correct answer index accordingly. After the fix, the correct answers were distributed approximately evenly across all four positions: A appeared 132 times, B appeared 137 times, C appeared 125 times, and D appeared 108 times."),
      emptyLine(),
      bodyPara("Bug 2 \u2014 Answer Buttons Overflowing Book Page: The four answer buttons on the right page of the book extended beyond the visible page boundary on the right side. This was caused by incorrect anchor calculations in the UI builder script. The bottom button\u2019s vertical position calculated to a negative value in normalized coordinates, pushing it outside the page area. The fix adjusted the button height from 0.20 to 0.19, reduced the gap between buttons from 0.03 to 0.02, and shifted the starting position upward from 0.88 to 0.93. The right page width was also slightly reduced to prevent horizontal overflow."),
      ...screenshotPlaceholder("Figure 5.23 Bug 1: All correct answers appearing at position A"),
      ...screenshotPlaceholder("Figure 5.24 Bug 2: Answer buttons overflowing the book page boundary"),
    ],
  }],
});

Packer.toBuffer(doc).then(buffer => {
  fs.writeFileSync("Chapter5_Implementation_Draft.docx", buffer);
  console.log("Done! Created Chapter5_Implementation_Draft.docx");
});
