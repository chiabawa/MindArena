"""
Merge Chapter 5 v4 into the UKH Thesis Template.
Replaces the "Experimental Work or Different Title" chapter slot.
Preserves all other chapters as placeholder content.
"""
import sys, io, copy
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

from docx import Document
from docx.shared import Pt, Cm
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

# Load template and chapter
template = Document("Thesis Template - Word Document.docx")
chapter = Document("Chapter5_Implementation_v4.docx")

# Find the "Experimental Work" chapter heading (paragraph index ~197)
# and the next Heading 1 after it ("Results and Discussion" at ~203)
exp_start = None
exp_end = None
for i, p in enumerate(template.paragraphs):
    t = p.text.strip()
    style = p.style.name if p.style else ""
    if "Experimental Work" in t and "Heading 1" in style:
        exp_start = i
    elif exp_start is not None and "Heading 1" in style and i > exp_start:
        exp_end = i
        break

if exp_start is None:
    print("ERROR: Could not find 'Experimental Work' heading in template")
    sys.exit(1)

print(f"Found Experimental Work chapter: paragraphs {exp_start} to {exp_end-1}")
print(f"Will replace {exp_end - exp_start} paragraphs with Chapter 5 content")

# Strategy: We cannot easily delete/insert paragraphs in python-docx.
# Instead, we'll build a new document that copies everything from the template
# EXCEPT the Experimental Work section, replacing it with Chapter 5 content.

# The simplest approach: manipulate the XML directly.
# Get the body element
body = template.element.body

# Collect the XML elements for the Experimental Work section to remove
# Each paragraph corresponds to a <w:p> element in the body
all_body_elements = list(body)
para_elements = [e for e in all_body_elements if e.tag.endswith('}p') or e.tag == 'p']

# Map paragraph indices to body element indices
para_to_body = []
pidx = 0
for bidx, elem in enumerate(all_body_elements):
    tag = elem.tag.split('}')[-1] if '}' in elem.tag else elem.tag
    if tag == 'p':
        para_to_body.append(bidx)
        pidx += 1
    elif tag == 'tbl':
        # Tables are body-level elements between paragraphs
        # We need to account for them but they don't map to paragraph indices
        pass

# We need to be more careful. Let's find the actual XML elements for the range.
# Get all <w:p> and <w:tbl> elements in order
body_children = list(body)
p_count = 0
remove_start_elem = None
remove_end_elem = None

for elem in body_children:
    tag = elem.tag.split('}')[-1] if '}' in elem.tag else elem.tag
    if tag == 'p':
        if p_count == exp_start:
            remove_start_elem = elem
        if p_count == exp_end:
            remove_end_elem = elem
            break
        p_count += 1

if remove_start_elem is None:
    print("ERROR: Could not find start element")
    sys.exit(1)

# Collect all elements between start (inclusive) and end (exclusive) to remove
elements_to_remove = []
found_start = False
for elem in body_children:
    if elem is remove_start_elem:
        found_start = True
    if elem is remove_end_elem:
        break
    if found_start:
        elements_to_remove.append(elem)

print(f"Removing {len(elements_to_remove)} XML elements from template")

# Remove the old experimental work section
for elem in elements_to_remove:
    body.remove(elem)

# Now insert Chapter 5 content before the "Results and Discussion" heading
# which is now at the position where remove_end_elem is
insert_point = remove_end_elem

# Get all body-level elements from Chapter 5
ch5_body = chapter.element.body
ch5_elements = list(ch5_body)

# We need to copy elements, not move them (they belong to a different document)
# Use deep copy and import into the template's document
inserted = 0
for elem in ch5_elements:
    tag = elem.tag.split('}')[-1] if '}' in elem.tag else elem.tag
    if tag in ('p', 'tbl'):
        new_elem = copy.deepcopy(elem)
        insert_point.addprevious(new_elem)
        inserted += 1
    elif tag == 'sectPr':
        # Skip section properties (page setup) from chapter doc
        pass

print(f"Inserted {inserted} XML elements from Chapter 5")

# Save
template.save("MindArena_Thesis_v1.docx")
print("Saved MindArena_Thesis_v1.docx")

# Count pages estimate
total_paras = len(template.paragraphs)
ch5_words = sum(len(p.text.split()) for p in template.paragraphs if p.text.strip())
print(f"Total paragraphs in merged doc: {total_paras}")
print(f"Total words (all chapters): ~{ch5_words}")
