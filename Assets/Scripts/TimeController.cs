using UnityEngine;
using UnityEngine.Events;

public class TimeController : MonoBehaviour
{
    [SerializeField] private float timer = 2f;
    [SerializeField] private UnityEvent onTimeUp;
    
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            TriggerTimedEvent();
        }
    }
    
    public void TriggerTimedEvent()
    {
        onTimeUp?.Invoke();
    }
}
