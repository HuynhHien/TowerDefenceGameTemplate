using UnityEngine;

/// <summary>
/// Shared combat stats inherited by Unit, Tower and Enemy configs.
/// </summary>
[CreateAssetMenu(fileName = "SharedAttributesSO", menuName = "TODTemplate/ConfigData/SharedAttributesSO")]
public class SharedAttributesSO : ScriptableObject
{
    [Header("Health")]
    public float MaxHealth = 100f;

    [Header("Combat")]
    public float Damage = 10f;
    public float AttackRange = 5f;
    public float AttackInterval = 1f;
}

