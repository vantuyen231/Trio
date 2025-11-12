using UnityEngine;
using TMPro;

public class InputPlayerName : MonoBehaviour
{
    [SerializeField] protected TMP_InputField nameInputField;

    public void SavePlayerName()
    {
        if (nameInputField != null && ManagerGame.Instance != null)
        {
            ManagerGame.Instance.playerName = nameInputField.text;
        }
    }
}
