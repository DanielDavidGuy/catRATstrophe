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
	private LevelElement levelElement;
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

	public void pushElement(Direction direction)
	{
		Tile targetTile = neighbors[direction];
		if (targetTile.hasElement()) return;
		Vector3 targetLocation = levelElement.gameObject.transform.position + (Vector3) DirectionUtils.DirectionDictionary[direction];
		StartCoroutine(MoveElement(levelElement, targetLocation, 0.1f));
		targetTile.setElement(levelElement);
		levelElement.offHover();
		levelElement = null;
	}

	protected IEnumerator MoveElement(LevelElement element, Vector3 target, float timeToMove)
    {
        Vector3 startPos = element.gameObject.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < timeToMove)
        {
            float t = elapsedTime / timeToMove;
            
            element.gameObject.transform.position = Vector3.Lerp(startPos, target, t);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        element.gameObject.transform.position = target;
    }

}
