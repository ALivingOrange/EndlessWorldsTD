/***************************************************************
*file: EnemySpawner.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/01/2026
*
*purpose: Manages enemy spawns with a ramping rate and cap. Spawns a boss
*         once ramped up, slows while it lives, resets on its death.
*
****************************************************************/
using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // This class exists solely for the purpose of making assigning enemies in the editor easier
    // so I figured it's fine to not give it its own file.
    [Serializable]
    private class SpawnOption
    {
        public EnemyData data;
        public float weight = 1f;
        public float unlockAt = 0f; // ramp seconds before it can spawn
    }

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Transform[] spawnPoints; // empty = this object
    [SerializeField] private SpawnOption[] enemies;

    [Header("Ramp")]
    [SerializeField] private float baseInterval = 2f;
    [SerializeField] private float rampRate = 0.02f; // rate multiplier gained per second
    [SerializeField] private int baseMaxAlive = 10;
    [SerializeField] private float capPerSecond = 0.1f;

    [Header("Boss")]
    [SerializeField] private EnemyData bossData;
    [SerializeField] private float bossAt = 90f; // ramp seconds
    [SerializeField] private float bossSlowdown = 3f; // interval multiplier while boss lives

    private float ramp;
    private float timer;
    private bool bossActive;
    private EnemyHealth boss;

    private float Interval => baseInterval / (1f + ramp * rampRate) * (bossActive ? bossSlowdown : 1f);
    private int MaxAlive => baseMaxAlive + (int)(ramp * capPerSecond);

    // function: Update
    // purpose: Advances ramp, handles boss cycle, spawns when timer and cap allow
    void Update()
    {
        if (gridMap == null || !gridMap.IsReady) return;

        if (bossActive && boss == null) // boss died
        {
            bossActive = false;
            ramp = 0f;
        }

        ramp += Time.deltaTime;

        if (!bossActive && bossData != null && ramp >= bossAt)
        {
            boss = Spawn(bossData);
            bossActive = true;
        }

        timer -= Time.deltaTime;
        if (timer > 0f || EnemyHealth.Active.Count >= MaxAlive) return;

        timer = Interval;
        EnemyData pick = Pick();
        if (pick != null) Spawn(pick);
    }

    // function: Pick
    // purpose: Weighted random choice among unlocked enemies
    private EnemyData Pick()
    {
        float total = 0f;
        foreach (SpawnOption o in enemies)
            if (ramp >= o.unlockAt) total += o.weight;
        if (total <= 0f) return null;

        float roll = UnityEngine.Random.value * total;
        EnemyData last = null;
        foreach (SpawnOption o in enemies)
        {
            if (ramp < o.unlockAt) continue;
            last = o.data;
            roll -= o.weight;
            if (roll <= 0f) break;
        }
        return last;
    }

    // function: Spawn
    // purpose: Creates an enemy of the given type at a random spawn point
    private EnemyHealth Spawn(EnemyData data)
    {
        Vector3 pos = spawnPoints.Length > 0
            ? spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position
            : transform.position;

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity, gridMap.transform.parent);



        enemy.GetComponent<EnemyMovement>().Initialize(gridMap, data);
        enemy.GetComponent<EnemyAttack>().Initialize(data);

        // EnemyHealth needs to be returned for Boss HP tracking so it's put in a variable
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        health.Initialize(data);
        return health;
    }
}
