using System.Collections;
using UnityEngine;

public class Resource : LevelElement {
    [SerializeField] private int capacity;
    [SerializeField] private Material material;
    [SerializeField] private int materialPerHit;
    [SerializeField] protected ParticleSystem particlePrefab;
    [SerializeField] protected Color particleColor;
    [SerializeField] protected AudioClip hitSound;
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
        AudioHelper.PlaySoundWithRandomizedPitch(hitSound, 0.7f, 0.9f);
        if (--materialsLeft <= 0) occupiedTile.destroyElement();
    }
}
