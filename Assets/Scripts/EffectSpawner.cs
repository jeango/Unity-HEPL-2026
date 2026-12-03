using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    public GameObject effectPrefab;
    
    public void SpawnEffect()
    {
        Instantiate(effectPrefab, transform.position, Quaternion.identity);
    }
}
