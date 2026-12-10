using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float timeBetweenSpawns;
    public float minYPosition;
    public float maxYPosition;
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
        float randomY = Random.Range(minYPosition, maxYPosition);
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + randomY);
        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
        OnSpawn?.Invoke();
    }


}
