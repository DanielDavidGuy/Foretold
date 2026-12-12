using UnityEngine;
using System.Collections;
using TMPro;
using System;

public class Enemy : MonoBehaviour, Hurtable
{
	public int health {get; set;}
	[SerializeField] protected int pointsOnDestroy;
	[SerializeField] private int startingHealth;
	[Header("Physics")]
	[SerializeField] private float friction;
	[SerializeField] private float maxSpeed, knockbackForce;
	[SerializeField] private Vector2 knockbackAngle;
	[Header("Damage")]
	[SerializeField] private float paralysisTime;
	[SerializeField] private float invincibilityTime;
	[Header("Grounded Check")]
	[SerializeField] private Transform groundCheck;
	[SerializeField] private float groundCheckRadius = 0.2f;
	[SerializeField] private LayerMask groundLayer;
	public bool canTakeDamage {get; set;}
	public bool paralyzed {get; set;}
	public Rigidbody2D rb {get; set;}
	protected bool isGrounded;
	[NonSerialized] public bool enemyActive;

	[SerializeField] AudioClip enemyDeathAudio;

	void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		canTakeDamage = true;
		health = startingHealth;
	}

	public void RunCoroutineAfterDamage()
	{
        StartCoroutine(ResetAfterDamage());
	}

	IEnumerator ResetAfterDamage()
	{
        yield return new WaitForSeconds(paralysisTime);
		paralyzed = false;
		yield return new WaitForSeconds(invincibilityTime - paralysisTime);
		canTakeDamage = true;
	}

	void OnCollisionEnter2D(Collision2D collision)
	{
		KnockbackHelper.tryToHurt<Player>(collision.gameObject, gameObject.transform, knockbackAngle, knockbackForce);
	}

	void CalculateMovement()
	{
		if (paralyzed) return;
		rb.AddForce(Vector2.right * -rb.linearVelocity.x * friction);
		ClampVelocity();
	}

	protected virtual void EnemyMovement()
	{
		CalculateMovement();
		CheckGrounded();
	}

	void ClampVelocity()
	{
		Vector2 velocity = rb.linearVelocity;
		velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
		rb.linearVelocity = velocity;
	}
	
	public void Die()
	{
		AudioSource.PlayClipAtPoint(enemyDeathAudio, transform.position);
        GameManager.score += pointsOnDestroy;
        Destroy(gameObject);	
	}

	protected void CheckGrounded()
	{
		if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)) isGrounded = true;
		else isGrounded = false;
	}

	public virtual void OnTakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		return;
	}

    void FixedUpdate()
    {
        if (enemyActive) EnemyMovement();
    }
}
