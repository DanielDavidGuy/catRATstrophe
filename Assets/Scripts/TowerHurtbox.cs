using System.Collections;
using UnityEngine;

public class TowerHurtbox : MonoBehaviour
{
    [SerializeField] protected Tower tower;
    [SerializeField] protected float IFrames;
    protected bool invulnerable;

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Enemy2D>(out Enemy2D enemy) && !invulnerable)
        {
            StartCoroutine(TowerHit(enemy));
        }
    }

    protected IEnumerator TowerHit(Enemy2D enemy)
    {
        Debug.Log("Ouch!");
        enemy.TakeDamage(1);
        tower.takeDamage();
        invulnerable = true;
        yield return new WaitForSeconds(IFrames);
        invulnerable = false;
    }
}
