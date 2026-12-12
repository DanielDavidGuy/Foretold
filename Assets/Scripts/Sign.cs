using System.Collections;
using TMPro;
using UnityEngine;

public class Sign : InteractObject
{
    [Header("Dialogue")]
    [SerializeField] private string speaker = "Prophecy";
    [SerializeField] private string[] dialogue;
    [SerializeField] private float textSpeed = 0.04f;
    [SerializeField] private bool oneTime;
    [SerializeField] private bool triggersEndSequence;

    protected bool interacting;
    protected bool skipText;
    protected bool interactedWith;

    protected int currentLine;
    protected Coroutine dialogueCoroutine;

    protected override void OnInteract()
    {
        interacting = true;
        currentLine = 0;
        GameManager.setGameActive(false);
        Dialogue.db.SetActive(true);
        Dialogue.np.SetActive(true);
        Dialogue.npText.text = speaker;
        ShowLine();
    }

    protected void ShowLine()
    {
        dialogueCoroutine = StartCoroutine(TypeLine());
    }

    protected IEnumerator TypeLine()
    {
        skipText = false;
        Dialogue.dbText.text = "";
        string line = dialogue[currentLine];

        foreach (char character in line)
        {
            if (skipText)
            {
                Dialogue.dbText.text = line;
                break;
            }
            Dialogue.dbText.text += character;
            yield return new WaitForSecondsRealtime(textSpeed);
        }
        dialogueCoroutine = null;
    }

    protected void NextLine()
    {
        currentLine++;

        if (currentLine >= dialogue.Length)
        {
            EndDialogue();
            return;
        }

        ShowLine();
    }

    protected void EndDialogue()
    {
        interacting = false;
        interactedWith = true;
        if (oneTime) {
            tooltip.gameObject.SetActive(false);
        }
        Dialogue.db.SetActive(false);
        Dialogue.np.SetActive(false);
        GameManager.setGameActive(true);
        if (triggersEndSequence) {
            StartCoroutine(GameManager.instance.endSequence());
            playerInRange = false;
        }
        else if (oneTime) Destroy(gameObject);
    }

    protected override void Update()
    {
        if (!(interacting || oneTime && interactedWith)) base.Update();
        else if (interactAction.WasPressedThisFrame())
        {
            if (dialogueCoroutine != null) skipText = true;
            else NextLine();
        }
    }
}
