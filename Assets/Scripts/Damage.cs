using System.Collections.Generic;
using UnityEngine;

public class Damage : MonoBehaviour
{
    public int damage = 1;

    private List<Damageable> _currentDamageables = new List<Damageable>(4);
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Damageable damageable = other.GetComponent<Damageable>();
        if (damageable != null && _currentDamageables.Contains(damageable) == false)
        {
            damageable.TakeDamage(damage);
            _currentDamageables.Add(damageable);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Damageable damageable = other.GetComponent<Damageable>();
        if (damageable != null)
        {
            _currentDamageables.Remove(damageable);
        }
    }
    
}
