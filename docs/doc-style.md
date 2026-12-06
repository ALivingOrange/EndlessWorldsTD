# Documentation Style Guide
[↑Index](index.md)

**Related:** [Index](index.md) · [Coding Conventions (Technical)](technical/conventions.md) · [Glossary](glossary.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Layout
- `design/` = what and why (player-facing); `technical/` = how (code, data, extension)
- `content/` = things in the game (towers, enemies, worlds); `systems/` = rules and machinery
- Paired docs share a filename across `design/` and `technical/` and link each other in the header
- Cross-cutting docs live at the top level (glossary, roadmap, credits, this guide)

### Required header
- Template block (H1 title → nav line `↑Index | counterpart` → **Related** → **Source** (technical only) → **Status**)
- Relative links only; reference code as backticked repo paths
- Every doc must be linked from [Index](index.md)

### Status values
- Outline / Draft / Complete / Stale; when to change them

### Writing rules
- Design docs avoid class names (point to the technical twin instead)
- Technical docs: responsibilities, data flow, public API, inspector fields, extension how-tos, gotchas
- Numbers cite their source (asset or serialized field); stats go in tables
- Mark planned vs implemented features explicitly
- Diagrams in Mermaid (as in [Game Manager (Technical)](technical/systems/game-manager.md))
- Terminology follows [Glossary](glossary.md)

### Maintenance
- Update docs in the same branch as the code change
- New doc checklist: header, index entry, counterpart link, glossary terms
