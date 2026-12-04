/***************************************************************
* file: PartSelectionEntryUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/03/2026
*
* purpose: Displays tower part sprites in the placement
*          wheel, handles selection, and detects hovering
*          over tower components.
*
****************************************************************/

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PartSelectionEntryUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI partText;
    [SerializeField] private Button selectButton;
    [SerializeField] private Image partIcon;

    private TowerPartData towerPart;
    private Action<TowerPartData> onPartSelected;

    private static Action<TowerPartData> onHoverPart;
    private static Action onExitPartHover;

    // function: setHoverCallbacks
    // purpose: Connects wheel entries to tooltip callbacks.
    public static void setHoverCallbacks(
        Action<TowerPartData> hoverCallback,
        Action exitCallback)
    {
        onHoverPart = hoverCallback;
        onExitPartHover = exitCallback;
    }

    // function: setPart
    // purpose: Sets the tower component name, quantity,
    //          sprite, and selection callback.
    public void setPart(
        TowerPartData part,
        int quantity,
        Action<TowerPartData> selectionCallback)
    {
        towerPart = part;
        onPartSelected = selectionCallback;

        if (partText != null)
        {
            partText.text = part.getDisplayName() +
                            " (Owned: " + quantity + ")";
        }

        if (partIcon != null)
        {
            Sprite icon = part.getPartIcon();
            partIcon.sprite = icon;
            partIcon.enabled = icon != null;
        }
    }

    // function: Awake
    // purpose: Registers the selection button listener.
    private void Awake()
    {
        if (selectButton != null)
        {
            selectButton.onClick.AddListener(selectPart);
        }
    }

    // function: OnPointerEnter
    // purpose: Notifies the tooltip when the cursor
    //          hovers over a tower component.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (towerPart != null)
        {
            onHoverPart?.Invoke(towerPart);
        }
    }

    // function: OnPointerExit
    // purpose: Hides the tooltip when the cursor
    //          leaves a tower component.
    public void OnPointerExit(PointerEventData eventData)
    {
        onExitPartHover?.Invoke();
    }

    // function: selectPart
    // purpose: Notifies the placement controller of
    //          the selected tower component.
    private void selectPart()
    {
        if (towerPart != null && onPartSelected != null)
        {
            onPartSelected(towerPart);
        }
    }

    // function: OnDestroy
    // purpose: Removes the selection button listener.
    private void OnDestroy()
    {
        if (selectButton != null)
        {
            selectButton.onClick.RemoveListener(selectPart);
        }
    }
}
