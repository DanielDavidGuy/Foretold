using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InteractObject : MonoBehaviour
{
	[SerializeField] protected int pointsOnInteract;
    protected bool hasGrantedPoints;
    [SerializeField] protected TMP_Text tooltip;
    [SerializeField] protected bool showTooltip;
    [SerializeField] protected string tooltipDescription;
    protected bool playerInRange;
    protected PlayerInput input;
    protected InputAction interactAction;
    
    protected virtual void Awake()
	{
		input = new PlayerInput();
        interactAction = input.Player.Interact;
        if (tooltip != null) tooltip.SetText(interactAction.GetBindingDisplayString(0) + " to " + tooltipDescription);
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
        if (showTooltip) tooltip.gameObject.SetActive(playerInRange);
        else if (tooltip != null) tooltip.gameObject.SetActive(false);

        if (playerInRange && interactAction.WasPressedThisFrame()) {
            if (!hasGrantedPoints) {
                GameManager.score += pointsOnInteract;
                hasGrantedPoints = true;
            }
            OnInteract();
        }
    }

    protected abstract void OnInteract();
}
