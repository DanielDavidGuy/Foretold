using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int pointsOnCollect;
    [SerializeField] protected ParticleSystem particlePrefab;
    [SerializeField] protected Color particleColor;
    [SerializeField] AudioClip coinSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        AudioSource.PlayClipAtPoint(coinSound, transform.position);
        ParticleSystem particles = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        var main = particles.main;
        main.startColor = particleColor;
        GameManager.score += pointsOnCollect;
        Destroy(gameObject);
    }
}
