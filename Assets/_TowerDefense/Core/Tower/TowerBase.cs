using UnityEngine;

/// <summary>
/// Abstract base for all towers.
/// Extends <see cref="BaseEntity"/> and implements <see cref="IAttacker"/>.
/// Auto-targets the nearest enemy, attacks on a timer, and notifies
/// <see cref="GameManager"/> when destroyed.
/// </summary>
public abstract class TowerBase : BaseEntity, IAttacker
{
    [SerializeField] protected TowerConfigSO config;

    protected float attackTimer;

    // ── IAttacker ────────────────────────────────────────────────────────────
    public float AttackDamage   => config?.SharedAttributes != null ? config.SharedAttributes.Damage        : 0f;
    public float AttackRange    => config?.SharedAttributes != null ? config.SharedAttributes.AttackRange   : 0f;
    public float AttackInterval => config?.SharedAttributes != null ? config.SharedAttributes.AttackInterval: 1f;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    protected override void InitializeHealth()
    {
        MaxHealth     = config?.SharedAttributes != null ? config.SharedAttributes.MaxHealth : 100f;
        currentHealth = MaxHealth;
    }

    protected virtual void Start()
    {
        GameManager.Instance.RegisterTower(this);
    }

    protected virtual void Update()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= AttackInterval)
        {
            IDamageable target = FindNearestEnemy();
            if (target != null)
            {
                Attack(target);
                attackTimer = 0f;
            }
        }
    }

    // ── IAttacker implementation ─────────────────────────────────────────────
    public abstract void Attack(IDamageable target);

    // ── Helpers ──────────────────────────────────────────────────────────────
    protected IDamageable FindNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, AttackRange);
        IDamageable nearest = null;
        float minDist = float.MaxValue;

        foreach (Collider hit in hits)
        {
            var enemy = hit.GetComponent<EnemyBase>();
            if (enemy == null) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest  = enemy;
            }
        }
        return nearest;
    }

    // ── Die override ─────────────────────────────────────────────────────────
    public override void Die()
    {
        OnDeathFeedback();
        RaiseDeath();
        GameManager.Instance.OnTowerDestroyed(this);
        Destroy(gameObject);
    }

    // ── Feedback ─────────────────────────────────────────────────────────────
    protected override void OnTakeDamageFeedback()
    {
        if (config?.HitVFXPrefab != null)
            FeedbackManager.Instance.PlayVFX(config.HitVFXPrefab, transform.position);
        if (config?.HitSFX != null)
            FeedbackManager.Instance.PlaySFX(config.HitSFX, transform.position);
    }

    protected override void OnDeathFeedback()
    {
        if (config?.DeathVFXPrefab != null)
            FeedbackManager.Instance.PlayVFX(config.DeathVFXPrefab, transform.position);
        if (config?.DeathSFX != null)
            FeedbackManager.Instance.PlaySFX(config.DeathSFX, transform.position);
    }
}

