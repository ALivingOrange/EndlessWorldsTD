/***************************************************************
 * file: BaseHealthBar.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/05/2026
 *
 *purpose: Draws a world-space health bar above the player's base or a tower
 *
 ****************************************************************/
using UnityEngine;

public class BaseHealthBar : MonoBehaviour
{
    [SerializeField] private float width = 2f;        // world units
    [SerializeField] private float height = 0.25f;    // world units
    [SerializeField] private float gapAboveBase = 0.2f;
    [SerializeField] private int sortingOrder = 20;
    [SerializeField] private Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.85f);
    [SerializeField] private Color fullColor = new Color(0.2f, 0.85f, 0.25f);
    [SerializeField] private Color emptyColor = new Color(0.9f, 0.15f, 0.15f);
    [SerializeField] private bool hideWhenFull = false;

    private IHealthSource source;
    private SpriteRenderer baseRenderer;
    private Transform barRoot;
    private Transform fill;
    private SpriteRenderer fillRenderer;

    private static Sprite pixelSprite;

    // function: Awake
    // purpose: Builds the bar's background and fill sprites
    void Awake()
    {
        source = GetComponent<IHealthSource>();
        baseRenderer = GetComponentInChildren<SpriteRenderer>();

        barRoot = new GameObject("BaseHealthBar").transform;

        SpriteRenderer bg = CreateQuad("Background", barRoot, backgroundColor, sortingOrder);
        bg.transform.localScale = new Vector3(width, height, 1f);
        bg.transform.localPosition = new Vector3(-width * 0.5f, 0f, 0f);

        fillRenderer = CreateQuad("Fill", barRoot, fullColor, sortingOrder + 1);
        fill = fillRenderer.transform;
        fill.localPosition = new Vector3(-width * 0.5f, 0f, 0f);
        SetFraction(1f);
    }

    // function: OnEnable
    // purpose: Subscribes to the owner's health updates
    void OnEnable()
    {
        source.HealthChanged += OnHealthChanged;
        OnHealthChanged(source.CurHealth, source.MaxHealth);
    }

    // function: Start
    // purpose: Syncs with the owner's health once every Awake has run
    void Start()
    {
        OnHealthChanged(source.CurHealth, source.MaxHealth);
    }

    // function: OnDisable
    // purpose: Unsubscribes and hides the bar
    void OnDisable()
    {
        source.HealthChanged -= OnHealthChanged;
        if (barRoot != null) barRoot.gameObject.SetActive(false);
    }

    // function: OnDestroy
    // purpose: Have to manually clean up bar since it isn't a child
    void OnDestroy()
    {
        if (barRoot != null) Destroy(barRoot.gameObject);
    }

    // function: LateUpdate
    // purpose: Keeps the bar positioned above its owner (the base can move on map build)
    void LateUpdate()
    {
        float top = baseRenderer != null ? baseRenderer.bounds.max.y : transform.position.y;
        barRoot.position = new Vector3(transform.position.x, top + gapAboveBase + height * 0.5f, transform.position.z);
    }

    // function: OnHealthChanged
    // purpose: Updates the fill amount when the owner takes damage
    private void OnHealthChanged(float current, float max)
    {
        SetFraction(max > 0f ? current / max : 0f);
    }

    // function: SetFraction
    // purpose: Shrinks the fill from the right and blends its color toward red
    //          Optionally hides the whole bar at full health
    private void SetFraction(float fraction)
    {
        fraction = Mathf.Clamp01(fraction);
        fill.localScale = new Vector3(width * fraction, height, 1f);
        fillRenderer.color = Color.Lerp(emptyColor, fullColor, fraction);
        fillRenderer.enabled = fraction > 0f;
        barRoot.gameObject.SetActive(enabled && !(hideWhenFull && fraction >= 1f));
    }

    // function: CreateQuad
    // purpose: Makes a solid-color 1x1 world unit sprite under the given parent
    private static SpriteRenderer CreateQuad(string name, Transform parent, Color color, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetPixelSprite();
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }

    // function: GetPixelSprite
    // purpose: Shared 1x1 white sprite (1 pixel per unit)
    private static Sprite GetPixelSprite()
    {
        if (pixelSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.filterMode = FilterMode.Point;
            tex.Apply();
            pixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        }
        return pixelSprite;
    }
}
