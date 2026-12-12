# Overview
[↑Index](../index.md) | [Technical](../technical/architecture.md)

**Related:** [Core Loop](core-loop.md)

### Elevator pitch
Endless Worlds TD is a top-down 2D tower defense game. You place a fortress on a procedurally generated map, build towers from interchangeable parts, and hold off an endless bandit assault that keeps getting stronger until it overwhelms you.

The original concept had the player defending several worlds at the same time, each reached through a portal, but these had to be cut for time.

### Summary
| | |
|---|---|
| Genre | Strategy / tower defense with open maps |
| Presentation | 2D, top-down, pixel art plus procedurally rasterized terrain |
| Time | Real-time; menus pause the game |
| Camera / POV | Disembodied overhead observer; mouse-driven with a few hotkeys |
| Ending | None: enemies scale until the player base falls |
| Platform | PC, mouse + keyboard |
| Engine | Unity (URP 2D) |

### Design pillars
- **Build-your-own tower.** Towers are composed of a Base, a Core and a Head. Bases determine HP against range, field of view and turn speed. Cores multiply damage, fire rate and area of effect, and some add an element. Heads decide the projectile itself and properties such as piercing, area, multishot.
- **Tactical Terrain.** Each map is procedurally generated. Terrain types change how fast enemies move, which routes they take and where you can build. No lanes, enemies follow flow fields toward the player's base.
- **Endless escalation.** Instead of discrete waves, enemy pressure rises continuously, broken up by boss fights. Each boss kill raises the difficulty tier. The run ends when your base falls.

### Player fantasy & goals
You are the engineer of a frontier outpost. Each run starts on an unfamiliar map where you pick the spot to defend, then turn whatever the enemies drop into increasingly specialized defenses. The game alternates between tense stretches when the defenses are barely holding and calmer stretches spent crafting, expanding extractors and planning the next tower.

The goal is to survive as long as possible, killing as many enemies and bosses as you can.

### Unique selling points
- Modular towers: 3 bases × 6 cores × 6 heads, with elemental cores (fire, ice, lightning) adding more combinations
- A boss-only part (the Roulette Head) rewards the player for surviving the boss cycle
- Procedural maps where terrain shapes both enemy pathing and where you can build
- Open maps: you choose where your base goes, and enemies path to it from the map edges
- Resource extractors give passive income, but enemies attack them, so you have more to defend

### Genre & references
The game keeps several tower-defense conventions: enemies walk toward a goal, towers are static and auto-targeting, and income comes from kills. It changes others:
- No fixed lanes or paths.
- Towers are constructed from parts instead of bought from a menu.
- Towers face a direction. Most bases have a limited FoV cone, so a tower's facing is another strategic decision.
- Pressure ramps up continuously instead of coming in direct waves.

### Target platform & audience
- PC with mouse and keyboard
- Roughly E10+: pixellated bandits and no gore
- Aimed at players who like spending some time working a system out. The concept targeted casual players of novel games, but at the current difficulty the game sits closer to core strategy players.
