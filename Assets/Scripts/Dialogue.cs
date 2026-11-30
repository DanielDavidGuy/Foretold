using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public static GameObject dialogueBoxInstance;
    public static TMP_Text textboxInstance;
    [SerializeField] protected GameObject dialogueBox;
    [SerializeField] protected TMP_Text textbox;

    void Awake()
    {
        dialogueBoxInstance = dialogueBox;
        textboxInstance = textbox;
    }
}