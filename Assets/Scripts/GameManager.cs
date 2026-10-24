using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Vector3 playerPosition;
    public bool hasSavedPlayerPosition = false;
    public bool hasSavedTaskTable = false;
    public bool recipeCompleted = false;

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

    //public void SavePlayerTaskTable(Vector3 position)
    //{
    //    playerPosition = position;
    //    hasSavedPlayerPosition = true;

    //    Debug.Log("Saved Momma position: " + position);
    //}

    //public void SaveTaskTable(blah status)
    //{
    //    taskStatus = status;
    //    hasSavedTaskTable = true;

    //    Debug.Log("Saved Task Table");
    //}
}