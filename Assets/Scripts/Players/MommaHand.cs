using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MommaHand : MonoBehaviour
{
    private Camera mainCamera;
    private Vector2 pointerPosition;

    private PickupObject heldObject;
    [SerializeField] private LayerMask pickupLayer;

    private Vector3 originalPosition;
    [SerializeField] private Vector2 holdOffset = new Vector2(-1f, 1f);

    // Grab necessary components at game start
    private void Awake()
    {
        Debug.Log("MOMMA HAND SCRIPT STARTED");
        mainCamera = Camera.main;
    }

    public void OnPoint(InputValue value)
    {
        pointerPosition = value.Get<Vector2>();
        Debug.Log("Pointer: " + pointerPosition);
    }

    // When 
    private void Update()
    {
        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(pointerPosition);

        worldPosition.z = transform.position.z;

        transform.position = worldPosition;

        if (heldObject != null)
        {
            Vector3 heldPosition = worldPosition;

            heldPosition.x += holdOffset.x;
            heldPosition.y += holdOffset.y;

            heldPosition.z = heldObject.transform.position.z;

            heldObject.transform.position = heldPosition;

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                Debug.Log("Mouse released - dropping object");
                DropObject();
            }
        }
    }

    public void OnClick(InputValue value)
    {

        if (!value.isPressed)
            return;

        Debug.Log("Mouse pressed - trying to grab");
        TryGrabObject();
    }

    public void OnExit(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Exit pressed!");

            SceneTransition.Instance.LoadScene("TopDownHome");
        }
    }

    private void TryGrabObject()
    {
        Vector2 worldPosition =
            mainCamera.ScreenToWorldPoint(pointerPosition);

        Debug.Log("Trying grab at: " + worldPosition);

        Collider2D hit = Physics2D.OverlapPoint(
            worldPosition,
            pickupLayer
        );

        if (hit == null)
        {
            Debug.Log("Nothing detected!");
            return;
        }

        Debug.Log("Collider detected: " + hit.gameObject.name);

        PickupObject pickup = hit.GetComponent<PickupObject>();

        if (pickup == null)
        {
            Debug.Log("Collider found, but no PickupObject component!");
            return;
        }

        SlotBox currentSlot =
            pickup.GetComponentInParent<SlotBox>();

        if (pickup.Location == ItemLocation.World &&
            string.IsNullOrEmpty(pickup.StoredScene))
        {
            TaskManager.Instance.MarkWorldItemCollected(
                pickup.WorldItemID
            );
        }

        if (currentSlot != null)
        {
            currentSlot.RemoveItem();

            pickup.transform.SetParent(
                TaskManager.Instance.GetPersistentTransform()
            );

            Debug.Log("Removed item from inventory slot");
        }

        heldObject = pickup;

        if (pickup.ItemID == "apple")
        {
            TaskManager.Instance.CompleteRecipeStep(
                "grab_apple"
            );
        }

        //originalPosition = pickup.transform.position;

        Debug.Log("Picked up: " + pickup.name);
    }

    private void DropObject()
    {
        if (heldObject == null)
            return;

        Vector2 dropPosition = heldObject.transform.position;

        Debug.Log("Dropping at: " + dropPosition);

        if (heldObject.IsRecipeCard() &&
            TaskManager.Instance.EquipBox.Contains(dropPosition))
        {

            Debug.Log("Recipe can be equipped");

            TaskManager.Instance.EquipRecipe(heldObject);
        } 
        else if (heldObject.IsFoodObject())
        {
            foreach (SlotBox slot in TaskManager.Instance.InventorySlots)
            {
                Debug.Log(
                    "Checking slot: " + slot.name +
                    " at " + dropPosition
                );

                if (slot != null &&
                    slot.Contains(dropPosition) &&
                    slot.IsEmpty)
                {
                    Debug.Log(
                        "Food dropped into " + slot.name
                    );

                    TaskManager.Instance.EquipFood(
                        heldObject,
                        slot
                    );

                    heldObject = null;
                    return;
                }
            }
        }
        TaskManager.Instance.StoreInCurrentScene(heldObject);

        heldObject = null;
    }

    //private bool IsMoveable(Vector3 targetPos)
    //{

    //}

    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    IInteractable interactable = other.GetComponent<IInteractable>();

    //    if (interactable != null)
    //    {
    //        currentInteractable = interactable;
    //        Debug.Log("Can interact with: " + other.name);
    //    }
    //}

    //private void OnTriggerExit2D(Collider2D other)
    //{
    //    IInteractable interactable = other.GetComponent<IInteractable>();

    //    if (interactable != null && interactable == currentInteractable)
    //    {
    //        currentInteractable = null;
    //        Debug.Log("Left interaction zone");
    //    }
    //}

    //public void OnInteractObject(InputValue value)
    //{
    //    if (value.isPressed && currentInteractable != null)
    //    {
    //        Debug.Log("Interact pressed!");
    //        currentInteractable.Interact();
    //    }
    //}
}