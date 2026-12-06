# Getting Started
[↑Index](../index.md)

**Related:** [Project Structure](project-structure.md) · [Coding Conventions](conventions.md) · [Scenes](scenes.md) · [Testing](testing.md)

**Source:** `ProjectSettings/ProjectVersion.txt` · `Packages/manifest.json`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Requirements: Unity 6000.6.3f1; key packages (URP 17.6, Input System 1.20, 2D Aseprite importer, uGUI, Test Framework)
- Clone, open, first import (Library regeneration)
- IDE setup (`.vscode` settings/launch, Rider / Visual Studio packages)
- Build Settings scenes: `MainMenuScene` (0), `Play` (1)
- Running: start from `MainMenuScene`, or `Play` directly (GameManager self-creates; pause menu supports direct testing)
- Building a standalone player
- Git workflow: branches → merge to `main`; close Unity before hand-editing scene YAML
- Gotcha: scripts created outside Unity get replaced by the header template on first import ([Editor Tools & Debugging](editor-tools.md))
