# Core Loop
[↑Index](../index.md) | [Technical](../technical/architecture.md)

**Related:** [Economy](systems/economy.md) · [Tower Construction](systems/tower-construction.md) · [Enemy Spawning & Difficulty](systems/enemy-spawning.md) · [Game Over & Scoring](systems/game-over-scoring.md)

### Run start
```mermaid
flowchart LR
    menu[Main menu] --> play[Play]
    play --> gen[World generates]
    gen --> place[Opening phase:<br/>place player base]
    place --> parts[Receive starter parts<br/>5 each: base / core / head]
```

### Moment-to-moment loop
```mermaid
flowchart LR
    read[Read spawn arrows] --> build[Build + orient towers]
    build --> path[Enemies path in]
    path --> kills[Kills drop<br/>resources / parts]
    kills --> craft[Craft parts]
    craft -->|build more| build
```

### Mid-term loop
```mermaid
flowchart LR
    subgraph Economy
        ext[Build extractors] --> income[Passive income]
        income --> defend[Defend extractors]
        defend -.-> ext
    end
    subgraph bosscycle [Boss cycle]
        alarm[Alarm] --> boss[Boss fight]
        boss --> drop[Part drop<br/>Roulette Head]
        drop --> tier[Difficulty tier up]
        tier -.->|next boss| alarm
    end
```

### Escalation signals
```mermaid
flowchart LR
    subgraph Spawning
        rate[Spawn rate + cap increase as boss approaches]
    end
    subgraph Bosses
        alarm[Huge alarm when a boss spawns] --> tier[Enemies become stronger after a boss dies]
    end
    subgraph Music
        calm[Calm] --> intense[Intense] --> bossm[Boss]
    end
```

### Fail state & restart
```mermaid
flowchart LR
    hp[Player base<br/>reaches 0 HP] --> over[Game over]
    over --> score[Score]
    score --> retry[Retry]
    score --> menu[Main menu]
    retry -.->|new run| start([Run start])
```
