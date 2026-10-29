using UnityEngine;

// Handles saving player position in main scene when shuffling between kitchen scenes
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Vector3 playerPosition;
    public bool hasSavedPlayerPosition = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SavePlayerPosition(Vector3 position)
    {
        playerPosition = position;
        hasSavedPlayerPosition = true;

        Debug.Log("Saved Momma position: " + position);
    }
}