
/***************************************************************
* file: PartSelectionEntryUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/28/2026
*
* purpose: Displays a crafted tower component in the tower
*          placement selection list and handles selection.
****************************************************************/

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartSelectionEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI partText;
    [SerializeField] private Button selectButton;

    private TowerPartData towerPart;
    private Action<TowerPartData> onPartSelected;

    // function: setPart
    // purpose: Sets the component's name, quantity, and selection action.
    public void setPart(TowerPartData part, int quantity,
                        Action<TowerPartData> selectionCallback)
    {
        towerPart = part;
        onPartSelected = selectionCallback;

        partText.text = part.getDisplayName() +
                        " (Owned: " + quantity + ")";
    }

    // function: Awake
    // purpose: Registers the button click listener.
    private void Awake()
    {
        selectButton.onClick.AddListener(selectPart);
    }

    // function: selectPart
    // purpose: Notifies the placement controller of the selected part.
    private void selectPart()
    {
        if (towerPart != null && onPartSelected != null)
        {
            onPartSelected(towerPart);
        }
    }

    // function: OnDestroy
    // purpose: Removes the button listener when this entry is destroyed.
    private void OnDestroy()
    {
        if (selectButton != null)
        {
            selectButton.onClick.RemoveListener(selectPart);
        }
    }
}