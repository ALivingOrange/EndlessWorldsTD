/***************************************************************
*file: CameraZoomer.cs
*author: J. Johnson
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/04/2026
*
*purpose: Reads the scroll wheel to zoom the camera in and out
*         within bounds.
****************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private ZoomInput defaultControl;
    private float mouseScrollY;

    private Camera camera;
    private float zoomTarget;
    [SerializeField]
    private float multiplier = 2f, minZoom = 1f, maxZoom = 10f, smoothTime = .1f; // multiplier is zoom speed, min zoom is how close it can get, max is how far, smoothTime smooths the transition between zooms
    private float velocity = 0f;

    private void Awake()
    {
        defaultControl = new ZoomInput();
        defaultControl.Player.MouseScrollY.performed += x => mouseScrollY = x.ReadValue<float>();

        camera = GetComponent<Camera>();
        zoomTarget = camera.orthographicSize;
    }

    private void Update()
    {
        zoomTarget -= mouseScrollY * multiplier;
        zoomTarget = Mathf.Clamp(zoomTarget, minZoom, maxZoom);
        camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, zoomTarget, ref velocity, smoothTime);

        /*
        if (mouseScrollY > 0)
        {
            Debug.Log("Up");
        }
        if (mouseScrollY < 0)
        {
            Debug.Log("Down");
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
