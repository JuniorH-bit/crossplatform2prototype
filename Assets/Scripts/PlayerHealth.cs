using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityDuration = 1f;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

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

    public bool TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return false;
        }

        if (Time.time < invulnerableUntil)
        {
            return false; 
        }

        ApplyDamage(amount);
        return true;
    }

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
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount); 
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
