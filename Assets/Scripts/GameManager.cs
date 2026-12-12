using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour 
{
    public static int score;
    public TextMeshProUGUI scoreText;
    public static bool gameActive = true;

    void Start()
    {
        score = 0;
    }
    void LateUpdate()
    {
        scoreText.text = score.ToString("D8");
    }

    public static void setGameActive(bool active)
    {
        if (active) Time.timeScale = 1f;
        else Time.timeScale = 0f;
        gameActive = active;
    }
}
