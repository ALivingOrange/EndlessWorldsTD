/***************************************************************
* file: TowerRangePreview.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/02/2026
*
* purpose: Displays the tower's attack range and vision
*          angle while the player selects its orientation.
*          Draws a circular preview for 360-degree attacks
*          and a cone for directional attacks.
*
****************************************************************/

using UnityEngine;

public class TowerRangePreview : MonoBehaviour
{
    [SerializeField] private int segments = 60;
    [SerializeField] private float lineWidth = 0.08f;

    private TowerBaseManager tower;
    private LineRenderer lineRenderer;

    // function: Awake
    // purpose: Creates and configures the LineRenderer.
    private void Awake()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;
        lineRenderer.widthMultiplier = lineWidth;
        lineRenderer.startColor = Color.cyan;
        lineRenderer.endColor = Color.cyan;
        lineRenderer.sortingOrder = 100;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            lineRenderer.material = new Material(shader);
        }

        lineRenderer.enabled = false;
    }

    // function: showPreview
    // purpose: Displays the range preview for the selected tower.
    public void showPreview(TowerBaseManager targetTower)
    {
        tower = targetTower;

        lineRenderer.enabled = tower != null;
    }

    // function: hidePreview
    // purpose: Hides the range preview after placement.
    public void hidePreview()
    {
        tower = null;

        lineRenderer.enabled = false;
    }

    // function: LateUpdate
    // purpose: Updates the preview's range and direction
    //          as the player rotates the tower head.
    private void LateUpdate()
    {
        if (tower == null || !lineRenderer.enabled)
        {
            return;
        }

        float range = tower.GetPreviewRange();

        float angle = Mathf.Clamp(
            tower.GetPreviewAngle(),
            0f,
            360f
        );

        if (range <= 0f)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        Vector3 center = tower.transform.position;
        center.z = -0.1f;

        Vector2 facing = tower.GetVisionDirection().normalized;

        float baseAngle =
            Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;

        // Draw a circular preview for 360-degree attacks.
        if (angle >= 359.9f)
        {
            lineRenderer.loop = true;
            lineRenderer.positionCount = segments;

            for (int i = 0; i < segments; i++)
            {
                float theta =
                    i * 360f / segments * Mathf.Deg2Rad;

                lineRenderer.SetPosition(
                    i,
                    center + new Vector3(
                        Mathf.Cos(theta) * range,
                        Mathf.Sin(theta) * range,
                        0f
                    )
                );
            }
        }
        // Draw a cone for directional attacks.
        else
        {
            lineRenderer.loop = false;
            lineRenderer.positionCount = segments + 3;

            lineRenderer.SetPosition(0, center);

            for (int i = 0; i <= segments; i++)
            {
                float theta = (
                    baseAngle - angle / 2f
                    + i * angle / segments
                ) * Mathf.Deg2Rad;

                lineRenderer.SetPosition(
                    i + 1,
                    center + new Vector3(
                        Mathf.Cos(theta) * range,
                        Mathf.Sin(theta) * range,
                        0f
                    )
                );
            }

            lineRenderer.SetPosition(
                segments + 2,
                center
            );
        }
    }
}
