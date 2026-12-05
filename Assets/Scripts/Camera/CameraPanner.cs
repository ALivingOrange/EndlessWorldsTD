/***************************************************************
*file: CameraPanner.cs
*author: (FILL THIS IN!)
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/02/2026
*
*purpose: (FILL THIS IN!)
*
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPanner : MonoBehaviour
{
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Camera cam;
    private Vector3 dragOrigin;


    // function: Awake
    // purpose: When this object starts doing stuff it gets the camera
    private void Awake() { cam = GetComponent<Camera>(); }

    private void LateUpdate()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        if (Mouse.current.rightButton.wasPressedThisFrame)
            dragOrigin = cam.ScreenToWorldPoint(mousePos);

        if (Mouse.current.rightButton.isPressed)
        {
            Vector3 newPos = transform.position + (dragOrigin - cam.ScreenToWorldPoint(mousePos));

            newPos.x = Mathf.Clamp(newPos.x, minBounds.x, maxBounds.x);
            newPos.y = Mathf.Clamp(newPos.y, minBounds.y, maxBounds.y);
            newPos.z = transform.position.z; // Z shouldn't change
            transform.position = newPos;
        }
    }
}
