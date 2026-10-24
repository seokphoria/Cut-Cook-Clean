using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    [SerializeField] private List<RecipeData> recipePool;

    public RecipeData ActiveRecipe { get; private set; }

    private HashSet<string> collectedWorldItems =
    new HashSet<string>();

    public int score = 0;
    public int highScore = 0;
    public bool recipeEquipped = false;

    private PickupObject savedObject;

    [SerializeField] private EquipBox equipBox;
    [SerializeField] private SlotBox[] inventorySlots;
    [SerializeField] private GameObject pouchInventory;

    [SerializeField] private GameObject taskTable;
    [SerializeField] private TMP_Text recipeStepsText;

    public EquipBox EquipBox => equipBox;
    public SlotBox[] InventorySlots => inventorySlots;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        SceneManager.sceneLoaded += OnSceneLoaded;
        //GenerateTasks();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TopDownHome")
        {
            pouchInventory.SetActive(false);
        }
        else
        {
            pouchInventory.SetActive(true);
        }

        UpdatePersistentItems(scene);

        if (recipeEquipped && savedObject != null)
        {
            savedObject.gameObject.SetActive(true);
        }
    }

    private void UpdatePersistentItems(Scene scene)
    {
        PickupObject[] items =
            GetComponentsInChildren<PickupObject>(true);

        foreach (PickupObject item in items)
        {
            if (item.Location == ItemLocation.Inventory)
            {
                continue;
            }

            if (item.Location == ItemLocation.Equipped)
            {
                item.gameObject.SetActive(true);
                continue;
            }

            if (!string.IsNullOrEmpty(item.StoredScene))
            {
                bool belongsHere =
                    item.StoredScene == scene.name;

                item.gameObject.SetActive(belongsHere);

                if (belongsHere)
                {
                    item.transform.position =
                        item.StoredPosition;
                }
            }
        }
    }

    public void EquipRecipe(PickupObject recipe)
    {
        if (recipe == null)
            return;

        if (equipBox == null)
        {
            Debug.LogError("Persistent EquipBox is NULL!");
            return;
        }

        recipeEquipped = true;
        savedObject = recipe;

        recipe.SetLocation(ItemLocation.Equipped);
        recipe.ClearStoredScene();

        recipe.transform.SetParent(equipBox.transform);
        recipe.transform.localPosition = Vector3.zero;

        recipe.gameObject.SetActive(true);

        Debug.Log(
            "Recipe equipped. Parent = " +
            recipe.transform.parent.name +
            ", Location = " +
            recipe.Location
        );

        Collider2D recipeCollider =
            recipe.GetComponent<Collider2D>();

        if (recipeCollider != null)
            recipeCollider.enabled = false;

        ActivateRecipe(recipe.ItemID);
    }

    public void EquipFood(PickupObject food, SlotBox slot)
    {
        if (food == null || slot == null)
            return;

        if (!slot.IsEmpty)
        {
            Debug.Log("Inventory slot is already occupied!");
            return;
        }

        food.SetLocation(ItemLocation.Inventory);
        food.ClearStoredScene();
        slot.StoreItem(food);

        Debug.Log("Stored " + food.name + " in inventory!");
    }

    public Transform GetPersistentTransform()
    {
        return transform;
    }

    public void StoreInCurrentScene(PickupObject item)
    {
        if (item == null)
            return;

        string currentScene =
            SceneManager.GetActiveScene().name;

        Vector3 currentPosition =
            item.transform.position;

        item.StoreInScene(
            currentScene,
            currentPosition
        );

        item.transform.SetParent(transform);

        Debug.Log(
            item.name +
            " stored in " +
            currentScene +
            " at " +
            currentPosition
        );
    }

    public void MarkWorldItemCollected(string worldItemID)
    {
        if (string.IsNullOrEmpty(worldItemID))
            return;

        collectedWorldItems.Add(worldItemID);

        Debug.Log(
            "World item collected: " + worldItemID
        );
    }

    public bool WasWorldItemCollected(string worldItemID)
    {
        return collectedWorldItems.Contains(worldItemID);
    }

    private void ActivateRecipe(string recipeID)
    {
        ActiveRecipe =
            recipePool.Find(r => r.recipeID == recipeID);

        if (ActiveRecipe == null)
        {
            Debug.LogError(
                "No recipe found with ID: " + recipeID
            );

            return;
        }

        Debug.Log(
            "Activated recipe: " +
            ActiveRecipe.recipeName
        );

        RefreshRecipeUI();
    }

    public void CompleteRecipeStep(string stepID)
    {
        if (ActiveRecipe == null)
            return;

        RecipeStep nextStep =
            ActiveRecipe.steps.Find(
                step => !step.completed
            );

        if (nextStep == null)
            return;

        if (nextStep.stepID != stepID)
        {
            Debug.Log(
                "Can't complete " +
                stepID +
                " yet. Next step is " +
                nextStep.stepID
            );

            return;
        }

        nextStep.completed = true;

        Debug.Log(
            "Completed: " +
            nextStep.description
        );

        RefreshRecipeUI();

        if (ActiveRecipe.IsCompleted())
        {
            CompleteRecipe();
        }
    }

    private void RefreshRecipeUI()
    {
        if (ActiveRecipe == null)
        {
            recipeStepsText.text = "";
            return;
        }

        string stepText = "";

        foreach (RecipeStep step in ActiveRecipe.steps)
        {
            if (step.completed)
            {
                stepText += "✓ ";
            }
            else
            {
                stepText += "○ ";
            }

            stepText += step.description + "\n";
        }

        recipeStepsText.text = stepText;
    }

    private void CompleteRecipe()
    {
        Debug.Log(
            ActiveRecipe.recipeName +
            " COMPLETE!"
        );

        score += ActiveRecipe.points;

        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt(
                "HighScore",
                highScore
            );

            PlayerPrefs.Save();
        }

        recipeEquipped = false;

        if (savedObject != null)
        {
            Destroy(savedObject.gameObject);
            savedObject = null;
        }

        ActiveRecipe = null;

        RefreshRecipeUI();
    }

    //private void GenerateTasks()
    //{
    //    activeTasks.Clear();

    //    List<TaskData> availableTasks =
    //        new List<TaskData>(taskPool);

    //    int numberOfTasks = Mathf.Min(5, availableTasks.Count);

    //    for (int i = 0; i < numberOfTasks; i++)
    //    {
    //        int randomIndex =
    //            Random.Range(0, availableTasks.Count);

    //        TaskData selected = availableTasks[randomIndex];

    //        activeTasks.Add(selected);
    //        availableTasks.RemoveAt(randomIndex);
    //    }
    //}

    //public void CompleteTask(string taskID)
    //{
    //    TaskData task =
    //        activeTasks.Find(t => t.id == taskID);

    //    if (task == null || task.completed)
    //        return;

    //    task.completed = true;

    //    score += task.points;

    //    Debug.Log(
    //        task.displayName +
    //        " completed! +" +
    //        task.points
    //    );

    //    if (score > highScore)
    //    {
    //        highScore = score;

    //        PlayerPrefs.SetInt("HighScore", highScore);
    //        PlayerPrefs.Save();
    //    }
    //}
}