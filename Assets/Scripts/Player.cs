using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    public UnityEvent OnGameOver;
    
    void OnDestroy()
    {
        OnGameOver?.Invoke();
        GameManager.OnGameOver();
    }
}
