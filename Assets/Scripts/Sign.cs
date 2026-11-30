using System.Collections;
using TMPro;
using UnityEngine;

public class Sign : InteractObject
{
    [Header("Dialogue")]
    [SerializeField] private string[] dialogue;
    [SerializeField] private float textSpeed = 0.04f;

    [Header("UI")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMP_Text dialogueText;

    protected bool interacting;
    protected bool skipText;

    protected int currentLine;
    protected Coroutine dialogueCoroutine;

    void Start()
    {
        dialogueBox = Dialogue.dialogueBoxInstance.gameObject;
        dialogueText = Dialogue.textboxInstance;
    }

    protected override void OnInteract()
    {
        if (interacting) return;
        interacting = true;
        currentLine = 0;
        Time.timeScale = 0f;
        dialogueBox.SetActive(true);
        ShowLine();
    }

    protected void ShowLine()
    {
        dialogueCoroutine = StartCoroutine(TypeLine());
    }

    protected IEnumerator TypeLine()
    {
        skipText = false;
        dialogueText.text = "";
        string line = dialogue[currentLine];

        foreach (char character in line)
        {
            if (skipText)
            {
                dialogueText.text = line;
                break;
            }
            dialogueText.text += character;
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
        dialogueBox.SetActive(false);
        Time.timeScale = 1f;
    }

    protected override void Update()
    {
        if (!interacting) base.Update();
        else if (interactAction.WasPressedThisFrame())
        {
            if (dialogueCoroutine != null) skipText = true;
            else NextLine();
        }
    }
}
