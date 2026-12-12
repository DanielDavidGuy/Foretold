using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] protected Color color;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ScreenTint.instance.SetTint(color);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ScreenTint.instance.ClearTint();
        }
    }
}