/***************************************************************
*file: EnemyElementalEffects.cs
*author: G. Valdiviez & Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/05/2026
*
*purpose: This is how enemies are affected by elemental damage types.
*         Made in a separate script to make this more universal.
*
****************************************************************/
using Unity.VisualScripting;
using UnityEngine;

public class EnemyElementalEffects : MonoBehaviour
{
    [Header("Freeze Status Variables")]
    public bool IsFrozen { get; private set; }
    [SerializeField] private float freezeDuration = 1.5f;
    [SerializeField] private float freezeImmunity = 2f; // can't refreeze this long after thaw
    private float freezeTimer;
    private float immuneTimer;

    [Header("Burn Status Variables")]
    public bool IsBurning { get; private set; }
    private float burnTimer;
    private float burnTickTimer;
    private float burnDamagePerTick;
    private EnemyHealth enemyHealth;
    private SpriteRenderer sprite;

    // function: Start
    // Purpose: Called on the frame when this script is enabled.
    //          Gives the variable enemyHealth it's EnemyHealth component.
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // function: Update
    // Purpose: Checks to see if the enemy is afflicted by a status effect.
    //          Calls other functions accordingly.
    void Update()
    {
        if (immuneTimer > 0f) immuneTimer -= Time.deltaTime;

        // Checks if Frozen
        if (IsFrozen)
        {
            freezeTimer -= Time.deltaTime;
            sprite.color = Color.blue; // tint of visual indication

            if (freezeTimer <= 0f)
            {
                IsFrozen = false;
                freezeTimer = 0f;
                immuneTimer = freezeImmunity;
                sprite.color = Color.white; // white = no tint
            }
        }


        if (IsBurning)
        {
            burnTimer -= Time.deltaTime;
            burnTickTimer -= Time.deltaTime;
            sprite.color = Color.orange; // overrides frozen tint

            if(burnTickTimer <= 0f)
            {
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(burnDamagePerTick);
                }

                burnTickTimer += 1f;
            }

            if (burnTimer <= 0f)
            {
                IsBurning = false;
                burnTimer = 0f;
                if(IsFrozen)
                {
                    sprite.color = Color.blue;
                }
                else sprite.color = Color.white; // white = no tint
            }
        }
    }

    // Function: ApplyFreeze
    // Purpose: Upon being hit with an ice DamageType projectile, applies freeze to enemy.
    //          Ignored while frozen or briefly after thawing (no permafreeze)
    public void ApplyFreeze()
    {
        if (freezeDuration <= 0f || IsFrozen || immuneTimer > 0f)
        {
            return;
        }

        IsFrozen = true;
        freezeTimer = freezeDuration;
    }

    public void ApplyBurn(float duration, float damagePerTick)
    {
        if (duration <= 0f || damagePerTick <= 0f || IsBurning)
        {
            return;
        }

        IsBurning = true;
        burnTimer = duration;
        burnTickTimer = 1f;
        burnDamagePerTick = damagePerTick;
    }
}
