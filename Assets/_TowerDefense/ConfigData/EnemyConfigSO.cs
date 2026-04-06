using UnityEngine;

/// <summary>
/// Configuration metadata for enemy units.
/// </summary>
[CreateAssetMenu(fileName = "EnemyConfigSO", menuName = "TODTemplate/ConfigData/EnemyConfigSO")]
public class EnemyConfigSO : ScriptableObject
{
    [Header("Shared Stats")]
    public SharedAttributesSO SharedAttributes;

    [Header("Enemy")]
    public float MoveSpeed = 2f;
    public int RewardOnKill = 10;

    [Header("VFX Prefabs")]
    public GameObject HitVFXPrefab;
    public GameObject DeathVFXPrefab;

    [Header("SFX Clips")]
    public AudioClip HitSFX;
    public AudioClip DeathSFX;
}

