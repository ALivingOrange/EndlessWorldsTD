/***************************************************************
*file: EnemyMovement.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/01/2026
*
*purpose: Script responsible for moving enemies. Attached to each
*         enemy. References the flow field for its cell for direction
*
****************************************************************/
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    // Spawner provides these two
    private GridMap gridMap;
    private EnemyData enemyData;

    private FlowField flowField;
    private Rigidbody2D rb;
    private EnemyAttack attack;
    private EnemyElementalEffects effects;

    // function: Initialize
    // purpose: Called by the spawner right after Instantiate (before Start runs)
    //   to hand this enemy its map and data.
    public void Initialize(GridMap map, EnemyData data)
    {
        gridMap = map;
        enemyData = data;
    }

    // function: Awake
    // purpose: Called on the first frame that this script is active
    //   Gets flow field from the gridMap and the rigidbody to move
    void Start()
    {
        flowField = gridMap.GetFlowField(enemyData);
        rb = GetComponent<Rigidbody2D>();
        attack = GetComponent<EnemyAttack>();
        effects = GetComponent<EnemyElementalEffects>();
    }


    // function: FixedUpdate
    // purpose: Called at a constant rate while script is active.
    //    When able to move, checks the flowField for where it should go
    void FixedUpdate()
    {
        // Don't Move conditions
        if(attack.HasTarget || effects.IsFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2Int coords = gridMap.WorldToCell(this.transform.position);
        (int x, int y) dirI = AI.DirectionHelp.DirToInts(flowField.DirectionAt(coords[0], coords[1]));
        Vector2 direction = new Vector2(0.0f + (float)dirI.x, 0.0f + (float)dirI.y).normalized;
        float speedMod = 1/gridMap.DifficultyAt(coords.x, coords.y);
        rb.linearVelocity = direction * enemyData.speed *speedMod;
    }
}
