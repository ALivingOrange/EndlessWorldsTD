/***************************************************************
*file: ResourceGeneration.cs
* author: J.Johnson & Ethan Buff
*class: CS 4700 – Game Development
*assignment: Endless Worlds TD
*date last modified: 12 / 05 / 2026
*
*purpose: The script for rescource generation from extractors.
*         Extractors can be attacked and revert to a node on death.
*
****************************************************************/
using System;
using System.Collections;
using UnityEngine;

public class RescourceGeneration : MonoBehaviour, IEnemyTarget, IHealthSource
{
    [SerializeField]
    public float rate;
    public Resource type;
    [SerializeField] private ResourceInventory inventory;

    [Header("Health")]
    [SerializeField] private float maxHealth = 25f;
    [SerializeField] private Color hitColor = Color.red;

    [HideInInspector] public GameObject nodePrefab; // set by ExtractorManager

    private float curHealth;
    private SpriteRenderer sprite;
    private Color baseColor;
    private Coroutine flash;

    public Vector3 Position => transform.position;
    public bool IsAlive => curHealth > 0f;
    public float CurHealth => curHealth;
    public float MaxHealth => maxHealth;
    public event Action<float, float> HealthChanged; // current, max

    void Awake()
    {
        curHealth = maxHealth;
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
            baseColor = sprite.color;
        if (GetComponent<BaseHealthBar>() == null)
            gameObject.AddComponent<BaseHealthBar>();
    }

    void OnEnable() { EnemyTargets.Register(this); }
    void OnDisable() { EnemyTargets.Unregister(this); }

    void Start()
    {
        // grab the persistent inventory
        if (inventory == null && GameManager.Instance != null)
            inventory = GameManager.Instance.resInventory;
        if (inventory == null || type == null || rate <= 0f)
        {
            Debug.LogError("Resource extractor is missing setup.");
            return;
        }
        // Starts loop via Coroutine
        StartCoroutine(Repetition());
    }

    IEnumerator Repetition()
    {
        while (true)
        {
            // Increments rescource type by 1 on loop
            yield return new WaitForSeconds(rate);
            inventory.addResource(type, 1);
            ResourcePickupFX.Play(type.getIcon(), 1, transform.position);
            Debug.Log(this.name + "Tick!");
        }
    }

    // function: TakeDamage
    // purpose: Lowers health; at 0, swaps back to a node
    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        curHealth = Mathf.Max(0f, curHealth - damage);
        HealthChanged?.Invoke(curHealth, maxHealth);
        if (curHealth > 0f)
        {
            if (sprite != null)
            {
                if (flash != null) StopCoroutine(flash);
                flash = StartCoroutine(Flash());
            }
            return;
        }

        Debug.Log(name + " destroyed!");
        if (ExtractorManager.Popup != null && nodePrefab != null)
            ExtractorManager.Popup.SpawnNode(nodePrefab, transform.position, transform.parent);
        Destroy(gameObject);
    }

    // function: Flash
    // purpose: Brief hit tint
    IEnumerator Flash()
    {
        sprite.color = hitColor;
        yield return new WaitForSeconds(0.1f);
        sprite.color = baseColor;
        flash = null;
    }
}
