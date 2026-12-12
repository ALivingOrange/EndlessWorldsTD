# Camera
[↑Index](../../index.md) | [Design](../../design/controls.md)

**Related:** [Input](input.md) · [World Rendering](world-rendering.md)

**Source:** `Assets/Scripts/Camera/` · `Assets/Settings/ZoomInput.inputactions` · `Assets/Prefabs/DefaultCamera.prefab`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `CameraPanner`: right-drag pan; clamp to bounds; centers when view exceeds map; bounds hard-coded
- `CameraZoom` (file `CameraZoomer.cs`): generated `ZoomInput`; orthographic size with SmoothDamp; speed / min / max / smoothing fields
- Pixel Perfect Camera must stay off
- `DefaultCamera` prefab
- Right mouse shared with construction cancel

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

The camera works via Unity's new Input System. An input of scrolling the mouse up or down correlates to the code zooming in or out. Zooming works via changing the camera's orthographic size with parameters in serialized fields that allow the speed of zooming, minimum zoom, maximum zoom, and smoothing multiplier to be changed.
Only adds one file, CameraZoomer, which is placed directly into the Camera in the scene. Remember to turn off the pixel perfect camera.
