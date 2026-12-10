using System.Collections;
using UnityEngine;

public class FoodBowl : MonoBehaviour
{
    public static FoodBowl instance;
    [SerializeField] public int startingHealth;
    [SerializeField] public HealthCarpet healthCarpet;
    [SerializeField] public ParticleSystem explodeParticle;
    [SerializeField] protected AudioClip explosionClip;
    [SerializeField] public Color particleColor;
    protected SpriteRenderer spriteRenderer;
    public int health;

    void Awake()
    {
        if (instance == null) instance = this;
        health = startingHealth;
        healthCarpet.UpdateSprite(health);
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        StartCoroutine(LevelManager.instance.EndGame());
    }

    public void Explode()
    {
        ParticleSystem particle = ParticleHelper.playParticle(explodeParticle, transform.position, particleColor);
        var main = particle.main;
        main.useUnscaledTime = true;
        particle.Play();
        spriteRenderer.enabled = false;
        AudioHelper.PlaySoundWithRandomizedPitch(explosionClip, 1f, 1f);
    }
}
