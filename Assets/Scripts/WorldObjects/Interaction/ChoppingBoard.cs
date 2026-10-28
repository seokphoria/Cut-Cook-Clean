using UnityEngine;

public class ChoppingBoard : MonoBehaviour, ICuttable
{
    private PickupObject foodOnBoard;

    public PickupObject FoodOnBoard => foodOnBoard;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PickupObject food =
            other.GetComponentInParent<PickupObject>();

        if (food == null || !food.IsFoodObject())
            return;

        foodOnBoard = food;

        Debug.Log(food.name + " is on chopping board");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PickupObject food =
            other.GetComponentInParent<PickupObject>();

        if (food == foodOnBoard)
        {
            foodOnBoard = null;

            Debug.Log("Food left chopping board");
        }
    }

    [SerializeField] private int requiredCuts = 3;

    private int cutCount = 0;

    public bool CanCut
    {
        get
        {
            return FoodOnBoard != null &&
                   FoodOnBoard.IsWashed &&
                   !FoodOnBoard.IsChopped;
        }
    }

    public void RegisterCut()
    {
        if (!CanCut)
            return;

        cutCount++;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayChop();
        }

        Debug.Log(
            "APPLE CUT: " +
            cutCount + "/" +
            requiredCuts
        );

        if (cutCount >= requiredCuts)
        {
            FoodOnBoard.Chop();

            cutCount = 0;

            Debug.Log(
                "APPLE FULLY CHOPPED!"
            );
        }
    }
}