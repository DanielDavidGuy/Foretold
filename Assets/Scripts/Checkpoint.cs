using System.Collections;
using UnityEngine;
public class Checkpoint : InteractObject
{
	[SerializeField] private ParticleSystem particlePrefab;
    [SerializeField] protected Color particleColor;

    AudioSource checkPointAudio;

    private void Start()
    {
        checkPointAudio = GetComponent<AudioSource>();
    }

    protected override void OnInteract()
    {
        ParticleSystem particles = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        var main = particles.main;
        main.startColor = particleColor;
        Player.instance.lastCheckpoint = this;
        checkPointAudio.Play();
    }

    protected override void Update()
    {
        if (Player.instance.lastCheckpoint == this) playerInRange = false;
        base.Update();
    }

	public void RespawnPlayer(float respawnTime)
	{
		StartCoroutine(RespawnPlayerCoroutine(respawnTime));
	}

    protected IEnumerator RespawnPlayerCoroutine(float respawnTime)
    {
        Player.instance.gameObject.SetActive(false);

        yield return new WaitForSeconds(respawnTime);

        Player.instance.gameObject.SetActive(true);
        Player.instance.transform.position = transform.position;

        Player.instance.RespawnStats();
        CameraBoundToPlayer.instance.manualUpdate();

        yield return new WaitForSeconds(0.2f);

        ParticleSystem particles = Instantiate(
            particlePrefab, transform.position, Quaternion.identity
        );

        var main = particles.main;
        main.startColor = particleColor;
    }
}