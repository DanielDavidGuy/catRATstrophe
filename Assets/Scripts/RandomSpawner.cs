using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

public class RandomSpawner : MonoBehaviour {
    [SerializeField] protected Tilemap tilemap;
    [SerializeField] protected LevelElement testElement;
    [SerializeField] protected LevelElement testElement2;
    protected List<Tile> tiles;
    protected List<Tile> boundaryTiles;

    void Start() {
        tiles = new List<Tile>();
        boundaryTiles = new List<Tile>();

        foreach (Transform child in tilemap.transform) {
            if (child.CompareTag("Tile")) tiles.Add(child.GetComponent<Tile>());
        }

        Dictionary<Vector2, Tile> tileLookup = new Dictionary<Vector2, Tile>();
        foreach (Tile tile in tiles) tileLookup[tile.transform.position] = tile;
        foreach (Tile tile in tiles) tile.FindNeighbors(tileLookup);
        foreach (Tile tile in tiles) if (tile.neighbors.Count < 4) boundaryTiles.Add(tile);
    }

    public void SpawnRandom(LevelElement element, bool onBoundary=false) {
        List<Tile> applicableTiles = onBoundary ? boundaryTiles : tiles;
        applicableTiles = applicableTiles.Where(tile => !tile.hasElement()).ToList();
        applicableTiles[Random.Range(0, applicableTiles.Count)].placeElement(element);
    }
}