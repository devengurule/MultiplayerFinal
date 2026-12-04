using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFieldUI : NetworkBehaviour
{
    [SerializeField] private GameObject HeartPrefab;
    [SerializeField] private GameObject HeartContainer;
    [SerializeField] private GameObject LoadingScreen;

    private void OnEnable()
    {
        LoadingScreen.SetActive(true);
        HPController.HPChanged += OnHealthChange;
    }

    private void OnDisable()
    {
        HPController.HPChanged -= OnHealthChange;
    }

    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += AllClientsFinishedLoading;
    }

    public override void OnNetworkDespawn()
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= AllClientsFinishedLoading;
    }

    private void AllClientsFinishedLoading(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        LoadingScreen.SetActive(false);
    }

    private void OnHealthChange(int hp)
    {
        for (int i = 0; i < hp; i++)
        {
            Instantiate(HeartPrefab, HeartContainer.GetComponent<RectTransform>());
        }
    }

    public void LeaveGame()
    {
        GameManager.instance.Leave();
    }
}
