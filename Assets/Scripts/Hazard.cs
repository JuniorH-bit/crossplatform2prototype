using UnityEngine;

/// <summary>
/// Anything that hurts the player on touch (spikes, bottomless pit).
/// Uses a trigger collider. Set "Instant Kill" for the pit.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private bool instantKill = false;

    public int Damage => damage;
    public bool InstantKill => instantKill;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    /// <summary>Lets code (LevelBuilder, tests) configure a hazard after adding it.</summary>
    public void Configure(int damageAmount, bool kill)
    {
        damage = damageAmount;
        instantKill = kill;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Hurt(other);
    }

    // Stay: if the player is still touching the hazard when invulnerability ends, they get hurt again.
    private void OnTriggerStay2D(Collider2D other)
    {
        Hurt(other);
    }

    private void Hurt(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null)
        {
            return;
        }

        if (instantKill)
        {
            health.Kill();
        }
        else
        {
            health.TakeDamage(damage);
        }
    }
}
