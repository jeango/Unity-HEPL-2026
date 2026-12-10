using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    public UnityEvent OnDeath;
    public int initialHealth;
    
    private int _currentHealth;

    void OnEnable()
    {
        _currentHealth = initialHealth;
    }

    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        if (_currentHealth <= 0)
        {
            Kill();
        }
    }
    
    public void TakeDamage()
    {
        TakeDamage(1);
    }

    public void Kill()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }
}
