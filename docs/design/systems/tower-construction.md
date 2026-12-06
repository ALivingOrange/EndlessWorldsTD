# Tower Construction
[↑Index](../../index.md) | [Technical](../../technical/systems/tower-construction.md)

**Related:** [Towers](../content/towers.md) · [Controls](../controls.md) · [UI/UX](../ui-ux.md) · [Terrain](../content/terrain.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Placement rules
- Valid tiles: buildable terrain, not occupied, not the player-base tile, no resource node; one tower per tile

### Build sequence
- Click tile → wheel: Base → Core → Head (each previews on the tile with its own sound) → orient → click to confirm

### Orientation
- Range + FoV cone preview follows cursor; locked after confirm
- 360° bases and Shockwave heads (orientation matters less or not at all)

### Costs & cancelling
- Parts deducted only on confirm
- Cancel via right click, clicking outside the wheel, or opening another menu: nothing consumed

### Lifetime
- Tile stays occupied until the tower dies; tower death loses all three parts

### Future
- Selling, moving, repairing, upgrading
