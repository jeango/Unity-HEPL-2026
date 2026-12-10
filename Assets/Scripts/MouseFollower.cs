using UnityEngine;
using UnityEngine.InputSystem;

public class MouseFollower : MonoBehaviour
{

    public void FollowMouse(InputAction.CallbackContext context)
    {
        Vector3 mousePosition = context.ReadValue<Vector2>();
        Vector2 newPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        transform.position = newPosition;
    }

}
