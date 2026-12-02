using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Cube : MonoBehaviour
{
    [Header("Collision")]
    [SerializeField] private LayerMask _platformLayer;

    [Header("Life time")]
    [SerializeField] private float _minLifeTime = 2f;
    [SerializeField] private float _maxLifeTime = 5f;

    [Header("Bounds")]
    [SerializeField] private float _fallLimitY = -10f;

    private Renderer _cubeRenderer;
    private Rigidbody _rigidbody;
    private bool _isFirstCollision = true;
    private bool _isRemoved;

    public event Action<Cube> ColorChanged;

    public event Action<Cube> Removed;

    public Renderer CubeRenderer => _cubeRenderer;

    private void Awake()
    {
        _cubeRenderer = GetComponent<Renderer>();
        _cubeRenderer.material = new Material(_cubeRenderer.sharedMaterial);
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (_isRemoved == false && transform.position.y < _fallLimitY)
            Remove();
    }

    public void ResetState()
    {
        StopAllCoroutines();
        _isRemoved = false;
        _isFirstCollision = true;

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;

        SetColor(Color.white);
    }

    public void SetColor(Color color)
    {
        _cubeRenderer.material.color = color;
    }

    private void Remove()
    {
        if (_isRemoved)
            return;

        _isRemoved = true;
        Removed?.Invoke(this);
    }

    private IEnumerator LifeTimer()
    {
        yield return new WaitForSeconds(UnityEngine.Random.Range(_minLifeTime, _maxLifeTime));
        Remove();
    }

    private void OnCollisionEnter(Collision collision)
    {
        int layer = collision.collider.gameObject.layer;

        if (_isFirstCollision && ((1 << layer) & _platformLayer.value) != 0)
        {
            _isFirstCollision = false;
            ColorChanged?.Invoke(this);
            StartCoroutine(LifeTimer());
        }
    }
}
