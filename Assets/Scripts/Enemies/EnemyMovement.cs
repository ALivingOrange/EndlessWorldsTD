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

    // next 3 are for for Separation()
    // this array is private static readonly for memory
    // (only one ever needs to exist unless multithreading happens)
    private static readonly Collider2D[] hits = new Collider2D[16];
    private ContactFilter2D enemyFilter;
    private Collider2D col;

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

        col = GetComponent<Collider2D>();
        enemyFilter = new ContactFilter2D { useTriggers = true };
        enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
    }

    // function: Separation
    // purpose: Gives a vector corresponding to a push away from another
    //          enemy to avoid clumping
    Vector2 Separation()
    {
        Vector2 pos = rb.position;
        int n = Physics2D.OverlapCircle(pos, 0.75f, enemyFilter, hits);
        Vector2 push = Vector2.zero;
        for(int i = 0; i < n; i++)
        {
            if (hits[i] == col) continue; // ignore own collider
            Vector2 deltaPos = pos - (Vector2)hits[i].transform.position;
            float dist = deltaPos.magnitude;
            if (dist < 0.0001f) continue; // avoid divide by zero

            // push inversely proportional to distance
            // (push harder if closer)
            push += (deltaPos/dist) * (1f - dist/0.75f);
        }
        return push;
    }

    // function: FixedUpdate
    // purpose: Called at a constant rate while script is active.
    //    When able to move, checks the flowField for where it should go
    void FixedUpdate()
    {
        Vector2 vel = new Vector2(0f, 0f);
        // Don't Move conditions
        if(attack.HasTarget || effects.IsFrozen) vel = Separation();
        else
        {
            Vector2Int coords = gridMap.WorldToCell(this.transform.position);
            (int x, int y) dirI = AI.DirectionHelp.DirToInts(flowField.DirectionAt(coords[0], coords[1]));
            Vector2 direction = new Vector2(0.0f + (float)dirI.x, 0.0f + (float)dirI.y).normalized;
            transform.right = direction; // face direction of movement

            float speedMod = 1/gridMap.DifficultyAt(coords.x, coords.y);
            float speed = speedMod * enemyData.speed;
            vel = direction * speed + Separation();

        }

        rb.MovePosition(rb.position + vel * Time.fixedDeltaTime);
    }
}
