using UnityEngine;

// Sits on the collider that the punch animation turns on and off
public class PunchHitbox : MonoBehaviour
{
    public int damage = 50;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore the enemy's range trigger, only hit its body collider
        if (!other.CompareTag("Enemy") || other.isTrigger) return;

        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.OnHit(damage);
        }
    }
}
