/***************************************************************
*file: UIClickSounds.cs
*author: Andrew Fincher
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/05/2026
*
*purpose: (FILL THIS IN!)
*
****************************************************************/


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class UIButtonSound : MonoBehaviour
{
    [Header("UI Sounds")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip secondaryClickSound;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;

    private AudioSource audioSource;
    private HashSet<Button> hookedButtons = new HashSet<Button>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        HookButtons();
    }

    private void HookButtons()
    {
        Button[] buttons = FindObjectsOfType<Button>(true);

        foreach (Button button in buttons)
        {
            if (button != null && hookedButtons.Add(button))
            {
                button.onClick.AddListener(PlayClick);
            }
        }
    }

    private void PlayClick()
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound, volume);
        }
    }

    public void PlaySecondaryClick()
    {
        if (secondaryClickSound != null)
        {
            audioSource.PlayOneShot(secondaryClickSound, volume);
        }
    }

    private void OnDestroy()
    {
        foreach (Button button in hookedButtons)
        {
            if (button != null)
            {
                button.onClick.RemoveListener(PlayClick);
            }
        }
    }
}
