/***************************************************************
 * file: IEnemyTarget.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/01/2026
 *
 *purpose: Interface for all things that enemies can attack
 *
 ****************************************************************/
using System.Collections.Generic;
using UnityEngine;

public interface IEnemyTarget
{
    Vector3 Position { get; }
    bool IsAlive { get; }
    void TakeDamage(float damage);
}

// This class is a registry for tracking all IEnemyTargets, might move to its own file
// according to class C# standards
public static class EnemyTargets
{
    private static readonly List<IEnemyTarget> active = new List<IEnemyTarget>();
    public static IReadOnlyList<IEnemyTarget> Active => active;

    // Call from OnEnable and OnDisable
    public static void Register(IEnemyTarget d) { if (!active.Contains(d)) active.Add(d); }
    public static void Unregister(IEnemyTarget d) { active.Remove(d); }
}
