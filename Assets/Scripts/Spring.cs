using UnityEngine;

public class Spring : MonoBehaviour
{
    [SerializeField] private float force;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Player>(out Player player)) player.Jump(force);
    }
}