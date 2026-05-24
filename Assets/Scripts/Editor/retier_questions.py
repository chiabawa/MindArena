"""
Re-tier questions.json by content difficulty.

D1 = General computer literacy (school graduate / non-CS major can answer)
D2 = Intro CS / first-year university (one programming course level)
D3 = Real CS knowledge (algorithms, data structures, OS, networking, advanced programming)

Target distribution: ~40% D1, ~35% D2, ~25% D3

Usage:
  python Assets/Scripts/Editor/retier_questions.py --audit     # Produce audit report only
  python Assets/Scripts/Editor/retier_questions.py --apply     # Apply re-tiering
  python Assets/Scripts/Editor/retier_questions.py --report    # Print final stats
"""
import json, re, sys, io, argparse

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"
AUDIT_PATH = "Assets/Screenshots/Thesis/difficulty_audit_report.txt"

# ===== CLASSIFICATION RULES =====
# Each question is classified by matching its text + correct answer against keyword sets.
# Rules are checked in order: D3 first (most specific), then D2, then D1 (default).

# D3 keywords: advanced CS concepts that require real coursework
D3_QUESTION_KEYWORDS = [
    # Algorithms & complexity
    r"\bbig[\-\s]?o\b", r"\btime complexity\b", r"\bspace complexity\b",
    r"\bO\(n", r"\bO\(log", r"\bO\(1\)", r"\bO\(n\^2\)",
    r"\bsorting algorithm\b", r"\bquick\s?sort\b", r"\bmerge\s?sort\b",
    r"\bheap\s?sort\b", r"\bbubble\s?sort\b", r"\binsertion\s?sort\b",
    r"\bselection\s?sort\b", r"\bbinary search\b", r"\bdynamic programming\b",
    r"\bgreedy algorithm\b", r"\bdivide and conquer\b", r"\bbacktracking\b",
    r"\bbfs\b", r"\bdfs\b", r"\bdijkstra\b", r"\bkruskal\b", r"\bprim\b",
    r"\bbellman[\-\s]ford\b", r"\bfloyd[\-\s]warshall\b",
    r"\brecursion\b", r"\brecursive\b", r"\bmemoization\b",
    # Data structures (specific)
    r"\blinked list\b", r"\bdoubly linked\b", r"\bcircular linked\b",
    r"\bbinary tree\b", r"\bbst\b", r"\bavl tree\b", r"\bred[\-\s]black tree\b",
    r"\bb[\-\s]tree\b", r"\btrie\b", r"\bsegment tree\b", r"\bfenwick\b",
    r"\bhash\s?table\b", r"\bhash\s?map\b", r"\bhash\s?set\b", r"\bhash\s?function\b",
    r"\bheap\b(?!.*sort)", r"\bpriority queue\b", r"\bgraph\s+algorithm\b",
    r"\badjacency\b", r"\bstack\b(?!.*overflow)", r"\bqueue\b(?!.*message)",
    r"\bdeque\b",
    # OS concepts
    r"\bdeadlock\b", r"\bsemaphore\b", r"\bmutex\b", r"\bthread\b(?!.*pool)",
    r"\bprocess schedul\b", r"\bthread schedul\b", r"\bpaging\b", r"\bpage fault\b",
    r"\bvirtual memory\b", r"\bmemory leak\b", r"\bgarbage collect\b",
    r"\bcontext switch\b", r"\brace condition\b", r"\bconcurren\b",
    r"\bkernel\b(?!.*popcorn)", r"\bsystem call\b",
    # Networking (advanced)
    r"\bosi\s+model\b", r"\bosi\s+layer\b", r"\btcp\s+vs\b", r"\budp\b",
    r"\btcp/ip\b", r"\bthree[\-\s]way handshake\b", r"\bdns\s+resolv\b",
    r"\barp\b(?!.*harp)", r"\bnat\b(?!.*natural)", r"\bsubnet\b",
    r"\brouting\b(?!.*daily)", r"\blatency\b", r"\bthroughput\b",
    r"\bload balanc\b", r"\bfirewall rule\b", r"\bproxy server\b",
    # Advanced programming
    r"\bpointer\b", r"\breference\b(?!.*job)", r"\bmemory manag\b",
    r"\bstack\s+vs\s+heap\b", r"\bstack\s+and\s+heap\b",
    r"\bclosure\b", r"\bhigher[\-\s]order function\b",
    r"\bdesign pattern\b", r"\bsingleton\b", r"\bfactory pattern\b",
    r"\bobserver pattern\b", r"\bstrategy pattern\b", r"\bcommand pattern\b",
    r"\bchain of responsibility\b",
    r"\bsolid\s+principle\b", r"\bsingle responsibility\b", r"\bopen[\-\s]closed\b",
    r"\bliskov\b", r"\binterface segregat\b", r"\bdependency invers\b",
    r"\bpolymorphism\b", r"\babstract\s+class\b", r"\binterface\s+vs\b",
    r"\bvirtual\s+method\b", r"\boverrid\b(?!.*manually)",
    r"\bgeneric\b(?!.*term)", r"\btemplate\b(?!.*thesis)",
    r"\blambda\b", r"\basync\b(?!.*ous)", r"\bawait\b",
    r"\bcompiler\b", r"\blexical analy\b", r"\bparser\b", r"\bsyntax tree\b",
    r"\bturing\b", r"\bhalting problem\b", r"\bnp[\-\s]hard\b", r"\bnp[\-\s]complete\b",
    r"\btechnical debt\b", r"\brefactor\b", r"\bcode smell\b",
    r"\bci/cd\b", r"\bcontinuous integrat\b", r"\bcontinuous deploy\b",
    r"\bcontaineriz\b", r"\bdocker\b", r"\bkubernetes\b",
    r"\bmicroservice\b", r"\bmonolith\b", r"\brest\s+api\b(?!.*aurant)",
    r"\bgraphql\b", r"\bwebsocket\b",
    r"\bbackpressure\b", r"\bconnection pool\b", r"\bbranch predict\b",
    r"\bcache\s+eviction\b", r"\bcache\s+miss\b", r"\bcache\s+hit\b",
    r"\bsharding\b", r"\breplication\b(?!.*dna)",
    r"\bepoch\b", r"\bunix\s+time\b",
    r"\bevent[\-\s]driven\b", r"\breactive\b",
    r"\btype\s+casting\b", r"\btype\s+coercion\b",
    r"\bweak\s+vs\b", r"\bstrong\s+typ\b",
    r"\bimmutable\b", r"\bpure\s+function\b",
    r"\bunit\s+test\b", r"\bintegration\s+test\b", r"\btdd\b",
    r"\bagile\b", r"\bscrum\b", r"\bsprint\b(?!.*run)",
    r"\bpull\s+request\b", r"\bbranch\b(?!.*tree)",
    r"\bhorizontal\s+scal\b", r"\bvertical\s+scal\b",
    r"\bnormalization\b(?!.*audio)", r"\bdenormalization\b",
    r"\btrigger\b(?!.*gun)", r"\bstored\s+procedure\b", r"\bview\b(?!.*screen)",
    r"\bjoin\b(?!.*club)", r"\binner\s+join\b", r"\bouter\s+join\b",
    r"\bleft\s+join\b", r"\bright\s+join\b",
    r"\bgroup\s+by\b", r"\bhaving\b(?!.*fun)", r"\bwhere\s+clause\b",
    r"\bindex\b(?!.*finger)(?!.*page)",
    r"\bacid\b(?!.*rain)", r"\btransaction\b(?!.*bank)",
    r"\bnosql\b", r"\bmongodb\b", r"\bredis\b",
    r"\brate\s+limit\b", r"\bthrottle\b",
    r"\b\.env\b", r"\benvironment\s+variable\b",
    r"\bpair\s+program\b",
    r"\bmethod\s+overload\b", r"\bmethod\s+overrid\b",
    r"\bstatic\s+method\b", r"\bstatic\s+variable\b",
    r"\bconstructor\b(?!.*building)", r"\bdestructor\b",
    r"\bencapsulat\b", r"\binheritance\b(?!.*family)", r"\babstract\b",
    r"\bget\s+vs\s+post\b", r"\bget\s+and\s+post\b",
    r"\bflexbox\b", r"\bcss\s+grid\b(?!.*iron)",
    r"\bajax\b",
    r"\bpromise\b(?!.*keep)", r"\bcallback\b",
    r"\bversion\s+control\b", r"\bgit\b(?!.*guitar)",
    r"\bide\b(?!.*idea)",
]

# D2 keywords: intro CS / first-year level
D2_QUESTION_KEYWORDS = [
    # Basic programming concepts
    r"\bvariable\b", r"\bloop\b(?!.*hole)", r"\bfunction\b(?!.*event)",
    r"\barray\b", r"\bstring\b(?!.*guitar)", r"\bboolean\b",
    r"\bif[\-\s]else\b", r"\bconditional\b", r"\bswitch\s+statement\b",
    r"\bfor\s+loop\b", r"\bwhile\s+loop\b",
    r"\bdata\s+type\b", r"\binteger\b", r"\bfloat\b(?!.*swim)",
    r"\bclass\b(?!.*school)", r"\bobject\b(?!.*physical)",
    r"\boop\b", r"\bobject[\-\s]oriented\b",
    r"\bmethod\b(?!.*overload)(?!.*overrid)(?!.*static)",
    r"\bsyntax\b", r"\bcompile\b(?!.*compiler)", r"\binterpret\b",
    r"\bdebug\b", r"\berror\b(?!.*404)", r"\bbug\b(?!.*insect)",
    r"\balgorithm\b(?!.*sort)(?!.*search)(?!.*complex)(?!.*greedy)(?!.*dynamic)",
    # Web basics
    r"\bhtml\b", r"\bcss\b(?!.*grid)(?!.*flex)", r"\bjavascript\b",
    r"\bpython\b(?!.*snake)", r"\bjava\b(?!.*coffee)(?!.*script)",
    r"\bc\+\+\b", r"\bc#\b", r"\bruby\b(?!.*gem)", r"\bswift\b(?!.*taylor)",
    r"\bphp\b", r"\bsql\b(?!.*join)(?!.*where)(?!.*group)(?!.*having)",
    r"\bweb\s+develop\b", r"\bfront[\-\s]end\b", r"\bback[\-\s]end\b",
    r"\bfull[\-\s]stack\b",
    # Basic database
    r"\bdatabase\b(?!.*normali)(?!.*trigger)(?!.*index)(?!.*join)(?!.*nosql)",
    r"\bprimary\s+key\b", r"\bforeign\s+key\b",
    r"\bsql\s+query\b", r"\bselect\b(?!.*css)",
    # Basic networking
    r"\bip\s+address\b", r"\bhttp\b(?!.*s\b)(?!.*get)(?!.*post)",
    r"\bhttps\b", r"\bprotocol\b(?!.*osi)(?!.*tcp)(?!.*udp)",
    r"\bserver\b(?!.*proxy)", r"\bclient\b(?!.*server)",
    r"\bapi\b(?!.*rest)",
    # Basic OS
    r"\boperating\s+system\b", r"\blinux\b", r"\bwindows\b(?!.*building)",
    r"\bprocess\b(?!.*schedul)(?!.*thread)", r"\bopen\s+source\b",
    r"\bcommand\s+line\b", r"\bterminal\b(?!.*airport)",
    # Development tools
    r"\bframework\b(?!.*design)", r"\blibrary\b(?!.*book)",
    r"\beditor\b(?!.*text)", r"\brepository\b",
    # Basic security
    r"\bencrypt\b(?!.*aes)(?!.*rsa)", r"\bfirewall\b(?!.*rule)",
    r"\bmalware\b", r"\bvirus\b(?!.*bio)", r"\bransomware\b",
    r"\bauthenticat\b(?!.*two[\-\s]factor)",
    r"\bpassword\b(?!.*policy)", r"\bhash\b(?!.*table)(?!.*map)(?!.*set)(?!.*function)",
]

# D1 keywords: general computer literacy
D1_QUESTION_KEYWORDS = [
    r"\bwhat\s+does\s+\w+\s+stand\b",  # "What does X stand for?"
    r"\bwhat\s+is\s+(a\s+)?(computer|laptop|tablet|phone|keyboard|mouse|monitor|printer|scanner)\b",
    r"\bwhat\s+is\s+(a\s+)?(browser|email|website|app|software|hardware)\b",
    r"\bwhat\s+is\s+(a\s+)?(file|folder|desktop|icon|taskbar|menu)\b",
    r"\bwhat\s+is\s+(the\s+)?(internet|wifi|bluetooth|cloud|streaming)\b",
    r"\bwhich\s+company\b", r"\bwho\s+created\b", r"\bwho\s+founded\b",
    r"\bwho\s+invented\b",
    r"\bctrl\+", r"\balt\+", r"\bshortcut\b",
    r"\bcopy\s+and\s+paste\b", r"\bctrl\s*c\b", r"\bctrl\s*v\b",
    r"\bsave\b(?!.*database)", r"\bprint\b(?!.*function)(?!.*statement)",
    r"\bdownload\b(?!.*npm)", r"\bupload\b(?!.*server)",
    r"\bsearch\s+engine\b", r"\bgoogle\b(?!.*cloud)", r"\bbrowser\b",
    r"\bsocial\s+media\b", r"\bfacebook\b", r"\binstagram\b", r"\btiktok\b",
    r"\bselfie\b", r"\bemoji\b",
    r"\bmegabyte\b", r"\bgigabyte\b", r"\bterabyte\b",
    r"\bpixel\b", r"\bresolution\b(?!.*conflict)",
    r"\bram\b(?!.*random access)(?!.*memory manag)",
    r"\bcpu\b(?!.*schedul)(?!.*pipeline)",
    r"\busb\b", r"\bhdmi\b", r"\bssd\b", r"\bhdd\b",
    r"\bwifi\b", r"\bbluetooth\b", r"\bgps\b",
    r"\bantivirus\b", r"\bspam\b(?!.*algorithm)",
    r"\bpassword\b", r"\bbackup\b(?!.*database)",
    r"\bphishing\b", r"\bscam\b",
    r"\bzip\s+file\b", r"\bpdf\b(?!.*library)",
    r"\bgif\b(?!.*animation)", r"\bjpeg\b", r"\bpng\b",
    r"\bcloud\s+comput\b", r"\bstreaming\b",
    r"\be[\-\s]?commerce\b", r"\bonline\s+shop\b",
    r"\btwo[\-\s]factor\b", r"\b2fa\b",
    r"\blag\b(?!.*algorithm)", r"\bfreeze\b(?!.*data)",
    r"\boffline\b", r"\bonline\b(?!.*algorithm)",
    r"\bmultitask\b",
    r"\bstart\s+menu\b", r"\btaskbar\b",
    r"\btouchpad\b", r"\btouchscreen\b",
    r"\bcaptcha\b",
    r"\bnamed\s+after\b",  # trivia about naming
]


def classify_question(q):
    """Classify a question into D1, D2, or D3 based on content."""
    text = q["question"].lower()
    correct = q["options"][q["correct"]].lower()
    combined = text + " " + correct

    # ---- OVERRIDES: Move common concepts to correct tier ----
    # Basic OOP (first-year course) → D2, not D3
    if re.search(r"\bencapsulat\b|\binheritance\b(?!.*multiple)|\bpolymorphism\b|\bconstructor\b(?!.*copy)|\bmethod\s+overload\b|\bmethod\s+overrid\b|\bstatic\s+method\b|\btype\s+cast\b", combined):
        if not re.search(r"\bvirtual\b|\babstract\b|\bmultiple inherit\b|\bcovariant\b", combined):
            return 2, "intro CS (basic OOP)"

    # Basic JS concepts → D2 (first programming course level)
    if re.search(r"\blet\s+vs\s+var\b|\blet\s+and\s+var\b|\b==\s+vs\s+===\b|\b==\s+and\s+===\b", combined):
        return 2, "intro CS (basic JS)"

    # Event-driven / basic paradigms → D2
    if re.search(r"\bevent[\-\s]driven\b|\bfunctional\s+program\b(?!.*monad)|\bimperative\b|\bdeclarative\b", combined):
        return 2, "intro CS (programming paradigms)"

    # Basic dev practices → D2
    if re.search(r"\b\.env\b|\benvironment\s+variable\b|\brate\s+limit\b|\bscaling\b|\bhorizontal\s+scal\b|\bvertical\s+scal\b", combined):
        return 2, "intro CS (dev practices)"

    # Tech literacy (above general knowledge) → D2
    if re.search(r"\bcloud\s+comput\b|\bthe\s+cloud\b|\bsaas\b|\bpaas\b|\biaas\b", combined):
        return 2, "intro CS (cloud concepts)"

    if re.search(r"\boperating\s+system\b|\blinux\b|\bwindows\b(?!.*building)|\bmacos\b|\bios\s+develop\b", combined):
        return 2, "intro CS (OS basics)"

    if re.search(r"\bserver\b(?!.*proxy)(?!.*dns)|\bclient[\-\s]server\b|\bhosting\b|\bdomain\s+name\b", combined):
        return 2, "intro CS (networking basics)"

    if re.search(r"\bopen\s+source\b|\blicense\b(?!.*driver)|\bfreeware\b|\bproprietary\b", combined):
        return 2, "intro CS (software licensing)"

    if re.search(r"\bmalware\b|\bransomware\b|\bvirus\b(?!.*bio)|\btrojan\b|\bworm\b(?!.*earth)|\bddos\b|\bsql\s+injection\b|\bxss\b", combined):
        return 2, "intro CS (security threats)"

    if re.search(r"\bfirewall\b|\bvpn\b|\bproxy\b|\bantivirus\b", combined):
        if re.search(r"\brule\b|\bconfig\b|\bchain\b", combined):
            return 3, "advanced CS (security config)"
        return 2, "intro CS (security tools)"

    if re.search(r"\bdata\s+type\b|\binteger\b|\bfloat\b(?!.*swim)|\bboolean\b|\bstring\b(?!.*guitar)", combined):
        return 2, "intro CS (data types)"

    if re.search(r"\bcookie\b(?!.*bake)|\bsession\b(?!.*class)|\blocal\s*storage\b|\bcache\b(?!.*eviction)(?!.*miss)(?!.*hit)", combined):
        return 2, "intro CS (web storage)"

    # Tech-specific acronyms/terms that school graduates wouldn't know → D2
    if re.search(r"\blan\b|\bwan\b|\bdns\b|\bapi\b|\boop\b|\bbios\b|\bvpn\b", combined):
        return 2, "intro CS (tech acronyms)"

    # Binary/hex/low-level concepts → D2
    if re.search(r"\bbinary\b(?!.*star)|\bhexadecimal\b|\bbit\s+vs\b|\bbyte\s+vs\b|\bascii\b|\bunicode\b", combined):
        return 2, "intro CS (number systems)"

    # Programming language identification → D2
    if re.search(r"\bprogramming\s+language\b|\bnot\s+a\s+programming\b|\bcreated\s+\w+\s*(language|java|python|c\+\+)", combined):
        return 2, "intro CS (programming languages)"

    # "Which company created X" for tech products → D2
    if re.search(r"\bcompany\b.*\b(java|android|linux|windows|python)\b", combined):
        return 2, "intro CS (tech history)"

    # IP address, router function, network concepts → D2
    if re.search(r"\bip\b(?!.*hone)|\brouter\b|\bswitch\b(?!.*light)|\bmodem\b|\bpacket\b(?!.*mail)", combined):
        return 2, "intro CS (networking basics)"

    # RAM function, CPU architecture basics → D2 (beyond just "what does it stand for")
    if re.search(r"\bfunction\s+of\s+ram\b|\bfunction\s+of\s+cpu\b|\bcpu\s+does\b|\bram\s+does\b|\bcache\s+memory\b", combined):
        return 2, "intro CS (hardware concepts)"

    # Basic version control / dev workflow → D2
    if re.search(r"\bgit\b(?!.*guitar)|\brepository\b|\bcommit\b(?!.*crime)|\bpull\s+request\b|\bversion\s+control\b", combined):
        if not re.search(r"\brebase\b|\bcherry[\-\s]pick\b|\bmerge\s+conflict\b", combined):
            return 2, "intro CS (version control)"

    # Basic software engineering → D2
    if re.search(r"\bagile\b|\bscrum\b|\bsprint\b(?!.*run)|\bpair\s+program\b|\bunit\s+test\b|\bdebug\b|\brefactor\b|\btechnical\s+debt\b", combined):
        if not re.search(r"\btdd\b|\bci/cd\b|\bcontinuous\b|\bdesign\s+pattern\b", combined):
            return 2, "intro CS (software engineering)"

    # Basic IDE/tools → D2
    if re.search(r"\bide\b(?!.*idea)|\bcompiler\b(?!.*lexical)(?!.*parser)|\binterpreter\b", combined):
        if not re.search(r"\blexical\b|\bparser\b|\bsyntax\s+tree\b|\boptimiz\b", combined):
            return 2, "intro CS (dev tools)"

    # Basic database → D2
    if re.search(r"\bprimary\s+key\b|\bforeign\s+key\b|\bsql\b(?!.*injection)|\bdatabase\b|\bnull\s+value\b", combined):
        if not re.search(r"\bnormali\b|\bjoin\b|\btrigger\b|\bindex\b(?!.*finger)|\btransaction\b|\bacid\b|\bnosql\b|\bstored\s+procedure\b|\bgroup\s+by\b|\bhaving\b|\bsharding\b|\breplication\b", combined):
            return 2, "intro CS (basic database)"

    # Basic encryption/security concepts → D2
    if re.search(r"\bencrypt\b|\bhash\b(?!.*table)(?!.*map)(?!.*set)(?!.*function)|\bssl\b|\btls\b|\bhttps\b(?!.*get)(?!.*post)", combined):
        if not re.search(r"\baes\b|\brsa\b|\bcipher\b|\bdigital\s+signature\b", combined):
            return 2, "intro CS (basic security)"

    # Basic web → D2
    if re.search(r"\bget\s+vs\s+post\b|\bget\s+and\s+post\b|\bflexbox\b|\bcss\s+grid\b|\bresponsive\b", combined):
        return 2, "intro CS (web development)"

    # Docker/Kubernetes/CI-CD → D3
    if re.search(r"\bdocker\b|\bkubernetes\b|\bci/cd\b|\bcontinuous\s+integrat\b|\bcontinuous\s+deploy\b|\bcontaineriz\b", combined):
        return 3, "advanced CS (devops)"

    # Check D3 (most restrictive)
    for pattern in D3_QUESTION_KEYWORDS:
        if re.search(pattern, combined, re.IGNORECASE):
            return 3, "advanced CS"

    # Check D2
    for pattern in D2_QUESTION_KEYWORDS:
        if re.search(pattern, combined, re.IGNORECASE):
            return 2, "intro CS"

    # Check D1
    for pattern in D1_QUESTION_KEYWORDS:
        if re.search(pattern, combined, re.IGNORECASE):
            return 1, "general literacy"

    # Default: if the question mentions CS-specific terms, it's at least D2
    cs_terms = re.search(
        r"\bcode\b|\bprogram\b|\bscript\b|\bcompil\b|\bexecut\b|\bsyntax\b|\bfunct\b|\bclass\b|\bmethod\b|\bmodule\b|\bpackage\b|\bdeploy\b|\bserver\b|\bclient\b",
        combined
    )
    if cs_terms:
        return 2, "intro CS (default)"
    return 1, "general literacy (default)"


def audit(data):
    """Produce audit report."""
    lines = ["QUESTION DIFFICULTY AUDIT REPORT", "=" * 80, ""]

    counts = {1: 0, 2: 0, 3: 0}
    moves = {"1->2": 0, "1->3": 0, "2->1": 0, "2->3": 0, "3->1": 0, "3->2": 0, "same": 0}

    for gi, q in enumerate(data["questions"]):
        old_diff = q["difficulty"]
        new_diff, category = classify_question(q)
        counts[new_diff] += 1

        if old_diff == new_diff:
            moves["same"] += 1
        else:
            moves[f"{old_diff}->{new_diff}"] += 1

        correct_text = q["options"][q["correct"]]
        lines.append(f"Q{gi:>3} | D{old_diff}->D{new_diff} | {category:<25} | {q['question'][:55]}")
        lines.append(f"      Correct: {correct_text[:65]}")
        lines.append("")

    lines.append("=" * 80)
    lines.append("SUMMARY")
    lines.append(f"  Total: {len(data['questions'])}")
    for d in [1, 2, 3]:
        pct = counts[d] / len(data["questions"]) * 100
        lines.append(f"  New D{d}: {counts[d]} ({pct:.1f}%)")
    lines.append("")
    lines.append("MOVEMENTS:")
    for key, val in sorted(moves.items()):
        if val > 0:
            lines.append(f"  {key}: {val}")

    import os
    os.makedirs(os.path.dirname(AUDIT_PATH), exist_ok=True)
    with open(AUDIT_PATH, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))

    print(f"Audit report saved to {AUDIT_PATH}")
    print(f"\nProposed distribution:")
    for d in [1, 2, 3]:
        pct = counts[d] / len(data["questions"]) * 100
        print(f"  D{d}: {counts[d]} ({pct:.1f}%)")
    print(f"\nMovements:")
    for key, val in sorted(moves.items()):
        if val > 0:
            print(f"  {key}: {val}")


def apply_retier(data):
    """Apply re-tiering to questions."""
    moved = 0
    for q in data["questions"]:
        new_diff, _ = classify_question(q)
        if q["difficulty"] != new_diff:
            q["difficulty"] = new_diff
            moved += 1
    return moved


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--audit", action="store_true", help="Produce audit report only")
    parser.add_argument("--apply", action="store_true", help="Apply re-tiering")
    parser.add_argument("--report", action="store_true", help="Print final stats")
    args = parser.parse_args()

    with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
        data = json.load(f)

    if args.audit:
        audit(data)
        return

    if args.apply:
        # Before stats
        print("BEFORE:")
        for d in [1, 2, 3]:
            c = sum(1 for q in data["questions"] if q["difficulty"] == d)
            print(f"  D{d}: {c}")

        moved = apply_retier(data)
        print(f"\nMoved {moved} questions")

        # After stats
        print("\nAFTER:")
        for d in [1, 2, 3]:
            c = sum(1 for q in data["questions"] if q["difficulty"] == d)
            pct = c / len(data["questions"]) * 100
            print(f"  D{d}: {c} ({pct:.1f}%)")

        with open(QUESTIONS_PATH, "w", encoding="utf-8") as f:
            json.dump(data, f, indent=2, ensure_ascii=False)
        print(f"\nSaved to {QUESTIONS_PATH}")
        return

    if args.report:
        for d in [1, 2, 3]:
            pool = [q for q in data["questions"] if q["difficulty"] == d]
            print(f"\nD{d}: {len(pool)} questions")
            print("Examples:")
            import random
            random.seed(42)
            for q in random.sample(pool, min(5, len(pool))):
                print(f"  Q: {q['question'][:65]}")
                print(f"  A: {q['options'][q['correct']][:65]}")
                print()
        return

    print("Specify --audit, --apply, or --report")


if __name__ == "__main__":
    main()
