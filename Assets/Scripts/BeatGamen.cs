using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BeatGamen : MonoBehaviour
{
    public Slider slider;
    public float cursorSpeed;
    public float cursorPosition;
    public float winPercentage;
    public RectTransform winZone;
    public UnityEvent onWin;
    public UnityEvent onLose;
    

    private int _direction = 1;

    void Start()
    {
        winZone.anchorMin = new Vector2(0.5f - winPercentage / 2, winZone.anchorMin.y);
        winZone.anchorMax = new Vector2(0.5f + winPercentage / 2, winZone.anchorMax.y);
    }
    
    public void TestWin()
    {
        if (cursorPosition >= 0.5f - winPercentage / 2 && cursorPosition <= 0.5f + winPercentage / 2)
        {
            onWin?.Invoke();
        }
        else
        {
            onLose?.Invoke();
        }
    }

    void Update()
    {
        UpdateCursorPosition();
    }
    
    public void UpdateCursorPosition()
    {
        cursorPosition += cursorSpeed * Time.deltaTime * _direction;
        if (cursorPosition >= 1)
        {
            _direction = -1;
        }

        if (cursorPosition <= 0)
        {
            _direction = 1;
        }
        
        slider.value = cursorPosition;
        
    }

    public void OnStop(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            TestWin();
        }
    }
}
