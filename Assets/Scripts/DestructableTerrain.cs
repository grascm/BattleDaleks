using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

class QuadColliders
{
    public List<BoxCollider2D> Colliders = new List<BoxCollider2D>();
    public float AccumulatedDamage = 0;
}

public class DestructableTerrain : MonoBehaviour
{
    [SerializeField] 
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private int quadSize;

    [SerializeField]
    private int durability;

    private Sprite _sprite;
    private Texture2D _texture;
    private Vector2 _textureOrigin;

    private GameObject _childForColliders;
    private int _terrainWidth;
    private int _terrainHeight;
    private bool[,] _hasTerrain;
    private QuadColliders[,] _colliders;
    private int _wQuads, _hQuads;

    private Thread _thread;

    public void Damage(Vector2 pos, float radius, float value)
    {
        int pixelRadius = (int)Math.Ceiling(radius * spriteRenderer.sprite.pixelsPerUnit);
        Vector2 texturePos = (Vector2)transform.InverseTransformPoint(pos) - _textureOrigin;
        Vector2 texturePixels = texturePos * spriteRenderer.sprite.pixelsPerUnit;

        Vector2 minPos = new Vector2(texturePixels.x - pixelRadius - 1, texturePixels.y - pixelRadius - 1);
        Vector2 maxPos = new Vector2(texturePixels.x + pixelRadius + 1, texturePixels.y + pixelRadius + 1);

        for (int x = (int)minPos.x/quadSize;
                     x <= Math.Ceiling(maxPos.x/quadSize);
                     x++)
        {
            for (int y = (int)minPos.y / quadSize;
                     y <= Math.Ceiling(maxPos.y / quadSize);
                    y++)
            {
                if (x < 0 || x >= _wQuads || y < 0 || y >= _hQuads) continue;
                if (_colliders[x, y] == null) continue;

                _colliders[x, y].AccumulatedDamage += value;
            }
        }
    }

    public void FixedUpdate()
    {
        bool textureChanged = false;
        for (int i = 0; i < _wQuads; i++)
        {
            for (int j = 0; j < _hQuads; j++)
            {
                if (_colliders[i, j] != null && _colliders[i, j].AccumulatedDamage >= durability)
                {
                    for (int x = i * quadSize; x < (i+1) * quadSize; x++)
                    {
                        for (int y = j * quadSize; y < (j+1) * quadSize; y++)
                        {
                            if (x >= _terrainWidth || y >= _terrainHeight) continue;

                            _texture.SetPixel(x, y, new Color(0, 0, 0, 0));
                            _hasTerrain[x, y] = false;
                            textureChanged = true;
                        }
                    }

                    foreach (var col in _colliders[i, j].Colliders)
                    {
                        col.enabled = false;
                    }
                    _colliders[i, j] = null;
                }
            }
        }

        if (textureChanged) _texture.Apply();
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
        _hasTerrain = new bool[_terrainWidth, _terrainHeight];

        var size = 1.0f / spriteRenderer.sprite.pixelsPerUnit;
        for (int x = 0; x < _terrainWidth; x++)
        {
            for (int y = 0; y < _terrainHeight; y++)
            {
                var pixel = _texture.GetPixel(x, y);
                _hasTerrain[x, y] = pixel.a > 0.8;
            }
        }

        SetupQuads();
    }

    private void SetupQuads()
    {
        _wQuads = _terrainWidth / quadSize;
        if (_terrainWidth % quadSize != 0)
        {
            _wQuads++;
        }

        _hQuads = _terrainHeight / quadSize;
        if (_terrainHeight % quadSize != 0)
        {
            _hQuads++;
        }

        _colliders = new QuadColliders[_wQuads, _hQuads];
        for (int i = 0; i < _wQuads; i++)
        {
            for (int j = 0; j < _hQuads; j++)
            {
                _colliders[i, j] = new QuadColliders();
                BuildQuads(i, j, quadSize, _colliders[i, j]);
            }
        }
    }

    private void BuildQuads(int x, int y, int quadSize, QuadColliders colliders)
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

        if (!hasTerrain)
        {
            return;
        }

        if (hasSpace)
        {
            BuildQuads(x*2, y*2, quadSize/2, colliders);
            if (colliderWidth > quadSize/2)
                BuildQuads(x*2+1, y*2, quadSize/2, colliders);
            if (colliderHeight > quadSize/2)
                BuildQuads(x*2, y*2+1, quadSize/2, colliders);
            if (colliderWidth > quadSize/2 && colliderHeight > quadSize/2)
                BuildQuads(x*2+1, y*2+1, quadSize/2, colliders);
            return;
        }

        var currentCollider = _childForColliders.AddComponent<BoxCollider2D>();
        colliders.Colliders.Add(currentCollider);

        var colliderWorldWidth = colliderWidth / spriteRenderer.sprite.pixelsPerUnit;
        var colliderWorldHeight = colliderHeight / spriteRenderer.sprite.pixelsPerUnit;

        var quadWorldSize = quadSize / spriteRenderer.sprite.pixelsPerUnit;
        currentCollider.size = new Vector2(colliderWorldWidth , colliderWorldHeight);
        currentCollider.offset = _textureOrigin + new Vector2(quadWorldSize * x + colliderWorldWidth * 0.5f, quadWorldSize * y + colliderWorldHeight * 0.5f);
        currentCollider.enabled = true;
    }

    private void RebuildQuads()
    {
        SetupQuads();
    }
}
