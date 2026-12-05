using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour 
{
    public static int score;
    public TextMeshProUGUI scoreText;

    void LateUpdate()
    {
        scoreText.text = score.ToString("D8");
    }
}
