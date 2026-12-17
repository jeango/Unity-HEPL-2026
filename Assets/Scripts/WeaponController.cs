using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    public GameObject projectile;
    public GameObject target;
    
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            GameObject newProjectile = Instantiate(projectile, transform.position, Quaternion.identity);
            if (target != null)
            {
                Vector3 directionToTarget = (target.transform.position - transform.position).normalized;
                newProjectile.transform.right = directionToTarget;
                MovementController movementController = newProjectile.GetComponent<MovementController>();
                if (movementController != null)
                {
                    movementController.direction = directionToTarget;
                }
            }
            
        }
    }
}
