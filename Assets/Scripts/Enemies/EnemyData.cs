/***************************************************************
*file: EnemyData.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/05/2026
*
*purpose: ScriptableObject definition for enemies. Everything
*         that makes an enemy unique should be defined here such
*         that 0 code is necessary for making new enemies
****************************************************************/
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBaseData", menuName = "EndlessWorldsTD Enemy Base Data")]
public class EnemyData : ScriptableObject
{
    public string name;
    public int health; // represents maximum
    public bool isBoss; // for "bosses killed" score
                        // bosses also get health bar when spawned
    public bool swims;
    public float speed;


    public Resource itemDrop;
    public int itemDropCount;
    public TowerPartData partDrop; // always only one probably
    public Sprite sprite; // static fallback + collider size

    [Header("Animation (optional)")]
    public SpriteAnim walk;
    public SpriteAnim idle;   // empty = hold first walk frame
    public SpriteAnim attack; // plays once per attack

    [Header("Attack")]
    public float attackRange;
    public float attackDamage;
    public float attackCooldown; // seconds
    public GameObject projectile; // null = instant hit
}
