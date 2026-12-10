using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShockWave : MonoBehaviour
{
    public float radius;

    public void Start()
    {
        EmitShockWave();
    }

    public void EmitShockWave()
    {
        Collider2D[] bodies = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D collider in bodies)
        {
            Rigidbody2D body = collider.attachedRigidbody;
            if (body != null)
            {
                body.AddRelativeForce(Vector2.right * Random.Range(-radius, radius), ForceMode2D.Impulse);
            }
        }
    }
}
