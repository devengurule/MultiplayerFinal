using System;
using TMPro;
using UnityEngine;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField roomCodeInput;
    [SerializeField] private TMP_InputField usernameInput;

    private void OnEnable()
    {
        roomCodeInput.onValueChanged.AddListener(CodeValChanged);
        usernameInput.onValueChanged.AddListener(UsernameValChanged);
    }

    private void OnDisable()
    {
        roomCodeInput.onValueChanged.RemoveListener(CodeValChanged);
        usernameInput.onValueChanged.RemoveListener(UsernameValChanged);
    }

    private void CodeValChanged(string val)
    {
        GameManager.instance.UpdateCodeValue(val);
    }

    private void UsernameValChanged(string val)
    {
        GameManager.instance.UpdateUsernameValue(val);
    }

    public TMP_InputField GetRoomCodeInput()
    {
        return roomCodeInput;
    }

    public void CreateGame()
    {
        GameManager.instance.Host();
    }

    public void JoinGame()
    {
        GameManager.instance.Join();
    }

    public void Quit()
    {
        GameManager.instance.Quit();
    }
}
