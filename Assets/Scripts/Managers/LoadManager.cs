using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadManager : MonoBehaviour
{
    public static LoadManager Instance { get; private set; }
    private int currentSceneIndex;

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

    public void LoadLevel(int index)
    { 
        currentSceneIndex = index;
        SceneManager.LoadScene(currentSceneIndex);
    }
    public void Restartlevel()
    {
        SceneManager.LoadScene(currentSceneIndex);
    }
}
