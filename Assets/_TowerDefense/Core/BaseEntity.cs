using System;
using UnityEngine;

/// <summary>
/// Abstract base MonoBehaviour for every entity in the game.
/// Implements <see cref="IDamageable"/>; provides health management and
/// protected VFX/SFX feedback hooks for subclasses.
/// </summary>
public abstract class BaseEntity : MonoBehaviour, IDamageable
{
    // ── IDamageable ──────────────────────────────────────────────────────────
    protected float currentHealth;
    public float CurrentHealth => currentHealth;
    public float MaxHealth { get; protected set; }

    // Event is raised via RaiseDeath() so derived classes can trigger it
    public event Action<IDamageable> OnDeath;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    protected virtual void Awake() => InitializeHealth();

    /// <summary>Subclasses must read their config SO and set MaxHealth / currentHealth here.</summary>
    protected abstract void InitializeHealth();

    // ── IDamageable implementation ───────────────────────────────────────────
    public virtual void TakeDamage(float damage)
    {
        if (currentHealth <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        OnTakeDamageFeedback();

        if (currentHealth <= 0f)
            Die();
    }

    public virtual void Die()
    {
        OnDeathFeedback();
        RaiseDeath();
        Destroy(gameObject);
    }

    // ── Feedback hooks (overridden by concrete classes) ──────────────────────
    protected virtual void OnTakeDamageFeedback() { }
    protected virtual void OnDeathFeedback() { }

    // ── Helper ───────────────────────────────────────────────────────────────
    /// <summary>Invoke the OnDeath event. Call this from overriding Die() methods.</summary>
    protected void RaiseDeath() => OnDeath?.Invoke(this);
}

