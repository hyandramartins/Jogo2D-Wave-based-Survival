using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyMoviment enemyMoviment;
    public EnemyAttack enemyAttack;
    public Transform target;

    void Update()
    {
        enemyAttack.TryAttack(target);
    }

    void FixedUpdate()
    {
        enemyMoviment.Move(target, enemyAttack.isAttacking);
    }
}
