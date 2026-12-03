using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameManager
{
    public static int score = 0;
    public static int highScore = 0;

    public static void OnGainScore(int value)
    {
        score += value;
        UpdateHighScore();
    }

    public static void UpdateHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }
    
    public static void OnGameStart()
    {
        score = 0;
        SceneManager.LoadScene("Game");
        highScore = PlayerPrefs.GetInt("HighScore",0);
    }

    public static void OnGameOver()
    {
        SceneManager.LoadSceneAsync("GameOver", LoadSceneMode.Additive);        
    }

    public static void OnGameQuit()
    {
        Application.Quit();
    }

    public static void OnOpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}