# Enemies
[↑Index](../../index.md) | [Technical: Enemies](../../technical/content/enemies.md) | [Technical: Enemy AI](../../technical/systems/enemy-ai.md)

**Related:** [Enemy Spawning & Difficulty](../systems/enemy-spawning.md) · [Combat](../systems/combat.md) · [Worlds](worlds.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Design roles: standard, tank, fast, swimmer, boss
- Catalogue (HP, speed, attack range / damage / cooldown, drop):
  - Basic Bandit: 15, 5, 5 / 1 / 1.5 s, 8 Wood
    - Fodder enemy, easy to kill
  - Beefy Bandit: 60, 3, 4 / 3 / 2.5 s, 20 Ore
    - Harder to kill enemy, but drops more resources
  - Rider Bandit: 10, 9, 3 / 1 / 1.2 s, 4 Crystals
    - Similar to the basic fodder bandit, except moves faster -> reaches tower fast, allows for the player's tower to take chip damage
  - Shark Bandit (swims): 20, 6, 3 / 4 / 5 s, 8 Crystals
    - The only enemy unit that can swim, makes pathing much simplier as they can move through the water terrain
  - Boss Bandit: 600, 2, 6 / 10 / 3 s, 100 Ore + Roulette Head
    - On defeat, allows for players to obtain a new tower head
- Behavior: Path to the base by terrain cost (Dijkstra's Algorithm)
  -  Swimmers (Shark Bandits) use water to traverse to the base
  -  Attack nearest target in range, i.e. towers, resource points, etc.
- Boss design (sprite, attack animation)
- Animation and readability
- Planned: Goblin Bandits (swarm), Trained Falcons (flying)
- Data gap: Shark Bandit has a blank display name

- The basis of the enemies revolve the **normal fodder enemies, fast fodder enemies, the beefier enemies, swimming enemies and then the boss**. Like any other game that has **fodder enemies**, they're just meant to be killed to gain a boost in resources, nothing much to it. There are also the **faster fodder enemies**, being the **rider bandits**, who has a lower max hp, but move a lot faster forcing the player to uprgade their towers to defeat them in time or risk having the rider bandit chip away at the tower. The **shark bandit** is the only enemy unit that can path through the water, just like a fodder enemy but they can swim through water. The beefier enemies, in this case, **the beefy bandit**, provides a large amount of resources that are harder to obtain/generate slower to give players a slight boost when it comes to the ore resource. The boss enemy, **Boss Bandit**, provides a tower head on defeat to give players an advantage when proceeding into a new world. **(Note: The multiple worlds feature is not implemented, so the player will not progress into a new world, but will still keep the upgrades obtained from the boss.)**
