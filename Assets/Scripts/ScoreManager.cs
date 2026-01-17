using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    int playerScore = 0;


    public void AddPoints(int pointsToAdd)
    {
        playerScore += pointsToAdd;
        ShowPlayerScoreText();
    }

    private void ShowPlayerScoreText()
    {
        scoreText.text = "Score: " + playerScore.ToString();
    }
}
