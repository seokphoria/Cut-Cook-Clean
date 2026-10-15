using UnityEngine;
using UnityEngine.Rendering;

public class YSort : MonoBehaviour
{
    private SortingGroup sortingGroup;

    private void Awake()
    {
        sortingGroup = GetComponent<SortingGroup>();
    }

    private void LateUpdate()
    {
        sortingGroup.sortingOrder =
            Mathf.RoundToInt(transform.position.y * -100);
    }
}