using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class WeaponController : MonoBehaviour
{
    public GameObject projectile;
    public UnityEvent OnProjectileFired;
    public Animator weaponAnimator;
    public Transform projectileSpawnPoint;
    
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            weaponAnimator.SetTrigger("OnShoot");
        }
    }

    public void Fire()
    {
        Vector3 spawnPosition = projectileSpawnPoint ? projectileSpawnPoint.position : transform.position;
        GameObject spawnedProjectile = Instantiate(projectile, spawnPosition, Quaternion.identity);
        MovementController movementController = spawnedProjectile.GetComponent<MovementController>();
        if (movementController)
        {
            movementController.direction = transform.right;
        }
        OnProjectileFired?.Invoke();
    }
}
