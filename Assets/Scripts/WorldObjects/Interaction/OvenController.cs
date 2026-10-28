using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class OvenController : MonoBehaviour
{
    [Header("Baking")]
    [SerializeField] private float bakeTime = 5f;

    [Header("Baking Overlay")]
    [SerializeField] private CanvasGroup bakingOverlay;
    [SerializeField] private TMP_Text bakingText;
    [SerializeField] private Slider bakingProgress;

    [Header("Fade")]
    [SerializeField] private float fadeDuration = 0.5f;

    private bool isBaking = false;

    private void Start()
    {
        bakingOverlay.alpha = 0f;
        bakingOverlay.blocksRaycasts = false;

        bakingProgress.value = 0f;
    }

    public void OnBake(InputValue value)
    {
        if (!value.isPressed || isBaking)
            return;

        TryBake();
    }

    private void TryBake()
    {
        BakingTinController tin =
            FindAnyObjectByType<BakingTinController>();

        if (tin == null ||
            !tin.gameObject.activeInHierarchy)
        {
            Debug.Log(
                "No baking tin available in StoveTop!"
            );

            return;
        }

        if (!tin.PieAssembled)
        {
            Debug.Log(
                "Pie is not assembled yet!"
            );

            return;
        }

        if (tin.IsBaked)
        {
            Debug.Log(
                "Pie is already baked!"
            );

            return;
        }

        StartCoroutine(
            BakeRoutine(tin)
        );
    }

    private IEnumerator BakeRoutine(
        BakingTinController tin)
    {
        isBaking = true;

        // Fade screen to black
        bakingOverlay.blocksRaycasts = true;

        yield return FadeOverlay(0f, 1f);

        bakingText.text = "Baking...";
        bakingProgress.value = 0f;

        // Bake for 5 seconds
        float elapsed = 0f;

        while (elapsed < bakeTime)
        {
            elapsed += Time.deltaTime;

            bakingProgress.value =
                Mathf.Clamp01(elapsed / bakeTime);

            yield return null;
        }

        bakingProgress.value = 1f;

        tin.Bake();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayFinishedBaking();
        }

        Debug.Log("Baking complete!");

        yield return new WaitForSeconds(0.25f);

        yield return FadeOverlay(1f, 0f);

        bakingOverlay.blocksRaycasts = false;

        isBaking = false;
    }

    private IEnumerator FadeOverlay(
        float startAlpha,
        float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            bakingOverlay.alpha =
                Mathf.Lerp(
                    startAlpha,
                    endAlpha,
                    elapsed / fadeDuration
                );

            yield return null;
        }

        bakingOverlay.alpha = endAlpha;
    }
}