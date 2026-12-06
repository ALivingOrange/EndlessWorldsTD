# Audio
[↑Index](../index.md) | [Technical](../technical/systems/audio.md)

**Related:** [Art Direction](art-direction.md) · [Enemy Spawning & Difficulty](systems/enemy-spawning.md) · [UI/UX](ui-ux.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Music
- Three tracks (`heartfollowed`, `heartpursued`, `heartattacked`) mapped to Calm / Intense / Boss
- Mood rules: intense when alive/cap ≥ 0.5, winds down below 0.3, holds ≥ 10 s; boss alarm then boss music; 1.25 s crossfades

### Sound effects
- Catalogue table (file → trigger): arrow shoot, tower twang, boss spawned, enemy attack swoosh, enemy hit, hammer install, screw gun ×2, head completion, UI click ×2

### Design goals
- Three-step construction sounds reinforce the Base → Core → Head build
- Boss alarm as an unmistakable warning

### Mixing
- Default volumes per source; no mixer or volume settings yet

### Planned
- Volume settings, per-world music
