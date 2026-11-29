using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
	[SerializeField] private float health;
	[SerializeField] private float maxSpeed;
	[SerializeField] private float acceleration;
	[SerializeField] private float friction;
	[SerializeField] private float jumpForce;
	[SerializeField] private float coyoteTime;
	[SerializeField] private Transform groundCheck;
	[SerializeField] private float groundCheckRadius = 0.2f;
	[SerializeField] private LayerMask groundLayer;

	[SerializeField] private Transform playerVisuals;

	public bool isGrounded;
	private Rigidbody2D rb;
	private PlayerInput input;
	private InputAction moveAction, jumpAction;
	private bool canTakeDamage, paralyzed, jumpRequested;
	public List<Vector2> additionalMovementVectors;

	Animator Player_animator;


	void Awake()
	{
		input = new PlayerInput();
		moveAction = input.Player.Move;
		jumpAction = input.Player.Jump;
		paralyzed = false;
		canTakeDamage = true;
		rb = GetComponent<Rigidbody2D>();
		Player_animator = GetComponentInChildren<Animator>();
	}

	void OnEnable()
	{
		input.Player.Enable();
	}

	void OnDisable()
	{
		input.Player.Disable();
	}

	private void CalculateMovement()
	{
		if (paralyzed) return;


		float horizontalMovement = moveAction.ReadValue<float>();

		if (horizontalMovement != 0) rb.AddForce(Vector2.right * horizontalMovement * acceleration);
		else rb.AddForce(Vector2.right * -rb.linearVelocity.x * friction);
		ClampVelocity();

		if (jumpRequested)
		{
			rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
			//sets pff trigger that plays jump animation
			Player_animator.SetTrigger("Jump");

			jumpRequested = false;
		}
	}
	private void RequestJump()
	{
		if (isGrounded)
        {
			jumpRequested = true;
		}
	}

	private void CheckGrounded()
	{
		if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer))
        {
			isGrounded = true;
		}
		else StartCoroutine(CoyoteTime());
	}

	public void Update()
	{
		//copied this from calculate movement to be able to play the animation
		float horizontalMovement = moveAction.ReadValue<float>();

		if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
			RequestJump();
		}

		//animation "walk" will play when player movement is above zero, see Foretold_MC > animator
		Player_animator.SetFloat("Speed", Mathf.Abs(horizontalMovement));

		//if not paralyzed and player is moving...
		if (!paralyzed && horizontalMovement != 0)
		{
			//scale the player sprite(s) by horizontal movement (- or +)
			Vector3 scale = playerVisuals.localScale;
			scale.x = Mathf.Abs(scale.x) * Mathf.Sign(horizontalMovement);
			playerVisuals.localScale = scale;
		}
	}

	public void FixedUpdate()
	{
		CheckGrounded();
		CalculateMovement();
		foreach (Vector2 vector in additionalMovementVectors) rb.linearVelocity += vector;

		//sets the bool that returns the animation to walking/idle
		Player_animator.SetBool("IsGrounded", isGrounded);
	}

	IEnumerator CoyoteTime()
	{
		yield return new WaitForSeconds(coyoteTime);
		if (!Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)) isGrounded = false;
	}

	public void Hurt(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		if (canTakeDamage) StartCoroutine(TakeDamage(damage, knockbackDirection, knockbackForce));
	}

	IEnumerator TakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		canTakeDamage = false;
		paralyzed = true;
		rb.linearVelocity = Vector2.zero;
		rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
		health--;
		if (health <= 0) Die();
		yield return new WaitForSeconds(0.4f);
		paralyzed = false;
		yield return new WaitForSeconds(0.6f);
		canTakeDamage = true;
	}

	void ClampVelocity()
	{
		Vector2 velocity = rb.linearVelocity;
		velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
		rb.linearVelocity = velocity;
	}

	void Die()
	{
		Destroy(gameObject);
	}
}
