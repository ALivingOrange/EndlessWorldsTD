# Project Structure
[↑Index](../index.md)

**Related:** [Getting Started](getting-started.md) · [Coding Conventions](conventions.md) · [Architecture](architecture.md)

**Source:** `Assets/`

- Top-level folders (Assets, Packages, ProjectSettings, docs; generated: Library, Logs, Temp, UserSettings)
- `Assets/` breakdown: Editor, Enemy Data, Prefabs (Bases, Cores, Heads, Projectiles, UI Prefabs), ResourceData, Resources/Music, Scenes (+testing), Scripts, Settings, SoundEffects, Sprites (Enemy, Resource, Tower Parts), Tower Data, UI, Worldgen Data, TextMesh Pro
- `Assets/Scripts/` subfolder → system → doc map
- Where new content goes (data assets, prefabs, sprites)
- Duplicates and legacy assets: see [Known Issues & Tech Debt](known-issues.md)
