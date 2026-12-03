using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    public GameObject effectPrefab;

    public void SpawnEffect(GameObject effect)
    {
        Instantiate(effect, transform.position, Quaternion.identity);
    }
    
    public void SpawnEffect()
    {
        SpawnEffect(effectPrefab);
    }
}
