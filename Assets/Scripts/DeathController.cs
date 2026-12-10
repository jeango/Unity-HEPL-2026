using UnityEngine;
using UnityEngine.Events;

public class DeathController : MonoBehaviour
{
    public int score;
    public UnityEvent OnDeath;
    public GameObject deathEffect;
    
    void GainScore()
    {
        GameManager.OnGainScore(score);
    }

    public void Kill()
    {
        Instantiate(deathEffect, transform.position, Quaternion.identity);
        OnDeath?.Invoke();
        GainScore();
        Destroy(gameObject);
    }
}
