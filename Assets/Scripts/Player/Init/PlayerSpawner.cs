using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public static PlayerSpawner Instance { get; private set; }

    [SerializeField] private GameObject playerPrefab;
    private Transform playerSpawnpoint;

    public GameObject CurrentPlayer { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void FindSpawnpoint()
    {
        GameObject spawnObject = GameObject.FindGameObjectWithTag("PlayerSpawnpoint");
        if (spawnObject != null)
        {
            playerSpawnpoint = spawnObject.transform;
        }
        else
        {
            CreateDefaultSpawnpoint();
        }
    }

    private void CreateDefaultSpawnpoint()
    {
        GameObject defaultSpawn = new GameObject("DefaultSpawnpoint");
        defaultSpawn.tag = "PlayerSpawnpoint";
        defaultSpawn.transform.position = Vector3.zero;
        playerSpawnpoint = defaultSpawn.transform;
    }

    public void SpawnPlayer()
    {
        if (playerSpawnpoint == null)
        {
            FindSpawnpoint();
        }

        if (CurrentPlayer != null)
        {
            Destroy(CurrentPlayer);
        }

        CurrentPlayer = Instantiate(playerPrefab, playerSpawnpoint.position, playerSpawnpoint.rotation);
        DontDestroyOnLoad(CurrentPlayer);
    }

    public void MovePlayerToSpawnpoint()
    {
        if (CurrentPlayer != null && playerSpawnpoint != null)
        {
            CurrentPlayer.transform.position = playerSpawnpoint.position;
            CurrentPlayer.transform.rotation = playerSpawnpoint.rotation;
        }
    }

    public void RespawnPlayer()
    {
        if (CurrentPlayer != null)
        {
            Destroy(CurrentPlayer);
            CurrentPlayer = null;
        }
        SpawnPlayer();
    }
}