using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    private void OnEnable()
    {
        _cubeSpawner.ItemSpawned += OnCubeSpawned;
    }

    private void OnDisable()
    {
        _cubeSpawner.ItemSpawned -= OnCubeSpawned;
    }

    private void OnCubeSpawned(Cube cube)
    {
        cube.ColorChanged -= SetRandomColor;
        cube.ColorChanged += SetRandomColor;
    }

    public void SetRandomColor(Cube cube)
    {
        cube.ColorChanged -= SetRandomColor;
        cube.SetColor(UnityEngine.Random.ColorHSV());
    }
}
