"""
AuditQuestionBank — One-time audit of questions.json for answer length bias.
Produces Assets/Screenshots/Thesis/question_bias_report.txt

Usage: python Assets/Scripts/Editor/audit_questions.py
"""
import json, os, sys

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"
REPORT_PATH = "Assets/Screenshots/Thesis/question_bias_report.txt"

def audit():
    with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
        data = json.load(f)

    os.makedirs(os.path.dirname(REPORT_PATH), exist_ok=True)

    lines = []
    lines.append("QUESTION BIAS AUDIT REPORT")
    lines.append("=" * 80)
    lines.append("")

    for diff in [1, 2, 3]:
        pool = [q for i, q in enumerate(data["questions"]) if q["difficulty"] == diff]
        longest_correct = 0
        flagged_14x = 0
        total = len(pool)

        lines.append(f"DIFFICULTY {diff} ({total} questions)")
        lines.append("-" * 80)
        lines.append(f"{'ID':>4} | {'Diff':>4} | {'CorrectLen':>10} | {'AvgWrongLen':>11} | {'Ratio':>5} | {'LongestIsCorrect':>16} | Question")
        lines.append("-" * 80)

        for idx, q in enumerate(pool):
            # Find global index
            global_idx = data["questions"].index(q)
            opts = q["options"]
            ci = q["correct"]
            correct_len = len(opts[ci])
            wrong_lens = [len(opts[i]) for i in range(4) if i != ci]
            avg_wrong = sum(wrong_lens) / len(wrong_lens) if wrong_lens else 1
            ratio = correct_len / avg_wrong if avg_wrong > 0 else 999

            longest_idx = max(range(4), key=lambda i: len(opts[i]))
            is_longest = longest_idx == ci

            if is_longest:
                longest_correct += 1
            if ratio > 1.4:
                flagged_14x += 1

            flag = "YES" if is_longest else "no"
            lines.append(f"{global_idx:>4} | {diff:>4} | {correct_len:>10} | {avg_wrong:>11.1f} | {ratio:>5.2f} | {flag:>16} | {q['question'][:50]}")

        pct = longest_correct / total * 100 if total else 0
        lines.append("")
        lines.append(f"SUMMARY D{diff}: Longest is correct = {longest_correct}/{total} ({pct:.1f}%) | >1.4x ratio = {flagged_14x}/{total}")
        lines.append("")
        lines.append("")

    with open(REPORT_PATH, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))

    print(f"Report saved to {REPORT_PATH}")

    # Print summary to console
    for diff in [1, 2, 3]:
        pool = [q for q in data["questions"] if q["difficulty"] == diff]
        longest_correct = sum(1 for q in pool if max(range(4), key=lambda i: len(q["options"][i])) == q["correct"])
        pct = longest_correct / len(pool) * 100
        print(f"  D{diff}: Longest is correct = {longest_correct}/{len(pool)} ({pct:.1f}%)")

if __name__ == "__main__":
    audit()
