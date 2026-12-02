/***************************************************************
*file: EnemyProjectile.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/02/2026
*
*purpose: Projectile fired by enemies at an IEnemyTarget (towers, base).
*         Flies straight to the target's position and deals damage on
*         arrival.
*
****************************************************************/
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Attributes")]
    public float speed = 10f;
    public float timeToDespawn = 5f; // infinite projectile prevention

    private IEnemyTarget target;
    private Vector3 destination;
    private float damage;
    private bool launched;

    // function: Seek
    // purpose: Called by EnemyAttack right after instantiation.
    //          Gives the projectile its target and how much damage to deal.
    public void Seek(IEnemyTarget target, float damage)
    {
        this.target = target;
        this.damage = damage;
        destination = target.Position;
        launched = true;
        FaceDestination();
    }

    // function: Start
    // purpose: Called on the frame when this script is enabled.
    //          Destroys the projectile if it somehow never arrives.
    void Start()
    {
        Destroy(gameObject, timeToDespawn);
    }

    // function: Update
    // purpose: Called every frame while the script is active.
    //          Moves toward the target (or where it was, if it died) and
    //          hits it once the remaining distance fits in this frame's step.
    void Update()
    {
        if (!launched) return;

        if (IsValid(target)) destination = target.Position;

        Vector3 toDest = destination - transform.position;
        toDest.z = 0f;
        float step = speed * Time.deltaTime;

        if (toDest.magnitude <= step)
        {
            Arrive();
            return;
        }

        transform.Translate(toDest.normalized * step, Space.World);
    }

    // function: Arrive
    // purpose: Damages the target if it's still alive, then removes the projectile.
    //          If the target died mid-flight the projectile just fizzles.
    void Arrive()
    {
        if (IsValid(target)) target.TakeDamage(damage);
        Destroy(gameObject);
    }

    // function: FaceDestination
    // purpose: Rotates the sprite so its right side (+x) points at the destination,
    //          same convention as tower fire points.
    void FaceDestination()
    {
        Vector2 dir = destination - transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // function: IsValid
    // purpose: Returns true if the target still exists (not destroyed) and is alive
    bool IsValid(IEnemyTarget t)
    {
        return t is Object o && o != null && t.IsAlive;
    }
}
