using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    public float speed;
    public Vector3 direction;

    private Rigidbody2D _body;

    private float _initialSpeed;

    void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _initialSpeed = speed;
    }

    public void PauseMovement()
    {
        speed = 0;
    }

    public void ResumeMovement()
    {
        speed = _initialSpeed;
    }
    
    void FlipController(bool requireFlip)
    {
        transform.rotation = Quaternion.Euler(0, requireFlip ? 180 : 0, 0);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {

        if (direction.x != 0)
        {
            FlipController(direction.x < 0);
        }

        if (_body != null && _body.bodyType == RigidbodyType2D.Dynamic)
        {
            _body.linearVelocity = direction.normalized * speed;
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
    }


}
