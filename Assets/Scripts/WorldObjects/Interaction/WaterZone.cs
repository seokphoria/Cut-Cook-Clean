using System.Collections;
using UnityEngine;

public class WaterZone : MonoBehaviour
{
    [SerializeField] private float washTime = 3f;

    private PickupObject currentFood;
    private Coroutine washCoroutine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("WATER ZONE ENTERED BY: " + other.name);

        PickupObject pickup = other.GetComponentInParent<PickupObject>();

        if (pickup == null)
        {
            Debug.Log("Water touched something, " + "but it isn't a PickupObject");

            return;
        }


        // POT
        PotController pot = pickup.GetComponent<PotController>();

        if (pot != null)
        {
            TryFillPot(pot);
            return;
        }

        // BOWL
        BowlController bowl =
            pickup.GetComponent<BowlController>();

        if (bowl != null)
        {
            TryFillBowl(bowl);
            return;
        }


        // FOOD
        if (!pickup.IsFoodObject())
        {
            Debug.Log(pickup.name + " isn't a FoodObject");

            return;
        }

        if (pickup.IsWashed)
        {
            Debug.Log(pickup.name + " is already washed");

            return;
        }

        Debug.Log("Started washing " + pickup.name);

        currentFood = pickup;

        washCoroutine = StartCoroutine(WashFood(pickup));
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PickupObject food =
            other.GetComponentInParent<PickupObject>();

        if (food == null || food != currentFood)
            return;

        CancelWashing();
    }

    private IEnumerator WashFood(PickupObject food)
    {
        Debug.Log("Washing " + food.name + " for " + washTime + " seconds");

        yield return new WaitForSeconds(washTime);

        if (food != null)
        {
            Debug.Log(food.name + " IS CLEAN!");

            food.Wash();
        }

        currentFood = null;
        washCoroutine = null;
    }

    private void CancelWashing()
    {
        if (washCoroutine != null)
        {
            StopCoroutine(washCoroutine);
            washCoroutine = null;
        }

        if (currentFood != null)
        {
            Debug.Log("Stopped washing " + currentFood.name);
        }

        currentFood = null;
    }

    private void TryFillPot(PotController pot)
    {
        if (pot == null)
            return;

        if (pot.HasWater)
        {
            Debug.Log("Pot already contains water");
            return;
        }

        if (TaskManager.Instance == null)
            return;

        RecipeStep waterStep = TaskManager.Instance.GetIncompleteWaterStep();

        if (waterStep == null)
        {
            Debug.Log("Active recipe does not currently require water");
            return;
        }

        Debug.Log("Recipe requires water - filling pot");

        pot.FillWithWater(waterStep.stepID);
    }

    private void TryFillBowl(BowlController bowl)
    {
        if (bowl.HasWater)
        {
            Debug.Log(
                "Bowl already contains water"
            );

            return;
        }

        if (TaskManager.Instance == null ||
            TaskManager.Instance.ActiveRecipe == null)
        {
            return;
        }

        RecipeStep doughStep =
            TaskManager.Instance.ActiveRecipe.steps.Find(
                step =>
                    !step.completed &&
                    step.usesBowl &&
                    step.requiresBowlWater
            );

        if (doughStep == null)
        {
            Debug.Log(
                "Active recipe does not require " +
                "water in the bowl"
            );

            return;
        }

        bowl.FillWithWater();
    }

    private void OnDisable()
    {
        CancelWashing();
    }
}