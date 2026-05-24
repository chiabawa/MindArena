import json, sys, io, re, random

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"

NOT_D2 = [
    r"\blinked list\b", r"\bdoubly linked\b", r"\bcircular linked\b",
    r"\btree\b(?!.*christmas)(?!.*directory)(?!.*folder)",
    r"\bhash\s*table\b", r"\bhash\s*map\b", r"\bhash\s*set\b", r"\bhash\s*function\b",
    r"\bheap\b(?!.*of)", r"\btrie\b", r"\bgraph\b(?!.*ics)(?!.*QL)",
    r"\bstack\b(?!.*overflow)(?!.*trace)", r"\bqueue\b(?!.*message)",
    r"\bpriority queue\b", r"\bdeque\b",
    r"\bDijkstra\b", r"\bKruskal\b", r"\bPrim\b", r"\bBellman\b", r"\bFloyd\b",
    r"\bquick\s*sort\b", r"\bmerge\s*sort\b", r"\bheap\s*sort\b",
    r"\bbubble\s*sort\b", r"\binsertion\s*sort\b", r"\bselection\s*sort\b",
    r"\bradix\s*sort\b", r"\bcounting\s*sort\b", r"\bbinary search\b",
    r"\bBFS\b", r"\bDFS\b", r"\bdynamic programming\b",
    r"\bgreedy\b(?!.*person)", r"\bbacktracking\b", r"\bdivide and conquer\b",
    r"\bO\(", r"\bcomplexity\b", r"\bBig[\s-]?O\b",
    r"\bamortized\b", r"\basymptotic\b", r"\bpolynomial\b", r"\bdeterministic\b",
    r"\bmutex\b", r"\bsemaphore\b", r"\bdeadlock\b", r"\brace condition\b",
    r"\bcontext switch\b", r"\bpage fault\b", r"\bpaging\b", r"\bTLB\b",
    r"\bthrashing\b", r"\bvirtual memory\b", r"\bscheduling\b(?!.*meeting)",
    r"\bpreemptive\b", r"\bkernel\b(?!.*popcorn)",
    r"\blexer\b", r"\blexical\b", r"\bparser\b", r"\bAST\b", r"\bJIT\b",
    r"\bsyntax tree\b", r"\btokeniz\b",
    r"\bsingleton\b", r"\bfactory\b(?!.*building)", r"\bobserver\b(?!.*news)",
    r"\bstrategy pattern\b", r"\bdecorator\b(?!.*cake)", r"\bcommand pattern\b",
    r"\bbuilder pattern\b", r"\badapter pattern\b", r"\bvisitor pattern\b",
    r"\bflyweight\b", r"\bchain of resp\b", r"\bdesign pattern\b",
    r"\bgeneric\b(?!.*term)(?!.*general)", r"\btype sound\b", r"\btype cast\b",
    r"\bTCP\s+vs\b", r"\bTCP\s+and\b", r"\bUDP\b", r"\bOSI\b",
    r"\bthree.way handshake\b", r"\bsubnet\b", r"\brouting\b(?!.*daily)",
    r"\blatency\b(?!.*lag)", r"\bthroughput\b",
    r"\bRSA\b", r"\bAES\b", r"\bMerkle\b", r"\bcipher\b", r"\bdigital signature\b",
    r"\bconsensus\b", r"\bconsistency\b", r"\breplication\b", r"\bCAP\b",
    r"\bsharding\b", r"\beventual\b", r"\bpartition tolerance\b",
    r"\bmicroservice\b", r"\bevent sourc\b", r"\bCQRS\b", r"\bmonolithic\b",
    r"\bneural net\b", r"\bdeep learn\b", r"\breinforcement\b",
    r"\bclosure\b", r"\bhigher.order\b",
    r"\bcallback\b", r"\bpromise\b(?!.*keep)", r"\basync.*await\b",
    r"\brecursi\b", r"\bmemoiz\b",
    r"\bgarbage collect\b", r"\bmemory leak\b", r"\bmemory manag\b",
    r"\bDocker\b", r"\bKubernetes\b", r"\bCI/CD\b", r"\bcontinuous integr\b",
    r"\bcontaineriz\b", r"\bload balanc\b",
    r"\bWebSocket\b", r"\bGraphQL\b", r"\bAJAX\b", r"\bwebhook\b",
    r"\bCORS\b", r"\bCSRF\b",
    r"\bSOLID\b", r"\bsingle responsibility\b", r"\bopen.closed\b",
    r"\bliskov\b", r"\binterface segreg\b", r"\bdependency invers\b",
    r"\bnormali[sz]ation\b", r"\btrigger\b(?!.*gun)", r"\bstored procedure\b",
    r"\binner join\b", r"\bouter join\b", r"\bleft join\b",
    r"\bgroup by\b", r"\bACID\b(?!.*rain)", r"\btransaction\b(?!.*bank)",
    r"\bNoSQL\b", r"\bindex\b(?!.*finger)(?!.*page)(?!.*file)",
    r"\bpolymorphism\b", r"\babstract class\b", r"\binterface\s+vs\b",
    r"\boverloading\b", r"\boverriding\b", r"\bstatic method\b",
    r"\bencapsulat\b",
    r"\bversion control\b", r"\bpull request\b", r"\bbranch\b(?!.*tree)",
    r"\brefactor\b", r"\btechnical debt\b",
    r"\bagile\b", r"\bscrum\b", r"\bsprint\b(?!.*run)", r"\bpair program\b",
    r"\bunit test\b", r"\bintegration test\b", r"\bTDD\b",
    r"\brate limit\b", r"\b\.env\b", r"\benvironment variable\b",
    r"\bidempoten\b",
]

with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
    data = json.load(f)

moved = 0
for q in data["questions"]:
    if q["difficulty"] != 2:
        continue
    text = (q["question"] + " " + q["options"][q["correct"]]).lower()
    for pat in NOT_D2:
        if re.search(pat, text, re.IGNORECASE):
            q["difficulty"] = 3
            moved += 1
            break

d2_count = sum(1 for q in data["questions"] if q["difficulty"] == 2)
print(f"Moved D2->D3: {moved}")
print(f"D2 remaining: {d2_count}")

moved_up = 0
if d2_count < 100:
    print(f"\nD2 below 100 - looking for borderline D3 to move down...")
    for q in data["questions"]:
        if q["difficulty"] != 3:
            continue
        if d2_count >= 100:
            break
        qt = q["question"].lower()
        ans = q["options"][q["correct"]].lower()
        # Simple acronym or "what is X" where X is basic
        if re.match(r"^what does \w+ stand for", qt):
            q["difficulty"] = 2
            d2_count += 1
            moved_up += 1

print(f"Moved D3->D2: {moved_up}\n")

for d in [1, 2, 3]:
    c = sum(1 for q in data["questions"] if q["difficulty"] == d)
    pct = c / len(data["questions"]) * 100
    print(f"D{d}: {c} ({pct:.1f}%)")

with open(QUESTIONS_PATH, "w", encoding="utf-8") as f:
    json.dump(data, f, indent=2, ensure_ascii=False)

# Sample 15 D2 questions
print("\n=== 15 RANDOM D2 QUESTIONS ===\n")
d2 = [q for q in data["questions"] if q["difficulty"] == 2]
random.seed(42)
for q in random.sample(d2, min(15, len(d2))):
    print(f"Q: {q['question']}")
    print(f"A: {q['options'][q['correct']]}\n")

print("Saved.")
