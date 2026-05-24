"""
Fix the 55 corrupted D2 questions from v1 script.
Replace nonsensical expansions with proper plausible wrong answers.
"""
import json, re, sys, io

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

QUESTIONS_PATH = "Assets/StreamingAssets/questions.json"

# Detect v1 corruption pattern
def is_corrupted(opt):
    patterns = [
        r"^(A |An )(method|process|technique|mechanism|protocol|framework|structure|component|system|approach) that",
    ]
    for p in patterns:
        if re.match(p, opt, re.IGNORECASE):
            # Check for " and (verb)" which is the v1 definition rebuild pattern
            if re.search(r" and (organizes|manages|handles|controls|validates|coordinates|monitors|enforces|translates|optimizes|maintains|schedules|resolves|provides|tracks)", opt):
                return True
    return False

def has_v1_suffix(opt):
    """Check if option has a v1 qualifier suffix appended."""
    v1_suffixes = [
        "used in modern systems", "commonly found in enterprise applications",
        "designed for high-performance computing", "optimized for large-scale operations",
        "primarily used in production environments", "implemented at the system level",
        "applied in distributed computing", "utilized in software development",
        "integrated into the system architecture", "supported by most modern frameworks",
        "maintained by the development team", "configured at the application level",
        "processed during runtime execution", "managed by the operating system kernel",
        "handled through the middleware layer", "executed within the virtual machine",
        "stored in the system registry", "accessed through the programming interface",
        "defined in the software specification", "controlled by the system administrator",
        "to improve system performance", "to enhance data processing speed",
        "to manage system resources efficiently", "to optimize memory allocation",
        "to ensure data integrity and security", "to handle concurrent operations",
        "to streamline the development workflow", "to reduce computational overhead",
        "to facilitate network communication", "to support backward compatibility",
        "to enable scalable deployments", "to maintain consistent data storage",
        "to provide fault tolerance mechanisms", "to simplify the debugging process",
        "to enforce access control policies",
    ]
    for suffix in v1_suffixes:
        if opt.endswith(suffix) or (", " + suffix) in opt:
            return True
    return False

def strip_v1_suffix(opt):
    """Remove v1 qualifier suffix from an option."""
    v1_suffixes = [
        "used in modern systems", "commonly found in enterprise applications",
        "designed for high-performance computing", "optimized for large-scale operations",
        "primarily used in production environments", "implemented at the system level",
        "applied in distributed computing", "utilized in software development",
        "integrated into the system architecture", "supported by most modern frameworks",
        "maintained by the development team", "configured at the application level",
        "processed during runtime execution", "managed by the operating system kernel",
        "handled through the middleware layer", "executed within the virtual machine",
        "stored in the system registry", "accessed through the programming interface",
        "defined in the software specification", "controlled by the system administrator",
        "to improve system performance", "to enhance data processing speed",
        "to manage system resources efficiently", "to optimize memory allocation",
        "to ensure data integrity and security", "to handle concurrent operations",
        "to streamline the development workflow", "to reduce computational overhead",
        "to facilitate network communication", "to support backward compatibility",
        "to enable scalable deployments", "to maintain consistent data storage",
        "to provide fault tolerance mechanisms", "to simplify the debugging process",
        "to enforce access control policies",
    ]
    result = opt
    for suffix in v1_suffixes:
        # Try ", suffix" first, then just suffix
        result = result.replace(", " + suffix, "").replace(" " + suffix, "")
    return result.strip().rstrip(",").strip()

# Manual replacements for the corrupted definition-rebuild pattern
# Format: { global_index: { wrong_option_index: "replacement text" } }
# These are written to be plausible wrong answers matching correct answer length

MANUAL_FIXES = {
    75: {  # Which protocol is used for secure web browsing? Correct: HTTPS
        1: "FTP",  # Keep simple — all options are short protocol names
    },
    79: {  # What does HTTPS add over HTTP? Correct: Encryption via SSL/TLS
        0: "Improved visual rendering speed",
        2: "Higher bandwidth throughput",
        3: "Compressed file transfer support",
    },
    82: {  # Purpose of a compiler? Correct: Translate source code to machine code
        0: "Execute code sequentially line by line",
        2: "Identify and report debugging errors",
        3: "Allocate and manage program memory",
    },
    83: {  # == vs === in JavaScript? Correct: === checks type and value, == only checks value
        0: "== validates both data type and value",
        1: "=== performs variable assignment only",
        2: "They function identically in all cases",
    },
    84: {  # DRY stand for? Correct: Don't Repeat Yourself
        0: "Data Ready for Yielding",
    },
    87: {  # Encapsulation in OOP? Correct: Bundling data and methods that operate on that data
        2: "Replacing methods from the parent class",
        3: "Instantiating multiple copies of objects",
    },
    88: {  # Inheritance in OOP? Correct: A class acquiring properties of another class
        0: "Specifying the interface for an abstraction",
        1: "Constructing new objects from base templates",
    },
    89: {  # Polymorphism in OOP? Correct: Objects taking many forms
        0: "Restricting access to internal data",
        1: "Allocating and freeing dynamic memory",
    },
    90: {  # Constructor? Correct: A method called when an object is created
        0: "A loop structure for repeated execution",
        2: "A method that deallocates object memory",
        3: "A type of variable for constant values",
    },
    91: {  # Purpose of index in DB? Correct: Speed up data retrieval
        1: "Remove duplicate record entries",
        2: "Encrypt sensitive data at rest",
        3: "Create backup copies of tables",
    },
    92: {  # Normalization in databases? Correct: Organizing data to reduce redundancy
        0: "Creating full backups of table data",
        1: "Applying encryption to stored records",
        2: "Expanding data to increase table size",
    },
    95: {  # IDE stand for? Correct: Integrated Development Environment
        0: "Intelligent Design Editor",
        2: "Internal Data Engine",
    },
    99: {  # Purpose of a loop? Correct: Repeat a block of code multiple times
        0: "Establish a connection to the database",
        1: "Define and instantiate a new class",
        3: "Declare and initialize a new variable",
    },
    101: {  # TCP vs UDP? Correct: TCP is reliable and ordered, UDP is faster but unreliable
        0: "TCP only works over wireless connections",
        2: "UDP offers stronger security guarantees",
        3: "Both protocols function exactly the same",
    },
    109: {  # Purpose of cache? Correct: Store frequently accessed data for faster retrieval
        0: "Establish a direct internet connection",
        1: "Permanently save files to the hard drive",
        3: "Render and display graphical user interface",
    },
    115: {  # NULL value in DB? Correct: The absence of a value
        0: "A boolean value equal to false",
        2: "A numeric value equal to zero",
    },
    119: {  # GET vs POST in HTTP? Correct: GET retrieves data, POST sends data
        1: "POST is inherently faster than GET",
        2: "GET provides stronger security features",
        3: "Both methods are completely identical",
    },
    121: {  # CSS Flexbox? Correct: Creating flexible responsive layouts
        1: "Adding animated transitions to elements",
        2: "Writing client-side JavaScript logic",
        3: "Connecting front-end to database servers",
    },
    124: {  # Stack vs heap memory? Correct: Stack is for local variables, heap for dynamic allocation
        0: "Heap memory stores constant values only",
        2: "Both memory types function identically",
        3: "Stack memory is inherently much slower",
    },
    125: {  # Big O notation? Correct: Describing algorithm performance
        0: "Organizing and managing database tables",
        2: "Designing graphical user interface layouts",
        3: "Writing large-scale software applications",
    },
    133: {  # JOIN in SQL? Correct: Combine rows from two or more tables
        1: "Remove unwanted records from a table",
        2: "Generate a completely new database schema",
        3: "Arrange data in ascending or descending order",
    },
    136: {  # CDN? Correct: Distribute content to servers closer to users
        1: "Identify and resolve network connectivity errors",
        2: "Create new database instances from templates",
        3: "Reduce the file size through compression",
    },
    138: {  # Pair programming? Correct: Two developers working together at one workstation
        1: "Writing source code using binary notation",
    },
    139: {  # Unit testing? Correct: Testing individual components of software
        0: "Validating the entire network infrastructure",
        1: "Evaluating the complete system end to end",
        3: "Verifying the physical hardware components",
    },
    239: {  # Static method? Correct: A method that belongs to the class, not instances
        1: "A method with slower execution speed",
        2: "A private method with restricted access",
        3: "A method that remains forever unchanged",
    },
    240: {  # Method overloading? Correct: Having multiple methods with the same name but different parameters
        0: "Permanently removing a method from a class",
        1: "Completely replacing a method in the parent",
        2: "Executing a single method multiple times in sequence",
    },
    241: {  # Method overriding? Correct: A subclass providing a specific implementation of a parent method
        2: "Removing the parent method from the hierarchy",
        3: "Defining a brand new method with a unique name",
    },
    245: {  # Doubly linked list? Correct: A linked list where each node points to both next and previous
        0: "A pair of independent separate linked lists",
        2: "A list containing exactly two stored elements",
        3: "A list that stores double precision float values",
    },
    247: {  # WHERE clause in SQL? Correct: Filter records based on conditions
        0: "Create a new table in the active database",
        1: "Delete an entire database and all its contents",
        3: "Arrange records in a specified sort order",
    },
    248: {  # GROUP BY in SQL? Correct: Group rows that share a value
        0: "Arrange results in alphabetical sort order",
        1: "Create separate groups of related tables",
        3: "Remove duplicate groups from query results",
    },
    250: {  # Trigger in databases? Correct: Automatically execute code when certain events occur
        1: "Manually start a specific database program",
        2: "Launch an unrelated external application",
        3: "Dispatch an outgoing email notification",
    },
    256: {  # Docker? Correct: Containerize applications for consistent deployment
        1: "Build responsive and dynamic web pages",
        2: "Generate and render graphical user assets",
        3: "Design and model relational database schemas",
    },
    257: {  # Pull request? Correct: A request to merge code changes into a repository
        3: "A method for downloading files from a server",
    },
    260: {  # Type casting? Correct: Converting a variable from one type to another
        0: "Permanently deleting a variable and its type",
        2: "Sorting variables by their assigned data type",
        3: "Creating a brand new custom data type definition",
    },
    265: {  # Debugging? Correct: Finding and fixing errors in code
        0: "Intentionally adding bugs to the source code",
        1: "Permanently deleting sections of the codebase",
        2: "Writing user-facing documentation for software",
    },
    268: {  # AJAX? Correct: Asynchronous JavaScript and XML
        0: "Active Java and Extended Markup Language",
        3: "Automated JSON and Extensible Markup Language",
    },
    332: {  # Overloading vs overriding? Correct: Overloading: same name different params. Overriding: subclass replaces parent method
        1: "Both concepts are functionally the same thing",
    },
    335: {  # Deadlock prevention? Correct: Ordering resource acquisition to avoid circular wait
        0: "Completely ignoring the problem and hoping for luck",
        1: "Simply adding more hardware resources to the system",
        3: "Forcefully restarting the system whenever it occurs",
    },
    336: {  # Inner join vs outer join? Correct: Inner returns matching rows only, outer includes non-matching rows
        1: "Outer join provides significantly faster performance",
        2: "Inner join always includes every row from all tables",
        3: "Both join types return the exact same result set",
    },
    337: {  # LEFT JOIN? Correct: Returns all rows from the left table and matching rows from the right
        1: "Deletes all data stored in the left-side table",
        2: "Creates an entirely new table on the left side",
    },
    341: {  # NoSQL advantage? Correct: Flexible schema and horizontal scalability
        0: "Significantly smaller overall storage requirements",
        1: "Full compatibility with standard SQL language queries",
        3: "Stronger data consistency enforcement and guarantees",
    },
    349: {  # CI/CD? Correct: Continuous Integration/Continuous Deployment
        0: "Compiled Input and Compiled Data output streams",
        1: "Code Inspection followed by Code Delivery phases",
    },
    351: {  # Hashing used for? Correct: Converting data to a fixed-size value for fast lookup or verification
        0: "Compressing large files into smaller archive formats",
        1: "Encrypting all network traffic between two endpoints",
        2: "A culinary food preparation and cooking technique",
    },
    392: {  # Closure in JS? Correct: A function that retains access to its outer scope variables
        0: "A CSS property for positioning page elements",
        1: "A network connection termination handshake",
        2: "A method for programmatically closing browser tabs",
    },
    393: {  # Event-driven programming? Correct: Flow is determined by events like user actions
        0: "Scheduling events on a calendar application",
        2: "Executing code in strict sequential order only",
        3: "Running operations based on fixed time intervals",
    },
    394: {  # let vs var in JS? Correct: let is block-scoped, var is function-scoped
        0: "var is block-scoped while let is global scope",
        1: "let has global scope across the whole program",
        3: "Both keywords behave exactly the same in scope",
    },
    406: {  # .env file? Correct: Store environment variables and configuration
        0: "A file for backing up the entire application",
        1: "A log file recording application error events",
        2: "A file used to encrypt and protect the source code",
    },
    407: {  # Rate limiting? Correct: Restricting the number of requests a user can make in a time period
        0: "Controlling and managing overall CPU clock speed",
        1: "Limiting maximum download speed on the network",
        2: "Reducing file size through compression algorithms",
    },
    411: {  # Indexing in DB? Correct: Speed up queries by creating a data structure for faster lookups
        0: "Encrypting data before storing it on disk permanently",
        2: "Expanding data to increase overall storage table size",
        3: "Sorting records in strictly alphabetical column order",
    },
    482: {  # Process vs thread scheduler? Correct: Process scheduler manages processes, thread scheduler manages threads within a process
        2: "Both schedulers perform the exact same role in the system",
    },
    485: {  # Horizontal scaling? Correct: Adding more machines to handle load
        0: "Increasing the display screen width for better visuals",
        1: "Upgrading the CPU speed on the primary server hardware",
    },
    486: {  # Vertical scaling? Correct: Adding more resources to a single machine
        1: "Deploying additional servers across the data center network",
        3: "Increasing the display screen height for more content space",
    },
    488: {  # Technical debt? Correct: The cost of reworking code due to choosing quick solutions over proper ones
        1: "The depreciation of physical hardware assets over time",
        2: "A recurring licensing fee for using commercial software tools",
        3: "The total monetary amount owed for purchasing software licenses",
    },
    490: {  # Refactoring? Correct: Restructuring code without changing its behavior
        0: "Completely rewriting the codebase from the ground up",
        1: "Permanently deleting outdated and unused code sections",
        3: "Adding new functional features to the existing application",
    },
    491: {  # Sprint in Agile? Correct: A fixed time period for completing a set of work items
        0: "A deployment phase for releasing code to production",
        1: "A type of automated test for performance benchmarking",
        2: "A rapid code execution optimization technique for speed",
    },
}


def main():
    with open(QUESTIONS_PATH, "r", encoding="utf-8") as f:
        data = json.load(f)

    fixed_corrupted = 0
    fixed_suffix = 0

    for gi, q in enumerate(data["questions"]):
        if q["difficulty"] != 2:
            continue
        ci = q["correct"]

        for i in range(4):
            if i == ci:
                continue

            # Check for manual fix
            if gi in MANUAL_FIXES and i in MANUAL_FIXES[gi]:
                data["questions"][gi]["options"][i] = MANUAL_FIXES[gi][i]
                fixed_corrupted += 1
                continue

            # Check for v1 suffix — strip it
            if has_v1_suffix(q["options"][i]):
                cleaned = strip_v1_suffix(q["options"][i])
                if cleaned != q["options"][i]:
                    data["questions"][gi]["options"][i] = cleaned
                    fixed_suffix += 1

    print(f"Fixed {fixed_corrupted} corrupted answers (manual replacements)")
    print(f"Fixed {fixed_suffix} answers with v1 suffixes (stripped)")

    # Stats
    d2 = [q for q in data["questions"] if q["difficulty"] == 2]
    longest_correct = sum(1 for q in d2 if max(range(4), key=lambda j: len(q["options"][j])) == q["correct"])
    shortest_correct = sum(1 for q in d2 if min(range(4), key=lambda j: len(q["options"][j])) == q["correct"])
    print(f"\nD2 stats after fix:")
    print(f"  Longest is correct:  {longest_correct}/{len(d2)} ({longest_correct/len(d2)*100:.1f}%)")
    print(f"  Shortest is correct: {shortest_correct}/{len(d2)} ({shortest_correct/len(d2)*100:.1f}%)")

    with open(QUESTIONS_PATH, "w", encoding="utf-8") as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
    print(f"\nSaved to {QUESTIONS_PATH}")


if __name__ == "__main__":
    main()
