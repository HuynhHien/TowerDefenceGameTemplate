using UnityEngine;


[System.Serializable]
public class SharedAttributes 
{
    [Header("Health")]
    public float MaxHealth = 100f;

    [Header("Combat")]
    public float Damage = 10f;
    public float AttackRange = 5f;
    public float AttackInterval = 1f;
}

