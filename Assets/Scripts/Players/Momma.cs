using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Momma : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float moveDistance = 0.5f;
    public LayerMask solidObjectsLayer;

    private bool isMoving;
    private Vector2 input;

    private Animator animator;
    private BoxCollider2D feetCollider;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        feetCollider = GetComponent<BoxCollider2D>();
    }


    public void OnMove(InputValue value)
    {
        input = value.Get<Vector2>();

        if (input != Vector2.zero)
        {
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);
        }

        if (input.x != 0)
        {
            input.y = 0;
        }
    }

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
    }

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
}