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
            Instantiate(projectile, transform.position, Quaternion.identity);
            OnProjectileFired?.Invoke();
        }
    }
}
