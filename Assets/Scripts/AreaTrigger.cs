using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private Color tintColor = Color.blue;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            ScreenTint.instance.EnterTrigger(this, tintColor);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            ScreenTint.instance.ExitTrigger(this);
    }
}