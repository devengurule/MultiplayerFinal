using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFieldUI : NetworkBehaviour
{
    [SerializeField] private GameObject HeartPrefab;
    [SerializeField] private GameObject HeartContainer;
    [SerializeField] private GameObject LoadingScreen;
    [SerializeField] private GameObject AliveScreen;
    [SerializeField] private GameObject DeathScreen;
    [SerializeField] private GameObject WinScreen;

    private List<GameObject> hearts = new();

    public override void OnNetworkSpawn()
    {
        LoadingScreen.SetActive(true);

        HPController.HPChanged += OnHealthChange;
        HPController.InitalizeHP += InitalizeHP;
        HPController.OnDead += TurnOnDead;

        GameManager.instance.GameEnd += TurnOnGameEnd;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += AllClientsFinishedLoading;
    }

    public override void OnNetworkDespawn()
    {
        HPController.HPChanged -= OnHealthChange;
        HPController.InitalizeHP -= InitalizeHP;
        HPController.OnDead -= TurnOnDead;

        GameManager.instance.GameEnd -= TurnOnGameEnd;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= AllClientsFinishedLoading;
    }

    private void AllClientsFinishedLoading(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        LoadingScreen.SetActive(false);
    }

    private void InitalizeHP(int hp)
    {
        for (int i = 0; i < hp; i++)
        {
            GameObject heart = Instantiate(HeartPrefab, HeartContainer.GetComponent<RectTransform>());
            hearts.Add(heart);
        }
    }

    private void OnHealthChange(int hp)
    {
        for (int i = hearts.Count - 1; i >= 0; i--)
        {
            Destroy(hearts[i]);
        }

        hearts.Clear();

        for (int i = 0; i < hp; i++)
        {
            GameObject heart = Instantiate(HeartPrefab, HeartContainer.GetComponent<RectTransform>());
            hearts.Add(heart);
        }
    }

    private void TurnOnDead()
    {
        Cursor.visible = true;
        AliveScreen.SetActive(false);
        DeathScreen.SetActive(true);
    }

    private void TurnOnGameEnd()
    {
        Cursor.visible = true;
        AliveScreen.SetActive(false);
        DeathScreen.SetActive(false);
        WinScreen.SetActive(true);
    }

    public void LeaveGame()
    {
        GameManager.instance.Leave();
    }
}
