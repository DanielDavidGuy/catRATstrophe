using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System;

public class TowerPlacer : MonoBehaviour
{
    [SerializeField] private Tower[] towerPrefabs;
    [SerializeField] private TileSelector tileSelector;
    [Range(0,100)]
	[SerializeField] private int scrapPercentage;
    private PlayerInput input;
    private InputAction placeAction;
    public int selectedTower;

    void Awake()
    {
        input = new PlayerInput();
        placeAction = input.Player.Place;
    }

    void OnEnable()
    {
        input.Player.Enable();
    }

    void OnDisable()
    {
        input.Player.Disable();
    }

    void Update()
    {
        updateSelection();
        if (!placeAction.WasPerformedThisFrame()) return;
        Tile tile = tileSelector.selectedTile;
        if (tile == null) return;
        switch (tile.getElement()) {
            case Resource resource when resource.hasMaterials():
                resource.mine();
                break;
            case Tower tower:
                removeTower(tile, tower);
                break;
            case null:
                placeTower(tile);
                break;
        }
    }

    private void placeTower(Tile tile) {
        Tower tower = towerPrefabs[selectedTower];
        if (!canAfford(tower)) return;
        tile.placeElement(tower);
        foreach (KeyValuePair<Material, int> cost in tower.getCost())
            Inventory.inventory[cost.Key] -= cost.Value;
    }

    private bool canAfford(Tower tower) {
        foreach (KeyValuePair<Material, int> cost in tower.getCost())
            if (Inventory.inventory[cost.Key] < cost.Value) return false;
        return true;
    }

    private void removeTower(Tile tile, Tower tower) {
        foreach (KeyValuePair<Material, int> cost in tower.getCost())
            Inventory.inventory[cost.Key] += Mathf.FloorToInt(cost.Value * scrapPercentage * 0.01f);
        tile.destroyElement();
    }

    private void updateSelection()
    {
        if (Keyboard.current == null) return;
        for (int i = 0; i < towerPrefabs.Length; i++)
        {
            Key key = Key.Digit1 + i;
            if (Keyboard.current[key].wasPressedThisFrame) 
            {selectedTower = i;
            Debug.Log(i);}
        }
    }
}
