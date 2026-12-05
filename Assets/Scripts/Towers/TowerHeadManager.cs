/***************************************************************
*file: TowerHeadManager.cs
*author: G. Valdiviez
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/2/2026
*
*purpose: Allows the Tower Heads to function as intended by the development team
*         Determines the projectile that a full tower fires, alongside the physical tower stats (damage, fire rate, AOE).
*         Calls BulletPhysics.cs to shoot at enemies nearby.
*         A TowerHeadManager object can be attached to a TowerBase.
*
****************************************************************/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;

public class TowerHeadManager : MonoBehaviour
{
    [Header("Tower Head Data")]
    public TowerHeadData headData;
    protected TowerBaseManager parentBase;

    [Header("Attack Components")]
    public Transform firePoint;
    private Quaternion defaultRotation;

    [Header("Audio")]
    [SerializeField] private AudioClip attackSound;
    [SerializeField, Range(0f, 1f)] private float attackVolume = .7f;

    [Header("Unity Setup Fields")]
    public Transform partToRotate;
    public Transform Target { get; private set; }
    public virtual bool RequiresTarget => true;

    // function: Initialize
    // Purpose: Assigns parentBase to the towerBase base and gives the head a default orientation (where it's head will rotate when no enemies are nearby).
    public virtual void Initialize(TowerBaseManager b)
    {
        parentBase = b;
        defaultRotation = partToRotate.rotation;
    }

    // Function: SetOrientation
    // Purpose:  When placing a tower, allows player to set the tower's defaultRotation
    public void SetOrientation(float angle)
    {
        if (partToRotate == null)
        {
            return;
        }

        defaultRotation = Quaternion.Euler(0f, 0f, angle);
        partToRotate.rotation = defaultRotation;
    }

    // function: Update
    // Purpose: Called every frame while the script is active.
    //          Every frame this function does a multitude of things:
    //               - Check to see if there The tower is complete, or if the head has a base
    //               - Stores information of all nearby enemies
    //               - Finds the angle where the Target can be located
    void Update()
    {
        if (parentBase == null || !parentBase.IsTowerComplete() || parentBase.IsPlacing)
        {
            return;
        }

        if (headData == null || partToRotate == null)
        {
            return;
        }

        if (!RequiresTarget)
        {
            return;
        }

        float effectiveTurnSpeed = headData.turnSpeed * parentBase.baseData.turnSpeedModifier;
        if (parentBase.Target == null)
        {
            partToRotate.rotation = Quaternion.RotateTowards(partToRotate.rotation, defaultRotation, effectiveTurnSpeed * Time.deltaTime * 50f);
            return;
        }

        Vector2 dir = parentBase.Target.position - partToRotate.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        // float offset = -90f;
        Quaternion lookRotation = Quaternion.Euler(new Vector3(0, 0, angle));

        partToRotate.rotation = Quaternion.RotateTowards(partToRotate.rotation, lookRotation, effectiveTurnSpeed * Time.deltaTime * 50f);
    }

    // function: Shoot
    // Purpose: Checks to see if the tower head is facing at most 5 degrees away from the nearest enemy.
    public bool IsFacingTarget()
    {
        if (parentBase == null || parentBase.Target == null || partToRotate == null)
        { 
            return false;
        }

        Vector2 direction = parentBase.Target.position - partToRotate.position;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        float angleDifference = Quaternion.Angle(partToRotate.rotation, targetRotation);

        return angleDifference <= 5f;
    }

    // Function: PlayAttackSound
    // Purpose: Plays the tower firing sound.
    void PlayAttackSound()
    {
        if (attackSound == null) return;

        GameObject audioObject = new GameObject("TowerAttackSound");

        AudioSource audioSource = audioObject.AddComponent<AudioSource>();

        audioSource.clip = attackSound;
        audioSource.volume = attackVolume;
        audioSource.spatialBlend = 0f;
        audioSource.Play();

        Destroy(audioObject, attackSound.length);
    }

    // function: Shoot
    // Purpose: Conjures a projectilePrefab. Doing so will call the projectile's separate file to see how to track it.
    //          The projectile will take the transform parameter as the target, and deal the float parameter's worth of damage to it.
    //          This function also calculates the spread for multiple projectiles (numOfProjectiles > 1), taking both number of projectiles and angle spread into consideration.
    public virtual void Shoot(Transform target, float damage)
    {
        if (target == null || headData == null)
        {
            return;
        }

        if (headData.projectilePrefab == null || firePoint == null)
        {
            return;
        }

        PlayAttackSound();

        int projectileCount = headData.numOfProjectiles;

        if (headData.randomizeProjectileCount)
        {
            projectileCount = UnityEngine.Random.Range(headData.minProjectiles, headData.maxProjectiles + 1);
        }

        Vector2 baseDirection = firePoint.right;
        float startingAngle = -headData.spreadAngle / 2f;

        float angleStep = projectileCount > 1 ? headData.spreadAngle / (projectileCount - 1) : 0f;

        for (int i = 0; i < projectileCount; i++)
        {
            float currentAngle = projectileCount == 1 ? 0f :  startingAngle + (angleStep * i);
            Vector2 projectileDirection = Quaternion.Euler(0f, 0f, currentAngle) * baseDirection;

            GameObject firedProjectile = Instantiate(headData.projectilePrefab, firePoint.position, Quaternion.identity);

            BulletPhysics projectile = firedProjectile.GetComponent<BulletPhysics>();

            if (projectile != null)
            {
                projectile.Seek(projectileDirection, damage, parentBase.attachedCore.currDamageType);
            }

            ContactAOEPhysics contactAOE = firedProjectile.GetComponent<ContactAOEPhysics>();
            if (contactAOE != null)
            {
                contactAOE.Seek(projectileDirection, damage, parentBase.attachedCore.currAOE, parentBase.attachedCore.currDamageType);
            }

            PierceBulletPhysics pierceBullet = firedProjectile.GetComponent<PierceBulletPhysics>();
            if (pierceBullet != null)
            {
                pierceBullet.Seek(projectileDirection, damage, parentBase.attachedCore.currAOE, parentBase.attachedCore.currDamageType);
            }
        }
    }
}
