using UnityEngine;

public class EnemyChasing : EnemyMoviment
{
    public override void Move(Transform target, bool attacking)
    {
        if(attacking)
        {
            rb.linearVelocity = Vector2.zero;
            SetWalk(false);
            SetIdle(false);
            return;
        }

        Vector2 direction = (target.position - transform.position).normalized;
        CheckFlip(direction);

        rb.linearVelocity = direction * speed;
        SetWalk(true);
    }
}
