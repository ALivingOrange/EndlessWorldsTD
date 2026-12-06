# Core Loop
[↑Index](../index.md) | [Technical](../technical/architecture.md)

**Related:** [Economy](systems/economy.md) · [Tower Construction](systems/tower-construction.md) · [Enemy Spawning & Difficulty](systems/enemy-spawning.md) · [Game Over & Scoring](systems/game-over-scoring.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Run start
- Main menu → Play → world generates → opening phase: place player base → receive starter parts (5 each of starter base/core/head)

### Moment-to-moment loop
- Read spawn arrows → build + orient towers → enemies path in → kills drop resources/parts → craft parts → build more
- Loop diagram (Mermaid)

### Mid-term loop
- Build extractors for passive income, then defend them
- Boss cycle: alarm → boss fight → part drop (Roulette Head) → difficulty tier up

### Escalation signals
- Spawn rate and cap ramp; boss tiers; calm → intense → boss music

### Fail state & restart
- Player base reaches 0 HP → game over → score → retry or main menu

### Pacing
- Targets live in [Balance & Pacing](systems/balance.md)

### Meta loop (planned)
- Multiple worlds, unlocks; see [Progression](systems/progression.md)
