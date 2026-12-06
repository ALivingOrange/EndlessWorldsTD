# Save/Load
[↑Index](../../index.md) | [Design](../../design/systems/progression.md)

**Related:** [Game Manager](game-manager.md) · [Inventory](inventory.md) · [Map Generation](map-generation.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Status: not implemented; only in-session persistence via GameManager `DontDestroyOnLoad`
- Requirements (from [Progression (Design)](../../design/systems/progression.md))
- Candidate data: settings, meta unlocks; mid-run state (seed, inventories, towers, enemies)?
- Format and location (JSON in `Application.persistentDataPath`; PlayerPrefs for settings)
- Serializing ScriptableObject references (stable IDs / registry)
- Versioning and migration
- GameManager integration points
