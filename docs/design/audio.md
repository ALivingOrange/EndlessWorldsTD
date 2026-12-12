# Audio
[↑Index](../index.md) | [Technical](../technical/systems/audio.md)

**Related:** [Art Direction](art-direction.md) · [Enemy Spawning & Difficulty](systems/enemy-spawning.md) · [UI/UX](ui-ux.md)

### Music
- Three tracks (`heartfollowed`, `heartpursued`, `heartattacked`) Calm, Intense, Boss
- Mood rules: intense when alive/cap ≥ 0.5, winds down below 0.3 but lasts 10 s at minimum when triggured; boss alarm then boss music; 1.25 s crossfades between calm ←→ intense

### Sound effects
- arrow shoot
- tower twang
- boss spawned (alarm of warning)
- enemy attack swoosh
- enemy hit clicky thing
- hammer for base install
- screw gun ×2 for core placement
- ding noise of achievement when head placed
- UI click ×2

### Design goals
- Three-step construction sounds reinforce the Base → Core → Head build as a process
- Boss alarm as an unmistakable warning

### Mixing
- Default volumes per source; no mixer or volume settings yet
