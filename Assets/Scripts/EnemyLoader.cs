using UnityEngine;

public class EnemyLoader : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.enemyActive = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.enemyActive = false;
            enemy.rb.linearVelocity = Vector2.zero;
        }
    }
}