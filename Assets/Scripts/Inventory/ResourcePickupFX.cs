/***************************************************************
*file: ResourcePickupFX.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Endless Worlds TD
*date last modified: 12/05/2026
*
*purpose: Generic "add resource" effect. Adds to the inventory and
*         spawns icons that pop out, then fly to the top left.
****************************************************************/
using UnityEngine;

public class ResourcePickupFX : MonoBehaviour
{
    const int MaxSprites = 12;           // cap for huge drops (boss drops like 100 right now)
    const float PopTime = 0.35f;
    const float FlyTime = 0.55f;
    const float StaggerTime = 0.04f;     // per icon, before flying
    static readonly Vector2 TargetViewport = new Vector2(0.04f, 0.96f);

    Vector3 start, popEnd;
    float popHeight, age, flyDelay;

    // function: Add
    // purpose: Adds resources to inventory and plays the pickup effect at worldPos
    public static void Add(Resource resource, int amount, Vector3 worldPos)
    {
        if (resource == null || amount <= 0) return;
        GameManager.Instance.resInventory.addResource(resource, amount);
        Play(resource.getIcon(), amount, worldPos);
    }

    // function: AddPart
    // purpose: Adds tower parts to inventory and plays the pickup effect
    public static void AddPart(TowerPartData part, int amount, Vector3 worldPos)
    {
        if (part == null || amount <= 0 || TowerPartInventory.Instance == null) return;
        TowerPartInventory.Instance.addPart(part, amount);
        Play(part.getPartIcon(), amount, worldPos);
    }

    // function: Play
    // purpose: Plays the pickup visual (per se, no inventory change)
    public static void Play(Sprite icon, int amount, Vector3 worldPos)
    {
        if (icon == null) return;

        int count = Mathf.Min(amount, MaxSprites);
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("ResourcePickupFX");
            go.transform.position = worldPos;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = icon;
            sr.sortingOrder = 50; // above world, healthbars

            ResourcePickupFX fx = go.AddComponent<ResourcePickupFX>();
            fx.start = worldPos;
            // single drop pops straight up, multiples spread out
            Vector2 dir = count == 1 ? Vector2.zero : Random.insideUnitCircle.normalized;
            fx.popEnd = worldPos + (Vector3)(dir * Random.Range(0.3f, 0.7f));
            fx.popHeight = Random.Range(0.3f, 0.5f);
            fx.flyDelay = PopTime + i * StaggerTime;
        }
    }

    // function: Update
    // purpose: Pop phase (hop + spread), then fly to top-left of screen
    void Update()
    {
        age += Time.deltaTime;

        if (age < flyDelay)
        {
            // pop: ease-out spread + parabolic hop (holds at end while staggered)
            float t = Mathf.Clamp01(age / PopTime);
            float ease = 1f - (1f - t) * (1f - t);
            transform.position = Vector3.Lerp(start, popEnd, ease)
                               + Vector3.up * (4f * popHeight * t * (1f - t));
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) { Destroy(gameObject); return; }

        // target recomputed each frame since camera pans/zooms
        Vector3 target = cam.ViewportToWorldPoint(new Vector3(TargetViewport.x, TargetViewport.y,
                                                              popEnd.z - cam.transform.position.z));
        float f = Mathf.Clamp01((age - flyDelay) / FlyTime);
        float flyEase = f * f * f; // ease-in, accelerates away
        transform.position = Vector3.Lerp(popEnd, target, flyEase);

        if (f >= 1f) Destroy(gameObject);
    }
}
