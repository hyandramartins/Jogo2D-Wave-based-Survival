using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class EnemyRetreating : EnemyMoviment
{
    public float minDistance;
    public float maxDistance;
    public float speedRetreating;

    private bool retreating;
    
    public override void Move(Transform target, bool isAttacking)
    {
        if(isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            SetWalk(false);
            SetIdle(false);
            return;
        }

        Vector2 direction = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.position);

        if(distance >= maxDistance)
        {
            CheckFlip(direction);
            rb.linearVelocity = direction * speed;
            SetWalk(true);
            return;
        }
        if(distance <= minDistance && retreating == false)
        {
            retreating = true;
        }
        if(distance < maxDistance && distance > minDistance && retreating == true)
        {
            retreating = false;
        }

        if(retreating)
        {
            CheckFlip(direction);
            rb.linearVelocity = -direction * (speed + speedRetreating);
            SetWalk(true);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            SetWalk(false);
        }
    }
}
