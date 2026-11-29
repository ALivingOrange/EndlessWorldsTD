/***************************************************************
*file: EnemySpawner.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 11/28/2026
*
*purpose: Barebones test spawner. Spawns one enemy prefab at this
*         object's position every spawnInterval seconds once the
*         GridMap has its flow fields ready.
*
****************************************************************/
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private GridMap gridMap;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxAlive = 20;

    private float timer;

    // function: Update
    // purpose: Called every frame when the script is active.
    //          Counts down and spawns an enemy when the timer runs out,
    //          if map ready and not at max amount
    void Update()
    {
        if (gridMap == null || !gridMap.IsReady) return;

        timer -= Time.deltaTime;
        if (timer > 0f || EnemyHealth.Active.Count >= maxAlive) return;

        timer = spawnInterval;
        Spawn();
    }

    // function: Spawn
    // purpose: Creates one enemy and gives it its map and data.
    private void Spawn()
    {
        GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity, gridMap.transform.parent);
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (movement != null)
        {
            movement.Initialize(gridMap, enemyData);
            health.Initialize(enemyData);
        }
    }
}
