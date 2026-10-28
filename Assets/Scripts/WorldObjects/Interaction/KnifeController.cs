using UnityEngine;

public class KnifeController : MonoBehaviour
{
    [Header("Swipe Settings")]
    [SerializeField] private float minimumCutDistance = 0.5f;

    private float previousKnifeY;
    private float swipeStartY;

    private bool isSwipingDown = false;
    private bool waitingForUpstroke = false;

    private ICuttable touchedTarget;

    private Collider2D knifeCollider;


    private void Awake()
    {
        knifeCollider = GetComponent<Collider2D>();

        if (knifeCollider == null)
        {
            Debug.LogWarning(
                "KnifeController needs a Collider2D!"
            );
        }
    }

    public void BeginUse()
    {
        previousKnifeY =
            transform.position.y;

        swipeStartY =
            previousKnifeY;

        isSwipingDown = false;
        waitingForUpstroke = false;

        touchedTarget = null;

        Debug.Log(
            "Knife grabbed and ready to cut"
        );
    }

    public void CheckSwipe()
    {
        float currentY =
            transform.position.y;

        // DOWNWARD MOVEMENT
        if (currentY < previousKnifeY)
        {
            if (!waitingForUpstroke)
            {
                if (!isSwipingDown)
                {
                    isSwipingDown = true;

                    swipeStartY =
                        previousKnifeY;

                    touchedTarget = null;

                    Debug.Log(
                        "DOWNWARD SWIPE STARTED"
                    );
                }

                ICuttable target =
                    FindCuttableUnderKnife();

                if (target != null &&
                    target.CanCut)
                {
                    touchedTarget = target;
                }


                float swipeDistance =
                    swipeStartY - currentY;


                if (swipeDistance >=
                    minimumCutDistance)
                {
                    Debug.Log(
                        "Full downward swipe detected"
                    );

                    if (touchedTarget != null &&
                        touchedTarget.CanCut)
                    {
                        Debug.Log(
                            "CUT TARGET HIT"
                        );

                        touchedTarget.RegisterCut();
                    }
                    else
                    {
                        Debug.Log(
                            "Swipe missed a valid target!"
                        );
                    }

                    isSwipingDown = false;
                    waitingForUpstroke = true;
                }
            }
        }

        // UPWARD MOVEMENT
        else if (currentY > previousKnifeY)
        {
            isSwipingDown = false;

            if (waitingForUpstroke)
            {
                waitingForUpstroke = false;
                touchedTarget = null;

                Debug.Log(
                    "Knife raised - ready for next cut"
                );
            }
        }


        previousKnifeY = currentY;
    }


    private ICuttable FindCuttableUnderKnife()
    {
        if (knifeCollider == null)
            return null;

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                knifeCollider.bounds.center,
                knifeCollider.bounds.size,
                0f
            );

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject)
                continue;

            MonoBehaviour[] behaviours =
                hit.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour behaviour
                     in behaviours)
            {
                if (behaviour is ICuttable cuttable &&
                    cuttable.CanCut)
                {
                    return cuttable;
                }
            }
        }

        return null;
    }
}