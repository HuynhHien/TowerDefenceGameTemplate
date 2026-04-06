using UnityEngine;

/// <summary>
/// Unit Type: Soldier — close-range, high-damage melee attacker.
/// Assign a <see cref="UnitConfigSO"/> with UnitType = Soldier.
/// </summary>
public class SoldierUnit : BaseUnit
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

