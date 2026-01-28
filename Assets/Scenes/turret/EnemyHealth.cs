using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public int maxHP = 5;
    int currentHP;

    public UnityEvent OnDead;   // Event khi chết

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        OnDead.Invoke();   // Gọi event
        Destroy(gameObject);
    }
}
