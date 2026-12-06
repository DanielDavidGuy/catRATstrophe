using System.Collections;
using UnityEngine;

public class Resource : LevelElement {
    [SerializeField] private int capacity;
    [SerializeField] private Material material;
    [SerializeField] private int materialPerHit;
    [SerializeField] protected ParticleSystem particlePrefab;
    [SerializeField] protected Color particleColor;
    // [SerializeField] private float refreshTime;
    private int materialsLeft;

    void Start()
    {
        materialsLeft = capacity;
    }

    public override void onMine()
    {
        mine();
    }

    public void mine()
    {
		Inventory.inventory[material] += materialPerHit;
        ParticleHelper.playParticle(particlePrefab, transform.position, particleColor);
        if (--materialsLeft <= 0) occupiedTile.destroyElement();
    }

    // public IEnumerator refreshResources()
    // {
	// 	yield return new WaitForSeconds(refreshTime);
	// 	materialsLeft = capacity;
    // }
}
