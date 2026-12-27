using UnityEngine;

public class AttackMelee : EnemyAttack
{
    protected override void Attack(Transform target)
    {
        animator.SetTrigger("Melee");
    }
}
