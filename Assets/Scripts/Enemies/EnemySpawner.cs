/***************************************************************
*file: EnemySpawner.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/05/2026
*
*purpose: Manages enemy spawns with a ramping rate and cap. Spawns a boss
*         once ramped up, slows while it lives, resets on its death and
*         opens a new spawn point. Each boss kill permanently raises
*         enemy HP, spawn rate and cap. Shows an arrow on each spawn point.
*
*         Also picks the music mood (calm / intense / boss)
*         since those are determined by active enemies.
*
****************************************************************/
using System;
using System.Collections.Generic;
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
    [SerializeField] private AudioClip bossSpawnSound;
    [SerializeField, Range(0f, 1f)] private float bossSpawnVolume = 1f;

    [Header("Boss Kill Scaling")]
    [SerializeField] private float healthPerTier = 0.5f; // +50% enemy HP
    [SerializeField] private float ratePerTier = 0.25f; // +25% spawn rate
    [SerializeField] private int capPerTier = 3; // +3 max alive

    [Header("Music")]
    [SerializeField] private float intenseOnFill = 0.5f; // alive:spawn cap ratio for intense music
    [SerializeField] private float intenseOffFill = 0.3f; // below this, intense starts winding down
    [SerializeField] private float intenseHold = 10f; // min seconds intense stays after last trigger

    [Header("Indicators")]
    [SerializeField] private int arrowScale = 2; // whole numbers keep pixels crisp
    [SerializeField] private int arrowSortingOrder = 4; // under enemies (5)

    private float ramp;
    private float timer;
    private bool bossActive;
    private EnemyHealth boss;
    private int tier; // bosses killed
    private float intenseUntil;
    private readonly List<SpawnIndicator> indicators = new List<SpawnIndicator>();

    private float Interval => baseInterval / (1f + ramp * rampRate) / (1f + tier * ratePerTier)
                              * (bossActive ? bossSlowdown : 1f);
    private int MaxAlive => baseMaxAlive + (int)(ramp * capPerSecond) + tier * capPerTier;
    private float HealthMult => 1f + tier * healthPerTier;

    // function: OnEnable
    // purpose: Rebuilds arrows whenever the map's spawn points change
    void OnEnable()
    {
        if (gridMap == null) return;
        gridMap.SpawnsChanged += RebuildIndicators;
        if (gridMap.IsReady) RebuildIndicators();
    }

    // function: OnDisable
    // purpose: Unsubscribes from the map
    void OnDisable()
    {
        if (gridMap != null) gridMap.SpawnsChanged -= RebuildIndicators;
    }

    // function: Update
    // purpose: Advances ramp, handles boss cycle, spawns when timer and cap allow
    void Update()
    {
        if (gridMap == null || !gridMap.IsReady || gridMap.SpawnCells.Count == 0) return;

        if (bossActive && boss == null) // boss died
        {
            bossActive = false;
            ramp = 0f;
            tier++;
            gridMap.AddSpawn();
        }

        ramp += Time.deltaTime;

        if (!bossActive && bossData != null && ramp >= bossAt)
        {
            boss = Spawn(bossData);
            bossActive = true;
            MusicPlayer music = ActiveMusic();
            if (music != null) music.PlayBossAlarm(bossSpawnSound, bossSpawnVolume);
        }

        UpdateMusic();

        timer -= Time.deltaTime;
        if (timer > 0f || EnemyHealth.Active.Count >= MaxAlive) return;

        timer = Interval;
        EnemyData pick = Pick();
        if (pick != null) Spawn(pick);
    }

    // function: UpdateMusic
    // purpose: Boss while boss lives, otherwise determines whether it should be intense or calm
    private void UpdateMusic()
    {
        MusicPlayer music = ActiveMusic();
        if (music == null) return;

        bool intense = music.Mood == MusicMood.Intense;
        float fill = EnemyHealth.Active.Count / (float)MaxAlive;
        bool trigger = fill >= intenseOnFill || (intense && fill > intenseOffFill);

        if (trigger) intenseUntil = Time.time + intenseHold;

        if (bossActive) music.SetMood(MusicMood.Boss);
        else music.SetMood(Time.time < intenseUntil ? MusicMood.Intense : MusicMood.Calm);
    }

    // function: ActiveMusic
    // purpose: Returns MusicPlayer, or null on game over / main menu
    private MusicPlayer ActiveMusic()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.CurrentState == GameState.GameOver
            || gm.CurrentState == GameState.MainMenu) return null; // spawner can still tick before scene unloads
        return gm.Music;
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
        int index = UnityEngine.Random.Range(0, gridMap.SpawnCells.Count);
        Vector3 pos = gridMap.CellToScene(gridMap.SpawnCells[index]);
        if (index < indicators.Count) indicators[index].Flash();

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity, gridMap.transform.parent);

        enemy.GetComponent<EnemyMovement>().Initialize(gridMap, data);
        enemy.GetComponent<EnemyAttack>().Initialize(data);

        // EnemyHealth needs to be returned for Boss HP tracking so it's put in a variable
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        health.Initialize(data, HealthMult);
        enemy.GetComponent<EnemyAnimator>().Initialize(data); // after health sets static sprite
        return health;
    }

    // function: RebuildIndicators
    // purpose: One arrow per spawn point, pointing away from the map edge it's on
    //   (diagonal in corners). Index matches gridMap.SpawnCells so Spawn can flash the right one.
    private void RebuildIndicators()
    {
        foreach (SpawnIndicator ind in indicators)
            if (ind != null) Destroy(ind.gameObject);
        indicators.Clear();

        foreach (Vector2Int cell in gridMap.SpawnCells)
        {
            Vector3 pos = gridMap.CellToScene(cell);
            Vector2 dir = Vector2.zero;
            if (cell.x == 0) dir.x += 1f;
            if (cell.x == gridMap.Width - 1) dir.x -= 1f;
            if (cell.y == 0) dir.y += 1f;
            if (cell.y == gridMap.Height - 1) dir.y -= 1f;
            if (dir == Vector2.zero && PlayerBase.Instance != null) // not on an edge: aim at base
                dir = PlayerBase.Instance.Position - pos;
            indicators.Add(SpawnIndicator.Create(pos, dir, gridMap.transform.parent, arrowScale, arrowSortingOrder));
        }
    }
}
