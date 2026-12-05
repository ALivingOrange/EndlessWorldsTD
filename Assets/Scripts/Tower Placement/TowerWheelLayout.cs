/***************************************************************
* file: TowerWheelLayout.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/03/2026
*
* purpose: Arranges available tower part selection buttons
*          around a circular wheel in the placement menu.
*
****************************************************************/

using UnityEngine;

public class TowerWheelLayout : MonoBehaviour
{
    [Header("Wheel Settings")]
    [SerializeField] private float radius = 95f;

    [SerializeField] private float entryWidth = 65f;

    [SerializeField] private float entryHeight = 65f;

    // function: GetRequiredRadius
    // purpose: Returns the outer radius of the wheel,
    //          including the selection buttons.
    public float GetRequiredRadius()
    {
        float halfWidth = entryWidth * 0.5f;
        float halfHeight = entryHeight * 0.5f;

        return radius + Mathf.Max(halfWidth, halfHeight);
    }

    // function: LateUpdate
    // purpose: Positions the tower part entries around
    //          the wheel after they are generated.

    // function: LateUpdate
    // purpose: Arranges tower part icons around the wheel
    //          while keeping SelectionTitle in the center.
    private void LateUpdate()
    {
        int count = 0;

        // Count only tower part selection entries.
        foreach (Transform child in transform)
        {
            if (child.GetComponent<PartSelectionEntryUI>() != null)
            {
                count++;
            }
        }

        if (count == 0)
        {
            return;
        }

        int index = 0;

        foreach (Transform child in transform)
        {
            // Ignore SelectionTitle and other UI elements.
            if (child.GetComponent<PartSelectionEntryUI>() == null)
            {
                continue;
            }

            RectTransform entry = child as RectTransform;

            if (entry == null)
            {
                continue;
            }

            float angle =
                (90f - index * 360f / count) * Mathf.Deg2Rad;

            entry.anchorMin = new Vector2(0.5f, 0.5f);
            entry.anchorMax = new Vector2(0.5f, 0.5f);
            entry.pivot = new Vector2(0.5f, 0.5f);

            entry.sizeDelta = new Vector2(
                entryWidth,
                entryHeight
            );

            entry.anchoredPosition = new Vector2(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius
            );

            index++;
        }
    }
}