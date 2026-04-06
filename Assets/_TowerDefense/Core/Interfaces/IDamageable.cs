using System;

/// <summary>
/// Implemented by any game object that can receive damage and die.
/// </summary>
public interface IDamageable
{
    float CurrentHealth { get; }
    float MaxHealth { get; }

    /// <summary>Reduce health by <paramref name="damage"/>. Triggers Die() when health reaches zero.</summary>
    void TakeDamage(float damage);

    /// <summary>Perform death logic, fire VFX/SFX feedback and destroy the object.</summary>
    void Die();

    /// <summary>Fired when this object is killed. Passes itself as the dead entity.</summary>
    event Action<IDamageable> OnDeath;
}

