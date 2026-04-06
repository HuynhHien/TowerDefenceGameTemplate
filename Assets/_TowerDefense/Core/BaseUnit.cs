using UnityEngine;

/// <summary>
/// Abstract base for every player-controlled unit.
/// Extends <see cref="BaseEntity"/> and implements <see cref="IMoveable"/> + <see cref="IAttacker"/>.
/// Handles WASD input, movement, and auto-attack timing.
/// Subclasses provide a concrete <see cref="Attack"/> implementation.
/// </summary>
public abstract class BaseUnit : BaseEntity, IMoveable, IAttacker
{
    [SerializeField] protected UnitConfigSO config;

    protected float attackTimer;

    // ── IMoveable ────────────────────────────────────────────────────────────
    public float MoveSpeed => config != null ? config.MoveSpeed : 0f;

    // ── IAttacker ────────────────────────────────────────────────────────────
    public float AttackDamage    => config?.SharedAttributes != null ? config.SharedAttributes.Damage        : 0f;
    public float AttackRange     => config?.SharedAttributes != null ? config.SharedAttributes.AttackRange   : 0f;
    public float AttackInterval  => config?.SharedAttributes != null ? config.SharedAttributes.AttackInterval: 1f;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    protected override void InitializeHealth()
    {
        MaxHealth      = config?.SharedAttributes != null ? config.SharedAttributes.MaxHealth : 100f;
        currentHealth  = MaxHealth;
    }

    protected virtual void Update()
    {
        HandleMovementInput();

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

    // ── Input ────────────────────────────────────────────────────────────────
    protected virtual void HandleMovementInput()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, 0f, v).normalized;

        if (dir.sqrMagnitude > 0.01f)
            Move(dir);
        else
            Stop();
    }

    // ── IMoveable implementation ─────────────────────────────────────────────
    public virtual void Move(Vector3 direction)
    {
        transform.position += direction * MoveSpeed * Time.deltaTime;
        if (direction != Vector3.zero)
            transform.forward = direction;
    }

    public virtual void Stop() { /* optional: rigidbody velocity = 0 */ }

    // ── IAttacker implementation ─────────────────────────────────────────────
    public abstract void Attack(IDamageable target);

    // ── Helpers ──────────────────────────────────────────────────────────────
    /// <summary>Returns the nearest <see cref="EnemyBase"/> within AttackRange, or null.</summary>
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