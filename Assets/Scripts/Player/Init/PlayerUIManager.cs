using UnityEngine;

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager Instance { get; private set; }

    [SerializeField] private UIManager uiPrefab;
    private UIManager uiInstance;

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

    public void InitializeUI()
    {
        if (uiInstance == null && uiPrefab != null)
        {
            uiInstance = Instantiate(uiPrefab);
            DontDestroyOnLoad(uiInstance.gameObject);
        }
    }

    public void ConnectPlayerComponents(GameObject player)
    {
        if (player == null || uiInstance == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        CollectItems collectItems = player.GetComponent<CollectItems>();

        if (playerHealth != null)
        {
            playerHealth.SetUIManager(uiInstance);
        }

        if (collectItems != null)
        {
            collectItems.manager = uiInstance;
        }
    }

    public UIManager GetUIManager()
    {
        return uiInstance;
    }
}