using UnityEngine;

public class SlotBox : MonoBehaviour
{
    private Collider2D boxCollider;

    public PickupObject StoredItem { get; private set; }
    public bool IsEmpty => StoredItem == null;

    [SerializeField] private GameObject hoverOutline;

    private void Awake()
    {
        boxCollider = GetComponent<Collider2D>();

        if (hoverOutline != null)
            hoverOutline.SetActive(false);
    }

    public bool Contains(Vector2 position)
    {
        return boxCollider.OverlapPoint(position);
    }

    public void StoreItem(PickupObject item)
    {
        if (item == null)
            return;

        StoredItem = item;

        item.transform.SetParent(transform);
        item.transform.localPosition = Vector3.zero;

        Debug.Log(item.name + " stored in " + name);
    }

    public void RemoveItem()
    {
        if (StoredItem != null)
        {
            Debug.Log(StoredItem.name + " removed from " + name);
        }

        StoredItem = null;
    }

    public void ShowHighlight()
    {
        if (hoverOutline != null)
            hoverOutline.SetActive(true);
    }

    public void HideHighlight()
    {
        if (hoverOutline != null)
            hoverOutline.SetActive(false);
    }
}
