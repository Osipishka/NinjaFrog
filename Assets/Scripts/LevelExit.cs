using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [Header("Level Settings")]
    public int nextLevelIndex = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
        LoadManager.Instance.LoadLevel(nextLevelIndex);
    }
}