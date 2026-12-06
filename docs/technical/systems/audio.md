# Audio
[↑Index](../../index.md) | [Design](../../design/audio.md)

**Related:** [Enemy Spawning](enemy-spawning.md) · [Game Manager](game-manager.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Scripts/MusicPlayer.cs` · `Assets/Scripts/UIClickSounds.cs` · `Assets/Resources/Music/` · `Assets/SoundEffects/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `MusicPlayer` (on GameManager): two AudioSources crossfading; clips loaded from `Resources/Music`; `SetMood`, `PlayBossAlarm`, `Stop`, `Mood`
- Mood drivers: `EnemySpawner.UpdateMusic`; stop on game over / main menu
- `UIButtonSound`: auto-hooks buttons; primary / secondary click
- One-shot SFX owners: `EnemyHealth` (hit), `EnemyAttack` (swoosh), `TowerHeadManager` (fire), `TowerPlacementUI` (construction), `EnemySpawner` (boss alarm)
- Volume fields; no mixer
- Adding a sound or track
