using System;
using UnityEngine;

public class Roamer : Enemy
{
    protected float initialX, targetX;
	[Header("Roamer")]
    [SerializeField] protected float speed;
    [SerializeField] protected float tilesToMove;
    protected int movingDirection;
    protected bool stunlocked;

    void Start()
    {
        initialX = transform.position.x;
        targetX = initialX + tilesToMove;
        if (tilesToMove > 0) movingDirection = 1;
        else movingDirection = -1;
    }

    protected override void EnemyMovement()
    {
        CheckGrounded();
        if (transform.position.x * movingDirection >= targetX * movingDirection) changeDirection();
        if (!paralyzed && isGrounded) stunlocked = false;
        if (!stunlocked) rb.linearVelocityX = speed * movingDirection;
    }

    public override void OnTakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
        stunlocked = true;
        if (Math.Sign(knockbackDirection.x) != movingDirection) changeDirection();
	}

    void changeDirection()
    {
        float temp = initialX;
        initialX = targetX;
        targetX = temp;
        movingDirection *= -1;
    }
}
