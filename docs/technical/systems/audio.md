# Audio

[↑Index](../../index.md) | [Design](../../design/audio.md)

**Related:** [Enemy Spawning](enemy-spawning.md) · [Game Manager](game-manager.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Scripts/MusicPlayer.cs` · `Assets/Scripts/UIClickSounds.cs` · `EnemyAttack.cs` · `EnemyHealth.cs` · `TowerPlacementUI.cs` · `TowerHeadManager.cs` · `EnemySpawner.cs` · `Assets/Resources/Music/` · `Assets/SoundEffects/`


## Overview

The audio system handles the background music and sound effects used throughout the game. It uses Unity AudioSources and AudioClips to provide audio feedback for UI interactions, enemy actions, tower construction, and combat.

The system separates background music from individual sound effects. `MusicPlayer` manages background music and its transitions, while the other gameplay scripts play sounds when their corresponding actions occur.

## Background Music

`MusicPlayer` is attached to the GameManager and manages three background music tracks: Calm, Intense, and Boss. The audio clips are loaded from the `Resources/Music` folder.

The system uses two AudioSources to crossfade between tracks. When the music changes, the next track fades in while the previous one fades out. The default crossfade time is 1.25 seconds. Music playback uses unscaled time, allowing transitions to continue even when gameplay is paused.

The three tracks are assigned to the following moods:

| Mood | Music track |
|---|---|
| Calm | `heartfollowed` |
| Intense | `heartpursued` |
| Boss | `heartattacked` |

## Music Mood Changes

`EnemySpawner.UpdateMusic()` determines which music mood should play based on the number of active enemies compared to the current enemy limit.

Intense music begins when the active enemy count reaches at least 50% of the current limit. When the count drops below 30%, the system can begin returning to Calm music. Intense music also remains active for at least 10 seconds after its last trigger, preventing frequent changes when the enemy count fluctuates.

When a boss is active, the system switches to Boss music instead. `GameManager` stops the music when returning to the main menu or entering the Game Over state.

## Boss Alarm

When a boss spawns, `EnemySpawner` passes the assigned alarm sound and its volume to `MusicPlayer.PlayBossAlarm()`.

The current music quickly fades out before the alarm plays. Once the alarm finishes, the system starts the Boss music track. If no alarm clip is assigned, the system transitions directly to Boss music.

This keeps the boss warning and music transition together in `MusicPlayer` rather than requiring the enemy spawning system to manage audio playback itself.

## MusicPlayer Functions

`MusicPlayer` provides public methods and a property for controlling music playback.

- `SetMood(MusicMood mood)` changes the current music mood and starts the appropriate track.
- `PlayBossAlarm(AudioClip alarm, float alarmVolume = 1f)` plays the boss warning before transitioning to Boss music.
- `Stop()` immediately stops the background music and any active boss alarm.
- `Mood` provides access to the current music mood.

The `MusicMood` enum contains `None`, `Calm`, `Intense`, and `Boss`. The `None` state represents when no background music is playing.

## UI Sounds

`UIClickSounds.cs` contains the `UIButtonSound` component, which automatically finds UI buttons present in the scene at startup and connects them to the primary click sound. It also provides a secondary click sound that can be triggered separately through `PlaySecondaryClick()`.

The component uses an AudioSource attached to its GameObject to play the assigned clips. It finds inactive buttons as well as active ones. When the component is destroyed, it removes the click listeners it added.

## Gameplay Sound Effects

Individual gameplay scripts handle the sound effects associated with their actions.

`EnemyAttack.cs` plays an attack swoosh when an enemy attacks, while `EnemyHealth.cs` plays a hit sound when an enemy takes damage. Both scripts create temporary AudioSources to play their assigned clips. These sources use 2D audio playback and their GameObjects are destroyed after the sound finishes playing.

`TowerHeadManager.cs` plays the tower firing sound when a tower attacks. It also uses a temporary AudioSource for playback.

`TowerPlacementUI.cs` handles construction audio. Placing a Base plays a hammer sound, attaching a Core randomly selects between two screw-gun sounds, and confirming the completed tower's orientation plays the completion sound. These sounds use the assigned construction AudioSource.

## Audio Configuration

Sound clips and volume settings are assigned through the Unity Inspector. Each gameplay script has its own audio fields, allowing individual sounds to be configured without changing the overall music system.

Some of the main audio settings include:

| Script | Inspector settings |
|---|---|
| `MusicPlayer` | Music volume, crossfade time, and alarm fade time. |
| `UIButtonSound` | Primary click, secondary click, and click volume. |
| `EnemySpawner` | Boss alarm clip, alarm volume, and music mood thresholds. |
| `EnemyAttack` | Attack clip and attack volume. |
| `EnemyHealth` | Hit clip and hit volume. |
| `TowerHeadManager` | Tower attack clip and attack volume. |
| `TowerPlacementUI` | Construction AudioSource, hammer, screw-gun, and completion clips. |

The default music volume is 1, the crossfade time is 1.25 seconds, and the boss alarm fade time is 0.3 seconds. The UI click volume defaults to 0.7. Individual enemy and tower sound volumes are configured separately.

The project currently uses Unity AudioSources directly and does not have a separate Audio Mixer. Volume is controlled through the individual audio components and their serialized settings.

## Adding Sounds and Music

To add a sound effect, assign the AudioClip to the script responsible for the corresponding gameplay action. For example, enemy attack sounds belong in `EnemyAttack.cs`, damage sounds belong in `EnemyHealth.cs`, and construction sounds are assigned through `TowerPlacementUI.cs`.

To add another background music track, place the audio file in `Assets/Resources/Music/` and update `MusicPlayer` to load the clip and associate it with the appropriate mood.

Keeping audio playback connected to the scripts responsible for each action makes it easier to add or replace sounds without changing unrelated gameplay systems.
