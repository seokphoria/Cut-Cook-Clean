using UnityEngine;

public class EquipBox : MonoBehaviour
{
    private Collider2D boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<Collider2D>();
    }

    public bool Contains(Vector2 position)
    {
        return boxCollider.OverlapPoint(position);
    }
}