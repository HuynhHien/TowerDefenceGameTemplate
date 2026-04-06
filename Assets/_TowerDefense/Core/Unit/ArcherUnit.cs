using UnityEngine;

/// <summary>
/// Unit Type: Archer — long-range, lower-damage ranged attacker.
/// Assign a <see cref="UnitConfigSO"/> with UnitType = Archer and a larger AttackRange.
/// </summary>
public class ArcherUnit : BaseUnit
{
    public override void Attack(IDamageable target)
    {
        target.TakeDamage(AttackDamage);

        if (config?.AttackVFXPrefab != null)
            FeedbackManager.Instance.PlayVFX(config.AttackVFXPrefab, transform.position);
        if (config?.AttackSFX != null)
            FeedbackManager.Instance.PlaySFX(config.AttackSFX, transform.position);
    }
}

