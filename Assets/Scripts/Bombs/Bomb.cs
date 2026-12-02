using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class Bomb : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private float _minFadeDuration = 2f;
    [SerializeField] private float _maxFadeDuration = 5f;

    [Header("Explosion")]
    [SerializeField] private float _explosionRadius = 4f;
    [SerializeField] private float _explosionForce = 700f;
    [SerializeField] private float _upwardsModifier = 1.5f;
    [SerializeField] private LayerMask _affectedLayers = ~0;
    [SerializeField] private float _fallLimitY = -10f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int SurfaceId = Shader.PropertyToID("_Surface");
    private static readonly int BlendId = Shader.PropertyToID("_Blend");
    private static readonly int BlendModePreserveSpecularId = Shader.PropertyToID("_BlendModePreserveSpecular");
    private static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlendId = Shader.PropertyToID("_DstBlend");
    private static readonly int SrcBlendAlphaId = Shader.PropertyToID("_SrcBlendAlpha");
    private static readonly int DstBlendAlphaId = Shader.PropertyToID("_DstBlendAlpha");
    private static readonly int ZWriteId = Shader.PropertyToID("_ZWrite");

    private Rigidbody _rigidbody;
    private Renderer _bombRenderer;
    private Material _material;
    private Color _baseColor = Color.black;
    private bool _isExploded;
    private Coroutine _countdownRoutine;

    public event Action<Bomb> Exploded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _bombRenderer = GetComponent<Renderer>();
        _material = new Material(_bombRenderer.sharedMaterial);
        _bombRenderer.material = _material;

        if (_material.HasProperty(BaseColorId))
            _baseColor = _material.GetColor(BaseColorId);
        else if (_material.HasProperty(ColorId))
            _baseColor = _material.GetColor(ColorId);
    }

    private void Update()
    {
        if (!_isExploded && transform.position.y < _fallLimitY)
            Explode();
    }

    public void ResetState()
    {
        StopCountdown();
        _isExploded = false;

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;

        SetTransparent(false);
        SetAlpha(1f);
    }

    public void StartCountdown()
    {
        StopCountdown();
        _countdownRoutine = StartCoroutine(CountdownRoutine());
    }

    public void SetAlpha(float alpha)
    {
        Color color = _baseColor;
        color.a = Mathf.Clamp01(alpha);

        if (_material.HasProperty(BaseColorId))
            _material.SetColor(BaseColorId, color);

        if (_material.HasProperty(ColorId))
            _material.SetColor(ColorId, color);
    }

    private IEnumerator CountdownRoutine()
    {
        float duration = UnityEngine.Random.Range(_minFadeDuration, _maxFadeDuration);

        SetTransparent(true);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(1f - elapsed / duration);
            yield return null;
        }

        _countdownRoutine = null;
        Explode();
    }

    private void Explode()
    {
        if (_isExploded)
            return;

        _isExploded = true;
        StopCountdown();

        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius, _affectedLayers);

        foreach (Collider collider in colliders)
        {
            if (!collider.TryGetComponent(out Rigidbody target) || target == _rigidbody)
                continue;

            target.AddExplosionForce(_explosionForce, transform.position, _explosionRadius, _upwardsModifier);
        }

        Exploded?.Invoke(this);
    }

    private void StopCountdown()
    {
        if (_countdownRoutine == null)
            return;

        StopCoroutine(_countdownRoutine);
        _countdownRoutine = null;
    }

    private void SetTransparent(bool isTransparent)
    {
        if (!_material.HasProperty(SurfaceId))
            return;

        if (isTransparent)
        {
            _material.SetFloat(SurfaceId, 1f);
            _material.SetFloat(BlendId, 0f);
            _material.SetFloat(BlendModePreserveSpecularId, 0f);
            _material.SetFloat(SrcBlendId, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            _material.SetFloat(DstBlendId, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            _material.SetFloat(SrcBlendAlphaId, (float)UnityEngine.Rendering.BlendMode.One);
            _material.SetFloat(DstBlendAlphaId, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            _material.SetFloat(ZWriteId, 0f);

            _material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            _material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            _material.DisableKeyword("_ALPHATEST_ON");

            _material.SetOverrideTag("RenderType", "Transparent");
            _material.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            _material.SetFloat(SurfaceId, 0f);
            _material.SetFloat(BlendModePreserveSpecularId, 1f);
            _material.SetFloat(SrcBlendId, (float)UnityEngine.Rendering.BlendMode.One);
            _material.SetFloat(DstBlendId, (float)UnityEngine.Rendering.BlendMode.Zero);
            _material.SetFloat(SrcBlendAlphaId, (float)UnityEngine.Rendering.BlendMode.One);
            _material.SetFloat(DstBlendAlphaId, (float)UnityEngine.Rendering.BlendMode.Zero);
            _material.SetFloat(ZWriteId, 1f);

            _material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            _material.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            _material.SetOverrideTag("RenderType", "Opaque");
            _material.renderQueue = (int)RenderQueue.Geometry;
        }
    }
}
