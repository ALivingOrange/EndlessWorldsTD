/***************************************************************
*file: ClickBehavior.cs
*author: J. Johnson
*class: CS 4700 – Game Development
*assignment: Endless Worlds TD
*date last modified: 11/21/2026
*
*purpose: Script that activates a function upon clicking a game object.
*
****************************************************************/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClickBehavior : MonoBehaviour
{
    public ExtractorManager popupManager;

    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    // function: Update
    // purpose: Every frame, polls for click (OnMouseDown doesn't work in newer InputSystem)
    private void Update()
    {
        if (col == null || Mouse.current == null || Camera.main == null)
            return;
        if (BasePlacement.BlocksInput)
            return;
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, -Camera.main.transform.position.z));
        if (!col.OverlapPoint(world))
            return;

        // Makes the popup appear on click
        ExtractorManager manager = popupManager != null ? popupManager : ExtractorManager.Popup;
        if (manager != null)
            manager.Appear(gameObject);
    }
}
