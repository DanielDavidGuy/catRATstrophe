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
    [SerializeField] private AudioClip placeSound;
	private AudioSource audioSource;
    private PlayerInput input;
    private InputAction placeAction, mineAction;
    public int selectedTower;

    void Awake()
    {
        input = new PlayerInput();
        placeAction = input.Player.Place;
        mineAction = input.Player.Mine;
		audioSource = GetComponent<AudioSource>();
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
        Tile targetTile = tileSelector.selectedTile;
        LevelElement targetElement = targetTile.getElement();
        if (placeAction.WasPerformedThisFrame()) {
            if (!targetTile.hasElement()) placeTower(targetTile);
            else if (targetElement != null) targetElement.onInteract();
        } else if (mineAction.WasPerformedThisFrame()) {
            if (targetElement != null) targetElement.onMine();
        }  
    }

    private void placeTower(Tile tile) {
        Tower tower = towerPrefabs[selectedTower];
        if (!canAfford(tower)) return;
        tile.placeElement(tower).onHover();
        foreach (KeyValuePair<Material, int> cost in tower.getCost())
            Inventory.inventory[cost.Key] -= cost.Value;
        AudioHelper.PlaySoundWithRandomizedPitch(audioSource, placeSound, 0.9f, 1.1f);
    }

    private bool canAfford(Tower tower) {
        foreach (KeyValuePair<Material, int> cost in tower.getCost())
            if (Inventory.inventory[cost.Key] < cost.Value) return false;
        return true;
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
