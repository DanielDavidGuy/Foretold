using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, Hurtable
{
	public int health {get; set;}
	public static Player instance;
	[SerializeField] private int startingHealth;
	[SerializeField] public Checkpoint lastCheckpoint;
	[Header("Physics")]
	[SerializeField] public float maxSpeed;
	[SerializeField] public float acceleration, friction, jumpForce, fallGravity, coyoteTime;
	[Header("Damage")]
	[SerializeField] private float paralysisTime;
	[SerializeField] public float invincibilityTime, respawnTime;
	[SerializeField] private ParticleSystem deathParticlePrefab;
	[SerializeField] protected Color particleColor;
	[Header("Air Dash")]
	[SerializeField] public float dashForce;
	[SerializeField] public float dashDuration, dashCooldown;
	[Header("Grounded Check")]
	[SerializeField] private Transform groundCheck;
	[SerializeField] private float groundCheckRadius = 0.2f;
	[SerializeField] private LayerMask groundLayer;

	[SerializeField] private Transform playerVisuals;
	[SerializeField] private float crouchTime = 0.15f;
	private bool isCrouching;

	public bool isGrounded;
	public bool canTakeDamage {get; set;}
	public bool paralyzed {get; set;}
	public Rigidbody2D rb {get; set;}
	private PlayerInput input;
	private InputAction moveAction, jumpAction, attackAction;
	private bool jumpRequested, airDashRequested;
	public List<Vector2> additionalMovementVectors;
	private float initialGravity;
	public Gem equippedGem;
	public bool hasAirDash, canAirDash;
	protected float horizontalMovement;
	public bool hasSword;
	private SwordHitbox swordHitbox;
	protected bool canAttack;
	protected Coroutine coyoteTimeCoroutine, swordCoroutine;

	Animator Player_animator;
	[SerializeField] GameObject swordSprite;

	//uses a list as there are multiple audio sounds being used for the player
	public AudioSource[] audioSources;


	void Awake()
	{
		input = new PlayerInput();
		moveAction = input.Player.Move;
		jumpAction = input.Player.Jump;
		attackAction = input.Player.Attack;
		canTakeDamage = true;
		canAirDash = true;
		canAttack = true;
		health = startingHealth;
		rb = GetComponent<Rigidbody2D>();
		initialGravity = rb.gravityScale;
		if (instance == null) instance = this;
		Player_animator = GetComponentInChildren<Animator>();
		swordHitbox = GetComponentInChildren<SwordHitbox>();
		audioSources = GetComponents<AudioSource>();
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


		horizontalMovement = moveAction.ReadValue<float>();
		int facingDirection = (int) horizontalMovement;

		if (horizontalMovement != 0 && rb.linearVelocity.x * horizontalMovement < maxSpeed) {
			rb.AddForce(Vector2.right * horizontalMovement * acceleration);
		}
		else {
			rb.AddForce(Vector2.right * -rb.linearVelocity.x * friction);
		}

		if (jumpRequested) Jump(jumpForce);
		if (airDashRequested) AirDash(horizontalMovement);
		AdjustGravity();
	}

	private void AirDash(float direction)
	{
		rb.AddForce(Vector2.right * direction * dashForce, ForceMode2D.Impulse);
		airDashRequested = false;
		StartCoroutine(DashCoroutine());
	}

	public void Jump(float force)
	{
		rb.linearVelocityY = 0;
		rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
		jumpRequested = false;
		isCrouching = false;
		isGrounded = false;
		if (coyoteTimeCoroutine != null) {
			StopCoroutine(coyoteTimeCoroutine);
			coyoteTimeCoroutine = null;
		}
		Player_animator.SetBool("IsCrouching", isCrouching);
		audioSources[0].Play();
	}

	private void AdjustGravity()
	{
		if (rb.linearVelocityY >= 0) rb.gravityScale = initialGravity;
		else rb.gravityScale = fallGravity * initialGravity;
	}

	private void CheckGrounded()
	{
		if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)) {
			isGrounded = true;
		} else if (coyoteTimeCoroutine == null) {
			coyoteTimeCoroutine = StartCoroutine(CoyoteTime());
		}
	}

	public void Update()
	{
		if (!GameManager.gameActive) return;

        if (!Player.instance.hasSword) { swordSprite.SetActive(false); }
		//changing the jump to wait for my crouch animation to finish
		if (jumpAction.WasPressedThisFrame() && isGrounded && !isCrouching && !paralyzed && rb.linearVelocity.y <= 0.1f)
        {
			StartCoroutine(CrouchThenJump());
		}
			
		if (attackAction.WasPressedThisFrame() && hasAirDash && canAirDash && !isGrounded) airDashRequested = true;
		//plays the attack audio when attack button is pressed
		if (attackAction.WasPressedThisFrame() && canAttack && Player.instance.hasSword) { StartCoroutine(Attack()); audioSources[1].Play(); }

		//animation "walk" will play when player movement is above zero, see Foretold_MC > animator
		Player_animator.SetFloat("Speed", Mathf.Abs(horizontalMovement));
		//animation upjump and downjump will switch with the positive and negative vertical velocity
		Player_animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);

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

	private IEnumerator DashCoroutine()
	{
		canAirDash = false;
		friction *= 0.1f;
		IgnoreEnemyCollisions(true);
		yield return new WaitForSeconds(dashDuration);
		friction /= 0.1f;
		IgnoreEnemyCollisions(false);
		yield return new WaitForSeconds(dashCooldown - dashDuration);
		canAirDash = true;
	}

	private IEnumerator CrouchThenJump()
	{
		isCrouching = true;
		Player_animator.SetBool("IsCrouching", isCrouching);
		yield return new WaitForSeconds(crouchTime);
		if (!paralyzed && isGrounded) jumpRequested = true;
		isCrouching = false;
	}
	private void IgnoreEnemyCollisions(bool ignore)
	{
		int layer1 = LayerMask.NameToLayer("Player");
		int layer2 = LayerMask.NameToLayer("Enemies");
		Physics2D.IgnoreLayerCollision(layer1, layer2, ignore);
	}

	IEnumerator CoyoteTime()
	{
		yield return new WaitForSeconds(coyoteTime);
		if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) == null) isGrounded = false;
		coyoteTimeCoroutine = null;
	}

	public void RunCoroutineAfterDamage()
	{
		//plays audio when player is damaged
        audioSources[2].Play();
        StartCoroutine(ResetAfterDamage());
	}

	IEnumerator ResetAfterDamage()
	{
		yield return new WaitForSeconds(paralysisTime);
		paralyzed = false;
		yield return new WaitForSeconds(invincibilityTime - paralysisTime);
		canTakeDamage = true;
	}

	public void Die()
	{
		ParticleSystem particles = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
		var main = particles.main;
		main.startColor = particleColor;
		if (swordCoroutine != null) StopCoroutine(swordCoroutine);
		lastCheckpoint.RespawnPlayer(respawnTime);
	}

	public void equipGem(Gem newGem)
	{
		if (equippedGem != null) equippedGem.DropGem(newGem.transform.position);
		equippedGem = newGem;
		newGem.ApplyEffects(this);
	}

	public void OnTakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
	{
		return;
	}

	public void RespawnStats()
	{
		health = startingHealth;
		paralyzed = false;
		canTakeDamage = true;
		canAttack = true;
		canAirDash = true;
		friction = 5f;
		swordHitbox.Toggle(false);
	}

	protected IEnumerator Attack()
	{
		canAttack = false;
		swordHitbox.Toggle(true);
		Player_animator.SetTrigger("Attack");
		swordSprite.SetActive(true);
		yield return new WaitForSeconds(swordHitbox.attackDuration);
		swordHitbox.Toggle(false);
		yield return new WaitForSeconds(swordHitbox.attackCooldown - swordHitbox.attackDuration);
		canAttack = true;
	}
}
