
using UnityEngine;

public class Flyer : Enemy
{
    protected Vector2 initialPosition, targetPosition;
    protected Vector2 recoveryStart;
    [Header("Flyer")]
    [SerializeField] protected float speed;
    [SerializeField] protected Vector2 distance;
    protected float lerpProgress;
    protected float recoveryProgress;
    protected bool stunlocked;
    protected bool recovering;

    void Start()
    {
        initialPosition = transform.position;
        targetPosition = initialPosition + distance;
    }

    protected override void EnemyMovement()
    {
        if (paralyzed) {
            stunlocked = true;
            return;
        }

        if (stunlocked)
        {
            recoveryStart = rb.position;
            recoveryProgress = 0;
            recovering = true;
            stunlocked = false;
        }

        if (recovering)
        {
            Recover();
            return;
        }

        lerpProgress += Time.fixedDeltaTime * speed;

        rb.position = Vector2.Lerp(initialPosition, targetPosition, lerpProgress);

        if (lerpProgress >= 1)
            ChangeDirection();
    }

    void Recover()
    {
        recoveryProgress += Time.fixedDeltaTime * speed;

        Vector2 patrolPosition = Vector2.Lerp(
            initialPosition,
            targetPosition,
            lerpProgress
        );

        rb.position = Vector2.Lerp(recoveryStart, patrolPosition, recoveryProgress);

        if (recoveryProgress >= 1)
        {
            recoveryProgress = 0;
            recovering = false;
        }
    }

    void ChangeDirection()
    {
        Vector2 temp = initialPosition;
        initialPosition = targetPosition;
        targetPosition = temp;
        lerpProgress = 0;
    }
}