# Audio
[↑Index](../../index.md) | [Design](../../design/audio.md)

**Related:** [Enemy Spawning](enemy-spawning.md) · [Game Manager](game-manager.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Scripts/MusicPlayer.cs` · `Assets/Scripts/UIClickSounds.cs` · `EnemyAttack.cs` · `EnemyHealth.cs` · `TowerPlacementUI.cs` · `TowerHeadManager.cs` · `EnemySpawner.cs` · `Assets/Resources/Music/` · `Assets/SoundEffects/`

## Overview

The sound system handles the sound effects used throughout the game. It uses Unity AudioSources and AudioClips to provide audio feedback for UI interactions, enemy actions, tower construction, and combat.

These sounds help make gameplay actions easier to recognize and give the player feedback when interacting with different parts of the game.

## Responsibilities

The sound system plays sounds for UI interactions, enemy attacks and damage, tower construction, and tower attacks. It also connects the boss spawn alarm to the existing background music system.

## UI Sounds

`UIClickSounds.cs` contains the `UIButtonSound` component, which connects UI buttons to their assigned click sounds. It supports a primary click sound and a secondary sound that can be triggered separately.

The sound clips and volume settings are assigned through the Unity Inspector.

## Enemy Sounds

Enemy audio is handled by the enemy scripts. `EnemyAttack.cs` plays an attack swoosh when an enemy attacks, while `EnemyHealth.cs` plays a hit sound when an enemy takes damage.

Both scripts use temporary AudioSources to play their assigned sound effects. These audio objects are destroyed after playback finishes.

## Tower Sounds

`TowerPlacementUI.cs` handles the sounds played during tower construction. Placing a Base plays a hammer sound, selecting a Core plays one of two randomly selected screw-gun sounds, and completing the Head plays a completion sound.

`TowerHeadManager.cs` handles the tower attack sound, playing it when the tower fires. These sounds provide feedback for both constructing and using towers.

## Music and Boss Audio

`MusicPlayer.cs` manages the game's existing background music and transitions between Calm, Intense, and Boss tracks.

When a boss spawns, `EnemySpawner.cs` passes the boss alarm sound to `MusicPlayer.cs`. The current music fades out, the alarm plays, and the system transitions to boss music afterward.

The boss alarm connects the enemy spawning system with the existing music system without requiring the enemy spawner to manage the music transitions itself.

## Data Flow and Connections

`UIButtonSound` connects to UI buttons and plays their assigned click sounds. `EnemyAttack.cs` and `EnemyHealth.cs` trigger audio during combat, while `TowerPlacementUI.cs` and `TowerHeadManager.cs` handle construction and tower attack sounds.

`EnemySpawner.cs` communicates with `MusicPlayer.cs` to trigger the boss alarm. Sound effect clips and volume settings are assigned through the Unity Inspector, while the existing background music tracks are loaded by `MusicPlayer.cs` from the Resources folder.

## Maintaining and Extending the Sound System

Additional sound effects can be integrated into the scripts responsible for the corresponding gameplay actions. For example, a new enemy sound would be connected to the appropriate enemy behavior.

## Implementation Notes

- `MusicPlayer` is attached to GameManager, crossfades between calm and intense music but plays Boss at full blast after alarm. Accessed with public funcitons: `SetMood`, `PlayBossAlarm`, `Stop`, `Mood`
- Volume is set per component through Inspector fields, no AudioMixer
