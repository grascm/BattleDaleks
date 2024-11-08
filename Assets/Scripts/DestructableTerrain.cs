using System.Collections.Generic;
using System.Threading;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Profiling;

struct DamagePoint
{
    public Vector2 Pos;
    public int Radius;

    public DamagePoint(Vector2 pos, int radius)
    {
        Pos = pos;
        Radius = radius;
    }
}

public class DestructableTerrain : MonoBehaviour
{
    [SerializeField] 
    private SpriteRenderer spriteRenderer;

    private Sprite _sprite;
    private Texture2D _texture;
    private Vector2 _textureOrigin;

    private GameObject _childForColliders;
    private int _terrainWidth;
    private int _terrainHeight;
    private bool[,] _hasTerrain;
    private BoxCollider2D[,] _colliders;
    private int _actualQuadSize;

    private Thread _thread;

    private readonly List<DamagePoint> _damagePoints = new();

    public void Damage(Vector2 pos, float radius)
    {
        int pixelRadius = (int)(radius * spriteRenderer.sprite.pixelsPerUnit);
        Vector2 texturePos = (Vector2)transform.InverseTransformPoint(pos) - _textureOrigin;
        Vector2 texturePixels = texturePos * spriteRenderer.sprite.pixelsPerUnit;
        _damagePoints.Add(new DamagePoint(texturePixels, pixelRadius));
    }

    public void FixedUpdate()
    {
        if (_damagePoints.Count > 0)
        {
            Profiler.BeginSample("Sample All");
            foreach (var damagePoint in _damagePoints)
            {
                for (int x = (int)damagePoint.Pos.x - damagePoint.Radius;
                     x < damagePoint.Pos.x + damagePoint.Radius;
                     x++)
                {
                    for (int y = (int)damagePoint.Pos.y - damagePoint.Radius;
                         y < damagePoint.Pos.y + damagePoint.Radius;
                         y++)
                    {
                        if (x < 0 || x >= _terrainWidth || y < 0 || y >= _terrainHeight) continue;
                        Profiler.BeginSample("Sample In");
                        if ((damagePoint.Pos - new Vector2(x, y)).magnitude < damagePoint.Radius)
                        {
                            _texture.SetPixel(x, y, new Color(0, 0, 0, 0));
                            _hasTerrain[x, y] = false;
                            if (_colliders[x, y] != null)
                                _colliders[x, y].enabled = false;
                        }
                        Profiler.EndSample();
                    }
                }
            }
            Profiler.EndSample();
            _texture.Apply();
            RebuildQuads();
            _damagePoints.Clear();
        }
    }

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _texture = new Texture2D(spriteRenderer.sprite.texture.width, spriteRenderer.sprite.texture.height);
        _texture.SetPixels(spriteRenderer.sprite.texture.GetPixels());
        _texture.Apply();

        var pivot = new Vector2(spriteRenderer.sprite.pivot.x / spriteRenderer.sprite.rect.width,
            spriteRenderer.sprite.pivot.y / spriteRenderer.sprite.rect.height);
        _sprite = Sprite.Create(_texture, spriteRenderer.sprite.rect, pivot, spriteRenderer.sprite.pixelsPerUnit);
        spriteRenderer.sprite = _sprite;

        _textureOrigin = -spriteRenderer.sprite.pivot / spriteRenderer.sprite.pixelsPerUnit;

        _childForColliders = new GameObject();
        _childForColliders.transform.SetParent(gameObject.transform, false);

        _terrainWidth = _texture.width;
        _terrainHeight = _texture.height;
        _colliders = new BoxCollider2D[_terrainWidth, _terrainHeight];
        _hasTerrain = new bool[_terrainWidth, _terrainHeight];

        var size = 1.0f / spriteRenderer.sprite.pixelsPerUnit;
        for (int x = 0; x < _terrainWidth; x++)
        {
            for (int y = 0; y < _terrainHeight; y++)
            {
                var pixel = _texture.GetPixel(x, y);
                _hasTerrain[x, y] = pixel.a > 0.8;
                if (_hasTerrain[x, y])
                {
                    var collider = _childForColliders.AddComponent<BoxCollider2D>();
                    collider.size = new Vector2(size, size);
                    collider.offset = _textureOrigin + new Vector2(size * (x + 0.5f), size * (y + 0.5f));
                    collider.enabled = false;
                    _colliders[x, y] = collider;
                }
            }
        }

        int quadSize = 1;
        while (quadSize < _terrainWidth && quadSize < _terrainHeight)
        {
            quadSize *= 2;
        }
        SetupQuads(quadSize/2);
    }

    private void SetupQuads(int quadSize)
    {
        var wQuads = _terrainWidth / quadSize;
        if (_terrainWidth % quadSize != 0)
        {
            wQuads++;
        }

        var hQuads = _terrainHeight / quadSize;
        if (_terrainHeight % quadSize != 0)
        {
            hQuads++;
        }

        for (int i = 0; i < wQuads; i++)
        {
            for (int j = 0; j < hQuads; j++)
            {
                BuildQuads(i, j, quadSize);
            }
        }
    }

    private void BuildQuads(int x, int y, int quadSize)
    {
        var colliderWidth = quadSize;
        var totalWidth = (x + 1) * quadSize;
        if (totalWidth > _terrainWidth)
        {
            colliderWidth -= totalWidth - _terrainWidth;
        }

        var colliderHeight = quadSize;
        var totalHeight = (y + 1) * quadSize;
        if (totalHeight > _terrainHeight)
        {
            colliderHeight -= totalHeight - _terrainHeight;
        }

        bool hasTerrain = false, hasSpace = false;
        for (int i = 0; i < colliderWidth; i++)
        {
            for (int j = 0; j < colliderHeight; j++)
            {
                var pixelX = x * quadSize + i;
                var pixelY = y * quadSize + j;

                if (_hasTerrain[pixelX, pixelY]) hasTerrain = true;
                else hasSpace = true;

                if (hasSpace && hasTerrain) break;
            }
            if (hasSpace && hasTerrain) break;
        }

        var currentCollider = _colliders[x * quadSize, y * quadSize];
        if (!hasTerrain)
        {
            if (currentCollider != null)
                currentCollider.enabled = false;
            return;
        }

        if (hasSpace)
        {
            if (currentCollider != null)
                currentCollider.enabled = false;
            BuildQuads(x*2, y*2, quadSize/2);
            if (colliderWidth > quadSize/2)
                BuildQuads(x*2+1, y*2, quadSize/2);
            if (colliderHeight > quadSize/2)
                BuildQuads(x*2, y*2+1, quadSize/2);
            if (colliderWidth > quadSize/2 && colliderHeight > quadSize/2)
                BuildQuads(x*2+1, y*2+1, quadSize/2);
            return;
        }

        if (_actualQuadSize < quadSize) _actualQuadSize = quadSize;

        var colliderWorldWidth = colliderWidth / spriteRenderer.sprite.pixelsPerUnit;
        var colliderWorldHeight = colliderHeight / spriteRenderer.sprite.pixelsPerUnit;


        currentCollider.enabled = true;
        var quadWorldSize = quadSize / spriteRenderer.sprite.pixelsPerUnit;
        currentCollider.size = new Vector2(colliderWorldWidth , colliderWorldHeight);
        currentCollider.offset = _textureOrigin + new Vector2(quadWorldSize * x + colliderWorldWidth * 0.5f, quadWorldSize * y + colliderWorldHeight * 0.5f);
    }

    private void RebuildQuads()
    {
        SetupQuads(_actualQuadSize);
    }
}
