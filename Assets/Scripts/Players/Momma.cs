using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Momma : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float moveDistance = 1f;
    public LayerMask solidObjectsLayer;

    private bool isMoving;
    private Vector2 input;

    private Animator animator;
    private BoxCollider2D feetCollider;

    private IInteractable currentInteractable;

    private bool walkingSoundPlaying = false;

    // Grab necessary components at game start
    private void Awake()
    {
        Debug.Log("MOMMA SCRIPT STARTED");
        animator = GetComponent<Animator>();
        feetCollider = GetComponent<BoxCollider2D>();
    }

    // When TopDownHome Scene starts, if a player position is already saved, then it is restored to keep scene transitions smooth
    private void Start()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.hasSavedPlayerPosition)
        {
            transform.position = GameManager.Instance.playerPosition;

            Debug.Log("Restored Momma position: " + transform.position);
        }
    }

    // Reads input value of keys mapped on player controller, and shows animation accordingly
    public void OnMove(InputValue value)
    {
        input = value.Get<Vector2>();

        if (input != Vector2.zero)
        {
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);
        }

        // Prevent diagonal movement
        if (input.x != 0)
        {
            input.y = 0;
        }
    }

    // Detects whether player is moving or not, and allows character to walk wherever it is walkable per frame
    private void Update()
    {
        if (!isMoving && input != Vector2.zero)
        {
            var targetPos = transform.position;

            targetPos.x += input.x * moveDistance;
            targetPos.y += input.y * moveDistance;

            if (IsWalkable(targetPos))
            {
                StartCoroutine(Move(targetPos));
            }
        }

        animator.SetBool("isMoving", isMoving);

        UpdateWalkingSound();
    }

    // Snaps player into nearest walkable unit space, helper method.
    IEnumerator Move(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPos;

        isMoving = false;
    }

    // Checks for collisions with certain objects, and ensures player can only walk in areas that are not blocked
    private bool IsWalkable(Vector3 targetPos)
    {

        Vector2 feetPosition =
            (Vector2)targetPos + feetCollider.offset;

        Collider2D collision = Physics2D.OverlapBox(
            feetPosition,
            feetCollider.size * 0.8f,
            0f,
            solidObjectsLayer
        );

        return collision == null;
    }

    // Trigger ability to interact when entering the object interaction zone
    private void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponent<IInteractable>();

        if (interactable != null)
        {
            currentInteractable = interactable;
            Debug.Log("Can interact with: " + other.name);
        }
    }

    // Remove ability to interact when exiting interaction zone
    private void OnTriggerExit2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponent<IInteractable>();

        if (interactable != null && interactable == currentInteractable)
        {
            currentInteractable = null;
            Debug.Log("Left interaction zone");
        }
    }

    // When interact input is pressed, do action
    public void OnInteract(InputValue value)
    {
        if (value.isPressed && currentInteractable != null)
        {
            Debug.Log("Interact pressed!");
            GameManager.Instance.SavePlayerPosition(transform.position);
            currentInteractable.Interact();
        }
    }

    // Plays walking sound when player is moving, and stops when player stops.
    private void UpdateWalkingSound()
    {
        if (AudioManager.Instance == null)
            return;

        if (isMoving && !walkingSoundPlaying)
        {
            AudioManager.Instance.StartWalking();

            walkingSoundPlaying = true;
        }
        else if (!isMoving &&
                 input == Vector2.zero &&
                 walkingSoundPlaying)
        {
            AudioManager.Instance.StopWalking();

            walkingSoundPlaying = false;
        }
    }

    // Ensures walking sound stops when switching between scenes.
    private void OnDisable()
    {
        if (walkingSoundPlaying &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.StopWalking();
        }

        walkingSoundPlaying = false;
    }
}