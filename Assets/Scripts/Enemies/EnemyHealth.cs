/***************************************************************
*file: EnemyHealth.cs
*authors: G. Valdiviez, Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/05/2026
*
*purpose: Keeps track of targetable enemies and their health.
*
****************************************************************/
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IHealthSource
{
    // provides identity and position on death for any visual effects
    public static event Action<EnemyData, Vector3> OnEnemyKilled;

    [SerializeField] private float curHealth = 15;

    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;

    private float maxHealth;
    private EnemyData enemyData;
    private bool isDead;
    private SpriteRenderer sprite;


    public event Action<float, float> HealthChanged; // current, max
    public float CurHealth => curHealth;
    public float MaxHealth => maxHealth;

    // Every enemy currently alive in the scene. Readonly public access
    private static readonly List<EnemyHealth> active = new List<EnemyHealth>();
    public static IReadOnlyList<EnemyHealth> Active => active;
    // Note: This would need to be replaced with a list tied to the world if we
    // get around to the multi-world idea, but it's looking unlikely


    // function: Initialize
    // purpose: Used by the spawner to provide necessary data (EnemyData)
    //          Should be called immediately on creation to avoid frames without data
    //          healthMult (from boss kills) scales max HP
    public void Initialize(EnemyData enemyData, float healthMult = 1f)
    {
        this.enemyData = enemyData;
        this.maxHealth = enemyData.health * healthMult;
        this.curHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();
        ApplySprite();

        // only bosses get a health bar
        if (enemyData.isBoss && GetComponent<BaseHealthBar>() == null)
            gameObject.AddComponent<BaseHealthBar>();
    }

    // function: ApplySprite
    // purpose: Sets sprite from data and fits collider to it
    private void ApplySprite()
    {
        sprite.sprite = enemyData.sprite;

        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            Vector3 extents = enemyData.sprite.bounds.extents;
            circle.radius = Mathf.Min(extents.x, extents.y);
        }
    }


    // function: OnEnable
    // Purpose: Runs when script is enabled. Adds this enemy to the registry of living enemies.
    void OnEnable()
    {
        active.Add(this);
        isDead = false;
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
        if (isDead) return; // double-death chicanery prevention
                            // (e.g. double drops if killed twice in one frame)

        if (damage > 0f && hitSound != null)
        {
            GameObject audioObject = new GameObject("EnemyHitSound");

            AudioSource audioSource = audioObject.AddComponent<AudioSource>();

            audioSource.clip = hitSound;
            audioSource.volume = hitVolume;
            audioSource.spatialBlend = 0f;
            audioSource.Play();

            Destroy(audioObject, hitSound.length);
        }

        curHealth -= damage;
        HealthChanged?.Invoke(Mathf.Max(curHealth, 0f), maxHealth);

        // damage flash
        sprite.color = Color.gray;
        Invoke(nameof(Untint), 0.05f);

        if (curHealth <= 0)
        {
            isDead = true;
            OnEnemyKilled?.Invoke(enemyData, transform.position);
            ResourcePickupFX.Add(enemyData.itemDrop, enemyData.itemDropCount, transform.position);
            ResourcePickupFX.AddPart(enemyData.partDrop, 1, transform.position);
            Destroy(gameObject);
        }
    }

    // Untint removes the tint from the damage flash.
    void Untint() {sprite.color = Color.white;}
}
