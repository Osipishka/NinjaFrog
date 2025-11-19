using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSceneManager : MonoBehaviour
{
    public static PlayerSceneManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeScene();
    }

    public void InitializeScene()
    {
        PlayerSpawner.Instance.FindSpawnpoint();
        PlayerUIManager.Instance.InitializeUI();

        if (PlayerSpawner.Instance.CurrentPlayer != null)
        {
            PlayerSpawner.Instance.MovePlayerToSpawnpoint();
        }
        else
        {
            PlayerSpawner.Instance.SpawnPlayer();
        }

        PlayerUIManager.Instance.ConnectPlayerComponents(PlayerSpawner.Instance.CurrentPlayer);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}