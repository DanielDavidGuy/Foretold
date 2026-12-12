using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public static GameObject db;
    public static TMP_Text dbText;
    public static GameObject np;
    public static TMP_Text npText;
    [SerializeField] protected GameObject dialogueBox;
    [SerializeField] protected TMP_Text textbox;
    [SerializeField] protected GameObject nameplate;
    [SerializeField] protected TMP_Text nameplateText;

    void Awake()
    {
        db = dialogueBox;
        dbText = textbox;
        np = nameplate;
        npText = nameplateText;
    }
}