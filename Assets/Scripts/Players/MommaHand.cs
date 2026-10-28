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

            if (heldObject.IsUtensil())
            {
                SlotBox utensilSlot =
                    TaskManager.Instance.UtensilSlot;

                if (utensilSlot != null)
                {
                    bool hovering =
                        utensilSlot.Contains(
                            heldObject.transform.position
                        );

                    if (hovering && utensilSlot.IsEmpty)
                    {
                        utensilSlot.ShowHighlight();
                    }
                    else
                    {
                        utensilSlot.HideHighlight();
                    }
                }
            }

            KnifeController heldKnife =
                heldObject.GetComponent<KnifeController>();

            if (heldKnife != null)
            {
                heldKnife.CheckSwipe();
            }

            BowlController heldBowl =
                heldObject.GetComponent<BowlController>();

            if (heldBowl != null)
            {
                heldBowl.CheckKneadingMovement();
            }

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

        SlotBox utensilSlot =
            TaskManager.Instance.UtensilSlot;

        if (pickup.IsUtensil() &&
            utensilSlot != null &&
            utensilSlot.StoredItem == pickup)
        {
            currentSlot = utensilSlot;
        }

        if (currentSlot != null)
        {
            currentSlot.RemoveItem();

            Debug.Log(
                "REMOVED FROM SLOT: " +
                currentSlot.name +
                " | IsEmpty: " +
                currentSlot.IsEmpty
            );

            pickup.transform.SetParent(
                TaskManager.Instance.GetPersistentTransform()
            );
        }

        if (pickup.Location == ItemLocation.World &&
            string.IsNullOrEmpty(pickup.StoredScene))
        {
            TaskManager.Instance.MarkWorldItemCollected(
                pickup.WorldItemID
            );

            pickup.transform.SetParent(
                TaskManager.Instance.GetPersistentTransform()
            );
        }

        heldObject = pickup;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGrab();
        }

        if (currentSlot != null)
        {
            currentSlot.RemoveItem();

            pickup.transform.SetParent(
                TaskManager.Instance.GetPersistentTransform()
            );

            Debug.Log("Removed item from inventory slot");
        }

        BowlController bowl =
            heldObject.GetComponent<BowlController>();

        if (bowl != null)
        {
            bowl.BeginKneading();
        }

        if (pickup.ItemID == "apple")
        {
            TaskManager.Instance.CompleteRecipeStep(
                "grab_apple"
            );
        }

        KnifeController knife =
            heldObject.GetComponent<KnifeController>();

        if (knife != null)
        {
            knife.BeginUse();
        }

        //originalPosition = pickup.transform.position;

        Debug.Log("Picked up: " + pickup.name);
    }

    private void DropObject()
    {
        if (heldObject == null)
            return;

        if (heldObject.IsUtensil())
        {
            SlotBox utensilSlot =
                TaskManager.Instance.UtensilSlot;

            if (utensilSlot != null)
            {
                utensilSlot.HideHighlight();
            }
        }

        Vector2 dropPosition = heldObject.transform.position;

        if (heldObject.ItemID == "pie_slice")
        {
            PlateController plate =
                GetPlateAtPosition(dropPosition);

            if (plate != null &&
                plate.TryPlateSlice(heldObject))
            {
                heldObject = null;
                return;
            }
        }

        if (heldObject.IsFoodObject())
        {
            PotController pot =
                GetPotAtPosition(dropPosition);

            if (pot != null)
            {
                if (pot.TryAddIngredient(heldObject))
                {
                    Destroy(heldObject.gameObject);

                    heldObject = null;
                    return;
                }
            }

            BowlController bowl =
                GetBowlAtPosition(dropPosition);

            if (bowl != null &&
                bowl.TryAddIngredient(heldObject))
            {
                Destroy(heldObject.gameObject);

                heldObject = null;
                return;
            }
        }

        BakingTinController tray =
            GetTrayAtPosition(dropPosition);

        if (tray != null)
        {
            PotController heldPot =
                heldObject.GetComponent<PotController>();

            if (heldPot != null &&
                tray.TryAddPot(heldPot))
            {
                TaskManager.Instance
                    .StoreInCurrentScene(heldObject);

                heldObject = null;
                return;
            }


            BowlController heldBowl =
                heldObject.GetComponent<BowlController>();

            if (heldBowl != null &&
                tray.TryAddBowl(heldBowl))
            {
                TaskManager.Instance
                    .StoreInCurrentScene(heldObject);

                heldObject = null;
                return;
            }
        }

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
        else if (heldObject.IsUtensil())
        {
            SlotBox utensilSlot =
                TaskManager.Instance.UtensilSlot;

            if (utensilSlot != null &&
                utensilSlot.Contains(dropPosition) &&
                utensilSlot.IsEmpty)
            {
                Debug.Log(
                    "Utensil dropped into utensil slot"
                );

                TaskManager.Instance.EquipUtensil(
                    heldObject
                );

                heldObject = null;
                return;
            }
        }

        TaskManager.Instance.StoreInCurrentScene(heldObject);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDrop();
        }

        heldObject = null;
    }

    private PotController GetPotAtPosition(
    Vector2 position)
    {
        Collider2D[] hits =
            Physics2D.OverlapPointAll(position);

        foreach (Collider2D hit in hits)
        {
            PotController pot =
                hit.GetComponentInParent<PotController>();

            if (pot != null)
                return pot;
        }

        return null;
    }

    private BowlController GetBowlAtPosition(
    Vector2 position)
    {
        Collider2D[] hits =
            Physics2D.OverlapPointAll(position);

        foreach (Collider2D hit in hits)
        {
            BowlController bowl =
                hit.GetComponentInParent<BowlController>();

            if (bowl != null)
                return bowl;
        }

        return null;
    }

    private BakingTinController GetTrayAtPosition(
    Vector2 position)
    {
        Collider2D[] hits =
            Physics2D.OverlapPointAll(position);

        foreach (Collider2D hit in hits)
        {
            BakingTinController tray =
                hit.GetComponentInParent
                    <BakingTinController>();

            if (tray != null)
                return tray;
        }

        return null;
    }

    private PlateController GetPlateAtPosition(
    Vector2 position)
    {
        Collider2D[] hits =
            Physics2D.OverlapPointAll(position);

        foreach (Collider2D hit in hits)
        {
            PlateController plate =
                hit.GetComponentInParent<PlateController>();

            if (plate != null)
                return plate;
        }

        return null;
    }
}