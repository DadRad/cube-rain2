using UnityEngine;

public class BombSpawner : Spawner<Bomb>
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private float _minBombHeight = -1f;

    protected override void OnEnable()
    {
        base.OnEnable();

        if (_cubeSpawner != null)
            _cubeSpawner.CubeRemoved += HandleCubeRemoved;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (_cubeSpawner != null)
            _cubeSpawner.CubeRemoved -= HandleCubeRemoved;
    }

    protected override void OnSpawned(Bomb bomb)
    {
        bomb.ResetState();
        bomb.Exploded -= HandleBombExploded;
        bomb.Exploded += HandleBombExploded;
        bomb.StartCountdown();
    }

    private void HandleCubeRemoved(Vector3 position)
    {
        if (position.y < _minBombHeight)
            return;

        Spawn(position);
    }

    private void HandleBombExploded(Bomb bomb)
    {
        bomb.Exploded -= HandleBombExploded;
        Release(bomb);
    }
}
