using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour 
{
    [SerializeField] protected RawImage screenCover;
    public static GameManager instance;
    public static int score;
    public TextMeshProUGUI scoreText;
    public static bool gameActive = true;

    void Start()
    {
        score = 0;
        instance = this;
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

    public IEnumerator endSequence()
    {
        yield return FadeScreen(1f, 0.3f);
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene("EndScene");
    }

    protected IEnumerator FadeScreen(float targetAlpha, float smoothTime)
    {
        float velocity = 0f;
        Color coverColor = screenCover.color;

        while (Mathf.Abs(coverColor.a - targetAlpha) > 0.01f)
        {
            coverColor.a = Mathf.SmoothDamp(
                coverColor.a,
                targetAlpha,
                ref velocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );

            screenCover.color = coverColor;

            yield return null;
        }

        coverColor.a = targetAlpha;
        screenCover.color = coverColor;
    }
}
