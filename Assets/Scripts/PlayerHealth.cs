using System;
using UnityEngine;

/// <summary>
/// Stores the player's health (3 points) and handles taking damage.
/// A short invulnerability window stops one spike from removing all health in a few frames.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityDuration = 1f;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    /// <summary>Seconds of protection after a hit. Public so tests can set it to 0.</summary>
    public float InvulnerabilityDuration
    {
        get => invulnerabilityDuration;
        set => invulnerabilityDuration = Mathf.Max(0f, value);
    }

    public event Action HealthChanged;
    public event Action Died;

    private float invulnerableUntil;
    private SpriteRenderer[] renderers;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    /// <summary>Removes health. Returns true if damage was actually applied.</summary>
    public bool TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return false;
        }

        if (Time.time < invulnerableUntil)
        {
            return false; // Still protected from the previous hit.
        }

        ApplyDamage(amount);
        return true;
    }

    /// <summary>Instantly removes all health (used by the bottomless pit).</summary>
    public void Kill()
    {
        if (IsDead)
        {
            return;
        }

        ApplyDamage(CurrentHealth);
    }

    private void ApplyDamage(int amount)
    {
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount); // Never negative.
        invulnerableUntil = Time.time + invulnerabilityDuration;
        HealthChanged?.Invoke();

        if (IsDead)
        {
            Died?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerDied();
            }
        }
    }

    // Blink the player while invulnerable so the hit is visible.
    private void Update()
    {
        if (renderers == null)
        {
            return;
        }

        bool protectedNow = Time.time < invulnerableUntil && !IsDead;
        float alpha = (protectedNow && Mathf.FloorToInt(Time.time * 12f) % 2 == 0) ? 0.35f : 1f;

        foreach (SpriteRenderer sr in renderers)
        {
            if (sr == null) continue;
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}
