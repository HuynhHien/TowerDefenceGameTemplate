/// <summary>
/// Implemented by any game object that can perform an attack on a damageable target.
/// </summary>
public interface IAttacker
{
    float AttackDamage { get; }
    float AttackRange { get; }
    float AttackInterval { get; }

    /// <summary>Deal damage to the specified target.</summary>
    void Attack(IDamageable target);
}

