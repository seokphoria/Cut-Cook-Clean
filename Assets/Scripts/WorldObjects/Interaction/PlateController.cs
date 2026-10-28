using UnityEngine;

public class PlateController : MonoBehaviour
{
    [Header("Slice Placement")]
    [SerializeField]
    private Vector3 slicePosition;

    private bool hasPieSlice = false;

    public bool HasPieSlice => hasPieSlice;

    public bool TryPlateSlice(PickupObject slice)
    {
        if (hasPieSlice ||
            slice == null ||
            slice.ItemID != "pie_slice")
        {
            return false;
        }

        hasPieSlice = true;

        slice.transform.SetParent(transform);
        slice.transform.localPosition =
            slicePosition;

        Collider2D sliceCollider =
            slice.GetComponent<Collider2D>();

        if (sliceCollider != null)
        {
            sliceCollider.enabled = false;
        }

        Debug.Log("Pie slice plated!");

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance
                .CompleteRecipeStepOutOfOrder(
                    "plate_pie"
                );
        }

        return true;
    }
}