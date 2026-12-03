using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    public GameObject projectile;
    public AudioSource audioSource;
    public AudioClip attackSound;
    
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            audioSource.PlayOneShot(attackSound);
            Instantiate(projectile, transform.position, Quaternion.identity);
            
        }
    }
}
