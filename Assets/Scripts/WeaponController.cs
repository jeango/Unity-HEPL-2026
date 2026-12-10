using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    public GameObject projectilePrefab;
    public GameObject enhancedProjectilePrefab;
    public float enhancedProjectileChance;
    public Transform aimDirection;
    
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Fire();
        }
    }

    public void Fire()
    {
        float roll = Random.Range(0f, 1f);
        GameObject projectileToSpawn = roll < enhancedProjectileChance ? enhancedProjectilePrefab : projectilePrefab;     
        var projectile = Instantiate(projectileToSpawn, transform.position, Quaternion.identity);
        Vector3 direction = aimDirection.position - transform.position;
        MovementController movement = projectile.GetComponent<MovementController>();
        if (movement != null)
        {
            movement.direction = direction;
        }
        projectile.transform.right = direction;
    }
}
