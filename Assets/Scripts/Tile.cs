using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Tile : MonoBehaviour
{
	[SerializeField] private Color baseColor, offsetColor;
	[SerializeField] private SpriteRenderer spriteRenderer;
	[SerializeField] private GameObject highlightTile;
	[SerializeField] private LevelElement startingElement;
	[SerializeField] private bool overrideOccupied;
	public LevelElement levelElement;
	[SerializeField] public Dictionary<Direction, Tile> neighbors = new Dictionary<Direction, Tile>();
	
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
		levelElement.occupiedTile = this;
		return levelElement;
	}

	public void setElement(LevelElement element)
	{
		levelElement = element;
	}

	public LevelElement getElement()
	{
		return levelElement;
	}

	public bool hasElement()
	{
		if (overrideOccupied) return true;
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
        foreach (KeyValuePair<Direction, Vector2> keyValuePair in DirectionUtils.DirectionDictionary)
        {
            Vector2 neighborPos = pos + keyValuePair.Value;
            if (tileLookup.TryGetValue(neighborPos, out Tile neighbor)) neighbors.Add(keyValuePair.Key, neighbor);
        }
    }

}
