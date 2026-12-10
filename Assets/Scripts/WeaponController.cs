using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class WeaponController : MonoBehaviour
{
    public GameObject projectile;
    public UnityEvent OnProjectileFired;
    
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            GameObject spawnedProjectile = Instantiate(projectile, transform.position, Quaternion.identity);
            MovementController movementController = spawnedProjectile.GetComponent<MovementController>();
            if (movementController)
            {
                movementController.direction = transform.right;
            }
            OnProjectileFired?.Invoke();
        }
    }
}
