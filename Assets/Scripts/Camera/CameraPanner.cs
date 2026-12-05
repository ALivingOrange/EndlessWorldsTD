/***************************************************************
*file: CameraPanner.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/05/2026
*
*purpose: Allows the player to r-click + drag to move the camera around
*
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPanner : MonoBehaviour
{
    [SerializeField] private Vector2 minBounds = Vector2.zero;          // map bottom-left
    [SerializeField] private Vector2 maxBounds = new Vector2(160, 100); // map top-right

    private Camera cam;
    private Vector3 dragOrigin;


    // function: Awake
    // purpose: When this object becomes active, it gets the camera
    private void Awake() { cam = GetComponent<Camera>(); }

    // function: LateUpdate
    // purpose: Pans on r-click drag, then keeps view inside map
    private void LateUpdate()
    {
        if (Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (Mouse.current.rightButton.wasPressedThisFrame)
                dragOrigin = cam.ScreenToWorldPoint(mousePos);

            if (Mouse.current.rightButton.isPressed)
                transform.position += dragOrigin - cam.ScreenToWorldPoint(mousePos);
        }

        transform.position = Clamp(transform.position); // every frame so zoom-out respects bounds too
    }

    // function: Clamp
    // purpose: Keeps view edges inside map; centers if view is bigger than map
    private Vector3 Clamp(Vector3 pos)
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        pos.x = ClampAxis(pos.x, minBounds.x + halfW, maxBounds.x - halfW);
        pos.y = ClampAxis(pos.y, minBounds.y + halfH, maxBounds.y - halfH);
        return pos;
    }

    // function: ClampAxis
    // purpose: Clamps one axis, or centers it if range is inverted
    private static float ClampAxis(float v, float min, float max) =>
        min > max ? (min + max) * 0.5f : Mathf.Clamp(v, min, max);
}
