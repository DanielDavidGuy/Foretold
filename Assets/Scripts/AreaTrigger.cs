using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private Color tintColor = Color.blue;
    [SerializeField] public AudioClip music;

    public void ReplaceMusic(AudioClip newMusic)
    {
        music = newMusic;
        MusicManager.instance.RefreshMusic();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) {
            ScreenTint.instance.EnterTrigger(this, tintColor);
            MusicManager.instance.EnterTrigger(this, music);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) {
            ScreenTint.instance.ExitTrigger(this);
            MusicManager.instance.ExitTrigger(this);
        }
    }
}