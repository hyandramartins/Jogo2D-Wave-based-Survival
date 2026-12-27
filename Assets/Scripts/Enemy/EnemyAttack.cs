using UnityEditor;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float range;
    public float cooldown;
    public bool isAttacking;
    protected Animator animator;
    private float timer;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void TryAttack(Transform target)
    {
        timer -= Time.deltaTime;

        if (timer > 0)
            return;

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance <= range)
        {
            isAttacking = true;
            timer = cooldown;
            Attack(target);
        }
    }

    protected virtual void Attack(Transform target)
    {

    }

    public void FinishAttack()
    {
        isAttacking = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
