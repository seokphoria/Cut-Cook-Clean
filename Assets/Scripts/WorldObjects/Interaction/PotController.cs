using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

[System.Serializable]
public class PotIngredient
{
    public string itemID;
    public bool isChopped;
}

public class PotController : MonoBehaviour
{
    [SerializeField] private bool hasWater = false;

    [Header("Water Visual")]
    [SerializeField] private Animator waterAnimator;
    [SerializeField] private SpriteRenderer contentsRenderer;
    [SerializeField] private float fillAnimationDuration = 1f;

    [Header("Cooking UI")]
    [SerializeField] private GameObject cookProgressUI;

    [SerializeField] private Slider cookProgressSlider;

    public bool HasWater => hasWater;

    private bool isFilling = false;

    private List<PotIngredient> ingredients = new List<PotIngredient>();
    public IReadOnlyList<PotIngredient> Ingredients => ingredients;

    private bool mixtureReady = false;

    public bool MixtureReady => mixtureReady;

    private float cookProgress = 0f;
    private bool cooked = false;

    public float CookProgress => cookProgress;
    public bool IsCooked => cooked;

    public void FillWithWater(string stepID)
    {
        if (hasWater || isFilling)
            return;

        StartCoroutine(FillWaterRoutine(stepID));
    }

    private IEnumerator FillWaterRoutine(string stepID)
    {
        isFilling = true;

        Debug.Log("Pot started filling with water");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartWater();
        }

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled = true;
        }

        if (waterAnimator != null)
        {
            waterAnimator.SetTrigger("Fill");
        }

        yield return new WaitForSeconds(fillAnimationDuration);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopWater();
        }

        hasWater = true;
        isFilling = false;

        MakePersistent();

        Debug.Log("Pot is now filled with water!");

        yield return null;

        CheckMixtureReady();

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.CompleteRecipeStepOutOfOrder(stepID);
        }
    }

    public bool TryAddIngredient(PickupObject ingredient)
    {
        if (ingredient == null ||
            !ingredient.IsFoodObject())
        {
            return false;
        }

        RecipeStep cookingStep =
            GetPotCookingStep();

        if (cookingStep == null)
        {
            Debug.Log(
                "Current recipe does not require pot ingredients"
            );

            return false;
        }

        PotIngredientRequirement requirement =
            cookingStep.requiredIngredients.Find(
                requirement =>
                    requirement.itemID == ingredient.ItemID
            );

        if (requirement == null)
        {
            Debug.Log(
                ingredient.ItemID +
                " is not needed in this pot"
            );

            return false;
        }

        if (requirement.mustBeChopped &&
            !ingredient.IsChopped)
        {
            Debug.Log(
                ingredient.ItemID +
                " must be chopped before adding it!"
            );

            return false;
        }

        if (HasIngredient(ingredient.ItemID))
        {
            Debug.Log(
                ingredient.ItemID +
                " is already in the pot"
            );

            return false;
        }

        PotIngredient potIngredient =
            new PotIngredient();

        potIngredient.itemID =
            ingredient.ItemID;

        potIngredient.isChopped =
            ingredient.IsChopped;

        ingredients.Add(potIngredient);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .PlayIngredientIntoUtensil();
        }

        MakePersistent();

        Debug.Log(
            ingredient.ItemID +
            " added to pot!"
        );

        CheckMixtureReady();

        return true;
    }

    private bool HasIngredient(string itemID)
    {
        return ingredients.Exists(
            ingredient =>
                ingredient.itemID == itemID
        );
    }

    private RecipeStep GetPotCookingStep()
    {
        if (TaskManager.Instance == null ||
            TaskManager.Instance.ActiveRecipe == null)
        {
            return null;
        }

        return TaskManager.Instance.ActiveRecipe.steps.Find(
            step =>
                !step.completed &&
                step.requiredIngredients != null &&
                step.requiredIngredients.Count > 0
        );
    }

    private void CheckMixtureReady()
    {
        RecipeStep cookingStep =
            GetPotCookingStep();

        if (cookingStep == null)
            return;

        bool waterReady =
            !cookingStep.requiresWater ||
            hasWater;

        bool ingredientsReady = true;

        foreach (PotIngredientRequirement requirement
                 in cookingStep.requiredIngredients)
        {
            PotIngredient ingredient =
                ingredients.Find(
                    item =>
                        item.itemID ==
                        requirement.itemID
                );

            if (ingredient == null)
            {
                ingredientsReady = false;
                break;
            }

            if (requirement.mustBeChopped &&
                !ingredient.isChopped)
            {
                ingredientsReady = false;
                break;
            }
        }

        Debug.Log(
            "MIXTURE CHECK -> Water: " +
            waterReady +
            ", Ingredients: " +
            ingredientsReady
        );

        mixtureReady =
            waterReady &&
            ingredientsReady;

        UpdateMixtureVisual();
    }

    private void UpdateMixtureVisual()
    {
        if (waterAnimator == null)
        {
            Debug.LogError("Cannot update mixture visual: waterAnimator is NULL!");

            return;
        }

        waterAnimator.SetBool("MixtureReady", mixtureReady);
    }

    public void ApplyHeat(float deltaTime)
    {
        if (!mixtureReady)
            return;

        if (waterAnimator != null)
        {
            waterAnimator.SetBool(
                "MixtureReady",
                mixtureReady
            );

            waterAnimator.SetBool(
                "Boiling",
                true
            );
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartBoiling();
        }

        if (cooked)
            return;

        RecipeStep cookingStep =
            GetPotCookingStep();

        if (cookingStep == null ||
            cookingStep.requiredCookTime <= 0f)
        {
            return;
        }

        cookProgress += deltaTime;

        cookProgress =
            Mathf.Min(
                cookProgress,
                cookingStep.requiredCookTime
            );

        UpdateCookingUI(
            cookProgress /
            cookingStep.requiredCookTime
        );

        if (cookProgress >=
            cookingStep.requiredCookTime)
        {
            FinishCooking(cookingStep);
        }
    }

    public void StopHeating()
    {

        HideCookingUI();

        if (waterAnimator != null)
        {
            waterAnimator.SetBool(
                "Boiling",
                false
            );
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBoiling();
        }
    }

    private void FinishCooking(RecipeStep cookingStep)
    {
        cooked = true;

        HideCookingUI();

        Debug.Log(
            "Pot mixture finished cooking!"
        );

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance
                .CompleteRecipeStepOutOfOrder(
                    cookingStep.stepID
                );
        }
    }

    private void UpdateCookingUI(float progress)
    {
        if (cookProgressUI != null)
        {
            cookProgressUI.SetActive(true);
        }

        if (cookProgressSlider != null)
        {
            cookProgressSlider.value = progress;
        }
    }

    private void HideCookingUI()
    {
        if (cookProgressUI != null)
        {
            cookProgressUI.SetActive(false);
        }
    }

    public bool TryTakeCookedMixture()
    {
        if (!cooked)
            return false;

        hasWater = false;
        mixtureReady = false;
        cooked = false;
        cookProgress = 0f;

        ingredients.Clear();

        if (waterAnimator != null)
        {
            waterAnimator.SetBool("MixtureReady", false);
            waterAnimator.SetBool("Boiling", false);

            waterAnimator.ResetTrigger("Fill");

            waterAnimator.Play(
                "NoWater",
                0,
                0f
            );

            waterAnimator.Update(0f);
        }

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled = false;
        }

        Debug.Log("Cooked mixture removed from pot");

        return true;
    }

    private bool madePersistent = false;

    private void MakePersistent()
    {
        if (madePersistent)
            return;

        PickupObject pickup =
            GetComponent<PickupObject>();

        if (pickup == null ||
            TaskManager.Instance == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(pickup.WorldItemID))
        {
            TaskManager.Instance.MarkWorldItemCollected(
                pickup.WorldItemID
            );
        }

        TaskManager.Instance.StoreInCurrentScene(
            pickup
        );

        madePersistent = true;
    }

    private void OnEnable()
    {
        SyncVisualState();
    }

    private void SyncVisualState()
    {
        if (waterAnimator == null)
            return;

        waterAnimator.SetBool(
            "MixtureReady",
            mixtureReady
        );

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled =
                hasWater || ingredients.Count > 0;
        }

        Debug.Log(
            "SYNC POT VISUAL -> " +
            "Water: " + hasWater +
            " | MixtureReady: " + mixtureReady +
            " | Cooked: " + cooked
        );
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBoiling();
        }
    }
}