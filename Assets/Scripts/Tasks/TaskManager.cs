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
    [SerializeField] private SlotBox utensilSlot;
    [SerializeField] private GameObject pouchInventory;
    [SerializeField] private GameObject utensilInventory;

    [SerializeField] private GameObject taskTable;
    [SerializeField] private TMP_Text recipeStepsText;

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text bestTimeText;

    [Header("Summary UI")]
    [SerializeField] private GameObject summaryPanel;
    [SerializeField] private TMP_Text summaryTitleText;

    [SerializeField] private TMP_Text summaryStepsText;

    [SerializeField] private TMP_Text summaryTotalTimeText;
    [SerializeField] private TMP_Text summaryTotalPointsText;

    public EquipBox EquipBox => equipBox;
    public SlotBox[] InventorySlots => inventorySlots;
    public SlotBox UtensilSlot => utensilSlot;

    public float RecipeTime { get; private set; }
    public float BestTime { get; private set; }

    private bool recipeTimerRunning = false;

    public bool RecipeTimerRunning =>
        recipeTimerRunning;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        if (!recipeTimerRunning)
            return;

        RecipeTime += Time.deltaTime;

        UpdateScoreUI();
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
            utensilInventory.SetActive(false);
        }
        else
        {
            pouchInventory.SetActive(true);
            utensilInventory.SetActive(true);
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

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEquip();
        }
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

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEquip();
        }

        Debug.Log("Stored " + food.name + " in inventory!");
    }

    public void EquipUtensil(PickupObject utensil)
    {
        if (utensil == null || utensilSlot == null)
            return;

        if (!utensil.IsUtensil())
            return;

        if (!utensilSlot.IsEmpty)
        {
            Debug.Log("Utensil slot is already occupied!");
            return;
        }

        utensil.SetLocation(ItemLocation.Inventory);
        utensil.ClearStoredScene();

        utensilSlot.StoreItem(utensil);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEquip();
        }

        Debug.Log(
            "Stored " + utensil.name +
            " in utensil slot!"
        );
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

        Debug.Log("Activated recipe: " + ActiveRecipe.recipeName);

        // Loads records specifically for this recipe.
        string highScoreKey =
            "HighScore_" +
            ActiveRecipe.recipeID;

        string bestTimeKey =
            "BestTime_" +
            ActiveRecipe.recipeID;

        highScore =
            PlayerPrefs.GetInt(
                highScoreKey,
                0
            );

        BestTime =
            PlayerPrefs.GetFloat(
                bestTimeKey,
                0f
            );

        StartRecipeRun();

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

        RecordStepCompletion(nextStep);

        RefreshRecipeUI();

        if (ActiveRecipe.IsCompleted())
        {
            CompleteRecipe();
        }
    }

    public void CompleteRecipeStepOutOfOrder(string stepID)
    {
        if (ActiveRecipe == null)
            return;

        RecipeStep step =
            ActiveRecipe.steps.Find(
                recipeStep =>
                    recipeStep.stepID == stepID
            );

        if (step == null)
        {
            Debug.LogWarning(
                "Recipe step not found: " + stepID
            );

            return;
        }

        if (step.completed)
            return;

        RecordStepCompletion(step);

        RefreshRecipeUI();

        if (ActiveRecipe.IsCompleted())
        {
            CompleteRecipe();
        }
    }

    public RecipeStep GetCurrentStep()
    {
        if (ActiveRecipe == null)
            return null;

        return ActiveRecipe.steps.Find(
            step => !step.completed
        );
    }

    public RecipeStep GetIncompleteWaterStep()
    {
        if (ActiveRecipe == null)
            return null;

        return ActiveRecipe.steps.Find(
            step =>
                step.requiresWater &&
                !step.completed
        );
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
                stepText += "+ ";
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
        recipeTimerRunning = false;

        Debug.Log(
            ActiveRecipe.recipeName +
            " COMPLETE!"
        );

        Debug.Log(
            "FINAL TIME: " +
            FormatTime(RecipeTime) +
            " | FINAL SCORE: " +
            score
        );

        string highScoreKey =
            "HighScore_" +
            ActiveRecipe.recipeID;

        string bestTimeKey =
            "BestTime_" +
            ActiveRecipe.recipeID;


        // HIGH SCORE
        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt(
                highScoreKey,
                highScore
            );
        }


        // BEST TIME
        if (BestTime <= 0f ||
            RecipeTime < BestTime)
        {
            BestTime = RecipeTime;

            PlayerPrefs.SetFloat(
                bestTimeKey,
                BestTime
            );
        }

        PlayerPrefs.Save();

        UpdateScoreUI();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .PlayRecipeComplete();
        }

        ShowSummaryCard();
    }

    private void StartRecipeRun()
    {
        score = 0;
        RecipeTime = 0f;
        recipeTimerRunning = true;

        foreach (RecipeStep step in ActiveRecipe.steps)
        {
            step.completed = false;
            step.completionTime = 0f;
            step.stepDuration = 0f;
            step.pointsAwarded = 0;
        }

        UpdateScoreUI();

        Debug.Log("Recipe timer started!");
    }

    private int CalculateStepPoints(RecipeStep step, float duration)
    {
        if (duration <= step.targetTime)
        {
            return step.maxPoints;
        }

        if (duration >= step.slowTime)
        {
            return step.minimumPoints;
        }

        float normalized =
            Mathf.InverseLerp(
                step.targetTime,
                step.slowTime,
                duration
            );

        return Mathf.RoundToInt(
            Mathf.Lerp(
                step.maxPoints,
                step.minimumPoints,
                normalized
            )
        );
    }

    private void RecordStepCompletion(
    RecipeStep step)
    {
        if (step == null || step.completed)
            return;

        step.completed = true;

        step.completionTime = RecipeTime;

        step.stepDuration = RecipeTime;

        step.pointsAwarded =
            CalculateStepPoints(
                step,
                step.stepDuration
            );

        score += step.pointsAwarded;

        Debug.Log(
            "Completed: " +
            step.description +
            " | Time: " +
            step.stepDuration.ToString("F2") +
            " sec | +" +
            step.pointsAwarded +
            " points"
        );

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text =
                "Score: " + score;
        }

        if (highScoreText != null)
        {
            highScoreText.text =
                "High Score: " + highScore;
        }

        if (timerText != null)
        {
            timerText.text =
                FormatTime(RecipeTime);
        }

        if (bestTimeText != null)
        {
            if (BestTime > 0f)
            {
                bestTimeText.text =
                    "Best: " +
                    FormatTime(BestTime);
            }
            else
            {
                bestTimeText.text =
                    "Best: --:--.--";
            }
        }
    }

    private string FormatTime(float time)
    {
        int minutes =
            Mathf.FloorToInt(time / 60f);

        int seconds =
            Mathf.FloorToInt(time % 60f);

        int hundredths =
            Mathf.FloorToInt(
                (time * 100f) % 100f
            );

        return string.Format(
            "{0:00}:{1:00}.{2:00}",
            minutes,
            seconds,
            hundredths
        );
    }

    private void ShowSummaryCard()
    {
        if (ActiveRecipe == null ||
            summaryPanel == null)
        {
            return;
        }

        if (summaryTitleText != null)
        {
            summaryTitleText.text =
                ActiveRecipe.recipeName +
                " Complete!";
        }

        string summaryText = "";

        foreach (RecipeStep step in ActiveRecipe.steps)
        {
            string displayName =
                TruncateStepName(
                    step.description,
                    13
                );

            summaryText +=
                displayName +
                "\t" +
                step.stepDuration.ToString("F2") +
                "s\t+" +
                step.pointsAwarded +
                "\n";
        }

        if (summaryStepsText != null)
        {
            summaryStepsText.text =
                summaryText;
        }

        if (summaryTotalTimeText != null)
        {
            summaryTotalTimeText.text =
                "Total Time: " +
                FormatTime(RecipeTime);
        }

        if (summaryTotalPointsText != null)
        {
            summaryTotalPointsText.text =
                "Total Score: " +
                score;
        }

        summaryPanel.SetActive(true);

        Debug.Log("SUMMARY CARD SHOWN!");
    }

    public void CloseSummary()
    {
        Debug.Log("CLOSE SUMMARY CLICKED!");

        if (summaryPanel != null)
        {
            summaryPanel.SetActive(false);
        }

        FinishRecipeCleanup();
    }

    private void FinishRecipeCleanup()
    {
        recipeEquipped = false;

        if (savedObject != null)
        {
            Destroy(savedObject.gameObject);
            savedObject = null;
        }

        ActiveRecipe = null;

        RefreshRecipeUI();

        Debug.Log(
            "Recipe summary closed - ready for next recipe"
        );
    }

    private string TruncateStepName(
    string text,
    int maxLength)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        if (text.Length <= maxLength)
            return text;

        return text.Substring(
            0,
            maxLength - 3
        ) + "...";
    }
}