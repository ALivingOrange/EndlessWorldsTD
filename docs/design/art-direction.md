# Art Direction
[↑Index](../index.md) | [Technical](../technical/systems/world-rendering.md)

**Related:** [Setting & Tone](setting.md) · [UI/UX](ui-ux.md) · [Audio](audio.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Visual identity
- Pixel art at 16 PPU; `PixelSprites` import preset; whole-number scaling for crisp pixels

### Palette
- Terrain base colors (normal / rough / water / cliff); UI palette

### Terrain
- Procedural pixel texture with noisy terrain borders and per-terrain detail

### Characters
- Bandit sprites (Aseprite sources); walk / idle / attack animations; readability at all zoom levels

### Towers
- Part sprites (`TB_` / `C_` / `H_`); stacking order; reading a composite tower at a glance

### Projectiles & VFX
- Arrowhead, bullet, bomb + explosion circle, iron ball, flower petal, shockwave ring
- Chain-lightning arcs; freeze / burn tints; hit flashes

### UI art
- Icons, font, panels

### Asset rules
- Naming prefixes, folders, Aseprite → PNG pipeline

### Rendering
- URP 2D renderer; whether 2D lighting is used
