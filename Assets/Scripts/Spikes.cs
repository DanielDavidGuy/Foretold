using UnityEngine;

public class Spikes : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
	{
        if (collision.gameObject.TryGetComponent<Hurtable>(out Hurtable collide)) collide.Die();
	}
}