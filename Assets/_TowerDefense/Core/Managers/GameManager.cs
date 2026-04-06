using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton that tracks all active towers and enemies, and decides game-over.
/// Lose condition: all towers are destroyed.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ── Singleton ────────────────────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ── State ────────────────────────────────────────────────────────────────
    private readonly List<TowerBase> activeTowers = new List<TowerBase>();
    private int activeEnemyCount;

    public bool IsGameOver { get; private set; }

    // ── Events ───────────────────────────────────────────────────────────────
    public event Action OnPlayerLose;
    public event Action OnAllEnemiesDefeated;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── Tower registration ───────────────────────────────────────────────────
    public void RegisterTower(TowerBase tower)
    {
        if (!activeTowers.Contains(tower))
            activeTowers.Add(tower);
    }

    public void OnTowerDestroyed(TowerBase tower)
    {
        activeTowers.Remove(tower);

        if (activeTowers.Count == 0 && !IsGameOver)
        {
            IsGameOver = true;
            Debug.Log("[GameManager] All towers destroyed — Player LOSES!");
            OnPlayerLose?.Invoke();
        }
    }

    public IReadOnlyList<TowerBase> GetActiveTowers() => activeTowers;

    // ── Enemy tracking ───────────────────────────────────────────────────────
    public void RegisterEnemy(EnemyBase enemy)
    {
        activeEnemyCount++;
    }

    public void OnEnemyDestroyed(EnemyBase enemy)
    {
        activeEnemyCount = Mathf.Max(0, activeEnemyCount - 1);

        if (activeEnemyCount == 0)
            OnAllEnemiesDefeated?.Invoke();
    }

    // ── Reset ────────────────────────────────────────────────────────────────
    public void ResetGame()
    {
        activeTowers.Clear();
        activeEnemyCount = 0;
        IsGameOver       = false;
    }
}

