using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InteractObject : MonoBehaviour
{
    protected bool playerInRange;
    protected PlayerInput input;
    protected InputAction interactAction;
    
    protected void Awake()
	{
		input = new PlayerInput();
        interactAction = input.Player.Interact;
    }

	protected void OnEnable()
	{
		input.Player.Enable();
	}

	protected void OnDisable()
	{
		input.Player.Disable();
	}

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player")) playerInRange = true;
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) playerInRange = false;
    }

    protected virtual void Update()
    {
        if (playerInRange == true && interactAction.WasPressedThisFrame()) OnInteract();
    }

    protected abstract void OnInteract();
}
