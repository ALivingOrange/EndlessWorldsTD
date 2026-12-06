# Sound System

The sound system handles the sound effects used throughout the game. It uses Unity AudioSources and AudioClips to provide audio feedback for UI interactions, enemy actions, tower construction, and combat.

## Responsibilities

- Play sounds when players interact with the UI.
- Play sounds when enemies attack or take damage.
- Provide audio feedback during tower construction and attacks.
- Connect the boss spawn alarm to the existing music system.

## UI Sounds

`UIClickSounds.cs` contains the `UIButtonSound` component, which connects UI buttons to their assigned click sounds. It supports a primary click sound and a secondary sound that can be triggered separately.

## Enemy Sounds

`EnemyAttack.cs` plays an attack swoosh when an enemy attacks, while `EnemyHealth.cs` plays a hit sound when an enemy takes damage. Both scripts use temporary AudioSources that are destroyed after playback.

## Tower Sounds

`TowerPlacementUI.cs` handles tower construction sounds. Placing a Base plays a hammer sound, selecting a Core plays one of two randomly selected screw-gun sounds, and completing the Head plays a completion sound.

`TowerHeadManager.cs` handles the tower attack sound, playing it when the tower fires.

## Music and Boss Audio

`MusicPlayer.cs` manages the existing background music and transitions between Calm, Intense, and Boss tracks.

When a boss spawns, `EnemySpawner.cs` passes the boss alarm sound to `MusicPlayer.cs`. The alarm plays before the system transitions to boss music.

## Connections to Other Systems

`UIButtonSound` connects to UI buttons, while `EnemyAttack.cs` and `EnemyHealth.cs` trigger sounds during combat. `TowerPlacementUI.cs` and `TowerHeadManager.cs` handle construction and tower attack audio.

`EnemySpawner.cs` communicates with `MusicPlayer.cs` to trigger the boss alarm. Sound effects are assigned through the Unity Inspector, while background music tracks are loaded from the Resources folder.
