/***************************************************************
 * file: SpawnIndicator.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/02/2026
 *
 *purpose: RED ARROW OF INDICATION. Sits on an enemy spawn point
 *         with more visual flair than is probably necessary.
 ****************************************************************/
using UnityEngine;

public class SpawnIndicator : MonoBehaviour
{
    private const int PPU = 16;

    // Pointing right (+x). '#' outline, 'l' light fill, 'r' fill.
    // I don't know if this is a genius or a moronic way to do this...
    // It's basically converted to pixels.
    private static readonly string[] ARROW =
    {
        "................",
        "................",
        "........#.......",
        "........##......",
        "........#l#.....",
        "........#ll#....",
        ".########lll#...",
        ".#lllllllllll#..",
        ".#rrrrrrrrrrr#..",
        ".########rrr#...",
        "........#rr#....",
        "........#r#.....",
        "........##......",
        "........#.......",
        "................",
        "................",
    };

    private static Sprite arrowSprite;

    private SpriteRenderer sr;
    private Transform visual;
    private Vector3 forward;
    private float bobAmount;
    private float flashTimer;
    private float baseScale;

    private const float BOB_SPEED = 4f;
    private const float FLASH_TIME = 0.35f;
    private static readonly Color NORMAL_TINT = new Color(1f, 1f, 1f, 0.9f);
    private static readonly Color FLASH_TINT = new Color(1f, 1f, 0.6f, 1f);

    // function: Create
    // purpose: Builds an arrow at a scene position pointing along direction
    public static SpawnIndicator Create(Vector3 position, Vector2 direction, Transform parent,
                                        int scale = 2, int sortingOrder = 4)
    {
        GameObject go = new GameObject("SpawnIndicator");
        go.transform.SetParent(parent, true);
        go.transform.position = position;

        SpawnIndicator ind = go.AddComponent<SpawnIndicator>();
        ind.forward = direction.sqrMagnitude > 0f ? (Vector3)direction.normalized : Vector3.right;
        ind.bobAmount = 2f * scale / PPU; // couple of (scaled) pixels
        ind.baseScale = scale;

        // Child holds the sprite so bobbing doesn't move the anchor
        ind.visual = new GameObject("Arrow").transform;
        ind.visual.SetParent(go.transform, false);
        ind.visual.localScale = new Vector3(scale, scale, 1f);
        ind.visual.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ind.forward.y, ind.forward.x) * Mathf.Rad2Deg);

        ind.sr = ind.visual.gameObject.AddComponent<SpriteRenderer>();
        ind.sr.sprite = GetArrowSprite();
        ind.sr.sortingOrder = sortingOrder;
        ind.sr.color = NORMAL_TINT;
        return ind;
    }

    // function: Flash
    // purpose: Brief highlight when an enemy comes out of this spawn
    public void Flash()
    {
        flashTimer = FLASH_TIME;
    }

    // function: Update
    // purpose: Bobs along the pointing direction and fades out any flash
    void Update()
    {
        float bob = (Mathf.Sin(Time.time * BOB_SPEED) * 0.5f + 0.5f) * bobAmount;
        visual.localPosition = forward * bob;

        if (flashTimer > 0f)
        {
            flashTimer = Mathf.Max(0f, flashTimer - Time.deltaTime);
            float t = flashTimer / FLASH_TIME;
            sr.color = Color.Lerp(NORMAL_TINT, FLASH_TINT, t);
            float s = baseScale * Mathf.Lerp(1f, 1.25f, t);
            visual.localScale = new Vector3(s, s, 1f);
        }
    }

    // function: GetArrowSprite
    // purpose: Shared arrow sprite generated from the ARROW pattern
    private static Sprite GetArrowSprite()
    {
        if (arrowSprite != null) return arrowSprite;

        Color outline = new Color(0.25f, 0.02f, 0.02f);
        Color light = new Color(1f, 0.35f, 0.3f);
        Color fill = new Color(0.85f, 0.08f, 0.08f);

        int size = ARROW.Length;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int row = 0; row < size; row++)
        {
            for (int x = 0; x < size; x++)
            {
                Color c = ARROW[row][x] switch
                {
                    '#' => outline,
                    'l' => light,
                    'r' => fill,
                    _ => Color.clear
                };
                tex.SetPixel(x, size - 1 - row, c); // textures start at the bottom row
            }
        }
        tex.Apply();
        arrowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PPU);
        return arrowSprite;
    }
}
