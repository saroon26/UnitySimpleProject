using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score : " + score;
    }
}