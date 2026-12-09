using UnityEngine;
using System.Collections;
using System;

public class Bullet : MonoBehaviour
{
    private float hitDamage;
    [SerializeField] private float lifetime;
	private string target;
	protected Rigidbody2D rb;
	protected float speed;

	public void setTarget(string name,Vector3 dir,float force){
		target = name;
		rb = GetComponent<Rigidbody2D>();
		speed=force;
		transform.up=dir;
		StartCoroutine(startCountdown());
	}
	
	public void setDamage(int damage) {
		hitDamage = damage;
	}

	public IEnumerator startCountdown(){
		yield return new WaitForSeconds(lifetime);
		Destroy(this.gameObject);
    }
	void FixedUpdate(){
		rb.linearVelocity = transform.up*speed;
	}

	void OnTriggerEnter2D(Collider2D other) {
		if (other.tag == target) {
			Enemy2D enemy = other.GetComponent<Enemy2D>();
			float damageToDeal = Math.Min(enemy.getCurrentHealth(), hitDamage);
			enemy.TakeDamage(damageToDeal);
			hitDamage -= damageToDeal;
			if (hitDamage <= 0) Die();
		}
	}

	void Die()
	{
		Destroy(gameObject);
	}
}
