using UnityEngine;

public class Spawner : MonoBehaviour
{
    
    // Spawner un objet toutes les secondes
    
    public WeightedObject[] objectToSpawn;
    public float maxYOffset;
    public float spawnRate;

    private int _totalWeight;
    
    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0f, spawnRate);
        for (int i = 0; i < objectToSpawn.Length; i++)
        {
            _totalWeight += objectToSpawn[i].weight;
        }
    }

    GameObject RollForObject()
    {
        if (_totalWeight == 0)
        {
            return null;
        }

        int cursor = 0;
        var roll = Random.Range(0, _totalWeight);
        for (int i = 0; i < objectToSpawn.Length; i++)
        {
            cursor += objectToSpawn[i].weight;
            if (cursor > roll)
            {
                return objectToSpawn[i].obj;
            }
        }
        return objectToSpawn[^1].obj;
    }

    public void Spawn()
    {
        GameObject newObject = RollForObject();
        Instantiate(newObject, transform.position, Quaternion.identity);
        float newYOffset = Random.Range(-maxYOffset, maxYOffset);
        newObject.transform.position += Vector3.up * newYOffset;
    }
}

[System.Serializable]
public class WeightedObject
{
    public GameObject obj;
    public int weight;
}
