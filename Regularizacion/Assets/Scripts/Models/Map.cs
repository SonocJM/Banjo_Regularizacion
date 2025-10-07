using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public enum MapType { Linea, Rectangulo, Circulo, Triangulo }

public class Map
{
    private Vector2Int _origin;
    private Vector2Int _size;
    private Tilemap _tilemap;
    private MapType _type;

    public Map(Vector2Int origin, Vector2Int size, Tilemap tilemap, MapType type)
    {
        _origin = origin;
        _size = size;
        _tilemap = tilemap;
        _type = type;
    }

    public Vector2 Origin
    {
        get
        {
            return _origin;
        }
    }

    public Vector2 Size
    {
        get
        {
            return _size;
        }
    }

}
