using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;

public class Tower : LevelElement {
	[SerializeField] public string towerName;
	[SerializeField] public string description;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] public int health, damage;
    [SerializeField] public float reloadTime, shootForce;
	[SerializeField] CircleCollider2D detectionArea;
    [SerializeField] public List<float> shootingAngles;
	[SerializeField] protected Dictionary<Material, int> cost;
    [SerializeField] protected ParticleSystem hitParticlePrefab;
    [SerializeField] protected Color hitParticleColor;
	[SerializeField] protected AudioClip shootClip, scrapClip, pushClip;
    private bool canShoot;
	private Vector2 lookDirection;
	private Enemy2D target;

    void Start() {
        canShoot = true;
		shootingAngles.Add(0);
    }

    void FixedUpdate() {
		target = GetClosestEnemy();
		lookAtEnemy(target);
        if (canShoot && target != null) StartCoroutine(Shoot(lookDirection, shootForce));
    }
	
	protected Enemy2D GetClosestEnemy() {
		Vector3 pos = transform.position;
		float dist = float.PositiveInfinity;
		Enemy2D targ = null;

		Collider2D[] colliders = Physics2D.OverlapCircleAll(detectionArea.bounds.center, detectionArea.radius);

		foreach (Collider2D collider in colliders) {
			Enemy2D enemy = collider.GetComponent<Enemy2D>();
			if (enemy == null) continue;
			float d = (pos - enemy.transform.position).sqrMagnitude;
			if (d < dist) {
				targ = enemy;
				dist = d;
			}
		}

		return targ;
	}

	protected void lookAtEnemy(Enemy2D enemy)
	{
		if (enemy == null) return;
		lookDirection = enemy.transform.position - transform.position;
    	lookDirection = GetInterceptDirection(enemy, shootForce);
		transform.eulerAngles = new Vector3(0, 0, -90 + Mathf.Atan2(lookDirection.y, lookDirection.x) * 180 / Mathf.PI);
	}

	protected Vector2 GetInterceptDirection(Enemy2D enemy, float bulletSpeed)
	{
		Vector2 towerPosition = transform.position;
		Vector2 enemyPosition = enemy.transform.position;
		Vector2 enemyVelocity = enemy.GetComponent<Rigidbody2D>().linearVelocity;

		Vector2 relativePosition = enemyPosition - towerPosition;

		float a = Vector2.Dot(enemyVelocity, enemyVelocity) - bulletSpeed * bulletSpeed;
		float b = 2 * Vector2.Dot(relativePosition, enemyVelocity);
		float c = Vector2.Dot(relativePosition, relativePosition);

		float discriminant = b * b - 4 * a * c;

		// No possible interception; aim directly at the enemy.
		if (discriminant < 0)
			return relativePosition.normalized;

		float t1 = (-b + Mathf.Sqrt(discriminant)) / (2 * a);
		float t2 = (-b - Mathf.Sqrt(discriminant)) / (2 * a);

		float interceptTime = Mathf.Infinity;

		if (t1 > 0) interceptTime = t1;
		if (t2 > 0 && t2 < interceptTime) interceptTime = t2;

		if (float.IsInfinity(interceptTime))
			return relativePosition.normalized;

		Vector2 interceptPosition = enemyPosition + enemyVelocity * interceptTime;

		return (interceptPosition - towerPosition).normalized;
	}

    protected virtual IEnumerator Shoot(Vector2 shootDirection,float shootForce){
		foreach (float angle in shootingAngles)
		{
			Bullet newBullet = Instantiate(bulletPrefab,transform.position,Quaternion.identity);
			Vector2 thisShootDirection = Quaternion.Euler(0, 0, angle) * shootDirection;
			newBullet.setTarget("Enemy",thisShootDirection,shootForce);
			newBullet.setDamage(damage);
		}
		AudioHelper.PlaySoundWithRandomizedPitch(shootClip, 0.6f, 1.4f);
		canShoot = false;
		yield return new WaitForSeconds(reloadTime);
		canShoot = true;
	}

	public Dictionary<Material, int> getCost()
	{
		return cost;
	}

	public void Push()
	{
        Direction direction = DirectionUtils.DirectionDictionary.FirstOrDefault(x => x.Value == PlayerMovement.instance.currentDirection.normalized).Key;
        Tile targetTile = occupiedTile.neighbors[direction];
		if (targetTile.hasElement()) return;
		Vector3 targetLocation = gameObject.transform.position + (Vector3) DirectionUtils.DirectionDictionary[direction];
		StartCoroutine(MoveTo(targetLocation, 0.1f));
		targetTile.setElement(this);
		offHover();
		occupiedTile.setElement(null);
		occupiedTile = targetTile;
		AudioHelper.PlaySoundWithRandomizedPitch(pushClip, 0.8f, 1.2f);
	}

	protected IEnumerator MoveTo(Vector3 target, float timeToMove)
    {
        Vector3 startPos = gameObject.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < timeToMove)
        {
            float t = elapsedTime / timeToMove;
            
            gameObject.transform.position = Vector3.Lerp(startPos, target, t);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        gameObject.transform.position = target;
    }

	public void Scrap()
	{
		AudioHelper.PlaySoundWithRandomizedPitch(scrapClip, 0.8f, 1.2f);
		ParticleHelper.playParticle(hitParticlePrefab, transform.position, hitParticleColor);
		foreach (KeyValuePair<Material, int> materialCost in getCost())
            Inventory.inventory[materialCost.Key] += Mathf.FloorToInt(materialCost.Value * 50f * 0.01f);
		occupiedTile.destroyElement();
	}

    public override void onInteract()
    {
        Push();
    }

    public override void onMine()
    {
        Scrap();
    }

    public void takeDamage()
    {
		ParticleHelper.playParticle(hitParticlePrefab, transform.position, hitParticleColor);
        if (--health <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }

	public float GetDetectionRange()
	{
		return detectionArea.radius;
	}
	
	public bool canBeAfforded()
	{
		foreach (KeyValuePair<Material, int> materialCost in getCost())
            if (Inventory.inventory[materialCost.Key] < materialCost.Value) return false;
        return true;
	}
}
