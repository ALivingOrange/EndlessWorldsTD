
/***************************************************************
* file: TowerPartInventoryEntryUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/02/2026
*
* purpose: Displays the name, quantity, and sprite
* of a crafted tower part inside the inventory menu.
*
****************************************************************/

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerPartInventoryEntryUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI partNameText;

    [SerializeField]
    private TextMeshProUGUI partQuantityText;

    [SerializeField]
    private Image partIcon;

    // function: setPart
    // purpose: Updates the displayed tower part
    // name, owned quantity, and sprite.
    public void setPart(string partName, int quantity, Sprite icon)
    {
        if (partNameText != null)
        {
            partNameText.text = partName;
        }

        if (partQuantityText != null)
        {
            partQuantityText.text = "×" + quantity;
        }

        if (partIcon != null)
        {
            partIcon.sprite = icon;
            partIcon.enabled = icon != null;
        }
    }
}
