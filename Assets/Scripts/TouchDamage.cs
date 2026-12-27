using UnityEditor.Callbacks;
using UnityEngine;

public class TouchDamage : MonoBehaviour
{
    public float damage;
    public float knockbackForce;
    public float knockbackDuration;
    public Transform attackPoint;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Health health = collision.GetComponent<Health>();
            if(health)
                health.TakeDamage(damage);

            PlayerController playerController = collision.GetComponent<PlayerController>();
            if(playerController)
                playerController.Knockback(attackPoint, knockbackForce, knockbackDuration);
        }
    }
}
