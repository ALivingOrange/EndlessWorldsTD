# Enemies
[↑Index](../../index.md) | [Technical: Enemies](../../technical/content/enemies.md) | [Technical: Enemy AI](../../technical/systems/enemy-ai.md)

**Related:** [Enemy Spawning & Difficulty](../systems/enemy-spawning.md) · [Combat](../systems/combat.md) · [Worlds](worlds.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Design roles: standard, tank, fast, swimmer, boss
- Catalogue (HP, speed, attack range / damage / cooldown, drop):
  - Basic Bandit: 15, 5, 5 / 1 / 1.5 s, 8 Wood
  - Beefy Bandit: 60, 3, 4 / 3 / 2.5 s, 20 Ore
  - Rider Bandit: 10, 9, 3 / 1 / 1.2 s, 4 Crystals
  - Shark Bandit (swims): 20, 6, 3 / 4 / 5 s, 8 Crystals
  - Boss Bandit: 600, 2, 6 / 10 / 3 s, 100 Ore + Roulette Head
- Behavior: path to the base by terrain cost; swimmers use water; attack nearest target in range
- Boss design
- Animation and readability
- Planned: Goblin Bandits (swarm), Trained Falcons (flying)
- Data gap: Shark Bandit has a blank display name
