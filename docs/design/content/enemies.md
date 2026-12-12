# Enemies
[↑Index](../../index.md) | [Technical: Enemy Data](../../technical/content/enemy-data.md) | [Technical: Enemies](../../technical/systems/enemies.md)

**Related:** [Enemy Spawning & Difficulty](../systems/enemy-spawning.md) · [Combat](../systems/combat.md) · [Worlds](worlds.md)

- Design roles: standard, tank, fast, swimmer, boss
- Catalogue (HP, speed, attack range / damage / cooldown, drop):
  - Basic Bandit: 15, 5, 5 / 1 / 1.5 s, 8 Wood
    - Fodder enemy, easy to kill
  - Beefy Bandit: 60, 3, 4 / 3 / 2.5 s, 20 Ore
    - Harder to kill enemy, but drops precious ore
  - Rider Bandit: 10, 9, 3 / 1 / 1.2 s, 4 Crystals
    - Similar to the basic fodder bandit, except moves faster -> reaches tower fast, allows for the player's tower to take chip damage
  - Shark Bandit (swims): 20, 6, 3 / 4 / 5 s, 8 Crystals
    - The only enemy unit that can swim, quicker paths since they can move through the water terrain
  - Boss Bandit: 600, 2, 6 / 10 / 3 s, 100 Ore + Roulette Head
    - On defeat, drops a special tower head
- Behavior: Path to the base by terrain cost (Dijkstra's Algorithm)
  -  Swimmers (Shark Bandits) use water to traverse to the base
  -  All will stop to attack any target in range, i.e. towers, resource points, etc.
- Boss is big, slow, and has a health bar to stand out. Also purple
- All enemies have walk and attack animations.
