using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;
    
    private Vector2 input;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isKnockback;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if(!isKnockback)
        {
            rb.linearVelocity = input * speed;
            animator.SetBool("Walk", rb.linearVelocity.magnitude > 0.01f);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {

        input = context.ReadValue<Vector2>();

        if(input.x != 0)
        {
            animator.SetFloat("Input", input.x);
            animator.SetFloat("LastInput", input.x);
        }
    }

    public void Knockback(Transform dealDamage, float knockbackForce, float knockbackDuration)
    {
        StartCoroutine(KnockbackTimer(dealDamage, knockbackForce, knockbackDuration));
    }

    private IEnumerator KnockbackTimer(Transform dealDamage, float knockbackForce, float knockbackDuration)
    {
        isKnockback = true;

        Vector2 direction = (transform.position - dealDamage.position).normalized;
        rb.linearVelocity = direction * knockbackForce;

        yield return new WaitForSeconds(knockbackDuration);
        rb.linearVelocity = Vector2.zero;
        isKnockback = false;
    }

}
