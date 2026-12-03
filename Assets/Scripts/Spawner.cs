using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float timeBetweenSpawns;
    public UnityEvent OnSpawn;

    void Start()
    {
        if (timeBetweenSpawns > 0)
        {
            InvokeRepeating(nameof(Spawn), timeBetweenSpawns, timeBetweenSpawns);
        }
    }
    
    public void Spawn()
    {
        Instantiate(objectToSpawn, transform.position, Quaternion.identity);
        OnSpawn?.Invoke();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Spawn();
        }
    }
}
