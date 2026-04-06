using UnityEngine;

public enum TowerType { Single, AOE }

/// <summary>
/// Configuration metadata for towers.
/// </summary>
[CreateAssetMenu(fileName = "TowerConfigSO", menuName = "TODTemplate/ConfigData/TowerConfigSO")]
public class TowerConfigSO : ScriptableObject
{
    [Header("Shared Stats")]
    public SharedAttributesSO SharedAttributes;

    [Header("Tower")]
    public TowerType TowerType;
    [Tooltip("Only used when TowerType is AOE")]
    public float AOERadius = 3f;

    [Header("VFX Prefabs")]
    public GameObject AttackVFXPrefab;
    public GameObject HitVFXPrefab;
    public GameObject DeathVFXPrefab;

    [Header("SFX Clips")]
    public AudioClip AttackSFX;
    public AudioClip HitSFX;
    public AudioClip DeathSFX;
}

