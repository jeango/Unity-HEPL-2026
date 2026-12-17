using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    public float speed;
    public Vector3 direction;
    
    private Rigidbody2D _body;

    void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (_body && _body.bodyType == RigidbodyType2D.Dynamic)
        {
            _body.linearVelocity = direction * speed;
        }
        else
        {
            Vector3 movement = direction.normalized;
            transform.position += movement * (Time.fixedDeltaTime * speed);
        }
    }
    

    public void OnMove(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
        if (direction.x == 0)
        {
            return;
        }
        if (direction.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }
    }


    
}
