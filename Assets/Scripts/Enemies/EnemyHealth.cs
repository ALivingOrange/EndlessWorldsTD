/***************************************************************
*file: EnemyHealth.cs
*authors: G. Valdiviez, Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 11/28/2026
*
*purpose: Keeps track of targetable enemies and their health.
*
****************************************************************/
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 15;

    // Every enemy currently alive in the scene. Readonly public access
    private static readonly List<EnemyHealth> active = new List<EnemyHealth>();
    public static IReadOnlyList<EnemyHealth> Active => active;
    // Note: This would need to be replaced with a list tied to the world if we
    // get around to the multi-world idea, but it's looking unlikely

    // function: OnEnable
    // Purpose: Runs when script is enabled. Adds this enemy to the registry of living enemies.
    void OnEnable()
    {
        active.Add(this);
    }

    // function: OnDisable
    // Purpose: Removes this enemy from the registry. Runs when the enemy is destroyed or disabled.
    void OnDisable()
    {
        active.Remove(this);
    }

    // function: TakeDamage()
    // Purpose: Called when a projectile collides with an enemy.
    //          Takes an integer from BulletPhysics.cs and subtracts it from the enemy's health pool.
    //          Once it hits 0 or less, the enemy is destroyed.
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
