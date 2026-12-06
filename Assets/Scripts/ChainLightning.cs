/***************************************************************
*file: ChainLightning.cs
*author: G. Valdiviez
*class: CS 4700 – Game Development
*assignment: Final Program
*
*purpose: Handles Lightning elemental damage by chaining damage between nearby enemies.
*
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

public static class ChainLightning
{
    // Maximum number of chains (additional enemies that could be hit)
    private const int MAX_CHAINS = 2;

    // Maximum distance between chained enemies
    private const float CHAIN_RANGE = 3f;

    // Modifier of base damage for chained enemies
    private const float CHAIN_DAMAGE_MULTIPLIER = 0.5f;

    // Arc visual settings
    private const float ARC_DURATION = 0.15f;
    private const float ARC_WIDTH = 0.08f;
    private const float ARC_JITTER = 0.2f;
    private const int ARC_SEGMENTS = 6;
    private static Material arcMaterial;

    // function: SpawnArc
    // Purpose: Draws a brief jagged line between two enemies
    private static void SpawnArc(Vector3 from, Vector3 to)
    {
        if (arcMaterial == null)
        {
            arcMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        GameObject arc = new GameObject("ChainLightningArc");
        LineRenderer line = arc.AddComponent<LineRenderer>();
        line.material = arcMaterial;
        line.useWorldSpace = true;
        line.startWidth = ARC_WIDTH;
        line.endWidth = ARC_WIDTH;
        line.startColor = new Color(1f, 1f, 0.5f);
        line.endColor = new Color(0.6f, 0.8f, 1f);
        line.sortingOrder = 100;
        line.positionCount = ARC_SEGMENTS + 1;

        for (int i = 0; i <= ARC_SEGMENTS; i++)
        {
            Vector3 point = Vector3.Lerp(from, to, (float)i / ARC_SEGMENTS);
            if (i > 0 && i < ARC_SEGMENTS)
            {
                point += (Vector3)(Random.insideUnitCircle * ARC_JITTER);
            }
            point.z = from.z;
            line.SetPosition(i, point);
        }

        Object.Destroy(arc, ARC_DURATION);
    }

    // function: FindNearestEnemy
    // Purpose: Acts as a special tracking system for lightning projectiles on contact.
    //          Takes in a HashSet of enemies to avoid to prevent multiple chains on a single enemy, and the currently targeted enemy
    //          We find all nearby enemies (Collider2D's) and determine which is the closest to chain to.
    private static EnemyHealth FindNearestEnemy(EnemyHealth currentEnemy, HashSet<EnemyHealth> hitEnemies)
    {
        EnemyHealth nearestEnemy = null;
        float nearestDistance = CHAIN_RANGE;

        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(currentEnemy.transform.position, CHAIN_RANGE);

        foreach (Collider2D collider in nearbyColliders)
        { 
            EnemyHealth enemy = collider.GetComponentInParent<EnemyHealth>();

            if (enemy == null || hitEnemies.Contains(enemy))
            {
                continue;
            }

            float distance = Vector2.Distance(currentEnemy.transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    // function: Trigger
    // Purpose: How we start the lightning chain.
    //          Avoiding damaging the initial enemy again, will chain damage to up to 2 nearby enemies for baseDamage * CHAIN_DAMAGE_MULTIPLIER
    public static void Trigger(EnemyHealth initialEnemy, float originalDamage, HashSet<EnemyHealth> excludedEnemies = null)
    {
        if (initialEnemy == null)
        {
            return;
        }

        HashSet<EnemyHealth> hitEnemies = excludedEnemies != null ? new HashSet<EnemyHealth>(excludedEnemies) : new HashSet<EnemyHealth>();

        hitEnemies.Add(initialEnemy);

        EnemyHealth currentEnemy = initialEnemy;

        for (int i = 0; i < MAX_CHAINS; i++)
        {
            EnemyHealth nextEnemy = FindNearestEnemy(currentEnemy, hitEnemies);

            if (nextEnemy == null)
            {
                return;
            }

            SpawnArc(currentEnemy.transform.position, nextEnemy.transform.position);
            nextEnemy.TakeDamage(originalDamage * CHAIN_DAMAGE_MULTIPLIER);

            hitEnemies.Add(nextEnemy);

            if (excludedEnemies != null)
            {
                excludedEnemies.Add(nextEnemy);
            }

            currentEnemy = nextEnemy;
        }
    }
}
