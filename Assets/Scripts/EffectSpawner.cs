using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    public GameObject effectPrefab;
    public float selfDestructTime;
    
    public void SpawnEffect()
    {
        GameObject effect = Instantiate(effectPrefab, transform.position, Quaternion.identity);
        Destroy(effect, selfDestructTime);
    }
}
