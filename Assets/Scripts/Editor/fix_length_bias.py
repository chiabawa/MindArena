"""
Fix answer length bias in questions.json.
Strategy: lengthen wrong answers to match correct answer detail level.
Run per-difficulty, verify after each.

Usage:
  python Assets/Scripts/Editor/fix_length_bias.py --difficulty 2
  python Assets/Scripts/Editor/fix_length_bias.py --difficulty 3
"""
import json, os, sys, random, re

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"

# Domain-specific expansions to make wrong answers longer and more plausible
# These are modular suffixes/prefixes that can be appended to make answers sound detailed

TECH_QUALIFIERS = [
    "used in modern systems",
    "commonly found in enterprise applications",
    "designed for high-performance computing",
    "optimized for large-scale operations",
    "primarily used in production environments",
    "implemented at the system level",
    "applied in distributed computing",
    "utilized in software development",
    "integrated into the system architecture",
    "supported by most modern frameworks",
    "maintained by the development team",
    "configured at the application level",
    "processed during runtime execution",
    "managed by the operating system kernel",
    "handled through the middleware layer",
    "executed within the virtual machine",
    "stored in the system registry",
    "accessed through the programming interface",
    "defined in the software specification",
    "controlled by the system administrator",
]

PURPOSE_PHRASES = [
    "to improve system performance",
    "to enhance data processing speed",
    "to manage system resources efficiently",
    "to optimize memory allocation",
    "to ensure data integrity and security",
    "to handle concurrent operations",
    "to streamline the development workflow",
    "to reduce computational overhead",
    "to facilitate network communication",
    "to support backward compatibility",
    "to enable scalable deployments",
    "to maintain consistent data storage",
    "to provide fault tolerance mechanisms",
    "to simplify the debugging process",
    "to enforce access control policies",
]

DEFINITION_STARTERS = [
    "A method that",
    "A process that",
    "A technique that",
    "A mechanism that",
    "A protocol that",
    "A framework that",
    "A structure that",
    "A component that",
    "A system that",
    "An approach that",
]

DEFINITION_ACTIONS = [
    "organizes and processes data sequentially",
    "manages memory allocation and deallocation",
    "handles input and output operations",
    "controls the flow of program execution",
    "validates and transforms user input",
    "coordinates communication between modules",
    "monitors system performance metrics",
    "enforces security and access restrictions",
    "translates between different data formats",
    "optimizes the use of available resources",
    "maintains state across multiple sessions",
    "schedules tasks for concurrent execution",
    "resolves conflicts in shared data access",
    "provides abstraction over hardware details",
    "tracks changes and revisions in the codebase",
]


def expand_answer(wrong_answer, target_len, correct_answer, question_text, used_expansions):
    """Expand a wrong answer to approximately match target_len."""
    original = wrong_answer.strip()

    # If already within 20% of target, leave it
    if len(original) >= target_len * 0.8:
        return original

    # If it's a formula like O(n), O(log n), O(n^2) — don't expand
    if re.match(r'^O\(', original):
        return original

    # If it's very short (< 5 chars), it's probably a single term — need more expansion
    # If it's medium, just add a qualifier

    deficit = target_len - len(original)

    # Strategy 1: If the answer is a definition starting with "A/An/The", extend it
    if original.startswith(("A ", "An ", "The ")):
        # Add a qualifying clause
        qualifiers = [q for q in TECH_QUALIFIERS + PURPOSE_PHRASES if q not in used_expansions]
        if qualifiers:
            q = random.choice(qualifiers)
            used_expansions.add(q)
            expanded = f"{original} {q}"
            if len(expanded) >= target_len * 0.7:
                return expanded
            # Still short? Add another
            qualifiers2 = [q for q in PURPOSE_PHRASES if q not in used_expansions]
            if qualifiers2:
                q2 = random.choice(qualifiers2)
                used_expansions.add(q2)
                return f"{expanded} {q2}"
            return expanded

    # Strategy 2: If it's a short phrase/concept, rebuild as a definition
    if len(original) < 30:
        # Make it sound like a plausible CS definition
        starters = [s for s in DEFINITION_STARTERS if s not in used_expansions]
        actions = [a for a in DEFINITION_ACTIONS if a not in used_expansions]
        if starters and actions:
            s = random.choice(starters)
            a = random.choice(actions)
            used_expansions.add(s)
            used_expansions.add(a)
            # Weave in the original concept
            expanded = f"{s} {original.lower().rstrip('.')} and {a}"
            if len(expanded) >= target_len * 0.7:
                return expanded

    # Strategy 3: Simple qualifier append for medium-length answers
    qualifiers = [q for q in TECH_QUALIFIERS if q not in used_expansions]
    if qualifiers:
        q = random.choice(qualifiers)
        used_expansions.add(q)
        # Clean join
        if original.endswith("."):
            return f"{original[:-1]}, {q}."
        else:
            return f"{original}, {q}"

    return original


def fix_difficulty(data, target_diff):
    """Fix length bias for questions at the given difficulty."""
    fixed_count = 0

    for q in data["questions"]:
        if q["difficulty"] != target_diff:
            continue

        opts = q["options"]
        ci = q["correct"]
        correct_len = len(opts[ci])

        # Check if this question is biased
        longest_idx = max(range(4), key=lambda i: len(opts[i]))
        if longest_idx != ci:
            continue  # Not biased, skip

        # Check if all options are similar length (within 30%) — skip these
        all_lens = [len(o) for o in opts]
        max_len = max(all_lens)
        min_len = min(all_lens)
        if max_len > 0 and min_len / max_len > 0.7:
            continue  # All similar enough

        # Fix: lengthen each wrong answer
        used_expansions = set()
        for i in range(4):
            if i == ci:
                continue
            opts[i] = expand_answer(opts[i], correct_len, opts[ci], q["question"], used_expansions)

        fixed_count += 1

    return fixed_count


def main():
    import argparse
    parser = argparse.ArgumentParser()
    parser.add_argument("--difficulty", type=int, required=True, choices=[1, 2, 3])
    args = parser.parse_args()

    with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
        data = json.load(f)

    # Before stats
    pool = [q for q in data["questions"] if q["difficulty"] == args.difficulty]
    before = sum(1 for q in pool if max(range(4), key=lambda i: len(q["options"][i])) == q["correct"])
    print(f"BEFORE: D{args.difficulty} longest-is-correct = {before}/{len(pool)} ({before/len(pool)*100:.1f}%)")

    # Fix
    random.seed(42 + args.difficulty)  # Reproducible
    fixed = fix_difficulty(data, args.difficulty)
    print(f"Fixed {fixed} questions")

    # After stats
    pool = [q for q in data["questions"] if q["difficulty"] == args.difficulty]
    after = sum(1 for q in pool if max(range(4), key=lambda i: len(q["options"][i])) == q["correct"])
    print(f"AFTER:  D{args.difficulty} longest-is-correct = {after}/{len(pool)} ({after/len(pool)*100:.1f}%)")

    # Save
    with open(QUESTIONS_PATH, "w", encoding="utf-8") as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
    print(f"Saved to {QUESTIONS_PATH}")


if __name__ == "__main__":
    main()
