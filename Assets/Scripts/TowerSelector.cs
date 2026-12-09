using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerSelector : MonoBehaviour
{
    [SerializeField] Transform towerCursor;
    [SerializeField] TowerSelectorPopup towerSelectorPopup;
    protected TowerSlot[] towerSlots;
    protected int index = 0;
    public static Tower selectedTower;
    void Start()
    {
        towerSlots = GetComponentsInChildren<TowerSlot>();
        SelectTower(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!LevelManager.gameOn) return;
        updateSelection();
    }

    private void updateSelection()
    {
        if (Keyboard.current == null) return;
        for (int i = 0; i < towerSlots.Length; i++)
        {
            Key key = Key.Digit1 + i;
            if (Keyboard.current[key].wasPressedThisFrame) {
                towerSelectorPopup.showPopup(SelectTower(i));
            }
        }
    }

    private TowerSlot SelectTower(int i)
    {
        index = i;
        TowerSlot selectedTowerSlot = towerSlots[i];
        selectedTowerSlot.Select();
        StartCoroutine(LerpTowerCursor(selectedTowerSlot.gameObject.transform.position, 0.05f));
        selectedTower = selectedTowerSlot.tower;
        return selectedTowerSlot;
    }

    IEnumerator LerpTowerCursor(Vector3 target, float timeToMove)
    {
        Vector3 startPosition = towerCursor.position;
        float elapsedTime = 0f;

        while (elapsedTime < timeToMove)
        {
            towerCursor.position = Vector3.Lerp(startPosition, target, elapsedTime / timeToMove);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        towerCursor.position = target;
    }

}
