using System;
using UnityEngine;
using System.Collections.Generic;

public class Tile : MonoBehaviour
{
	[SerializeField] private Color baseColor, offsetColor;
	[SerializeField] private SpriteRenderer spriteRenderer;
	[SerializeField] private GameObject highlightTile;
	[SerializeField] private LevelElement startingElement;
	private LevelElement levelElement;
	[SerializeField] public Dictionary<Vector2, Tile> neighbors = new Dictionary<Vector2, Tile>();
	
	// [Range(0f, 1f)]
	// [SerializeField] private float highlightIntensity = 0.5f;

	void Awake()
	{
		highlightTile.SetActive(false);
	}
	void Start()
	{
		if (startingElement != null) placeElement(startingElement);
	}
	public void initializeColor(bool isOffset)
	{
		spriteRenderer.color = isOffset ? offsetColor : baseColor;
	}

	public void onHover()
	{
		highlightTile.SetActive(true);
		if (levelElement != null) levelElement.onHover();
	}

	public void offHover()
	{
		highlightTile.SetActive(false);
		if (levelElement != null) levelElement.offHover();
	}

	public LevelElement placeElement(LevelElement elementPrefab)
	{
		levelElement = Instantiate(elementPrefab, transform);
		return levelElement;
	}

	public LevelElement getElement()
	{
		return levelElement;
	}

	public bool hasElement()
	{
		return levelElement != null;
	}

	public void destroyElement()
	{
		if (levelElement == null) return;
		Destroy(((MonoBehaviour)levelElement).gameObject);
		levelElement = null;
	}

	public void FindNeighbors(Dictionary<Vector2, Tile> tileLookup)
    {
        Vector2 pos = transform.position;
        Vector2[] directions =
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right
        };

        foreach (Vector2 direction in directions)
        {
            Vector2 neighborPos = pos + direction;
            if (tileLookup.TryGetValue(neighborPos, out Tile neighbor)) neighbors.Add(direction, neighbor);
        }
    }
}
