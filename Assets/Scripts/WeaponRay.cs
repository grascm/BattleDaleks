using UnityEngine;

public class WeaponRay : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    private const float MinimalRaySize = 0.001f;
    
    private Transform _origin;
    private Vector2 _direction;
    private LayerMask _layerMask;
    private float _speed;
    private bool _active;
    private bool _emitting;
    private float _dps;

    private Vector2 _lineStart;
    private Vector2 _lineEnd;
    
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }
    
    void Update()
    {
        if (!_active) return;

        var distDelta = Time.deltaTime * _speed;
        if (_emitting)
        {
            if ((Vector2)_origin.forward != _direction)
            {
                var rayObject = Instantiate(gameObject, transform.parent, true);
                var ray = rayObject.GetComponent<WeaponRay>();
                ray._origin = _origin;
                ray._direction = _direction;
                ray._layerMask = _layerMask;
                ray._speed = _speed;
                ray._active = _active;
                ray._emitting = false;
                ray._dps = _dps;
                ray._lineStart = _lineStart;
                ray._lineEnd = _lineEnd;

                _lineEnd = _lineStart = _origin.position;
                _direction = _origin.forward;
            } else {
                _lineStart = _origin.position;
            }
        }

        _lineEnd += _direction * distDelta;

        
        var hit = Physics2D.Raycast(_lineStart, _direction, float.PositiveInfinity, _layerMask);
        if (hit.collider != null)
        {
            var originalRay = _lineEnd - _lineStart;
            var limitRay = hit.point - _lineStart;
            if (limitRay.magnitude < originalRay.magnitude)
            {
                distDelta = Mathf.Min(distDelta, limitRay.magnitude);
                _lineEnd = hit.point;
                var objectToDamage = hit.collider.gameObject.GetComponentInParent<AliveObject>();
                if (objectToDamage != null)
                    objectToDamage.Damage(_dps * Time.deltaTime);

                var terrainToDamage = hit.collider.gameObject.GetComponentInParent<DestructableTerrain>();
                if (terrainToDamage != null)
                    terrainToDamage.Damage(hit.point, lineRenderer.endWidth/2, _dps * Time.deltaTime);
            }
        }
        
        if (!_emitting)
        {
            _lineStart += _direction * distDelta;
            if ((_lineEnd - _lineStart).magnitude < MinimalRaySize)
            {
                Destroy(gameObject);
            }
        }
        
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, _lineStart);
        lineRenderer.SetPosition(1, _lineEnd);
    }
    
    public void StartEmitting(Transform origin, float speed, LayerMask layerMask, float dps)
    {
        _origin = origin;
        _direction = origin.forward;
        _lineStart = _lineEnd = origin.position;

        _speed = speed;
        _layerMask = layerMask;
        _dps = dps;

        _emitting = true;
        _active = true;
    }

    public void StopEmitting()
    {
        _emitting = false;
    }
}
