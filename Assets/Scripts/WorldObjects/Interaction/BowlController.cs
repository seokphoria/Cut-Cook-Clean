using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BowlController : MonoBehaviour
{
    [Header("Bowl State")]
    [SerializeField] private bool hasWater = false;

    [Header("Visuals")]
    [SerializeField] private Animator bowlAnimator;
    [SerializeField] private SpriteRenderer contentsRenderer;

    [SerializeField] private float fillAnimationDuration = 1f;

    private bool isFilling = false;

    private List<PotIngredient> ingredients =
        new List<PotIngredient>();

    private bool doughReady = false;
    private bool doughMixed = false;

    private int kneadCount = 0;

    public bool HasWater => hasWater;
    public bool DoughReady => doughReady;
    public bool DoughMixed => doughMixed;
    public int KneadCount => kneadCount;

    [Header("Kneading")]
    [SerializeField]
    private float minimumKneadDistance = 0.5f;

    private float kneadStartX;

    private int lastDirection = 0;

    [Header("Kneading UI")]
    [SerializeField] private GameObject kneadProgressUI;
    [SerializeField] private Slider kneadProgressSlider;

    [SerializeField]
    private float kneadAnimationTimeout = 0.2f;

    private float lastKneadTime;

    private void Update()
    {
        if (!doughReady || doughMixed)
            return;

        if (Time.time - lastKneadTime >
            kneadAnimationTimeout)
        {
            SetKneading(false);
        }
    }

    public void FillWithWater()
    {
        if (hasWater || isFilling)
            return;

        StartCoroutine(FillWaterRoutine());
    }

    private IEnumerator FillWaterRoutine()
    {
        isFilling = true;

        MakePersistent();

        Debug.Log("Bowl started filling with water");

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled = true;
        }

        if (bowlAnimator != null)
        {
            bowlAnimator.SetTrigger("Fill");
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartWater();
        }

        yield return new WaitForSeconds(
            fillAnimationDuration
        );

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopWater();
        }

        hasWater = true;
        isFilling = false;

        Debug.Log("Bowl filled with water");

        CheckDoughReady();
    }

    public bool TryAddIngredient(PickupObject ingredient)
    {
        if (ingredient == null)
        {
            Debug.Log("BOWL REJECTED: ingredient is null");
            return false;
        }

        if (!ingredient.IsFoodObject())
        {
            Debug.Log(
                "BOWL REJECTED: " +
                ingredient.name +
                " is not tagged FoodObject"
            );

            return false;
        }

        Debug.Log(
            "TRYING TO ADD TO BOWL: " +
            ingredient.ItemID
        );

        RecipeStep doughStep = GetDoughStep();

        if (doughStep == null)
        {
            Debug.Log(
                "BOWL REJECTED: No unfinished usesBowl recipe step found"
            );

            return false;
        }

        Debug.Log(
            "BOWL USING STEP: " +
            doughStep.stepID
        );

        PotIngredientRequirement requirement =
            doughStep.requiredBowlIngredients.Find(
                requirement =>
                    requirement.itemID ==
                    ingredient.ItemID
            );

        if (requirement == null)
        {
            Debug.Log(
                "BOWL REJECTED: " +
                ingredient.ItemID +
                " is not in requiredBowlIngredients"
            );

            return false;
        }

        if (HasIngredient(ingredient.ItemID))
        {
            Debug.Log(
                "BOWL REJECTED: " +
                ingredient.ItemID +
                " is already in the bowl"
            );

            return false;
        }

        PotIngredient bowlIngredient =
            new PotIngredient();

        bowlIngredient.itemID =
            ingredient.ItemID;

        bowlIngredient.isChopped =
            ingredient.IsChopped;

        ingredients.Add(bowlIngredient);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .PlayIngredientIntoUtensil();
        }

        MakePersistent();

        Debug.Log(
            ingredient.ItemID +
            " ADDED TO BOWL"
        );

        Debug.Log("BOWL NOW CONTAINS:");

        foreach (PotIngredient item in ingredients)
        {
            Debug.Log("- " + item.itemID);
        }

        CheckDoughReady();

        return true;
    }

    private bool HasIngredient(string itemID)
    {
        return ingredients.Exists(
            ingredient =>
                ingredient.itemID == itemID
        );
    }

    private RecipeStep GetDoughStep()
    {
        if (TaskManager.Instance == null ||
            TaskManager.Instance.ActiveRecipe == null)
        {
            return null;
        }

        return TaskManager.Instance.ActiveRecipe.steps.Find(
            step =>
                !step.completed &&
                step.usesBowl
        );
    }

    private void CheckDoughReady()
    {
        RecipeStep doughStep = GetDoughStep();

        if (doughStep == null)
            return;

        bool waterReady =
            !doughStep.requiresBowlWater ||
            hasWater;

        bool ingredientsReady = true;

        foreach (PotIngredientRequirement requirement
                 in doughStep.requiredBowlIngredients)
        {
            bool found = HasIngredient(requirement.itemID);

            Debug.Log(
                "DOUGH REQUIREMENT: " +
                requirement.itemID +
                " | Found: " +
                found
            );

            if (!found)
            {
                ingredientsReady = false;
            }
        }

        Debug.Log(
            "DOUGH CHECK -> Water: " +
            waterReady +
            ", Ingredients: " +
            ingredientsReady
        );

        if (!waterReady || !ingredientsReady)
            return;

        if (doughReady)
            return;

        doughReady = true;

        Debug.Log("DOUGH READY = TRUE");

        if (bowlAnimator != null)
        {
            bowlAnimator.SetBool(
                "DoughMix",
                true
            );
        }
    }

    public void SetKneading(bool kneading)
    {
        if (!doughReady || doughMixed)
            return;

        if (bowlAnimator != null)
        {
            bowlAnimator.SetBool(
                "IsKneading",
                kneading
            );
        }

        if (AudioManager.Instance != null)
        {
            if (kneading)
            {
                AudioManager.Instance
                    .StartKneading();
            }
            else
            {
                AudioManager.Instance
                    .StopKneading();
            }
        }
    }

    public void RegisterKnead()
    {
        if (!doughReady || doughMixed)
            return;

        RecipeStep doughStep =
            GetDoughStep();

        if (doughStep == null)
            return;

        kneadCount++;

        Debug.Log(
            "KNEAD: " +
            kneadCount + "/" +
            doughStep.requiredKneads
        );

        UpdateKneadProgress(
            (float)kneadCount /
            doughStep.requiredKneads
        );

        if (kneadCount >=
            doughStep.requiredKneads)
        {
            FinishDough(doughStep);
        }
    }

    private void FinishDough(RecipeStep doughStep)
    {
        doughMixed = true;

        SetKneading(false);

        HideKneadProgress();

        Debug.Log("DOUGH FINISHED!");

        if (bowlAnimator != null)
        {
            bowlAnimator.SetBool(
                "IsKneading",
                false
            );

            bowlAnimator.SetBool(
                "IsKneaded",
                true
            );
        }

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance
                .CompleteRecipeStepOutOfOrder(
                    doughStep.stepID
                );
        }
    }

    public void BeginKneading()
    {
        if (!doughReady || doughMixed)
            return;

        kneadStartX = transform.position.x;
        lastDirection = 0;

        SetKneading(false);
    }

    public void CheckKneadingMovement()
    {
        if (!doughReady || doughMixed)
            return;

        float difference =
            transform.position.x - kneadStartX;

        int direction = 0;

        if (difference >= minimumKneadDistance)
        {
            direction = 1;
        }
        else if (
            difference <= -minimumKneadDistance)
        {
            direction = -1;
        }

        if (direction == 0)
            return;

        if (direction != lastDirection)
        {
            RegisterKnead();

            lastDirection = direction;
            kneadStartX = transform.position.x;

            SetKneading(true);

            lastKneadTime = Time.time;
        }
    }

    private void UpdateKneadProgress(float progress)
    {
        if (kneadProgressUI != null)
        {
            kneadProgressUI.SetActive(true);
        }

        if (kneadProgressSlider != null)
        {
            kneadProgressSlider.value = progress;
        }
    }

    private void HideKneadProgress()
    {
        if (kneadProgressUI != null)
        {
            kneadProgressUI.SetActive(false);
        }
    }

    public bool TryTakeDough()
    {
        if (!doughMixed)
            return false;

        hasWater = false;
        doughReady = false;
        doughMixed = false;

        kneadCount = 0;
        ingredients.Clear();

        HideKneadProgress();

        if (bowlAnimator != null)
        {
            bowlAnimator.ResetTrigger("Fill");

            bowlAnimator.SetBool("DoughMix", false);
            bowlAnimator.SetBool("IsKneading", false);
            bowlAnimator.SetBool("IsKneaded", false);

            bowlAnimator.Play("Empty", 0, 0f);
        }

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled = false;
        }

        Debug.Log("Finished dough removed from bowl");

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

        pickup.transform.SetParent(
            TaskManager.Instance.GetPersistentTransform()
        );

        madePersistent = true;

        Debug.Log(
            "Bowl made persistent without changing its location state"
        );
    }

    private void OnEnable()
    {
        SyncVisualState();
    }

    private void SyncVisualState()
    {
        if (bowlAnimator == null)
            return;

        bowlAnimator.SetBool("DoughMix", doughReady);
        bowlAnimator.SetBool("IsKneaded", doughMixed);

        // Don't resume the active kneading animation
        // just because the bowl changed scenes.
        bowlAnimator.SetBool("IsKneading", false);

        if (contentsRenderer != null)
        {
            contentsRenderer.enabled =
                hasWater ||
                ingredients.Count > 0 ||
                doughReady ||
                doughMixed;
        }

        Debug.Log(
            "SYNC BOWL -> Water: " + hasWater +
            " | DoughReady: " + doughReady +
            " | DoughMixed: " + doughMixed
        );
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopKneading();
        }
    }
}