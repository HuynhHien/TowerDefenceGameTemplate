using UnityEngine;

/// <summary>
/// Tower Type: AOE — damages ALL enemies within <see cref="TowerConfigSO.AOERadius"/> each attack.
/// </summary>
public class AOEAttackTower : TowerBase
{
    // Override Update to use AOE radius instead of single nearest target
    protected override void Update()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= AttackInterval)
        {
            AttackAOE();
            attackTimer = 0f;
        }
    }

    private void AttackAOE()
    {
        float radius = config != null ? config.AOERadius : AttackRange;
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        bool hitAny = false;
        foreach (Collider hit in hits)
        {
            var enemy = hit.GetComponent<EnemyBase>();
            if (enemy == null) continue;

            Attack(enemy);
            hitAny = true;
        }

        // Fire VFX/SFX once per AOE burst (not per enemy)
        if (hitAny)
        {
            if (config?.AttackVFXPrefab != null)
                FeedbackManager.Instance.PlayVFX(config.AttackVFXPrefab, transform.position);
            if (config?.AttackSFX != null)
                FeedbackManager.Instance.PlaySFX(config.AttackSFX, transform.position);
        }
    }

    public override void Attack(IDamageable target)
    {
        target.TakeDamage(AttackDamage);
    }
}

