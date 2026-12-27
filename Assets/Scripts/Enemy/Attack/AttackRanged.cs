using Unity.VisualScripting;
using UnityEngine;

public class AttackRanged : EnemyAttack
{
    public GameObject prefab;
    public Transform point;
    public float speed;
    public float lifeTimer;

    private Transform copyTarget;

    protected override void Attack(Transform target)
    {
        copyTarget = target;
        animator.SetTrigger("Melee");
    }

    public void Fire()
    {
        Vector2 direction = (copyTarget.position - point.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle += 90;
        
        Rigidbody2D rb = Instantiate(prefab, point.position, Quaternion.Euler(0, 0, angle)).GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * speed;
      
        Destroy(rb.gameObject, lifeTimer);
    }
}
