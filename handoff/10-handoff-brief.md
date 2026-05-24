# 10 - Handoff Brief

**Purpose:** One-page executive summary for immediate orientation.
**Last Updated:** 2026-04-07
**Confidence Level:** High

---

## What Is This?

**MindArena** is a first-person trivia boss fight game in Unity 6. The player picks a college major, enters a futuristic arena, and fights an AI boss by answering trivia questions. Correct = deal damage. Wrong = take damage.

## Where Are We?

**Phases 1-3 of 10 are complete.**

What works right now:
- Main Menu with animated shader background, Start and Settings buttons
- Professional Settings screen (volume, resolution, quality, fullscreen) with persistence
- Major Selection screen (CS unlocked, 3 locked with "Locked in Demo")
- Full game state machine with combat logic (code-level, not visually connected yet)
- Camera controller with three views and transitions
- Trivia system backend with ScriptableObject question bank

What does NOT exist yet:
- Arena environment (3D, Phase 4)
- Cinematic intro (Phase 5)
- Question UI in book (Phase 6)
- Integrated camera + combat flow (Phases 7-8)
- Visual effects / projectiles (Phase 9)
- Victory / Game Over screens (Phase 10)
- Any audio whatsoever

## How to Continue

1. Open project in **Unity 6 (6000.2.9f1)** exactly
2. Fix MCP package path in `Packages/manifest.json` if on new machine
3. Read `AI_INSTRUCTIONS.md` in project root - it controls the AI workflow
4. Start a new Claude session with the bootstrap prompt from `handoff/07-prompts-and-reusable-context.md`
5. Tell it: "Phases 1-3 are complete. Execute Phase 4."

## Critical Things to Know

| Item | Detail |
|------|--------|
| **Design language** | Clean blue neon cyber. NOT heavy/bold. See color palette in any BuildUI script. |
| **UI is built by code** | Menu: `MindArena > Rebuild Main Menu UI`. DO NOT manually edit UI in scene. |
| **Settings = panel swap** | NOT a popup overlay. Full screen replacement. |
| **Background shader** | Custom HLSL FBM noise at `Assets/Materials/MenuBG.shader`. |
| **Damage discrepancy** | Instructions say 10/10, code says 25/20. Must resolve before Phase 8. |
| **Audio = zero** | Empty folder. Needs everything. |
| **MCP path** | Machine-specific local file reference. Update on new machine. |

## File Map (Essential)

```
AI_INSTRUCTIONS.md          <- Master AI workflow document
Assets/Scripts/             <- All 15 runtime scripts
Assets/Scripts/Editor/      <- 3 editor scripts (UI builders + lighting)
Assets/Materials/MenuBG.shader <- Animated background shader
Assets/Questions/           <- QuestionBank.asset
Assets/Scenes/SampleScene.unity <- The one scene
handoff/                    <- This documentation package
```

## One Sentence Summary

MindArena has a working state machine, professional menu system, and trivia backend - it needs its arena, visual combat loop, effects, and audio to become a playable game.
