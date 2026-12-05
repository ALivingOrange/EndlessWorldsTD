/***************************************************************
*file: EnemyAttack.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/04/2026
*
*purpose: Control enemy attacks
*
****************************************************************/
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private EnemyData enemyData;
    private IEnemyTarget target;
    private float cooldown;
    private EnemyElementalEffects effects;
    private EnemyAnimator anim;

    [Header("Audio")]
    [SerializeField] private AudioClip attackSound;
    [SerializeField, Range(0f, 1f)] private float attackVolume = 1f;

    public bool HasTarget => IsValid(target);

    // Function: Initialize, it just receives the enemy data from the spawner
    public void Initialize(EnemyData enemyData) {this.enemyData = enemyData; }

    // function: Start
    // purpose: Starts the update target loop less frequently than every frame
    //          and get effects
    void Start()
    {
        InvokeRepeating(nameof(UpdateTarget), 0.0f, 0.2f);
        effects = GetComponent<EnemyElementalEffects>();
        anim = GetComponent<EnemyAnimator>();
    }

    // function: UpdateTarget
    // purpose: Invoked by start to check for a new target every so often
    void UpdateTarget()
    {
        if (IsValid(target) && InRange(target)) return; // sticky
        target = null;
        float best = Mathf.Infinity;
        foreach (IEnemyTarget t in EnemyTargets.Active)
        {
            if (!IsValid(t)) continue;
            float d = Vector2.Distance(transform.position, t.Position);
            if (d <= enemyData.attackRange && d < best) { best = d; target = t; }
        }
    }

    // function: Update
    // purpose: Called every frame when the script is active. Here it manages cooldown
    void Update()
    {
        if(!effects.IsFrozen) cooldown -= Time.deltaTime;
        if (!HasTarget || cooldown > 0f) return;
        cooldown = enemyData.attackCooldown;
        PlayAttackSound();
        if (anim != null) anim.PlayAttack();
        if (enemyData.projectile == null) target.TakeDamage(enemyData.attackDamage);
        else FireProjectile();
    }

    // Function: play attack sound
    // Purpose: play attack swoosh sound
    void PlayAttackSound()
    {
        if (attackSound == null) return;

        GameObject audioObject = new GameObject("EnemyAttackSound");

        AudioSource audioSource = audioObject.AddComponent<AudioSource>();

        audioSource.clip = attackSound;
        audioSource.volume = attackVolume;
        audioSource.spatialBlend = 0f;
        audioSource.Play();

        Destroy(audioObject, attackSound.length);
    }

    // function: FireProjectile
    // purpose: Spawns this enemy's projectile prefab and sends it at the current target
    void FireProjectile()
    {
        GameObject obj = Instantiate(enemyData.projectile, transform.position, Quaternion.identity);
        EnemyProjectile projectile = obj.GetComponent<EnemyProjectile>();
        if (projectile == null)
        {
            Debug.LogWarning($"{enemyData.projectile.name} is missing EnemyProjectile; hitting instantly instead");
            Destroy(obj);
            target.TakeDamage(enemyData.attackDamage);
            return;
        }
        projectile.Seek(target, enemyData.attackDamage);
    }

    // function: InRange
    // purpose: Returns true if the target is within this enemy's attack range
    bool InRange(IEnemyTarget target)
    {
        return Vector2.Distance(transform.position, target.Position) <= enemyData.attackRange;
    }

    // function: InRange
    // purpose: Returns true if the target exists and is alive
    bool IsValid(IEnemyTarget target)
    {
        return (target is Object o && o != null && target.IsAlive);
    }

}
