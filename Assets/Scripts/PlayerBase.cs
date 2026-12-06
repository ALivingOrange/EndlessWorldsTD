/***************************************************************
 * file: PlayerBase.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/01/2026
 *
 *purpose: The player's base. Enemies attack it and it's gameover at 0 HP
 *
 ****************************************************************/
using System;
using UnityEngine;

public class PlayerBase : MonoBehaviour, IEnemyTarget, IHealthSource
{
    public static PlayerBase Instance { get; private set; }

    public event Action<float, float> HealthChanged; // current, max
    // both for updating UI mostly
    // could be used for dynamic music
    // but I don't think we have time

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float regenPerSecond = 0.5f;
    private float curHealth;

    public float MaxHealth => maxHealth;
    public float CurHealth => curHealth;
    public Vector3 Position => transform.position;
    public bool IsAlive => curHealth > 0f;

    void Awake()
    {
        Instance = this;
        curHealth = maxHealth;
    }

    void OnEnable() { EnemyTargets.Register(this); }
    void OnDisable() { EnemyTargets.Unregister(this); }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // function: Update
    // purpose: Slowly regenerates health while alive and playing
    void Update()
    {
        if (!IsAlive || curHealth >= maxHealth) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Play) return;

        curHealth = Mathf.Min(maxHealth, curHealth + regenPerSecond * Time.deltaTime);
        HealthChanged?.Invoke(curHealth, maxHealth);
    }

    // function: TakeDamage
    // purpose: Lowers health and reports it to GameManager
    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        curHealth = Mathf.Max(0f, curHealth - damage);
        HealthChanged?.Invoke(curHealth, maxHealth);
        if (GameManager.Instance != null)
            GameManager.Instance.HandleBaseHealthChanged(curHealth);
    }
}
