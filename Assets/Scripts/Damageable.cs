using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    public UnityEvent OnDeath;
    
    public int initialHealth;
    public int health;

    void OnEnable()
    {
        health = initialHealth;
    }
    
    public void TakeDamage()
    {
        TakeDamage(1);
    }
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Kill();
        }
    }

    public void Kill()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }
}
