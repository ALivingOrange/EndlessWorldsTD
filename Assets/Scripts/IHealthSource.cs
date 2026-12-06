/***************************************************************
*file: IHealthSource.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/05/2026
*
*purpose: Interface for things with health bars
*
****************************************************************/
using System;

public interface IHealthSource
{
    float CurHealth { get; }
    float MaxHealth { get; }
    event Action<float, float> HealthChanged; // current, max
}
