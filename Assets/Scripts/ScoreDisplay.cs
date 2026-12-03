using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public void DisplayScore()
    {
        scoreText.text = GameManager.score.ToString();
        highScoreText.text = GameManager.highScore.ToString();
    }

    private void Update()
    {
        DisplayScore();
    }
}
