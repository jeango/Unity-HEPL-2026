using UnityEngine;

public class Damage : MonoBehaviour
{
    public int damage = 1;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Damageable damageable = other.GetComponent<Damageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }
    }
}
