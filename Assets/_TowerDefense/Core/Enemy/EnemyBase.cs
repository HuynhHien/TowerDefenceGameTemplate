using UnityEngine;

/// <summary>
/// Abstract base for all enemy units.
/// Extends <see cref="BaseEntity"/> and implements <see cref="IMoveable"/> + <see cref="IAttacker"/>.
/// AI behaviour: locate the nearest tower, walk toward it, attack when in range.
/// </summary>
public abstract class EnemyBase : BaseEntity, IMoveable, IAttacker
{
    [SerializeField] protected EnemyConfigSO config;

    protected TowerBase currentTarget;
    protected float attackTimer;

    // ── IMoveable ────────────────────────────────────────────────────────────
    public float MoveSpeed => config != null ? config.MoveSpeed : 2f;

    // ── IAttacker ────────────────────────────────────────────────────────────
    public float AttackDamage   => config?.SharedAttributes != null ? config.SharedAttributes.Damage        : 10f;
    public float AttackRange    => config?.SharedAttributes != null ? config.SharedAttributes.AttackRange   : 1.5f;
    public float AttackInterval => config?.SharedAttributes != null ? config.SharedAttributes.AttackInterval: 1f;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    protected override void InitializeHealth()
    {
        MaxHealth     = config?.SharedAttributes != null ? config.SharedAttributes.MaxHealth : 100f;
        currentHealth = MaxHealth;
    }

    protected virtual void Start()
    {
        GameManager.Instance.RegisterEnemy(this);
    }

    protected virtual void Update()
    {
        // Re-acquire target if lost (destroyed tower)
        if (currentTarget == null)
            AcquireTarget();

        if (currentTarget == null)
        {
            Stop();
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (dist > AttackRange)
        {
            Vector3 dir = (currentTarget.transform.position - transform.position).normalized;
            Move(dir);
        }
        else
        {
            Stop();
            attackTimer += Time.deltaTime;
            if (attackTimer >= AttackInterval)
            {
                Attack(currentTarget);
                attackTimer = 0f;
            }
        }
    }

    // ── IMoveable implementation ─────────────────────────────────────────────
    public virtual void Move(Vector3 direction)
    {
        transform.position += direction * MoveSpeed * Time.deltaTime;
        if (direction != Vector3.zero)
            transform.forward = direction;
    }

    public virtual void Stop() { }

    // ── IAttacker implementation ─────────────────────────────────────────────
    public virtual void Attack(IDamageable target)
    {
        target.TakeDamage(AttackDamage);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    protected void AcquireTarget()
    {
        var towers = GameManager.Instance.GetActiveTowers();
        float minDist = float.MaxValue;
        currentTarget = null;

        foreach (TowerBase tower in towers)
        {
            if (tower == null) continue;
            float dist = Vector3.Distance(transform.position, tower.transform.position);
            if (dist < minDist)
            {
                minDist       = dist;
                currentTarget = tower;
            }
        }
    }

    // ── Die override ─────────────────────────────────────────────────────────
    public override void Die()
    {
        OnDeathFeedback();
        RaiseDeath();
        GameManager.Instance.OnEnemyDestroyed(this);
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

