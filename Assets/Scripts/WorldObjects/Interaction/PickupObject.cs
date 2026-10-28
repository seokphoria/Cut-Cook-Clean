using UnityEngine;
using System.Collections;

public enum ItemLocation
{
    World,
    Inventory,
    Equipped
}

public class PickupObject : MonoBehaviour
{
    [SerializeField] private string itemID;
    [SerializeField] private string worldItemID;

    [SerializeField] private bool isWashed = false;
    [SerializeField] private bool isChopped = false;
    [SerializeField] private bool isBoiled = false;
    [SerializeField] private bool isBaked = false;
    [SerializeField] private bool isPlated = false;

    [SerializeField] private SpriteRenderer grimeSprite;
    [SerializeField] private float grimeFadeTime = 1f;

    [SerializeField] private SpriteRenderer mainSprite;
    [SerializeField] private Sprite choppedSprite;

    public ItemLocation Location { get; private set; } = ItemLocation.World;
    public string StoredScene { get; private set; } = "";
    public Vector3 StoredPosition { get; private set; }

    public string ItemID => itemID;
    public string WorldItemID => worldItemID;
    public bool HasBeenRemovedFromWorld =>
        Location != ItemLocation.World ||
        !string.IsNullOrEmpty(StoredScene);

    public bool IsWashed => isWashed;
    public bool IsChopped => isChopped;
    public bool IsBoiled => isBoiled;
    public bool IsBaked => isBaked;
    public bool IsPlated => isPlated;

    public void SetLocation(ItemLocation newLocation)
    {
        Location = newLocation;

        Debug.Log(
            itemID + " location changed to " + Location
        );
    }

    public void StoreInScene(string sceneName, Vector3 position)
    {
        Location = ItemLocation.World;

        StoredScene = sceneName;
        StoredPosition = position;

        Debug.Log(
            itemID +
            " stored in " +
            StoredScene +
            " at " +
            StoredPosition
        );
    }

    public void ClearStoredScene()
    {
        StoredScene = "";
        StoredPosition = Vector3.zero;
    }

    private void Start()
    {
        UpdateVisuals();

        if (TaskManager.Instance != null &&
        !string.IsNullOrEmpty(worldItemID))
        {
            if (TaskManager.Instance.WasWorldItemCollected(worldItemID))
            {
                Destroy(gameObject);
                return;
            }
        }
    }

    public bool IsRecipeCard()
    {
        return CompareTag("RecipeCard");
    }

    public bool IsFoodObject()
    {
        return CompareTag("FoodObject");
    }

    public bool IsUtensil()
    {
        return CompareTag("Utensil");
    }

    public void Wash()
    {
        if (!IsFoodObject() || isWashed)
            return;

        isWashed = true;

        if (grimeSprite != null)
        {
            StartCoroutine(FadeGrime());
        }

        if (itemID == "apple")
        {
            TaskManager.Instance.CompleteRecipeStep(
                "wash_apple"
            );
        }

        Debug.Log(itemID + " has been washed!");
    }

    private IEnumerator FadeGrime()
    {
        float elapsed = 0f;

        Color startColor = grimeSprite.color;

        while (elapsed < grimeFadeTime)
        {
            elapsed += Time.deltaTime;

            float alpha =
                Mathf.Lerp(
                    startColor.a,
                    0f,
                    elapsed / grimeFadeTime
                );

            Color newColor = startColor;
            newColor.a = alpha;

            grimeSprite.color = newColor;

            yield return null;
        }

        Color finalColor = startColor;
        finalColor.a = 0f;

        grimeSprite.color = finalColor;
        grimeSprite.gameObject.SetActive(false);
    }

    public void Chop()
    {
        if (!IsFoodObject())
            return;

        if (isChopped)
            return;

        if (!isWashed)
        {
            Debug.Log(itemID + " must be washed first!");
            return;
        }

        isChopped = true;

        if (mainSprite != null && choppedSprite != null)
        {
            mainSprite.sprite = choppedSprite;
        }

        TaskManager.Instance.CompleteRecipeStep(
            "chop_apple"
        );

        Debug.Log(itemID + " has been chopped!");
    }

    private void UpdateVisuals()
    {
        if (grimeSprite == null)
            return;

        grimeSprite.gameObject.SetActive(!isWashed);

        if (!isWashed)
        {
            Color color = grimeSprite.color;
            color.a = 1f;
            grimeSprite.color = color;
        }
    }
}