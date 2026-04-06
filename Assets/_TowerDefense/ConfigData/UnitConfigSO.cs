using UnityEngine;

public enum UnitType { Soldier, Archer }

/// <summary>
/// Configuration metadata for player-controlled units.
/// </summary>
[CreateAssetMenu(fileName = "UnitConfigSO", menuName = "TODTemplate/ConfigData/UnitConfigSO")]
public class UnitConfigSO : ScriptableObject
{
    [Header("Shared Stats")]
    public SharedAttributesSO SharedAttributes;

    [Header("Unit")]
    public UnitType UnitType;
    public float MoveSpeed = 5f;

    [Header("VFX Prefabs")]
    public GameObject HitVFXPrefab;
    public GameObject DeathVFXPrefab;
    public GameObject AttackVFXPrefab;

    [Header("SFX Clips")]
    public AudioClip HitSFX;
    public AudioClip DeathSFX;
    public AudioClip AttackSFX;
}
