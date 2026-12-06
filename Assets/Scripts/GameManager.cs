using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour 
{
    public static int score;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        score = 0;
    }
    void LateUpdate()
    {
        scoreText.text = score.ToString("D8");
    }
}
