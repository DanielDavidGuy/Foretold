using UnityEngine;

public interface Hurtable
{
    bool canTakeDamage {get; set;}
    bool paralyzed {get; set;}
    Rigidbody2D rb {get; set;}
    int health {get; set;}

    void Hurt(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		if (canTakeDamage) TakeDamage(damage, knockbackDirection, knockbackForce);
	}

	public void TakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		canTakeDamage = false;
		paralyzed = true;
		rb.linearVelocity = Vector2.zero;
		rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
		health--;
		if (health <= 0) Die();
		else {
			OnTakeDamage(damage, knockbackDirection, knockbackForce);
			RunCoroutineAfterDamage();
		}
	}

	void OnTakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce);

    void Die();

    void RunCoroutineAfterDamage();
}
