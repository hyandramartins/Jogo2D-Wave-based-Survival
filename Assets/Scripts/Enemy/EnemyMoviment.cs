using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyMoviment : MonoBehaviour
{
    public float speed;

    protected Rigidbody2D rb;
    protected Animator animator;
    private int directionFace = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public virtual void Move(Transform target, bool attacking)
    {

    }

    public void SetWalk(bool isWalk)
    {
        animator.SetBool("Walk", isWalk);
    }

    public void SetIdle(bool isIdle)
    {
        animator.SetBool("Idle", isIdle);
    }

    public void CheckFlip(Vector2 direction)
    {
        if(directionFace > 0 && direction.x < 0 || directionFace < 0 && direction.x > 0)
        {
            Flip();
        }
    }

    public void Flip()
    {
        directionFace *= -1;

        Vector2 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * directionFace;

        transform.localScale = scale;
    }

}
