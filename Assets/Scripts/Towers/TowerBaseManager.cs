/***************************************************************
*file: TowerBaseManager.cs
*author: G. Valdiviez
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/5/2026
*
*purpose: Allows the Towers bases to function as intended by the development team
*         Let's tower heads and cores be attached to the base, giving it a place to shoot from and a general type of damage.
*         Acts as the foundation for tower code as a whole.
*
****************************************************************/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class TowerBaseManager : MonoBehaviour, IEnemyTarget, IHealthSource
{
    [Header("Tower Base Data")]
    public TowerBaseData baseData;

    [Header("Effective Base Stats")]
    public float currentHP;
    public float currentRange;

    [Header("Unity Setup Fields")]
    public Transform socket;

    [Header("Core and Head")]
    public TowerCoreManager attachedCore;
    public TowerHeadManager attachedHead;
    public Transform Target { get; private set; }
    public bool IsPlacing { get; private set; } = false;
    public event Action Died;
    public event Action<float, float> HealthChanged; // current, max
    public float CurHealth => currentHP;
    public float MaxHealth => baseData.health;

    [Header("Damage Flash")]
    public Color flashColor = Color.red;
    public float flashDuration = 0.1f;
    private SpriteRenderer[] flashRenderers;
    private Color[] flashOriginals;

    // function: IsTowerComplete
    // Purpose: Determines whether a base has an accompanying core and head (requirements for a functional tower)
    public bool IsTowerComplete()
    {
        return (attachedCore != null && attachedHead != null);
    }

    // Function: BeginPlacement
    // Purpose:  Prevents normal tower behavior while the player is choosing an orientation
    public void BeginPlacement()
    { 
        IsPlacing = true;
        Target = null;
        EnemyTargets.Unregister(this);
    }

    // Function: ConfirmPlacement
    // Purpose:  Allows the tower to function after the player confirms its orientation.
    public void ConfirmPlacement()
    {
        IsPlacing = false;
        EnemyTargets.Register(this);
    }

    // Function: GetVisionDirection
    // Purpose:  Returns the current forward direction of the tower.
    //           Useful for targeting and placement previews.
    public Vector2 GetVisionDirection()
    {
        if (attachedHead == null || attachedHead.partToRotate == null)
        {
            return transform.right;
        }

        return attachedHead.partToRotate.right;
    }

    // Function: GetPreviewRange
    // Purpose:  Return the appropriate radius for the tower's placement preview.
    public float GetPreviewRange()
    {
        if (attachedHead != null && attachedCore != null)
        {
            if (!attachedHead.RequiresTarget)
            {
                return attachedCore.currAOE;
            }
        }

        return currentRange > 0f ? currentRange : baseData.attackRange;
    }

    // Function: GetPreviewAngle
    // Purpose:  Returns the appropriate vision angle for the tower's placement preview.
    public float GetPreviewAngle()
    {
        if (attachedHead != null && !attachedHead.RequiresTarget)
        {
            return 360f;
        }
        return baseData.visionAngle;
    }

    // function: Awake
    // Purpose: Sets HP early so the health bar reads it in OnEnable
    void Awake()
    {
        currentHP = baseData.health;
    }

    // function: Start
    // Purpose: Called on the frame when this script is enabled.
    //          If there are already parts on the tower, it will Initialize() them
    //          Initializes currentRange in line with TowerBaseData.cs
    void Start()
    {
        currentRange = baseData.attackRange;
        HealthChanged?.Invoke(currentHP, MaxHealth);

        if (attachedHead != null)
        {
            attachedHead.Initialize(this);
        }

        if (attachedCore != null)
        {
            attachedCore.Initialize(this);
        }

        InvokeRepeating(nameof(UpdateTarget), 0f, 0.1f);
    }

    // function: UpdateTarget
    // Purpose: Every tenth of a second, this function will check to see if there is an enemy to lock on to
    //          If there isn't nearest enemy is null, if there is it determines which enemy is closest.
    //          If the tower isn't complete, then Target will be set to null until the tower is complete.
    //          If the tower already has a target, it won't switch targets until it or the tower is destroyed.
    void UpdateTarget()
    {
        if (!IsTowerComplete() || IsPlacing)
        {
            Target = null;
            return;
        }

        if (Target != null)
        {
            float distanceToTarget = Vector2.Distance(transform.position, Target.position);

            if (distanceToTarget <= currentRange)
            {
                return;
            }

            Target = null;
        }

        float shortestDistance = Mathf.Infinity;
        EnemyHealth nearestEnemy = null;

        Vector2 headForward = GetVisionDirection();

        /*
         * Debug Code (Just In Case)
        Debug.DrawRay(transform.position, headForward * currentRange, Color.green, 0.1f);

        Vector2 leftBoundary = Quaternion.Euler(0, 0, baseData.visionAngle / 2f) * headForward;
        Vector2 rightBoundary = Quaternion.Euler(0, 0, -baseData.visionAngle / 2f) * headForward;

        Debug.DrawRay(transform.position, leftBoundary * currentRange, Color.red, 0.1f);
        Debug.DrawRay(transform.position, rightBoundary * currentRange, Color.red, 0.1f);
        */

        foreach (EnemyHealth enemy in EnemyHealth.Active)
        {
            Vector2 directionToEnemy = enemy.transform.position - transform.position;
            float distanceToEnemy = directionToEnemy.magnitude;

            if (distanceToEnemy > currentRange)
            {
                continue;
            }

            float angleToEnemy = Vector2.Angle(headForward, directionToEnemy);

            if (angleToEnemy > baseData.visionAngle / 2f)
            {
                continue;
            }

            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        Target = nearestEnemy != null ? nearestEnemy.transform : null;

    }

    public Vector3 Position => transform.position;
    public bool IsAlive => currentHP > 0f;

    void IEnemyTarget.TakeDamage(float damage) { TakeDamage(damage); }

    // Unfinished towers stay untargetable
    void OnEnable() { if (!IsPlacing) EnemyTargets.Register(this); }
    void OnDisable() { EnemyTargets.Unregister(this); }

    // function: TakeDamage
    // Purpose: If an enemy collides with the tower, it will decrease its health by the variable damage.
    //          If the tower's health reaches zero, all components of the tower (Base, Core, Head) are destroyed.
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        HealthChanged?.Invoke(Mathf.Max(0f, currentHP), MaxHealth);

        if (currentHP > 0f) Flash();

        if (currentHP <= 0f) 
        {
            if (attachedCore != null)
            {
                Destroy(attachedCore.gameObject);

            }

            if (attachedHead != null)
            {
                Destroy(attachedHead.gameObject);

            }

            Died?.Invoke();
            Destroy(gameObject);
        }

    }


    // function: Flash
    // Purpose: Tints every tower sprite briefly on hit. Gathers sprites per hit since parts attach later
    void Flash()
    {
        if (flashRenderers == null) // not mid-flash, so colors are originals
        {
            flashRenderers = GetComponentsInChildren<SpriteRenderer>();
            flashOriginals = Array.ConvertAll(flashRenderers, r => r.color);
        }
        for (int i = 0; i < flashRenderers.Length; i++)
        {
            // sprite alpha shouldn't change on tint
            Color c = flashColor;
            c.a = flashOriginals[i].a;
            if (flashRenderers[i] != null) flashRenderers[i].color = c;
        }
        CancelInvoke(nameof(Untint));
        Invoke(nameof(Untint), flashDuration);
    }

    // function: Untint
    // Purpose: Restores sprite colors after Flash
    void Untint()
    {
        for (int i = 0; i < flashRenderers.Length; i++)
        {
            if (flashRenderers[i] != null) flashRenderers[i].color = flashOriginals[i];
        }
        flashRenderers = null;
    }

    // function: AttachCore
    // Purpose: Attaches a core to the base. This isn't fully implement yet.
    public void AttachCore(TowerCoreManager core)
    {
        if (core == null || attachedCore != null || socket == null)
        {
            return;
        }

        core.transform.SetParent(socket, false);
        core.transform.localPosition = Vector3.zero;
        core.transform.localRotation = Quaternion.identity;

        attachedCore = core;
        core.Initialize(this);

        return;
    }

    // function: AttachHead
    // Purpose: Attaches a head to the base. This isn't fully implement yet.
    public void AttachHead(TowerHeadManager head)
    {
        if (head == null || attachedHead != null || socket == null)
        {
            return;
        }

        head.transform.SetParent(socket, false);
        head.transform.localPosition = Vector3.zero;
        head.transform.localRotation = Quaternion.identity;

        attachedHead = head;
        head.Initialize(this);
        if (attachedCore != null)
        {
            attachedCore.Initialize(this);
        }

        return;

    }
}
