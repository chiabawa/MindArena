"""
Fix answer length bias v2 — Smarter approach.

Strategy:
1. Skip questions where all 4 options are short (< 15 chars avg) — bias is cosmetic
2. For questions where correct is a long explanation and wrongs are short:
   - Rewrite wrong answers as plausible-length alternatives that sound like real CS answers
3. Match wrong answer length to within 80-120% of correct answer
4. Preserve the meaning/incorrectness of wrong answers while adding detail

Usage:
  python Assets/Scripts/Editor/fix_length_bias_v2.py --difficulty 2
  python Assets/Scripts/Editor/fix_length_bias_v2.py --difficulty 3
  python Assets/Scripts/Editor/fix_length_bias_v2.py --all
"""
import json, os, sys, random, re, argparse

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"

# Topic-aware expansion templates
# Key insight: expand wrong answers by adding CONTEXT relevant to their topic,
# not random CS jargon. The expansion should sound like the wrong answer is
# trying to be a real answer.

def is_formula(s):
    """Check if answer is a formula like O(n), O(log n), etc."""
    return bool(re.match(r'^O\(', s.strip()))

def is_short_term(s):
    """Check if answer is a single word/acronym/short proper noun."""
    s = s.strip()
    return len(s) < 12 and ' ' not in s

def expand_wrong_contextually(wrong, correct, question, target_len):
    """Expand a wrong answer to match target length using contextual additions."""
    wrong = wrong.strip()

    # Don't expand formulas
    if is_formula(wrong):
        return wrong

    # Don't expand single words/acronyms — they'd become nonsensical
    if is_short_term(wrong):
        return wrong

    # Already long enough
    if len(wrong) >= target_len * 0.9:
        return wrong

    # Analyze the correct answer's structure to mirror it
    correct_words = len(correct.split())
    wrong_words = len(wrong.split())
    words_needed = max(0, correct_words - wrong_words)

    if words_needed == 0:
        return wrong

    # Build contextual expansion based on what the wrong answer says
    q_lower = question.lower()
    w_lower = wrong.lower()

    # Category-based expansion
    expansion = get_contextual_suffix(wrong, question, target_len - len(wrong))

    if expansion:
        result = f"{wrong.rstrip('.')} {expansion}"
        # Trim if too long
        if len(result) > target_len * 1.3:
            result = result[:int(target_len * 1.2)].rsplit(' ', 1)[0]
        return result

    return wrong


def get_contextual_suffix(wrong, question, chars_needed):
    """Generate a contextual suffix based on the answer and question content."""
    w = wrong.lower().strip()
    q = question.lower().strip()

    if chars_needed < 5:
        return None

    # Database-related
    if any(kw in q for kw in ['database', 'sql', 'key', 'table', 'query', 'record']):
        suffixes = [
            "within the database schema",
            "for organizing table records",
            "across the relational database",
            "during query execution",
            "to maintain database consistency",
            "in the database management system",
            "for structured data retrieval",
            "to link related table entries",
        ]
        return random.choice(suffixes)

    # Networking/protocol-related
    if any(kw in q for kw in ['protocol', 'network', 'http', 'tcp', 'ip', 'web', 'internet', 'server']):
        suffixes = [
            "over the network connection",
            "between client and server",
            "through the transport layer",
            "for secure data transmission",
            "during network communication",
            "across the application layer",
            "using standard port numbers",
            "within the protocol stack",
        ]
        return random.choice(suffixes)

    # Algorithm/complexity-related
    if any(kw in q for kw in ['algorithm', 'sort', 'search', 'complexity', 'time', 'space']):
        suffixes = [
            "depending on the input size",
            "for the given data structure",
            "in the average case scenario",
            "with the standard implementation",
            "when processing sorted input",
            "across all possible inputs",
            "using the iterative approach",
            "relative to the input elements",
        ]
        return random.choice(suffixes)

    # Programming concept-related
    if any(kw in q for kw in ['function', 'variable', 'class', 'object', 'method', 'programming', 'code', 'language']):
        suffixes = [
            "within the program execution flow",
            "during the compilation process",
            "in the source code structure",
            "when the program is executed",
            "throughout the code lifecycle",
            "as part of the language syntax",
            "for the given programming context",
            "in object-oriented design patterns",
        ]
        return random.choice(suffixes)

    # Data structure-related
    if any(kw in q for kw in ['data structure', 'array', 'list', 'tree', 'graph', 'stack', 'queue', 'hash']):
        suffixes = [
            "for efficient data organization",
            "when handling large datasets",
            "in the underlying data model",
            "during insertion and deletion",
            "to access stored elements",
            "within the allocated memory space",
            "for sequential data processing",
            "using the standard implementation",
        ]
        return random.choice(suffixes)

    # OS/system-related
    if any(kw in q for kw in ['operating system', 'process', 'thread', 'memory', 'kernel', 'cpu', 'scheduler']):
        suffixes = [
            "managed by the operating system",
            "during process scheduling",
            "within the system memory space",
            "at the hardware abstraction level",
            "through the kernel interface",
            "for system resource management",
            "during program execution time",
            "by the process control block",
        ]
        return random.choice(suffixes)

    # Security-related
    if any(kw in q for kw in ['security', 'encrypt', 'password', 'auth', 'access', 'attack', 'hash', 'cipher']):
        suffixes = [
            "as a security countermeasure",
            "to protect sensitive data",
            "during the authentication process",
            "within the security framework",
            "against unauthorized access attempts",
            "using cryptographic principles",
            "for data protection compliance",
            "through the security protocol",
        ]
        return random.choice(suffixes)

    # Broader fallback for remaining questions — still topic-adjacent, not fully generic
    if any(kw in q.lower() for kw in ['stand for', 'acronym', 'abbreviat']):
        # Acronym questions — expand the fake acronym to match correct length
        return None  # Don't suffix acronyms, handle separately

    if any(kw in q.lower() for kw in ['what is', 'what are', 'define', 'purpose of', 'meaning of']):
        suffixes = [
            "for handling specific operations",
            "when working with related components",
            "within a computing environment",
            "for processing related requests",
            "during standard system operations",
        ]
        return random.choice(suffixes)

    return None


def fix_difficulty(data, target_diff):
    """Fix length bias for questions at the given difficulty."""
    fixed = 0
    skipped_short = 0
    skipped_formula = 0

    random.seed(42 + target_diff)

    for q in data["questions"]:
        if q["difficulty"] != target_diff:
            continue

        opts = q["options"]
        ci = q["correct"]
        correct_len = len(opts[ci])

        # Check if biased
        longest_idx = max(range(4), key=lambda i: len(opts[i]))
        if longest_idx != ci:
            continue

        # Skip if all options are short terms (avg < 15 chars)
        avg_len = sum(len(o) for o in opts) / 4
        if avg_len < 15:
            skipped_short += 1
            continue

        # Skip if correct is a formula
        if is_formula(opts[ci]):
            skipped_formula += 1
            continue

        # Skip if difference is trivial (< 5 chars)
        wrong_lens = [len(opts[i]) for i in range(4) if i != ci]
        max_wrong = max(wrong_lens)
        if correct_len - max_wrong < 5:
            skipped_short += 1
            continue

        # Fix each wrong answer
        used_suffixes = set()
        target = correct_len
        changed = False

        for i in range(4):
            if i == ci:
                continue
            old = opts[i]
            new = expand_wrong_contextually(opts[i], opts[ci], q["question"], target)
            if new != old:
                opts[i] = new
                changed = True

        if changed:
            fixed += 1

    print(f"  Fixed: {fixed}, Skipped (short/trivial): {skipped_short}, Skipped (formula): {skipped_formula}")
    return fixed


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--difficulty", type=int, choices=[1, 2, 3])
    parser.add_argument("--all", action="store_true")
    args = parser.parse_args()

    with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
        data = json.load(f)

    diffs = [args.difficulty] if args.difficulty else ([1, 2, 3] if args.all else [])
    if not diffs:
        print("Specify --difficulty N or --all")
        return

    for d in diffs:
        pool = [q for q in data["questions"] if q["difficulty"] == d]
        before = sum(1 for q in pool if max(range(4), key=lambda i: len(q["options"][i])) == q["correct"])
        print(f"D{d} BEFORE: longest-is-correct = {before}/{len(pool)} ({before/len(pool)*100:.1f}%)")

        fix_difficulty(data, d)

        after = sum(1 for q in pool if max(range(4), key=lambda i: len(q["options"][i])) == q["correct"])
        print(f"D{d} AFTER:  longest-is-correct = {after}/{len(pool)} ({after/len(pool)*100:.1f}%)")
        print()

    with open(QUESTIONS_PATH, "w", encoding="utf-8") as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
    print(f"Saved to {QUESTIONS_PATH}")


if __name__ == "__main__":
    main()
