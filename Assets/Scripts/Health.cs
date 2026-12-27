using UnityEngine;

public class Health : MonoBehaviour
{
    public float hp;
    public float currentHp;

    void Start()
    {
        currentHp = hp;
    }
    public void TakeDamage(float damage)
    {
        currentHp = Mathf.Max(currentHp - damage, 0);
        
        if(currentHp == 0)
        {
            Destroy(gameObject);
        }
    }
}
