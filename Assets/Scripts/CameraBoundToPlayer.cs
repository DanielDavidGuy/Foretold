using UnityEngine;

public class CameraBoundToPlayer : MonoBehaviour
{
	public static CameraBoundToPlayer instance;
	[SerializeField] private Player player;
	[SerializeField] private GameObject focus;
	[SerializeField] private float cameraSpeed, cameraSettleRadius;
	private bool cameraIsSet, playerWasGrounded;
	private float targetY, yThreshold;
	private GameObject currentFocus;
	
	void Start()
	{
		instance = this;
		currentFocus = focus;
		cameraIsSet = true;
		targetY = focus.transform.position.y;
		BoxCollider2D box = GetComponent<BoxCollider2D>();
		yThreshold = box.size.y / 2 + box.offset.y;
		transform.position = new Vector3(focus.transform.position.x, targetY, transform.position.z);
	}

	void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.CompareTag("Player")) cameraIsSet = false;
	}

	void Update()
	{
		if ((!playerWasGrounded && player.isGrounded) || currentFocus.transform.position.y < targetY || currentFocus.transform.position.y > transform.position.y + yThreshold) {
			manualUpdate();
		}
		playerWasGrounded = player.isGrounded;
	}

	void LateUpdate()
	{
		if (cameraIsSet) return;

		float t = 1f - Mathf.Exp(-cameraSpeed * Time.deltaTime);
		Vector3 targetPosition = new Vector3(currentFocus.transform.position.x, targetY, transform.position.z);
		transform.position = Vector3.Lerp(transform.position, targetPosition, t);
		cameraIsSet = Vector2.Distance(transform.position, targetPosition) < cameraSettleRadius;
	}

	public void manualUpdate()
	{
		cameraIsSet = false;
		targetY = currentFocus.transform.position.y;
	}

	public void changeFocus(GameObject newFocus)
	{
		currentFocus = newFocus;
		manualUpdate();
	}

	public void resetFocus()
	{
		changeFocus(focus);
	}
}
