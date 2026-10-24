using System.Collections;
using UnityEngine;

public class WaterZone : MonoBehaviour
{
    [SerializeField] private float washTime = 3f;

    private PickupObject currentFood;
    private Coroutine washCoroutine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PickupObject food =
            other.GetComponentInParent<PickupObject>();

        if (food == null)
        {
            Debug.Log("Water touched something, but it isn't a PickupObject");
            return;
        }

        if (!food.IsFoodObject())
        {
            Debug.Log(food.name + " isn't a FoodObject");
            return;
        }

        if (food.IsWashed)
        {
            Debug.Log(food.name + " is already washed");
            return;
        }

        Debug.Log("Started washing " + food.name);

        currentFood = food;
        washCoroutine = StartCoroutine(WashFood(food));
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

    private void OnDisable()
    {
        CancelWashing();
    }
}