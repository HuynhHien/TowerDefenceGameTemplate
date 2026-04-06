using UnityEngine;

/// <summary>
/// Tower Type: Single — targets and damages one enemy per attack.
/// </summary>
public class SingleAttackTower : TowerBase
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

