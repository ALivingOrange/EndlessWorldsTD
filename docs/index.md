# Endless Worlds TD Documentation

Design docs cover what the game is and why. Technical docs cover how it's built. Paired docs share a filename. Conventions: [Documentation Style Guide](doc-style.md).

> **Status:** Outline. Every file has its header and a bullet list of planned coverage; the prose write-up is the next pass.

## Start Here
- [Overview](design/overview.md) · [Core Loop](design/core-loop.md) · [Getting Started](technical/getting-started.md)
- [Glossary](glossary.md) · [Roadmap](roadmap.md) · [Credits & Ownership](credits.md) · [Documentation Style Guide](doc-style.md)

## Design
### Vision & Experience
- [Overview](design/overview.md)
- [Core Loop](design/core-loop.md)
- [Setting & Tone](design/setting.md)
- [Controls](design/controls.md)
- [UI/UX](design/ui-ux.md)
- [Art Direction](design/art-direction.md)
- [Audio](design/audio.md)

### Systems
| System | Design | Technical |
|---|---|---|
| Economy | [Design](design/systems/economy.md) | [Technical](technical/systems/inventory.md) |
| Crafting | [Design](design/systems/crafting.md) | [Technical](technical/systems/crafting.md) |
| Tower Construction | [Design](design/systems/tower-construction.md) | [Technical](technical/systems/tower-construction.md) |
| Combat | [Design](design/systems/combat.md) | [Projectiles](technical/systems/projectiles.md) · [Health & Damage](technical/systems/health-and-damage.md) |
| Elemental Effects | [Design](design/systems/elemental-effects.md) | [Technical](technical/systems/elemental-effects.md) |
| Enemy Spawning & Difficulty | [Design](design/systems/enemy-spawning.md) | [Technical](technical/systems/enemy-spawning.md) |
| Player Base | [Design](design/systems/player-base.md) | [Technical](technical/systems/player-base.md) |
| Resource Nodes & Extractors | [Design](design/systems/resource-extractors.md) | [Technical](technical/systems/resource-extractors.md) |
| Map Generation | [Design](design/systems/map-generation.md) | [Technical](technical/systems/map-generation.md) |
| Progression | [Design](design/systems/progression.md) | [Technical](technical/systems/save-load.md) |
| Game Over & Scoring | [Design](design/systems/game-over-scoring.md) | [Technical](technical/systems/game-manager.md) |
| Balance & Pacing | [Design](design/systems/balance.md) | n/a |

### Content
| Content | Design | Technical |
|---|---|---|
| Towers | [Design](design/content/towers.md) | [Technical](technical/content/towers.md) |
| Tower Bases / Cores / Heads | [Bases](design/content/tower-bases.md) · [Cores](design/content/tower-cores.md) · [Heads](design/content/tower-heads.md) | [Technical](technical/content/towers.md) |
| Enemies | [Design](design/content/enemies.md) | [Data](technical/content/enemies.md) · [AI](technical/systems/enemy-ai.md) |
| Resources | [Design](design/content/resources.md) | [Technical](technical/content/resources.md) |
| Terrain | [Design](design/content/terrain.md) | [Map Generation](technical/systems/map-generation.md) · [Pathfinding](technical/systems/pathfinding.md) |
| Worlds | [Design](design/content/worlds.md) | [Technical](technical/content/worlds.md) |

## Technical
### Foundations
- [Getting Started](technical/getting-started.md)
- [Project Structure](technical/project-structure.md)
- [Architecture](technical/architecture.md)
- [Coding Conventions](technical/conventions.md)
- [Scenes](technical/scenes.md)
- [Events & Registries](technical/events-and-registries.md)

### Systems
- Core: [Game Manager](technical/systems/game-manager.md) · [Save/Load](technical/systems/save-load.md)
- World: [Map Generation](technical/systems/map-generation.md) · [World Rendering](technical/systems/world-rendering.md) · [Pathfinding](technical/systems/pathfinding.md)
- Enemies: [Enemy AI](technical/systems/enemy-ai.md) · [Enemy Spawning](technical/systems/enemy-spawning.md)
- Combat: [Health & Damage](technical/systems/health-and-damage.md) · [Projectiles](technical/systems/projectiles.md) · [Elemental Effects](technical/systems/elemental-effects.md)
- Building: [Tower Construction](technical/systems/tower-construction.md) · [Player Base](technical/systems/player-base.md) · [Resource Nodes & Extractors](technical/systems/resource-extractors.md)
- Economy: [Inventory](technical/systems/inventory.md) · [Crafting](technical/systems/crafting.md)
- Presentation: [Menus & HUD](technical/systems/menus-and-hud.md) · [Audio](technical/systems/audio.md) · [Camera](technical/systems/camera.md) · [Input](technical/systems/input.md)

### Content
- [Towers](technical/content/towers.md) · [Enemies](technical/content/enemies.md) · [Resources](technical/content/resources.md) · [Worlds](technical/content/worlds.md)

### Tooling & Quality
- [Testing](technical/testing.md) · [Editor Tools & Debugging](technical/editor-tools.md) · [Known Issues & Tech Debt](technical/known-issues.md)
