using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;

public class TowerPlacer : MonoBehaviour
{
    [SerializeField] private Tower[] towerPrefabs;
    [SerializeField] private TileSelector tileSelector;
    [Range(0,100)]
	[SerializeField] private int scrapPercentage;
    private PlayerInput input;
    private InputAction placeAction, mineAction;
    public int selectedTower;

    void Awake()
    {
        input = new PlayerInput();
        placeAction = input.Player.Place;
        mineAction = input.Player.Mine;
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
        Tile tile = tileSelector.selectedTile;
        if (placeAction.WasPerformedThisFrame()) {
            switch (tile.getElement()) {
                case Tower tower:
                    pushTower(tile);
                    break;
                case null:
                    placeTower(tile);
                    break;
            }
        } else if (mineAction.WasPerformedThisFrame()) {
            switch (tile.getElement()) {
                case Tower tower:
                    removeTower(tile, tower);
                    break;
                case Resource resource:
                    resource.mine();
                    break;
                case null:
                    break;
            }
        }  
    }

    private void placeTower(Tile tile) {
        Tower tower = towerPrefabs[selectedTower];
        if (!canAfford(tower)) return;
        tile.placeElement(tower).onHover();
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

    private void pushTower(Tile tile)
    {
        Direction direction = DirectionUtils.DirectionDictionary.FirstOrDefault(x => x.Value == PlayerMovement.instance.currentDirection.normalized).Key;
        tile.pushElement(direction);
    }

    private void updateSelection()
    {
        if (Keyboard.current == null) return;
        for (int i = 0; i < towerPrefabs.Length; i++)
        {
            Key key = Key.Digit1 + i;
            if (Keyboard.current[key].wasPressedThisFrame) selectedTower = i;
        }
    }
}
