using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;


public abstract class Spawner<T> : SpawnerBase where T : Component
{
    [Header("Spawn settings")]
    [SerializeField] protected GameObject _prefab;
    [SerializeField] protected bool _autoSpawn;
    [SerializeField] protected float _repeatRate = 1f;
    [SerializeField] protected int _poolSize = 5;
    [SerializeField] protected int _maxPoolSize = 20;
    [SerializeField] protected Vector3 spawnAreaCenter;
    [SerializeField] protected Vector3 spawnAreaSize = Vector3.one;

    [Header("Statistics")]
    [SerializeField] private int _spawnedCount;
    [SerializeField] private int _createdCount;

    protected const float HalfAreaScale = 0.5f;

    public event Action<T> ItemSpawned;

    protected ObjectPool<T> _pool;

    private Coroutine _spawnRoutine;
    private bool _isStarted;
    private Vector3 _requestedPosition;
    private bool _hasRequestedPosition;

    public override int SpawnedCount => _spawnedCount;

    public override int CreatedCount => _createdCount;

    public override int ActiveCount => _pool?.CountActive ?? 0;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<T>
        (
            createFunc: CreateItem,
            actionOnGet: HandleGet,
            actionOnRelease: HandleRelease,
            actionOnDestroy: HandleDestroy,
            collectionCheck: true,
            defaultCapacity: _poolSize,
            maxSize: _maxPoolSize
        );
    }

    protected virtual void OnEnable()
    {
        if (_autoSpawn && _isStarted)
            _spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    protected virtual void Start()
    {
        _isStarted = true;

        if (_autoSpawn)
            _spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    protected virtual void OnDisable()
    {
        if (_spawnRoutine == null)
            return;

        StopCoroutine(_spawnRoutine);
        _spawnRoutine = null;
    }
    protected T Spawn()
    {
        T item = _pool.Get();
        NotifyStatisticsChanged();
        return item;
    }

    protected T Spawn(Vector3 position)
    {
        _requestedPosition = position;
        _hasRequestedPosition = true;

        T item = _pool.Get();
        NotifyStatisticsChanged();
        return item;
    }

    protected void Release(T item)
    {
        _pool.Release(item);
        NotifyStatisticsChanged();
    }

    protected virtual void OnSpawned(T item)
    {
    }

    private IEnumerator SpawnRoutine()
    {
        var waitForSeconds = new WaitForSeconds(_repeatRate);

        while (enabled)
        {
            Spawn();
            yield return waitForSeconds;
        }
    }

    private T CreateItem()
    {
        GameObject instance = Instantiate(_prefab);
        T item = instance.GetComponent<T>();

        if (item == null)
        {
            Debug.LogError($"{name}: у префаба нет компонента {typeof(T).Name}", this);
            Destroy(instance);
            return null;
        }

        _createdCount++;
        NotifyStatisticsChanged();

        instance.SetActive(false);

        return item;
    }

    private void HandleGet(T item)
    {
        Vector3 position = _hasRequestedPosition ? _requestedPosition : GetRandomSpawnPosition();
        _hasRequestedPosition = false;

        item.transform.SetPositionAndRotation(position, Quaternion.identity);
        item.gameObject.SetActive(true);

        _spawnedCount++;
        OnSpawned(item);
        ItemSpawned?.Invoke(item);
    }

    private void HandleRelease(T item)
    {
        item.gameObject.SetActive(false);
    }

    private void HandleDestroy(T item)
    {
        if (item != null)
            Destroy(item.gameObject);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 randomOffset = new Vector3(
            UnityEngine.Random.Range(-spawnAreaSize.x * HalfAreaScale, spawnAreaSize.x * HalfAreaScale),
            UnityEngine.Random.Range(-spawnAreaSize.y * HalfAreaScale, spawnAreaSize.y * HalfAreaScale),
            UnityEngine.Random.Range(-spawnAreaSize.z * HalfAreaScale, spawnAreaSize.z * HalfAreaScale)
        );

        return spawnAreaCenter + randomOffset;
    }
}
