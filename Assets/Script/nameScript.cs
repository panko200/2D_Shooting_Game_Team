using UnityEngine;
using UnityEngine.UI;

public class nameScript : MonoBehaviour
{
    public Text nameText;
    public InputField nameInputField;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameInputField = nameInputField.GetComponent<InputField>();
        nameText = nameText.GetComponent<Text>();
    }

    // Update is called once per frame
    public void InputText()
    {
        nameText.text = nameInputField.text;
        gameGodscript.playerName = nameInputField.text;
    }
}
