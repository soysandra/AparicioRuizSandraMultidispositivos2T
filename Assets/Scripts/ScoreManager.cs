using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        instance = this;
    }

    public void AddPoints(int amount)
    {
        score += amount;
        scoreText.text = score.ToString();
    }
}
