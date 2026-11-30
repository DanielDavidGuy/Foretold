using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour 
{
    public TextMeshProUGUI enemiedKilledText;
    public int enemiesKilled;

    void Start()
    {
        enemiedKilledText.text = "Enemies Killed: " + enemiesKilled;
    }

    public void UpdateEnemiesKilled(int enemies)
    {
        enemiesKilled += 1;

        enemiedKilledText.text = "Enemies Killed: " + enemiesKilled;
    }
}
