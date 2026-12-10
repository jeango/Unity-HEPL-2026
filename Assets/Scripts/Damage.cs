using UnityEngine;

public class Damage : MonoBehaviour
{
    public int damageValue;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Damageable otherDamageable = other.GetComponent<Damageable>();
        if (otherDamageable != null)
        {
            otherDamageable.TakeDamage(damageValue);
        }
    }
}
