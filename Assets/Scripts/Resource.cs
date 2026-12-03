using System.Collections;
using UnityEngine;

public class Resource : LevelElement {
    [SerializeField] private int capacity;
    [SerializeField] private Material material;
    [SerializeField] private int materialPerHit;
    // [SerializeField] private float refreshTime;
    private int materialsLeft;

    void Start()
    {
        materialsLeft = capacity;
    }

    public bool hasMaterials()
    {
        return materialsLeft > 0;
    }

    public void mine()
    {
		Inventory.inventory[material] += materialPerHit;
        if (--materialsLeft <= 0) Destroy(gameObject);
    }

    // public IEnumerator refreshResources()
    // {
	// 	yield return new WaitForSeconds(refreshTime);
	// 	materialsLeft = capacity;
    // }
}
