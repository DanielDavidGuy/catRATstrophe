using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Tower : LevelElement {
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int health, damage;
    [SerializeField] private float reloadTime, shootForce;
	[SerializeField] CircleCollider2D detectionArea;
    [SerializeField] private List<float> shootingAngles;
	[SerializeField] private Dictionary<Material, int> cost;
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
		lookDirection += enemy.GetComponent<Rigidbody2D>().linearVelocity * 0.6f;
		transform.eulerAngles = new Vector3(0, 0, -90 + Mathf.Atan2(lookDirection.y, lookDirection.x) * 180 / Mathf.PI);
	}

    protected virtual IEnumerator Shoot(Vector2 shootDirection,float shootForce){
		foreach (float angle in shootingAngles)
		{
			Bullet newBullet = Instantiate(bulletPrefab,transform.position,Quaternion.identity);
			Vector2 thisShootDirection = Quaternion.Euler(0, 0, angle) * shootDirection;
			newBullet.setTarget("Enemy",thisShootDirection,shootForce);
			newBullet.setDamage(damage);
		}
		
		canShoot = false;
		yield return new WaitForSeconds(reloadTime);
		canShoot = true;
	}

	public Dictionary<Material, int> getCost()
	{
		return cost;
	}
}
