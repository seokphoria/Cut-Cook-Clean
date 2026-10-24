using UnityEngine;

public class RecipeCardSmol : MonoBehaviour
{
    private void Start()
    {
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        if (TaskManager.Instance == null)
            return;

        gameObject.SetActive(
            !TaskManager.Instance.recipeEquipped
        );
    }
}