using UnityEngine;

public class Destructible : SwordInteractObject
{
    [SerializeField] protected int pointsOnDestroy;
    [SerializeField] protected ParticleSystem particlePrefab;
    [SerializeField] protected Color particleColor;
    public override void OnSwordHit(int hitDirection)
    {
        ParticleSystem particles = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        var main = particles.main;
        main.startColor = particleColor;
        GameManager.score += pointsOnDestroy;
        Destroy(gameObject);
    }
}