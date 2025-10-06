using UnityEngine;

public class WeaponRay : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    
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

        
        var hit = Physics2D.CircleCast(_lineStart, lineRenderer.endWidth / 2, _direction, (_lineEnd - _lineStart).magnitude, _layerMask);
        if (hit.collider != null)
        {
            var limitRay = hit.centroid - _lineStart;
            distDelta = Mathf.Min(distDelta, limitRay.magnitude);
            _lineEnd = hit.centroid;

            var objectToDamage = hit.collider.gameObject.GetComponentInParent<AliveObject>();
            if (objectToDamage != null)
                objectToDamage.Damage(_dps * Time.deltaTime);

            var terrainToDamage = hit.collider.gameObject.GetComponentInParent<DestructableTerrain>();
            if (terrainToDamage != null)
                terrainToDamage.Damage(hit.centroid, lineRenderer.endWidth/2, _dps * Time.deltaTime);
            
        }
        
        if (!_emitting)
        {
            _lineStart += _direction * distDelta;
            if ((_lineEnd - _lineStart).magnitude < lineRenderer.endWidth / 2)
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
