# Coding Conventions
[↑Index](../index.md)

**Related:** [Documentation Style Guide](../doc-style.md) · [Getting Started](getting-started.md) · [Editor Tools & Debugging](editor-tools.md)

**Source:** `Assets/Editor/ScriptStylePostProcessor.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- File header block (file, author, class, assignment, date last modified, purpose)
- `// function:` / `// purpose:` comment above every function; keep comments terse
- Naming: PascalCase types; mixed method casing (camelCase in UI/inventory code): pick and document a rule
- File name must match the MonoBehaviour class name (current mismatches in [Known Issues & Tech Debt](known-issues.md))
- `[SerializeField] private` over public fields; getters vs properties
- ScriptableObjects for data; `CreateAssetMenu` naming
- Events: subscribe in `OnEnable`/`Start`, unsubscribe in `OnDisable`/`OnDestroy`
- Singletons and static registries: when allowed; reset statics on scene reload
- Input via serialized `InputAction` fields
- Constants vs serialized tuning fields
- Branch and commit-message conventions
