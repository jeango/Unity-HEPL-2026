using UnityEngine;

public class MenuController : MonoBehaviour
{
    public RectTransform optionsMenu;
    public void StartGame()
    {
        GameManager.OnGameStart();
    }

    public void OpenOptionsMenu()
    {
        optionsMenu.gameObject.SetActive(true);
    }
    
    public void QuitGame()
    {
        GameManager.OnGameQuit();
    }

    public void OpenMainMenu()
    {
        GameManager.OnOpenMainMenu();
    }
}