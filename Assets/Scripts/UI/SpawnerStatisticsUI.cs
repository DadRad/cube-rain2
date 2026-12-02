using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SpawnerStatisticsUI : MonoBehaviour
{
    [SerializeField] private Text _label;
    [SerializeField] private SpawnerBase[] _spawners;

    private readonly StringBuilder _builder = new StringBuilder();

    private void OnEnable()
    {
        if (_spawners == null)
            return;

        foreach (SpawnerBase spawner in _spawners)
        {
            if (spawner != null)
                spawner.StatisticsChanged += Refresh;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (_spawners == null)
            return;

        foreach (SpawnerBase spawner in _spawners)
        {
            if (spawner != null)
                spawner.StatisticsChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        if (_label == null || _spawners == null)
            return;

        _builder.Clear();

        foreach (SpawnerBase spawner in _spawners)
        {
            if (spawner == null)
                continue;

            if (_builder.Length > 0)
                _builder.AppendLine();

            _builder.Append(spawner.DisplayName);
            _builder.Append(" — заспавлено: ").Append(spawner.SpawnedCount);
            _builder.Append(", создано: ").Append(spawner.CreatedCount);
            _builder.Append(", активно: ").Append(spawner.ActiveCount);
        }

        _label.text = _builder.ToString();
    }
}
