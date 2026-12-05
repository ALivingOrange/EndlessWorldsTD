/***************************************************************
*file: CameraZoomer.cs
*author: (FILL THIS IN!)
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/04/2026
*
*purpose: (FILL THIS IN!)
*
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraZoom2D : MonoBehaviour
{
    DefaultControl defaultControl;
    private float mouseScrollY;
    private Camera camera;
    private float zoomTarget;

    [SerializeField]
    private float multiplier = 2f, minZoom = 1f, maxZoom = 10f, smoothTime = .1f;
    private float velocity = 0f;

    private void Awake()
    {
        camera = GetComponent<Camera>();

        defaultControl = new DefaultControl();

        defaultControl.Player.MouseScrollY.performed += x => mouseScrollY = x.ReadValue<float>();
    }

    private void Update()
    {
        zoomTarget -= mouseScrollY * multiplier;
        zoomTarget = Mathf.Clamp(zoomTarget, minZoom, maxZoom);
        camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, zoomTarget, ref velocity, smoothTime);

        /*
        if (mouseScrollY < 0)
        {
            Debug.Log("Scrolled Down");
        }

        if (mouseScrollY > 0)
        {
            Debug.Log("Scrolled Up");
        }
        */
    }

    void OnEnable()
    {
        defaultControl.Enable();
    }

    void OnDisable()
    {
        defaultControl.Disable();
    }
}

