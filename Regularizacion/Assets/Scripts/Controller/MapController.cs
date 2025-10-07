using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
public class MapController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject grid = new GameObject();
        grid.name = "Grid";

        grid.AddComponent<Grid>();

        Grid plane = grid.GetComponent<Grid>();
        plane.cellLayout = GridLayout.CellLayout.Rectangle;
        plane.cellSize = new Vector3(1, 0.5f, 1);

        GameObject tilemap = new GameObject();
        tilemap.name = "tilemap";

        tilemap.AddComponent<Tilemap>();
        tilemap.AddComponent<TilemapRenderer>();

        tilemap.transform.parent = grid.transform;

        Tilemap map = tilemap.GetComponent<Tilemap>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
