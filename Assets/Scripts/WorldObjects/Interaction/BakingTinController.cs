using UnityEngine;

public class BakingTinController : MonoBehaviour, ICuttable
{
    [SerializeField] private GameObject pieVisual;
    [SerializeField] private SpriteRenderer pieSprite;

    [Header("Pie Sprites")]
    [SerializeField] private Sprite unbakedPieSprite;
    [SerializeField] private Sprite bakedPieSprite;
    [SerializeField] private Sprite slicedPieSprite;

    private bool hasAppleMixture = false;
    private bool hasDough = false;

    private bool madePersistent = false;

    private bool pieAssembled = false;
    private bool baked = false;
    private bool sliced = false;

    public bool PieAssembled => pieAssembled;
    public bool IsBaked => baked;
    public bool IsSliced => sliced;

    public bool CanBake =>
    pieAssembled &&
    !baked &&
    gameObject.activeInHierarchy;

    [Header("Pie Cutting")]
    [SerializeField] private int requiredCuts = 3;
    [SerializeField] private GameObject pieSliceObject;

    public bool CanCut =>
    baked && !sliced;

    private int pieCutCount = 0;

    private void Start()
    {
        UpdateVisual();
    }

    public bool TryAddPot(PotController pot)
    {
        if (pot == null ||
            pieAssembled ||
            hasAppleMixture)
        {
            return false;
        }

        if (!pot.TryTakeCookedMixture())
        {
            Debug.Log(
                "Pot does not contain cooked filling"
            );

            return false;
        }

        hasAppleMixture = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .PlayIngredientIntoUtensil();
        }

        MakePersistent();

        Debug.Log(
            "Apple mixture added to baking tray"
        );

        CheckPieAssembly();

        return true;
    }

    public bool TryAddBowl(BowlController bowl)
    {
        if (bowl == null ||
            pieAssembled ||
            hasDough)
        {
            return false;
        }

        if (!bowl.TryTakeDough())
        {
            Debug.Log(
                "Bowl does not contain finished dough"
            );

            return false;
        }

        hasDough = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .PlayIngredientIntoUtensil();
        }

        MakePersistent();

        Debug.Log(
            "Dough added to baking tray"
        );

        CheckPieAssembly();

        return true;
    }

    private void CheckPieAssembly()
    {
        Debug.Log(
            "PIE ASSEMBLY CHECK -> Dough: " +
            hasDough +
            ", Apple Mixture: " +
            hasAppleMixture
        );

        if (!hasAppleMixture ||
            !hasDough)
        {
            return;
        }

        if (pieAssembled)
            return;

        pieAssembled = true;

        Debug.Log(
            "UNBAKED APPLE PIE ASSEMBLED!"
        );

        UpdateVisual();

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance
                .CompleteRecipeStepOutOfOrder(
                    "assemble_pie"
                );
        }
    }

    public void Bake()
    {
        if (!pieAssembled || baked)
            return;

        baked = true;

        Debug.Log("Apple pie baked!");

        UpdateVisual();

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance
                .CompleteRecipeStepOutOfOrder(
                    "bake_pie"
                );
        }
    }

    public void Slice()
    {
        if (!baked || sliced)
            return;

        sliced = true;

        Debug.Log("Slice cut from apple pie!");

        UpdateVisual();

        if (pieSliceObject != null)
        {
            pieSliceObject.SetActive(true);

            PickupObject slicePickup =
                pieSliceObject.GetComponent<PickupObject>();

            if (slicePickup != null &&
                TaskManager.Instance != null)
            {
                pieSliceObject.transform.SetParent(
                    TaskManager.Instance
                        .GetPersistentTransform()
                );

                pieSliceObject.transform.position =
                    transform.position +
                    new Vector3(1f, 0f, 0f);

                TaskManager.Instance
                    .StoreInCurrentScene(
                        slicePickup
                    );
            }
        }
    }

    private void UpdateVisual()
    {
        if (pieVisual == null ||
            pieSprite == null)
        {
            return;
        }

        pieVisual.SetActive(pieAssembled);

        if (!pieAssembled)
            return;

        if (sliced)
        {
            pieSprite.sprite =
                slicedPieSprite;
        }
        else if (baked)
        {
            pieSprite.sprite =
                bakedPieSprite;
        }
        else
        {
            pieSprite.sprite =
                unbakedPieSprite;
        }
    }

    private void MakePersistent()
    {
        if (madePersistent)
            return;

        PickupObject pickup =
            GetComponent<PickupObject>();

        if (pickup == null ||
            TaskManager.Instance == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(pickup.WorldItemID))
        {
            TaskManager.Instance.MarkWorldItemCollected(
                pickup.WorldItemID
            );
        }

        TaskManager.Instance.StoreInCurrentScene(
            pickup
        );

        madePersistent = true;
    }

    public void RegisterCut()
    {
        if (!CanCut)
            return;

        pieCutCount++;

        Debug.Log(
            "PIE CUT: " +
            pieCutCount + "/" +
            requiredCuts
        );

        if (pieCutCount >= requiredCuts)
        {
            Slice();
        }
    }
}
