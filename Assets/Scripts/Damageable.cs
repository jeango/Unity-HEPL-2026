using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    public UnityEvent OnDeath;
    public UnityEvent OnDamageTaken;
    public int initialHealth;
    public bool canTakeDamage = true;
    
    private int _currentHealth;

    void OnEnable()
    {
        _currentHealth = initialHealth;
    }

    public void TakeDamage(int amount)
    {
        if (canTakeDamage == false)
        {
            return;
        }
        _currentHealth -= amount;
        if (_currentHealth <= 0)
        {
            Kill();
        }
        else
        {
            OnDamageTaken?.Invoke();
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
