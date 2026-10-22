using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MommaHand : MonoBehaviour
{
    private Camera mainCamera;
    private Vector2 pointerPosition;

    private void Awake()
    {
        Debug.Log("MOMMA HAND SCRIPT STARTED");
        mainCamera = Camera.main;
        // animator = GetComponent<Animator>();
        // handCollider = GetComponent<BoxCollider2D>();
    }

    public void OnPoint(InputValue value)
    {
        pointerPosition = value.Get<Vector2>();
        Debug.Log("Pointer: " + pointerPosition);
    }

    private void Update()
    {
        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(pointerPosition);

        worldPosition.z = transform.position.z;

        transform.position = worldPosition;
    }

    public void OnClick(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Hand clicked!");
        }
    }

    public void OnExit(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Exit pressed!");

            SceneTransition.Instance.LoadScene("TopDownHome");
        }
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