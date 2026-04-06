/// <summary>
/// Concrete enemy unit. Behaviour is driven entirely by <see cref="EnemyConfigSO"/>.
/// Attach to a prefab and assign a config to create different enemy variants
/// (e.g. fast/weak vs slow/tanky) without any code changes.
/// </summary>
public class EnemyUnit : EnemyBase
{
    // All logic inherited from EnemyBase.
    // Override Update / Attack / Move here for special enemy variants.
}

