/***************************************************************
*file: EnemyAnimator.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/04/2026
*
*purpose: Plays the SpriteAnims from EnemyData on the enemy's
*         SpriteRenderer. Moving = walk, not moving = idle.
*         Attack plays when a projectile is fired.
*         Pauses when frozen.
*
****************************************************************/
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private EnemyData data;
    private SpriteRenderer sr;
    private EnemyAttack attack;
    private EnemyElementalEffects effects;

    private SpriteAnim current;
    private int frame;
    private float timer;
    private bool attacking; // one-shot attack anim playing

    // function: Initialize
    // purpose: Called by the spawner after EnemyHealth sets the static sprite
    public void Initialize(EnemyData data)
    {
        this.data = data;
        sr = GetComponent<SpriteRenderer>();
        attack = GetComponent<EnemyAttack>();
        effects = GetComponent<EnemyElementalEffects>();
        Play(data.walk);
    }

    // function: PlayAttack
    // purpose: Plays attack animation. Called by EnemyAttack
    public void PlayAttack()
    {
        if (data == null || data.attack.IsEmpty) return;
        attacking = true;
        Play(data.attack, true);
    }

    // function: Update
    // purpose: Picks the anim for the current state and advances frames
    void Update()
    {
        if (data == null || effects.IsFrozen) return;

        if (!attacking)
        {
            bool stopped = attack.HasTarget;
            if (stopped && data.idle.IsEmpty)
            {
                // no idle anim: hold first walk frame
                Play(data.walk, true);
                return;
            }
            Play(stopped ? data.idle : data.walk);
        }

        if (current == null || current.IsEmpty) return;

        timer += Time.deltaTime;
        while (timer >= current.Duration(frame))
        {
            timer -= current.Duration(frame);
            if (frame + 1 < current.frames.Length) { frame++; continue; }

            if (attacking)
            {
                attacking = false;
                Play(attack.HasTarget && !data.idle.IsEmpty ? data.idle : data.walk, true);
                return;
            }
            if (current.loop) frame = 0;
            else { timer = 0f; break; } // hold last frame
        }
        Show();
    }

    // function: Play
    // purpose: Switches to anim. Same anim keeps its place unless restart
    private void Play(SpriteAnim anim, bool restart = false)
    {
        if (anim == current && !restart) return;
        current = anim;
        frame = 0;
        timer = 0f;
        Show();
    }

    // function: Show
    // purpose: Puts the current frame on the renderer
    private void Show()
    {
        if (current == null || current.IsEmpty) return;
        Sprite s = current.frames[frame];
        if (s != null) sr.sprite = s;
    }
}
