using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EndSceneScript : MonoBehaviour
{
    [SerializeField] private string[] lines;
    [SerializeField] private float textSpeed = 0.04f;
    [SerializeField] private float pauseBetweenLines = 5.0f;


    protected int currentLine;
    protected Coroutine dialogueCoroutine, endSequenceCoroutine;

    void Start()
    {
        currentLine = 0;
        endSequenceCoroutine = StartCoroutine(EndSequence());
    }

    IEnumerator EndSequence()
    {
        yield return new WaitForSeconds(pauseBetweenLines);
        ShowLine();
        while (true)
        {
            yield return new WaitForSeconds(pauseBetweenLines);
            NextLine();
        }
    }

    protected void ShowLine()
    {
        dialogueCoroutine = StartCoroutine(TypeLine());
    }

    protected IEnumerator TypeLine()
    {
        Dialogue.dbText.text = "";
        string line = lines[currentLine];

        foreach (char character in line)
        {
            Dialogue.dbText.text += character;
            yield return new WaitForSecondsRealtime(textSpeed);
        }
        dialogueCoroutine = null;
    }

    protected void NextLine()
    {
        currentLine++;

        if (currentLine >= lines.Length)
        {
            EndDialogue();
            return;
        }

        ShowLine();
    }

    protected void EndDialogue()
    {
        StopCoroutine(endSequenceCoroutine);
    }
}
