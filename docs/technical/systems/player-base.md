# Player Base
[↑Index](../../index.md) | [Design](../../design/systems/player-base.md)

**Related:** [Pathfinding](pathfinding.md) · [Game Manager](game-manager.md) · [Health & Damage](health-and-damage.md)

**Source:** `Assets/Scripts/PlayerBase.cs` · `Assets/Scripts/BasePlacement.cs` · `Assets/Scripts/BaseHealthBar.cs`

The player base is an object that implements IEnemyTarget and IHealthSource. It's placed by the player before enemy spawn points and flow fields are created. During placement, it blocks towers and resource extractors from being placed.

The base regenerates health slowly over time. Being the object whose health generally matters the most, it has a visible healthbar. Whenever its health depletes it reports to GameManager.HandleBaseHealthChanged.
