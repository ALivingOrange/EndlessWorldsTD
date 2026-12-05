/***************************************************************
*file: SpriteAnim.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/04/2026
*
*purpose: Simple processor for one animation (e.g. walk, idle, attack)
*         since Unity's default takes a bit too much setup.
*
****************************************************************/
using System;
using UnityEngine;

[Serializable]
public class SpriteAnim
{
    public Sprite[] frames = new Sprite[0];
    public float[] durations = new float[0]; // seconds per frame
    public bool loop = true;

    public bool IsEmpty => frames == null || frames.Length == 0;

    // function: Duration
    // purpose: Seconds to show frame i. Defaults to 0.1 if missing
    public float Duration(int i)
    {
        float d = (durations != null && i < durations.Length) ? durations[i] : 0.1f;
        return Mathf.Max(d, 0.01f);
    }
}
