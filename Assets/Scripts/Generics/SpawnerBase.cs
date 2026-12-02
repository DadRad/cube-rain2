using System;
using UnityEngine;

public abstract class SpawnerBase : MonoBehaviour
{
    [SerializeField] protected string _displayName = "Спавнер";

    public event Action StatisticsChanged;

    public string DisplayName => _displayName;

    public abstract int SpawnedCount { get; }
    public abstract int CreatedCount { get; }
    public abstract int ActiveCount { get; }

    protected void NotifyStatisticsChanged()
    {
        StatisticsChanged?.Invoke();
    }
}
