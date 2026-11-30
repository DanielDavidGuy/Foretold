using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwordHitbox : MonoBehaviour
{
	public static SwordHitbox instance;
	[SerializeField] public float attackDuration, attackCooldown, knockbackForce;
	[SerializeField] private Vector2 knockbackAngle;
	private Vector2 initialLocalOffset;
	private Vector2 localOffset;
	private PlayerInput input;
	private InputAction moveAction, attackAction;
	private bool canAttack;
	private BoxCollider2D collider;
	private SpriteRenderer spriteRenderer;
	void Awake()
	{
		input = new PlayerInput();
		moveAction = input.Player.Move;
		attackAction = input.Player.Attack;
		initialLocalOffset = transform.localPosition;
		collider = GetComponent<BoxCollider2D>();
		spriteRenderer = GetComponent<SpriteRenderer>();
		Toggle(false);
		canAttack = true;
		if (instance == null) instance = this;
	}

	void OnEnable()
	{
		input.Player.Enable();
	}

	void OnDisable()
	{
		input.Player.Disable();
	}

	void Toggle(bool on)
	{
		collider.enabled = on;
		spriteRenderer.enabled = on;
	}

	void Update()
	{
		float facingDirection = moveAction.ReadValue<float>();
		if (facingDirection != 0) transform.localPosition = new Vector3(initialLocalOffset.x * facingDirection, initialLocalOffset.y, 0);
		if (attackAction.WasPressedThisFrame() && canAttack && Player.instance.hasSword) { StartCoroutine(Attack()); }
	}

	protected IEnumerator Attack()
	{
		canAttack = false;
		Toggle(true);
		yield return new WaitForSeconds(attackDuration);
		Toggle(false);
		yield return new WaitForSeconds(attackCooldown - attackDuration);
		canAttack = true;
	}

    void OnTriggerEnter2D(Collider2D collision)
    {
		KnockbackHelper.tryToHurt<Enemy>(collision.gameObject, gameObject.transform, knockbackAngle, knockbackForce);
		if (collision.TryGetComponent<SwordInteractObject>(out SwordInteractObject target))
		{
			target.OnSwordHit(Math.Sign(target.transform.position.x - Player.instance.transform.position.x));
		}
    }
}
