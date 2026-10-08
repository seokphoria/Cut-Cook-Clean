using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Momma : MonoBehaviour
{
    public float moveSpeed = 5f;

    private bool isMoving;
    private Vector2 input;

    public void OnMove(InputValue value)
    {
        input = value.Get<Vector2>();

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

            targetPos.x += input.x;
            targetPos.y += input.y;

            StartCoroutine(Move(targetPos));
        }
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
}