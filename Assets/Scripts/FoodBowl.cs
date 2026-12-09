using UnityEngine;

public class FoodBowl : MonoBehaviour
{
    public static FoodBowl instance;
    [SerializeField] public int startingHealth;
    [SerializeField] public HealthCarpet healthCarpet;
    public int health;

    void Awake()
    {
        if (instance == null) instance = this;
        health = startingHealth;
        healthCarpet.UpdateSprite(health);
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Enemy2D>(out Enemy2D enemy))
        {
            enemy.Die();
            takeDamage();
        }
    }

    void takeDamage()
    {
        health--;
        healthCarpet.UpdateSprite(health);
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Destroy(gameObject); // don't destroy this
        Debug.Log("Food bowl died.");
    }
}
