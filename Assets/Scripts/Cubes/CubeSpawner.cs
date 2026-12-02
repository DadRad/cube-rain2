using System;
using UnityEngine;

public class CubeSpawner : Spawner<Cube>
{
    public event Action<Vector3> CubeRemoved;

    protected override void OnSpawned(Cube cube)
    {
        cube.ResetState();
        cube.Removed -= HandleCubeRemoved;
        cube.Removed += HandleCubeRemoved;
    }

    private void HandleCubeRemoved(Cube cube)
    {
        cube.Removed -= HandleCubeRemoved;

        Vector3 position = cube.transform.position;
        Release(cube);

        CubeRemoved?.Invoke(position);
    }
}
