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

    // Track cursor value
    public void OnPoint(InputValue value)
    {
        pointerPosition = value.Get<Vector2>();
    }

    // Ensures held object is tracked frame by frame
    private void Update()
    {
        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(pointerPosition);

        worldPosition.z = transform.position.z;

        transform.position = worldPosition;

        // Iterates held object position
        if (heldObject != null)
        {
            Vector3 heldPosition = worldPosition;

            heldPosition.x += holdOffset.x;
            heldPosition.y += holdOffset.y;

            heldPosition.z = heldObject.transform.position.z;

            heldObject.transform.position = heldPosition;

            // Check for object type, Utensil objects can be placed in the slot box 
            if (heldObject.IsUtensil())
            {
                SlotBox utensilSlot =
                    TaskManager.Instance.UtensilSlot;

                // Highlight over empty slot box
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

            // Establish knife object while being held, and use swipe logic to check for cuts
            KnifeController heldKnife =
                heldObject.GetComponent<KnifeController>();

            if (heldKnife != null)
            {
                heldKnife.CheckSwipe();
            }

            // Establish bowl object while being held, and use knead logic to check for kneading progress
            BowlController heldBowl =
                heldObject.GetComponent<BowlController>();

            if (heldBowl != null)
            {
                heldBowl.CheckKneadingMovement();
            }

            // Check for mouse dropping object
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                Debug.Log("Mouse released - dropping object");
                DropObject();
            }
        }
    }

    // When left mouse button is pressed, try to grab object if detected
    public void OnClick(InputValue value)
    {

        if (!value.isPressed)
            return;

        Debug.Log("Mouse pressed - trying to grab");
        TryGrabObject();
    }

    // When esc button is pressed, main scene is reloaded.
    public void OnExit(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Exit pressed!");

            SceneTransition.Instance.LoadScene("TopDownHome");
        }
    }

    // Method for grabbing objects.
    private void TryGrabObject()
    {
        Vector2 worldPosition =
            mainCamera.ScreenToWorldPoint(pointerPosition);

        Debug.Log("Trying grab at: " + worldPosition);

        // Check for collisions between collider of hand and object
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

        // Checks if object contains PickupObject.cs, which makes it interactable
        PickupObject pickup = hit.GetComponent<PickupObject>();

        if (pickup == null)
        {
            Debug.Log("Collider found, but no PickupObject component!");
            return;
        }

        // Grabs object stored in slot box of puch inventory if there is one, such as ingredients
        SlotBox currentSlot =
            pickup.GetComponentInParent<SlotBox>();

        // Grabs object stored in slot box of utensil slot if there is one, such as a utensil
        SlotBox utensilSlot =
            TaskManager.Instance.UtensilSlot;

        // Checks for object atrribute, then removes it from slot box ui and assigns the current scene as the parent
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

        // Officially assigns pickup object as the held object after all the checks, and plays grab audio
        heldObject = pickup;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGrab();
        }

        // Same logic for ingredients in inventory slots, and sets current scene as parent for object
        if (currentSlot != null)
        {
            currentSlot.RemoveItem();

            pickup.transform.SetParent(
                TaskManager.Instance.GetPersistentTransform()
            );

            Debug.Log("Removed item from inventory slot");
        }

        // Checks if current held object is a bowl, then calls kneading logic
        BowlController bowl =
            heldObject.GetComponent<BowlController>();

        if (bowl != null)
        {
            bowl.BeginKneading();
        }

        // Hardcoded task checker, to soon implement more robust code
        if (pickup.ItemID == "apple")
        {
            TaskManager.Instance.CompleteRecipeStep(
                "grab_apple"
            );
        }

        // Checks if current held object is a knife, then calls cutting logic
        KnifeController knife =
            heldObject.GetComponent<KnifeController>();

        if (knife != null)
        {
            knife.BeginUse();
        }

        Debug.Log("Picked up: " + pickup.name);
    }

    // Method for handling dropped objects
    private void DropObject()
    {
        if (heldObject == null)
            return;

        // Check if utensil is being dropped into slot box, and block if not empty
        if (heldObject.IsUtensil())
        {
            SlotBox utensilSlot =
                TaskManager.Instance.UtensilSlot;

            if (utensilSlot != null)
            {
                utensilSlot.HideHighlight();
            }
        }

        // Save position that object was dropped
        Vector2 dropPosition = heldObject.transform.position;

        // Hardcoded to handle apple pie slice plating game ending logic, to soon implement more robust code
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

        // Check if the object is a food object/usable ingredient
        if (heldObject.IsFoodObject())
        {
            // Check if it is being placed in a pot, then add the ingredient while destroying held instance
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

            // Check if it is being placed in a bowl, then add the ingredient while destroying held instance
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

        // Check if it is being placed in a baking tin, then add the ingredient while destroying held instance
        BakingTinController tray =
            GetTrayAtPosition(dropPosition);

        if (tray != null)
        {
            // Check for food object inside pot to be transferred
            PotController heldPot =
                heldObject.GetComponent<PotController>();

            if (heldPot != null &&
                tray.TryAddPot(heldPot))
            {
                TaskManager.Instance.StoreInCurrentScene(heldObject);

                heldObject = null;
                return;
            }

            // Check for food object inside bowl to be transferred
            BowlController heldBowl =
                heldObject.GetComponent<BowlController>();

            if (heldBowl != null &&
                tray.TryAddBowl(heldBowl))
            {
                TaskManager.Instance.StoreInCurrentScene(heldObject);

                heldObject = null;
                return;
            }
        }

        Debug.Log("Dropping at: " + dropPosition);

        // Check if object held is recipe card, and if equip box is empty when hovered (has an open drop position where collider is)
        if (heldObject.IsRecipeCard() &&
            TaskManager.Instance.EquipBox.Contains(dropPosition))
        {

            Debug.Log("Recipe can be equipped");

            TaskManager.Instance.EquipRecipe(heldObject);
        }
        // Check if food object is being dropped in open inventory slot
        else if (heldObject.IsFoodObject())
        {
            foreach (SlotBox slot in TaskManager.Instance.InventorySlots)
            {
                Debug.Log(
                    "Checking slot: " + slot.name +
                    " at " + dropPosition
                );

                //Checks if slot hovered is empty and has a drop position, then equip it and assign its parent as the inventory slot box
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
        // Check if utensil is being dropped in utensil slot if empty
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

        // Sets object current scene as parent, and stores it in there, then plays drop sound
        TaskManager.Instance.StoreInCurrentScene(heldObject);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDrop();
        }

        heldObject = null;
    }

    // Checks pot position and collisions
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

    // Checks bowl position and collisions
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

    // Checks tray position and collisions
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

    // Checks plate position and collisions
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