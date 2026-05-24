# 05 - Roadmap and Next Steps

**Purpose:** Remaining work, priorities, and blockers for completing MindArena.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## Remaining Phases

### Phase 4 - Arena + Player View (NEXT)
**Scope:** Arena environment setup, first-person camera, player hands (left=book, right=glove).
**Pre-existing assets:** BookCover.mat, BookPages.mat, GloveMat.mat, GloveGlowMat.mat, SkinColor.mat, NeonRingBlue.mat, NeonRingRed.mat, HologramMat.mat
**Key tasks:**
- Set up arena geometry (futuristic/neon/digital theme per AI_INSTRUCTIONS.md)
- Configure first-person camera position
- Create or position hand models (book left, glove right)
- Apply existing materials
- Ensure CameraController integration

### Phase 5 - Cinematic
**Scope:** Camera movement into arena, boss entrance animation.
**Key tasks:**
- Create intro camera path/animation
- Boss appear sequence (could use Timeline 1.8.9 which is already in packages)
- Transition from SelectMajor to arena with cinematic feel

### Phase 6 - Question System (UI)
**Scope:** Question display in book, answer selection UI.
**Pre-existing:** TriviaController.cs, QuestionBank.cs, QuestionData.cs, BattleUIController.cs
**Key tasks:**
- Build question UI that appears on/near the book (first-person view)
- Style answer buttons with established design language
- Connect to existing TriviaController events
- Verify QuestionBank.asset has sufficient Computer Science questions
- Structure ready for future database connection

### Phase 7 - Camera System (Integration)
**Scope:** Book focus view, attack view transitions integrated with gameplay.
**Pre-existing:** CameraController.cs with Boss/Book/Attack views
**Key tasks:**
- Fine-tune camera angles for actual arena geometry
- Ensure smooth transitions during combat loop
- Test Book view -> answer -> Attack view -> back to Book flow

### Phase 8 - Combat
**Scope:** HP system integration, turn logic with visual feedback.
**Pre-existing:** GameManager combat coroutines, HP events
**Key tasks:**
- RESOLVE DAMAGE DISCREPANCY: AI_INSTRUCTIONS.md says -10/-10, GameManager has 25/20
- Visual HP bars in battle UI
- Turn state indicators
- Boss hard mode visual feedback at 50% HP

### Phase 9 - Effects
**Scope:** Attack visuals, projectile behavior.
**Key tasks:**
- Magic projectile from glove to boss on correct answer
- Boss attack visual effect on wrong answer
- Code-like/digital themed particles per AI_INSTRUCTIONS.md
- Hit effects, damage numbers (optional)

### Phase 10 - End System
**Scope:** Victory screen, Game Over screen, restart.
**Pre-existing:** EndScreenUI.cs (stub), GameManager.RestartGame()
**Key tasks:**
- Build Victory screen with score display, stats
- Build Game Over screen with retry option
- Match established design language
- Possibly add score breakdown (correct/wrong counts from PlayerStats)

---

## Critical Blockers

1. **Damage Values:** Must decide whether to use AI_INSTRUCTIONS.md values (-10/-10) or current GameManager values (25/20). This affects game balance and pacing.
2. **Question Content:** Unknown how many questions exist in QuestionBank.asset. Need minimum ~20-30 CS questions for a playable demo.
3. **Audio:** Completely empty. No sound effects or music. Will need at minimum: menu click, correct answer, wrong answer, boss hit, victory, game over sounds.
4. **3D Arena:** Need to verify what 3D geometry exists in the scene. Materials exist but models may be placeholder.

---

## Recommended Execution Order

1. Phase 4 first (arena is the foundation for everything else)
2. Phase 6 next (questions are the core gameplay)
3. Phase 8 (combat connects questions to HP)
4. Phase 7 (camera polish for the combat loop)
5. Phase 5 (cinematic is polish, not core)
6. Phase 9 (effects are polish)
7. Phase 10 (end screens complete the loop)

---

## Design Language Continuity

All future UI must use the established color palette and patterns:
- Animated FBM shader background on full-screen panels
- Dark semi-transparent card surfaces
- Blue accent colors for interactive elements
- TMP text with the defined color hierarchy
- Button styles matching main menu (primary with glow outline, secondary flat)
- Editor rebuild scripts for reproducibility
